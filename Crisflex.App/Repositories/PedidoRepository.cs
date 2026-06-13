using Dapper;
using Crisflex.App.Infrastructure;
using Microsoft.Data.SqlClient;

namespace Crisflex.App.Repositories;

/// <summary>
/// Repositório de acesso às tabelas CmPedido (cabeçalho) e CmPedidoItem (itens).
/// CRUD transacional Mestre/Detalhe com Dapper.
/// CdCli é varchar no banco, NumPed é numérico sequencial.
/// </summary>
public class PedidoRepository
{
    // ═══════════════════════════════════════════════════
    // CABEÇALHO
    // ═══════════════════════════════════════════════════

    public Pedido? BuscarPorNumero(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Pedido>(
            "SELECT * FROM CmPedido WHERE NumPed = @numPed", new { numPed });
    }

    public List<Pedido> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>(
            "SELECT * FROM CmPedido ORDER BY NumPed DESC").AsList();
    }

    public List<Pedido> Buscar(string filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>(@"
            SELECT * FROM CmPedido
            WHERE CAST(NumPed AS VARCHAR) LIKE @filtro
               OR CdCli LIKE @filtro
               OR RazSocCli LIKE @filtro
            ORDER BY NumPed DESC",
            new { filtro = $"%{filtro}%" }).AsList();
    }

    public int ObterProximoNumero()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COALESCE(NumPedCom, 0) + 1 FROM Parametros WHERE CdEmpresaDef = 1");
    }

    // ═══════════════════════════════════════════════════
    // ITENS
    // ═══════════════════════════════════════════════════

    public List<PedidoItem> ListarItens(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PedidoItem>(
            "SELECT * FROM CmPedidoItem WHERE NumPed = @numPed ORDER BY SeqItem",
            new { numPed }).AsList();
    }

    // ═══════════════════════════════════════════════════
    // GRAVAÇÃO TRANSAcional (Mestre/Detalhe)
    // ═══════════════════════════════════════════════════

    public void GravarPedidoCompleto(Pedido cabecalho, List<PedidoItem> itens)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            // Upsert do cabeçalho
            var existe = conn.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM CmPedido WHERE NumPed = @NumPed",
                new { cabecalho.NumPed }, tran) > 0;

            if (existe)
            {
                conn.Execute(@"
                    UPDATE CmPedido SET
                        DataPed = @DataPed,
                        CdCli = @CdCli,
                        RazSocCli = @RazSocCli,
                        NumPedCli = @NumPedCli,
                        CondPgto = @CondPgto,
                        CdStPed = @CdStPed,
                        ValorTotal = @ValorTotal,
                        QtdTotal = @QtdTotal,
                        UserName = @UserName,
                        DataHora = GETDATE()
                    WHERE NumPed = @NumPed", cabecalho, tran);
            }
            else
            {
                conn.Execute(@"
                    INSERT INTO CmPedido (
                        NumPed, DataPed, CdCli, RazSocCli, NumPedCli,
                        CondPgto, CdStPed, ValorTotal, QtdTotal,
                        UserName, DataHora
                    ) VALUES (
                        @NumPed, @DataPed, @CdCli, @RazSocCli, @NumPedCli,
                        @CondPgto, @CdStPed, @ValorTotal, @QtdTotal,
                        @UserName, GETDATE()
                    )", cabecalho, tran);
            }

            // Remove itens antigos
            conn.Execute(
                "DELETE FROM CmPedidoItem WHERE NumPed = @NumPed",
                new { cabecalho.NumPed }, tran);

            // Insere novos itens (parametrizado, em lote)
            if (itens.Count > 0)
            {
                conn.Execute(@"
                    INSERT INTO CmPedidoItem (
                        NumPed, SeqItem, CdPro, DscPro,
                        QtdPed, PrecoUnit, TotalItem, DataEnt
                    ) VALUES (
                        @NumPed, @SeqItem, @CdPro, @DscPro,
                        @QtdPed, @PrecoUnit, @TotalItem, @DataEnt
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

    public void Excluir(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            conn.Execute("DELETE FROM CmPedidoItem WHERE NumPed = @numPed",
                new { numPed }, tran);
            conn.Execute("DELETE FROM CmPedido WHERE NumPed = @numPed",
                new { numPed }, tran);
            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public bool Existe(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM CmPedido WHERE NumPed = @numPed",
            new { numPed }) > 0;
    }

    // ═══════════════════════════════════════════════════
    // NAVEGAÇÃO
    // ═══════════════════════════════════════════════════

    public List<Pedido> ListarAPartir(int numPed, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>(@"
            SELECT * FROM CmPedido WHERE NumPed >= @numPed ORDER BY NumPed ASC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { numPed, offset, limite }).AsList();
    }

    public List<Pedido> ListarAte(int numPed, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>(@"
            SELECT * FROM CmPedido WHERE NumPed <= @numPed ORDER BY NumPed DESC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { numPed, offset, limite }).AsList();
    }
}

// ═══════════════════════════════════════════════════
// MODELOS
// ═══════════════════════════════════════════════════

/// <summary>
/// Cabeçalho do Pedido de Venda (tabela CmPedido).
/// </summary>
public class Pedido
{
    public int NumPed { get; set; }
    public DateTime? DataPed { get; set; }
    public string CdCli { get; set; } = "";
    public string? RazSocCli { get; set; }
    public string? NumPedCli { get; set; }
    public string? CondPgto { get; set; }
    public int? CdStPed { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal QtdTotal { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

/// <summary>
/// Item do Pedido de Venda (tabela CmPedidoItem).
/// Suporta múltiplos produtos por pedido.
/// </summary>
public class PedidoItem
{
    public int NumPed { get; set; }
    public int SeqItem { get; set; }
    public string CdPro { get; set; } = "";
    public string? DscPro { get; set; }
    public decimal QtdPed { get; set; }
    public decimal PrecoUnit { get; set; }
    public decimal TotalItem { get; set; }
    public DateTime? DataEnt { get; set; }
}