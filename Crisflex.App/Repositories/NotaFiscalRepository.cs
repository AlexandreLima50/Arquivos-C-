using Dapper;
using Crisflex.App.Infrastructure;
using Microsoft.Data.SqlClient;

namespace Crisflex.App.Repositories;

/// <summary>
/// Repositório de acesso às tabelas CmNF (cabeçalho) e CmItNF (itens da nota fiscal).
/// CRUD transacional Mestre/Detalhe com Dapper parametrizado.
/// Coluna chave: NF (conforme banco físico).
/// </summary>
public class NotaFiscalRepository
{
    // ═══════════════════════════════════════════════════
    // CABEÇALHO
    // ═══════════════════════════════════════════════════

    public NotaFiscal? BuscarPorNumero(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<NotaFiscal>(
            "SELECT * FROM CmNF WHERE NF = @nf", new { nf });
    }

    public List<NotaFiscal> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<NotaFiscal>(
            "SELECT * FROM CmNF ORDER BY NF DESC").AsList();
    }

    public List<NotaFiscal> Buscar(string filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<NotaFiscal>(@"
            SELECT * FROM CmNF
            WHERE CAST(NF AS VARCHAR) LIKE @filtro
               OR CdCli LIKE @filtro
               OR RazSocCli LIKE @filtro
            ORDER BY NF DESC",
            new { filtro = $"%{filtro}%" }).AsList();
    }

    public int ObterProximoNumero()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COALESCE(NumNFCom, 0) + 1 FROM Parametros WHERE CdEmpresaDef = 1");
    }

    public Pedido? BuscarPedidoPorNumero(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Pedido>(
            "SELECT * FROM CmPedido WHERE NumPed = @numPed", new { numPed });
    }

    // ═══════════════════════════════════════════════════
    // ITENS
    // ═══════════════════════════════════════════════════

    public List<NotaFiscalItem> ListarItens(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<NotaFiscalItem>(@"
            SELECT i.*, p.AliICMPro AS AliICMSProduto, p.AliIPIPro AS AliIPIProduto
            FROM CmItNF i
            LEFT JOIN CmProduto p ON p.CdPro = i.CdPro
            WHERE i.NF = @nf
            ORDER BY i.ItNF",
            new { nf }).AsList();
    }

    /// <summary>
    /// Busca itens do pedido para carregar automaticamente na NF.
    /// </summary>
    public List<NotaFiscalItem> CarregarItensDoPedido(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<NotaFiscalItem>(@"
            SELECT 
                pi.NumPed,
                pi.SeqItem AS ItNF,
                pi.CdPro,
                pi.DscPro,
                pi.QtdPed AS QtdItNF,
                pi.PrecoUnit AS ValUniItNF,
                pi.TotalItem AS ValTotItNF,
                0 AS NF,
                COALESCE(p.AliICMPro, 0) AS AliICMS,
                COALESCE(p.AliIPIPro, 0) AS AliIPI,
                0 AS ValIPI,
                p.CdClaFisPro AS CdClaFis,
                p.SitTrib AS SitTrib,
                p.CdUndMedPro AS CdUndMed
            FROM CmPedidoItem pi
            LEFT JOIN CmProduto p ON p.CdPro = pi.CdPro
            WHERE pi.NumPed = @numPed
            ORDER BY pi.SeqItem",
            new { numPed }).AsList();
    }

    // ═══════════════════════════════════════════════════
    // GRAVAÇÃO TRANSAcional (Mestre/Detalhe)
    // ═══════════════════════════════════════════════════

    public void GravarNotaFiscalCompleta(NotaFiscal cabecalho, List<NotaFiscalItem> itens)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            // Upsert do cabeçalho
            var existe = conn.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM CmNF WHERE NF = @NF",
                new { cabecalho.NF }, tran) > 0;

            if (existe)
            {
                conn.Execute(@"
                    UPDATE CmNF SET
                        SerieNF = @SerieNF,
                        DatEmiNF = @DatEmiNF,
                        ModNF = @ModNF,
                        CdNatOpe = @CdNatOpe,
                        NumPed = @NumPed,
                        CdCli = @CdCli,
                        RazSocCli = @RazSocCli,
                        DatSaiNF = @DatSaiNF,
                        HoraSaiNF = @HoraSaiNF,
                        BaseCalICMS = @BaseCalICMS,
                        ValICMS = @ValICMS,
                        BaseCalICMSSub = @BaseCalICMSSub,
                        ValICMSSub = @ValICMSSub,
                        ValTotPro = @ValTotPro,
                        ValFrete = @ValFrete,
                        ValSeguro = @ValSeguro,
                        OutDesAce = @OutDesAce,
                        ValTotIPI = @ValTotIPI,
                        ValDesc = @ValDesc,
                        ValTotNF = @ValTotNF,
                        CdStNF = @CdStNF,
                        UserName = @UserName,
                        DataHora = GETDATE()
                    WHERE NF = @NF", cabecalho, tran);
            }
            else
            {
                conn.Execute(@"
                    INSERT INTO CmNF (
                        NF, SerieNF, DatEmiNF, ModNF, CdNatOpe,
                        NumPed, CdCli, RazSocCli,
                        DatSaiNF, HoraSaiNF,
                        BaseCalICMS, ValICMS, BaseCalICMSSub, ValICMSSub,
                        ValTotPro, ValFrete, ValSeguro, OutDesAce,
                        ValTotIPI, ValDesc, ValTotNF,
                        CdStNF, UserName, DataHora
                    ) VALUES (
                        @NF, @SerieNF, @DatEmiNF, @ModNF, @CdNatOpe,
                        @NumPed, @CdCli, @RazSocCli,
                        @DatSaiNF, @HoraSaiNF,
                        @BaseCalICMS, @ValICMS, @BaseCalICMSSub, @ValICMSSub,
                        @ValTotPro, @ValFrete, @ValSeguro, @OutDesAce,
                        @ValTotIPI, @ValDesc, @ValTotNF,
                        @CdStNF, @UserName, GETDATE()
                    )", cabecalho, tran);
            }

            // Remove itens antigos
            conn.Execute(
                "DELETE FROM CmItNF WHERE NF = @NF",
                new { cabecalho.NF }, tran);

            // Insere novos itens (parametrizado, em lote)
            if (itens.Count > 0)
            {
                conn.Execute(@"
                    INSERT INTO CmItNF (
                        NF, ItNF, CdPro, DscPro,
                        QtdItNF, ValUniItNF, ValTotItNF,
                        AliICMS, AliIPI, ValIPI,
                        CdClaFis, SitTrib, CdUndMed
                    ) VALUES (
                        @NF, @ItNF, @CdPro, @DscPro,
                        @QtdItNF, @ValUniItNF, @ValTotItNF,
                        @AliICMS, @AliIPI, @ValIPI,
                        @CdClaFis, @SitTrib, @CdUndMed
                    )", itens, tran);
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    // ═══════════════════════════════════════════════════
    // EXCLUSÃO (cabeçalho + itens em cascata)
    // ═══════════════════════════════════════════════════

    public void Excluir(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            conn.Execute("DELETE FROM CmItNF WHERE NF = @nf",
                new { nf }, tran);
            conn.Execute("DELETE FROM CmNF WHERE NF = @nf",
                new { nf }, tran);
            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public bool Existe(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM CmNF WHERE NF = @nf",
            new { nf }) > 0;
    }

    // ═══════════════════════════════════════════════════
    // NAVEGAÇÃO
    // ═══════════════════════════════════════════════════

    public List<NotaFiscal> ListarAPartir(int nf, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<NotaFiscal>(@"
            SELECT * FROM CmNF WHERE NF >= @nf ORDER BY NF ASC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { nf, offset, limite }).AsList();
    }

    public List<NotaFiscal> ListarAte(int nf, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<NotaFiscal>(@"
            SELECT * FROM CmNF WHERE NF <= @nf ORDER BY NF DESC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { nf, offset, limite }).AsList();
    }
}

// ═══════════════════════════════════════════════════
// MODELOS
// ═══════════════════════════════════════════════════

/// <summary>
/// Cabeçalho da Nota Fiscal (tabela CmNF).
/// Coluna chave: NF (conforme banco físico).
/// </summary>
public class NotaFiscal
{
    public int NF { get; set; }
    public string? SerieNF { get; set; }
    public DateTime? DatEmiNF { get; set; }
    public string? ModNF { get; set; }
    public string? CdNatOpe { get; set; }
    public int? NumPed { get; set; }
    public string CdCli { get; set; } = "";
    public string? RazSocCli { get; set; }
    public DateTime? DatSaiNF { get; set; }
    public string? HoraSaiNF { get; set; }
    public decimal? BaseCalICMS { get; set; }
    public decimal? ValICMS { get; set; }
    public decimal? BaseCalICMSSub { get; set; }
    public decimal? ValICMSSub { get; set; }
    public decimal? ValTotPro { get; set; }
    public decimal? ValFrete { get; set; }
    public decimal? ValSeguro { get; set; }
    public decimal? OutDesAce { get; set; }
    public decimal? ValTotIPI { get; set; }
    public decimal? ValDesc { get; set; }
    public decimal? ValTotNF { get; set; }
    public int? CdStNF { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

/// <summary>
/// Item da Nota Fiscal (tabela CmItNF).
/// Alíquotas de ICMS/IPI carregadas da tabela de produtos.
/// Coluna chave estrangeira: NF.
/// </summary>
public class NotaFiscalItem
{
    public int NF { get; set; }
    public int ItNF { get; set; }
    public string CdPro { get; set; } = "";
    public string? DscPro { get; set; }
    public decimal QtdItNF { get; set; }
    public decimal ValUniItNF { get; set; }
    public decimal ValTotItNF { get; set; }
    public double? AliICMS { get; set; }
    public double? AliIPI { get; set; }
    public decimal ValIPI { get; set; }
    public string? CdClaFis { get; set; }
    public string? SitTrib { get; set; }
    public string? CdUndMed { get; set; }
    // Campos auxiliares vindos do JOIN com produto (não persistidos diretamente)
    public double? AliICMSProduto { get; set; }
    public double? AliIPIProduto { get; set; }
}