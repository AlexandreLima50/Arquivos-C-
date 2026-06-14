using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

/// <summary>
/// Repositorio do cadastro de pedidos conforme o VB6 CmPedido.frm.
/// Cada registro de CmPedido representa um pedido/produto, com quantidade e saldo.
/// </summary>
public class PedidoRepository
{
    private const string SelectPedido = @"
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
        LEFT JOIN CmProduto pr ON pr.CdPro = p.CdPro";

    public Pedido? BuscarPorNumero(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Pedido>(
            $"{SelectPedido} WHERE p.NumPed = @numPed", new { numPed });
    }

    public List<Pedido> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>(
            $"{SelectPedido} ORDER BY p.NumPed DESC").AsList();
    }

    public List<Pedido> Buscar(string filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>($@"
            {SelectPedido}
            WHERE CAST(p.NumPed AS VARCHAR) LIKE @filtro
               OR p.CdCli LIKE @filtro
               OR c.RazSocCli LIKE @filtro
               OR p.NumPedCli LIKE @filtro
               OR p.CdPro LIKE @filtro
            ORDER BY p.NumPed DESC",
            new { filtro = $"%{filtro}%" }).AsList();
    }

    public int ObterProximoNumero()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COALESCE(NumPedCom, 0) + 1 FROM Parametros WHERE CdEmpresaDef = 1");
    }

    public List<string> ListarProdutosDoCliente(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<string>(
            "SELECT CdPro FROM CmProduto WHERE CdCliPro = @cdCli AND IndAtvPro = 'S' ORDER BY CdPro",
            new { cdCli }).AsList();
    }

    public Produto? BuscarProdutoDoPedido(string cdPro, string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Produto>(@"
            SELECT TOP 1 *
            FROM CmProduto
            WHERE CdPro = @cdPro
              AND IndAtvPro = 'S'
              AND (@cdCli = '' OR CdCliPro = @cdCli OR CdCliPro IS NULL)
            ORDER BY CASE WHEN CdCliPro = @cdCli THEN 0 ELSE 1 END",
            new { cdPro, cdCli });
    }

    public string? BuscarNumeroPedidoCliente(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT NumPedCli FROM CmCliente WHERE CdCli = @cdCli", new { cdCli });
    }

    public double? BuscarEstoqueProduto(string cdPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<double?>(
            "SELECT SldEst FROM MtMatPri WHERE CdMatPri = @cdPro", new { cdPro });
    }

    public void Gravar(Pedido pedido)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            EXEC CmPedidofrm02
                @NumPed,
                @CdCli,
                @NumPedCli,
                @NumPecaCli,
                @CdPro,
                @CdStPed,
                @DataPed,
                @DataEnt,
                @QtdPed,
                @QtdProc,
                @QtdSaldo,
                @UserName",
            new
            {
                pedido.NumPed,
                pedido.CdCli,
                pedido.NumPedCli,
                pedido.NumPecaCli,
                pedido.CdPro,
                CdStPed = pedido.CdStPed ?? 10,
                DataPed = pedido.DataPed ?? DateTime.Now,
                pedido.DataEnt,
                QtdPed = pedido.QtdPed ?? 0,
                QtdProc = pedido.QtdProc ?? 0,
                QtdSaldo = pedido.QtdSaldo ?? pedido.QtdPed ?? 0,
                UserName = SessionManager.Ini.Usuario
            });
    }

    public void Excluir(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM CmPedido WHERE NumPed = @numPed", new { numPed });
    }

    public bool Existe(int numPed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM CmPedido WHERE NumPed = @numPed",
            new { numPed }) > 0;
    }

    public List<Pedido> ListarAPartir(int numPed, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>($@"
            {SelectPedido}
            WHERE p.NumPed >= @numPed
            ORDER BY p.NumPed ASC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { numPed, offset, limite }).AsList();
    }

    public List<Pedido> ListarAte(int numPed, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Pedido>($@"
            {SelectPedido}
            WHERE p.NumPed <= @numPed
            ORDER BY p.NumPed DESC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { numPed, offset, limite }).AsList();
    }
}

public class Pedido
{
    public int NumPed { get; set; }
    public DateTime? DataPed { get; set; }
    public string CdCli { get; set; } = "";
    public string? RazSocCli { get; set; }
    public string? NumPedCli { get; set; }
    public string? NumPecaCli { get; set; }
    public string CdPro { get; set; } = "";
    public string? DscPro { get; set; }
    public double? PreVenPro { get; set; }
    public int? CdStPed { get; set; }
    public DateTime? DataEnt { get; set; }
    public double? QtdPed { get; set; }
    public double? QtdEnt { get; set; }
    public double? QtdProc { get; set; }
    public double? QtdSaldo { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}
