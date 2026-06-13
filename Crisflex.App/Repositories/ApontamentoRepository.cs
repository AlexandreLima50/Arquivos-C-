using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class ApontamentoRepository
{
    // ═══ APONTAMENTO DE PRODUÇÃO — PrApontamento ═══

    public int ObterProximoNumero()
    {
        using var conn = DatabaseHelper.OpenConnection();
        var max = conn.QueryFirstOrDefault<int?>(
            "SELECT MAX(NumApo) FROM PrApontamento");
        return (max ?? 0) + 1;
    }

    public ApontamentoProducao? BuscarPorNumero(int numApo)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<ApontamentoProducao>(
            @"SELECT a.*, p.DscPro, o.DscOperacao, s.DscSet, f.NomeFunc
              FROM PrApontamento a
              LEFT JOIN CmProduto p ON a.CdPro = p.CdPro
              LEFT JOIN TrOperacao o ON a.CdOperacao = o.CdOperacao
              LEFT JOIN BsSetor s ON a.CdSet = s.CdSet
              LEFT JOIN TrFuncionario f ON a.Chapa = f.Chapa
              WHERE a.NumApo = @numApo",
            new { numApo });
    }

    public List<ApontamentoProducao> ListarTodos(int top = 50)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<ApontamentoProducao>(
            $@"SELECT TOP {top} a.*, p.DscPro, o.DscOperacao, s.DscSet, f.NomeFunc
               FROM PrApontamento a
               LEFT JOIN CmProduto p ON a.CdPro = p.CdPro
               LEFT JOIN TrOperacao o ON a.CdOperacao = o.CdOperacao
               LEFT JOIN BsSetor s ON a.CdSet = s.CdSet
               LEFT JOIN TrFuncionario f ON a.Chapa = f.Chapa
               ORDER BY a.NumApo DESC").AsList();
    }

    public List<ApontamentoProducao> ListarPorData(DateTime data)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<ApontamentoProducao>(
            @"SELECT a.*, p.DscPro, o.DscOperacao, s.DscSet, f.NomeFunc
              FROM PrApontamento a
              LEFT JOIN CmProduto p ON a.CdPro = p.CdPro
              LEFT JOIN TrOperacao o ON a.CdOperacao = o.CdOperacao
              LEFT JOIN BsSetor s ON a.CdSet = s.CdSet
              LEFT JOIN TrFuncionario f ON a.Chapa = f.Chapa
              WHERE CAST(a.ApoEnt AS DATE) = @data
              ORDER BY a.NumApo DESC",
            new { data = data.Date }).AsList();
    }

    public void Gravar(ApontamentoProducao apo)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM PrApontamento WHERE NumApo = @NumApo)
                UPDATE PrApontamento SET
                    LoteProducao = @LoteProducao,
                    ApoEnt = @ApoEnt,
                    ApoSai = @ApoSai,
                    CdSet = @CdSet,
                    PrateleiraCod = @PrateleiraCod,
                    Chapa = @Chapa,
                    CdPro = @CdPro,
                    CdOperacao = @CdOperacao,
                    QtdProd = @QtdProd
                WHERE NumApo = @NumApo
            ELSE
                INSERT INTO PrApontamento
                    (NumApo, LoteProducao, ApoEnt, ApoSai, CdSet, PrateleiraCod,
                     Chapa, CdPro, CdOperacao, QtdProd)
                VALUES
                    (@NumApo, @LoteProducao, @ApoEnt, @ApoSai, @CdSet, @PrateleiraCod,
                     @Chapa, @CdPro, @CdOperacao, @QtdProd)", apo);
    }

    public void Excluir(int numApo)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM PrApontamento WHERE NumApo = @numApo",
            new { numApo });
    }

    // ═══ NAVEGAÇÃO ═══

    public List<ApontamentoProducao> NavegarAPartir(int numApo, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<ApontamentoProducao>(
            @"SELECT a.*, p.DscPro, o.DscOperacao, s.DscSet, f.NomeFunc
              FROM PrApontamento a
              LEFT JOIN CmProduto p ON a.CdPro = p.CdPro
              LEFT JOIN TrOperacao o ON a.CdOperacao = o.CdOperacao
              LEFT JOIN BsSetor s ON a.CdSet = s.CdSet
              LEFT JOIN TrFuncionario f ON a.Chapa = f.Chapa
              WHERE a.NumApo >= @numApo
              ORDER BY a.NumApo ASC
              OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { numApo, skip }).AsList();
    }

    public List<ApontamentoProducao> NavegarAte(int numApo, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<ApontamentoProducao>(
            @"SELECT a.*, p.DscPro, o.DscOperacao, s.DscSet, f.NomeFunc
              FROM PrApontamento a
              LEFT JOIN CmProduto p ON a.CdPro = p.CdPro
              LEFT JOIN TrOperacao o ON a.CdOperacao = o.CdOperacao
              LEFT JOIN BsSetor s ON a.CdSet = s.CdSet
              LEFT JOIN TrFuncionario f ON a.Chapa = f.Chapa
              WHERE a.NumApo <= @numApo
              ORDER BY a.NumApo DESC
              OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { numApo, skip }).AsList();
    }

    // ═══ LOOKUPS AUXILIARES ═══

    public FuncionarioChapa? BuscarFuncionario(int chapa)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<FuncionarioChapa>(
            "SELECT Chapa, NomeFunc, CdSet FROM TrFuncionario WHERE Chapa = @chapa",
            new { chapa });
    }

    public ProdutoApo? BuscarProduto(string cdPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<ProdutoApo>(
            "SELECT CdPro, DscPro, NumPecaPro, PesLiqUniPro FROM CmProduto WHERE CdPro = @cdPro AND IndAtvPro = 'S'",
            new { cdPro });
    }

    public OperacaoApo? BuscarOperacao(string cdOperacao)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<OperacaoApo>(
            "SELECT CdOperacao, DscOperacao FROM TrOperacao WHERE CdOperacao = @cdOperacao",
            new { cdOperacao });
    }

    public SetorApo? BuscarSetor(string cdSet)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<SetorApo>(
            "SELECT CdSet, DscSet FROM BsSetor WHERE CdSet = @cdSet",
            new { cdSet });
    }

    public List<ProdutoApo> ListarProdutos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<ProdutoApo>(
            "SELECT CdPro, DscPro, NumPecaPro, PesLiqUniPro FROM CmProduto WHERE IndAtvPro = 'S' ORDER BY CdPro ASC").AsList();
    }

    public List<OperacaoApo> ListarOperacoes()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<OperacaoApo>(
            "SELECT CdOperacao, DscOperacao FROM TrOperacao ORDER BY CdOperacao ASC").AsList();
    }

    public List<SetorApo> ListarSetores()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<SetorApo>(
            "SELECT CdSet, DscSet FROM BsSetor ORDER BY CdSet ASC").AsList();
    }

    /// <summary>
    /// Obtém totais do dia (acumulados de QtdProd e peso total)
    /// </summary>
    public (double qtdTotal, double pesoTtotal) ObterTotaisDoDia(DateTime data)
    {
        using var conn = DatabaseHelper.OpenConnection();
        var result = conn.QueryFirstOrDefault(
            @"SELECT
                ISNULL(SUM(a.QtdProd), 0) AS QtdTotal,
                ISNULL(SUM(a.QtdProd * ISNULL(p.PesLiqUniPro, 0)), 0) AS PesoTotal
              FROM PrApontamento a
              LEFT JOIN CmProduto p ON a.CdPro = p.CdPro
              WHERE CAST(a.ApoEnt AS DATE) = @data",
            new { data = data.Date });
        return (result?.QtdTotal ?? 0, result?.PesoTotal ?? 0);
    }
}

// ═══ MODELOS ═══

public class ApontamentoProducao
{
    public int NumApo { get; set; }
    public int? LoteProducao { get; set; }
    public DateTime? ApoEnt { get; set; }
    public DateTime? ApoSai { get; set; }
    public string? CdSet { get; set; }
    public string? DscSet { get; set; }
    public string? PrateleiraCod { get; set; }
    public int? Chapa { get; set; }
    public string? NomeFunc { get; set; }
    public string? CdPro { get; set; }
    public string? DscPro { get; set; }
    public string? CdOperacao { get; set; }
    public string? DscOperacao { get; set; }
    public double? QtdProd { get; set; }
}

public class FuncionarioChapa
{
    public int Chapa { get; set; }
    public string? NomeFunc { get; set; }
    public string? CdSet { get; set; }
}

public class ProdutoApo
{
    public string CdPro { get; set; } = string.Empty;
    public string? DscPro { get; set; }
    public string? NumPecaPro { get; set; }
    public double? PesLiqUniPro { get; set; }
}

public class OperacaoApo
{
    public string CdOperacao { get; set; } = string.Empty;
    public string? DscOperacao { get; set; }
}

public class SetorApo
{
    public string CdSet { get; set; } = string.Empty;
    public string? DscSet { get; set; }
}