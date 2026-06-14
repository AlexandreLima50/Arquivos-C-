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
        return conn.QueryFirstOrDefault<Pedido>(@"
            SELECT
                p.NumPed,
                p.DataPed,
                p.CdCli,
                c.RazSocCli,
                p.NumPedCli,
                p.NumPecaCli,
                p.CdPro,
                pr.DscPro,
                pr.PreVenPro,
                p.CdStPed,
                p.DataEnt,
                p.QtdPed,
                p.QtdEnt,
                p.QtdProc,
                p.QtdSaldo,
                p.UserName,
                p.DataHora
            FROM CmPedido p
            LEFT JOIN CmCliente c ON c.CdCli = p.CdCli
            LEFT JOIN CmProduto pr ON pr.CdPro = p.CdPro
            WHERE p.NumPed = @numPed", new { numPed });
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
                ped.NumPed,
                1 AS ItNF,
                ped.CdPro,
                p.DscPro,
                ped.QtdSaldo AS QtdItNF,
                COALESCE(p.PreVenPro, 0) AS ValUniItNF,
                COALESCE(ped.QtdSaldo, 0) * COALESCE(p.PreVenPro, 0) AS ValTotItNF,
                0 AS NF,
                COALESCE(p.AliICMPro, 0) AS AliICMS,
                COALESCE(p.AliIPIPro, 0) AS AliIPI,
                (COALESCE(ped.QtdSaldo, 0) * COALESCE(p.PreVenPro, 0)) * COALESCE(p.AliIPIPro, 0) / 100 AS ValIPI,
                p.CdClaFisPro AS CdClaFis,
                NULL AS SitTrib,
                p.CdUndMed AS CdUndMed
            FROM CmPedido ped
            LEFT JOIN CmProduto p ON p.CdPro = ped.CdPro
            WHERE ped.NumPed = @numPed
              AND ISNULL(ped.QtdSaldo, 0) > 0",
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
                        DatEmiNF = @DatEmiNF,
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
                        NF, DatEmiNF, CdNatOpe,
                        NumPed, CdCli, RazSocCli,
                        DatSaiNF, HoraSaiNF,
                        BaseCalICMS, ValICMS, BaseCalICMSSub, ValICMSSub,
                        ValTotPro, ValFrete, ValSeguro, OutDesAce,
                        ValTotIPI, ValDesc, ValTotNF,
                        CdStNF, UserName, DataHora
                    ) VALUES (
                        @NF, @DatEmiNF, @CdNatOpe,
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

    public void GravarNotaFiscalCompletaViaProcedures(NotaFiscal cabecalho, List<NotaFiscalItem> itens)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            // A tela C# ainda cobre apenas a NF simplificada. Os campos fiscais/logisticos
            // que existem no VB6 ficam com defaults ate a tela completa ser migrada.
            conn.Execute(@"
                EXEC CmNFfrm02
                    @NF, @ES, @CdNatOpe, @DatEmiNF, @DatSaiNF, @HoraSaiNF,
                    @CdStNF, @CdCli, @BaseCalICMS, @ValICMS, @BaseCalICMSSub, @ValICMSSub,
                    @ValTotPro, @ValFrete, @ValSeguro, @OutDesAce, @ValTotIPI, @ValTotNF,
                    @CdTra, @FretePorConta, @PlacaVeiculo, @UFVeiculo, @QtdVol, @EspVol,
                    @MarcaVol, @NumVol, @PesoBruto, @PesoLiq, @Obs1, @Obs2, @Obs3, @Obs4,
                    @Obs5, @Obs6, @Obs7, @Obs8, @Obs9, @Obs10, @UserName, @AdCli1, @AdCli2",
                new
                {
                    cabecalho.NF,
                    ES = "S",
                    CdNatOpe = cabecalho.CdNatOpe ?? "",
                    DatEmiNF = cabecalho.DatEmiNF ?? DateTime.Today,
                    DatSaiNF = cabecalho.DatSaiNF ?? cabecalho.DatEmiNF ?? DateTime.Today,
                    HoraSaiNF = cabecalho.HoraSaiNF ?? "",
                    CdStNF = cabecalho.CdStNF ?? 10,
                    cabecalho.CdCli,
                    BaseCalICMS = cabecalho.BaseCalICMS ?? 0m,
                    ValICMS = cabecalho.ValICMS ?? 0m,
                    BaseCalICMSSub = cabecalho.BaseCalICMSSub ?? 0m,
                    ValICMSSub = cabecalho.ValICMSSub ?? 0m,
                    ValTotPro = cabecalho.ValTotPro ?? 0m,
                    ValFrete = cabecalho.ValFrete ?? 0m,
                    ValSeguro = cabecalho.ValSeguro ?? 0m,
                    OutDesAce = cabecalho.OutDesAce ?? 0m,
                    ValTotIPI = cabecalho.ValTotIPI ?? 0m,
                    ValTotNF = cabecalho.ValTotNF ?? 0m,
                    CdTra = (int?)null,
                    FretePorConta = "",
                    PlacaVeiculo = "",
                    UFVeiculo = "",
                    QtdVol = "",
                    EspVol = "",
                    MarcaVol = "",
                    NumVol = "",
                    PesoBruto = "",
                    PesoLiq = "",
                    Obs1 = "",
                    Obs2 = "",
                    Obs3 = "",
                    Obs4 = "",
                    Obs5 = "",
                    Obs6 = "",
                    Obs7 = "",
                    Obs8 = "",
                    Obs9 = "",
                    Obs10 = "",
                    UserName = cabecalho.UserName ?? "",
                    AdCli1 = "",
                    AdCli2 = ""
                }, tran);

            conn.Execute(
                "IF COL_LENGTH('CmNF', 'ValDesc') IS NOT NULL UPDATE CmNF SET ValDesc = @ValDesc WHERE NF = @NF",
                new { cabecalho.NF, ValDesc = cabecalho.ValDesc ?? 0m }, tran);

            conn.Execute("DELETE FROM CmItNF WHERE NF = @NF", new { cabecalho.NF }, tran);

            if (itens.Count > 0)
            {
                conn.Execute(@"
                    EXEC CmNFfrm08
                        @NF, @ItNF, @CdPro, @DscPro, @CdClaFis, @SitTrib, @CdUndMed,
                        @QtdItNF, @ValUniItNF, @ValTotItNF, @AliICMS, @AliIPI, @ValIPI",
                    itens.Select(i => new
                    {
                        i.NF,
                        i.ItNF,
                        i.CdPro,
                        DscPro = i.DscPro ?? "",
                        CdClaFis = i.CdClaFis ?? "",
                        SitTrib = i.SitTrib ?? "",
                        CdUndMed = i.CdUndMed ?? "",
                        i.QtdItNF,
                        i.ValUniItNF,
                        i.ValTotItNF,
                        AliICMS = i.AliICMS ?? 0d,
                        AliIPI = i.AliIPI ?? 0d,
                        i.ValIPI
                    }), tran);
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public void Excluir(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            conn.Execute("EXEC CmNFfrm03 @nf",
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
