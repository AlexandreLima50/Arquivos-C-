using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class PlanejamentoProducaoRepository
{
    public List<string> ListarClientesAtivos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<string>(
            "SELECT CdCli FROM CmCliente WHERE IndAtvCli = 'S' ORDER BY CdCli").AsList();
    }

    public List<string> ListarProdutosAtivos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<string>(
            "SELECT CdPro FROM CmProduto WHERE IndAtvPro = 'S' ORDER BY CdPro").AsList();
    }

    public List<int> ListarChapas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<int>(
            "SELECT Chapa FROM TrFuncionario WHERE Chapa IS NOT NULL ORDER BY Chapa").AsList();
    }

    public ClientePlanejamento? BuscarCliente(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<ClientePlanejamento>(
            "SELECT CdCli, RazSocCli FROM CmCliente WHERE CdCli = @cdCli",
            new { cdCli });
    }

    public ProdutoPlanejamento? BuscarProduto(string cdPro, string? cdCli = null)
    {
        using var conn = DatabaseHelper.OpenConnection();
        var sql = """
            SELECT CdPro, DscPro, NumPecaPro, SubProcesso, CdCliPro
            FROM CmProduto
            WHERE CdPro = @cdPro
              AND (@cdCli IS NULL OR @cdCli = '' OR CdCliPro = @cdCli)
            """;
        return conn.QueryFirstOrDefault<ProdutoPlanejamento>(sql, new { cdPro, cdCli });
    }

    public ProdutoPlanejamento? BuscarProdutoPorNumeroPeca(string numPecaPro, string? cdCli = null)
    {
        using var conn = DatabaseHelper.OpenConnection();
        var sql = """
            SELECT CdPro, DscPro, NumPecaPro, SubProcesso, CdCliPro
            FROM CmProduto
            WHERE NumPecaPro = @numPecaPro
              AND (@cdCli IS NULL OR @cdCli = '' OR CdCliPro = @cdCli)
            """;
        return conn.QueryFirstOrDefault<ProdutoPlanejamento>(sql, new { numPecaPro, cdCli });
    }

    public SubProcessoPlanejamento? BuscarSubProcesso(int subProcesso)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<SubProcessoPlanejamento>(
            "SELECT SubProcesso, SubProcessoDsc FROM SubProcesso WHERE SubProcesso = @subProcesso",
            new { subProcesso });
    }

    public List<PedidoPlanejamento> ListarPedidosPendentes(PlanejamentoFiltro filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        var parameters = new DynamicParameters();
        var sql = """
            SELECT Pro.NumPecaPro, Pro.DscPro, Ped.DataEnt, Cli.CdCli, Cli.RazSocCli,
                   Pro.CdPro, Ped.NumPed, Ped.NumPedCli, Ped.DataPed, Ped.QtdPed,
                   Ped.QtdEnt, Ped.QtdSaldo
            FROM CmPedido Ped
            INNER JOIN CmCliente Cli ON Ped.CdCli = Cli.CdCli
            INNER JOIN CmProduto Pro ON Pro.CdPro = Ped.CdPro
            WHERE Ped.NumPed <> 0
              AND Ped.CdStPed IN (5,10,15,20,40)
              AND Ped.QtdSaldo > 0
            """;

        sql += MontarFiltrosPedido(filtro, parameters, "Ped", "Cli");
        sql += filtro.OrdenarPorCliente
            ? " ORDER BY Cli.CdCli, Pro.CdPro"
            : " ORDER BY Ped.DataEnt, Ped.CdCli";

        return conn.Query<PedidoPlanejamento>(sql, parameters).AsList();
    }

    public List<PlanejamentoProducao> ListarPlanejamento()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PlanejamentoProducao>(
            "SELECT * FROM PrPlan ORDER BY Tipo, DataEnt, Cliente, Produto").AsList();
    }

    public void LimparPlanejamento()
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("TRUNCATE TABLE PrPlan");
    }

    public int MontarPlanejamento(string tipo, string operacao, PlanejamentoFiltro filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var transaction = conn.BeginTransaction();

        conn.Execute("TRUNCATE TABLE PrPlan", transaction: transaction);

        var parameters = new DynamicParameters();
        parameters.Add("@tipo", tipo);
        parameters.Add("@operacao", operacao);

        var sql = """
            INSERT INTO PrPlan
                (Tipo, CdOpe, Cliente, Produto, Descricao, Saldo_Pedido, Cav,
                 Massa, TempoOpe, CompPro, DataEnt, Peso, PesoPreFormado)
            SELECT @tipo,
                   @operacao,
                   LEFT(p.CdCli, 7) AS Cliente,
                   LEFT(p.CdPro, 12) AS Produto,
                   LEFT(pr.DscPro, 20) AS Descricao,
                   SUM(p.QtdSaldo) AS Saldo_Pedido,
                   ISNULL(f.NumCavFer, 0) AS Cav,
                   pr.CdCpPro AS Massa,
                   po.TempoOpe,
                   pr.CompPro,
                   p.DataEnt,
                   pr.PesBruUniPro AS Peso,
                   pr.PesLiqUniPro AS PesoPreFormado
            FROM CmPedido p
            INNER JOIN CmProduto pr ON p.CdPro = pr.CdPro
            INNER JOIN SubProcessoxOperacao so ON so.SubProcesso = pr.SubProcesso
            INNER JOIN EpFerramenta f ON f.CdFer = pr.CdFerPro
            LEFT JOIN EpPlaOpe po ON p.CdPro = po.CdPro AND po.CdOpe = @operacao
            WHERE p.CdStPed IN (5,10,15,20,40)
              AND p.QtdSaldo > 0
              AND so.CdOperacao = @operacao
            """;

        sql += MontarFiltrosPedido(filtro, parameters, "p", null);
        sql += """
            GROUP BY p.CdCli, p.CdPro, pr.DscPro, po.TempoOpe, p.DataEnt,
                     pr.CdCpPro, pr.PesLiqUniPro, pr.PesBruUniPro,
                     f.NumCavFer, pr.CompPro
            HAVING SUM(p.QtdSaldo) > 0
            """;

        var inseridos = conn.Execute(sql, parameters, transaction);

        var itens = conn.Query<PlanejamentoProducao>(
            "SELECT Tipo, CdOpe, Produto, DataEnt FROM PrPlan",
            transaction: transaction).AsList();

        foreach (var item in itens)
        {
            if (item.DataEnt is not null && !string.IsNullOrWhiteSpace(item.CdOpe))
            {
                var dataProgramada = RetornarDataProgramadaOperacao(conn, transaction, item.DataEnt.Value, item.CdOpe);
                conn.Execute("""
                    UPDATE PrPlan
                    SET DataEntOri = @dataOriginal,
                        DataEnt = @dataProgramada
                    WHERE Tipo = @tipo
                      AND Produto = @produto
                      AND DataEnt = @dataOriginal
                    """,
                    new
                    {
                        tipo = item.Tipo,
                        produto = item.Produto,
                        dataOriginal = item.DataEnt.Value.Date,
                        dataProgramada
                    },
                    transaction);
            }
        }

        var produtos = conn.Query<string>(
            "SELECT DISTINCT Produto FROM PrPlan WHERE Produto IS NOT NULL",
            transaction: transaction).AsList();

        foreach (var produto in produtos)
        {
            var estoque = BuscarEstoque(conn, transaction, produto);
            conn.Execute("""
                UPDATE PrPlan
                SET Estoque = @estoque,
                    EstoqueExp = @estoqueExp
                WHERE Produto = @produto
                """,
                new { produto, estoque = estoque.Processo, estoqueExp = estoque.Expedicao },
                transaction);
        }

        transaction.Commit();
        return inseridos;
    }

    public void ExcluirPlanejamentoPorProduto(string tipo, string produto)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM PrPlan WHERE Tipo = @tipo AND Produto = @produto",
            new { tipo, produto });
    }

    private static string MontarFiltrosPedido(PlanejamentoFiltro filtro, DynamicParameters parameters, string pedidoAlias, string? clienteAlias)
    {
        var sql = "";

        if (!string.IsNullOrWhiteSpace(filtro.CdCli))
        {
            var alias = clienteAlias ?? pedidoAlias;
            sql += $" AND {alias}.CdCli = @cdCli";
            parameters.Add("@cdCli", filtro.CdCli.Trim());
        }

        if (!string.IsNullOrWhiteSpace(filtro.CdPro))
        {
            sql += $" AND {pedidoAlias}.CdPro = @cdPro";
            parameters.Add("@cdPro", filtro.CdPro.Trim());
        }

        if (filtro.DataInicial is not null && filtro.DataFinal is not null)
        {
            sql += $" AND {pedidoAlias}.DataEnt >= @dataInicial AND {pedidoAlias}.DataEnt <= @dataFinal";
            parameters.Add("@dataInicial", filtro.DataInicial.Value.Date);
            parameters.Add("@dataFinal", filtro.DataFinal.Value.Date.AddDays(1).AddTicks(-1));
        }
        else if (filtro.DataInicial is not null)
        {
            sql += $" AND CONVERT(date, {pedidoAlias}.DataEnt) = @dataInicial";
            parameters.Add("@dataInicial", filtro.DataInicial.Value.Date);
        }

        return sql;
    }

    private static DateTime RetornarDataProgramadaOperacao(
        System.Data.IDbConnection conn,
        System.Data.IDbTransaction transaction,
        DateTime dataEntrega,
        string cdOperacao)
    {
        var dias = conn.QueryFirstOrDefault<int?>(
            "SELECT SetDayPrg FROM TrOperacao WHERE CdOperacao = @cdOperacao",
            new { cdOperacao },
            transaction) ?? 0;

        if (dias <= 0)
            return dataEntrega.Date;

        var datas = conn.Query<DateTime>(
            """
            SELECT DtFluCai
            FROM FiFluxoCaixa
            WHERE DtFluCai <= @dataEntrega
              AND FluCaiWrk = 'S'
            ORDER BY DtFluCai DESC
            """,
            new { dataEntrega = dataEntrega.Date },
            transaction).AsList();

        if (datas.Count == 0)
            return dataEntrega.Date;

        var indice = Math.Max(0, Math.Min(dias - 1, datas.Count - 1));
        return datas[indice].Date.AddDays(-1);
    }

    private static (double Processo, double Expedicao) BuscarEstoque(
        System.Data.IDbConnection conn,
        System.Data.IDbTransaction transaction,
        string produto)
    {
        var processo = conn.ExecuteScalar<double?>(
            """
            SELECT SUM(CASE WHEN SldEstSet > 0 THEN SldEstSet ELSE 0 END)
            FROM MtMovEstSet
            WHERE CdSet <> '22'
              AND CdMatPri = @produto
            """,
            new { produto },
            transaction) ?? 0;

        var expedicao = conn.ExecuteScalar<double?>(
            """
            SELECT SUM(CASE WHEN SldEstSet > 0 THEN SldEstSet ELSE 0 END)
            FROM MtMovEstSet
            WHERE CdSet = '22'
              AND CdMatPri = @produto
            """,
            new { produto },
            transaction) ?? 0;

        return (processo, expedicao);
    }
}

public class PlanejamentoFiltro
{
    public string? CdCli { get; set; }
    public string? CdPro { get; set; }
    public DateTime? DataInicial { get; set; }
    public DateTime? DataFinal { get; set; }
    public bool OrdenarPorCliente { get; set; }
}

public class PlanejamentoProducao
{
    public string? Tipo { get; set; }
    public string? CdOpe { get; set; }
    public string? Cliente { get; set; }
    public string? Produto { get; set; }
    public string? Descricao { get; set; }
    public int? Saldo_Pedido { get; set; }
    public double? Estoque { get; set; }
    public double? EstoqueExp { get; set; }
    public double? Saldo_Produzir { get; set; }
    public int? QtdProd { get; set; }
    public double? Qtde_Nominal { get; set; }
    public double? Tempo { get; set; }
    public double? TempoOpe { get; set; }
    public DateTime? DataEnt { get; set; }
    public DateTime? DataEntOri { get; set; }
    public string? Massa { get; set; }
    public double? Peso { get; set; }
    public double? PesoPreFormado { get; set; }
    public int? Cav { get; set; }
    public double? CompPro { get; set; }
}

public class PedidoPlanejamento
{
    public int NumPed { get; set; }
    public string? NumPedCli { get; set; }
    public string? CdCli { get; set; }
    public string? RazSocCli { get; set; }
    public string? CdPro { get; set; }
    public string? DscPro { get; set; }
    public string? NumPecaPro { get; set; }
    public DateTime? DataPed { get; set; }
    public DateTime? DataEnt { get; set; }
    public double? QtdPed { get; set; }
    public double? QtdEnt { get; set; }
    public double? QtdSaldo { get; set; }
}

public class ClientePlanejamento
{
    public string CdCli { get; set; } = "";
    public string? RazSocCli { get; set; }
}

public class ProdutoPlanejamento
{
    public string CdPro { get; set; } = "";
    public string? DscPro { get; set; }
    public string? NumPecaPro { get; set; }
    public int? SubProcesso { get; set; }
    public string? CdCliPro { get; set; }
}

public class SubProcessoPlanejamento
{
    public int SubProcesso { get; set; }
    public string? SubProcessoDsc { get; set; }
}
