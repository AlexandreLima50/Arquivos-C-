using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class MtMovEstRepository
{
    // ═══ MOVIMENTAÇÃO DE ESTOQUE — MtMovEst ═══
    public int ObterProximoLancamento()
    {
        using var conn = DatabaseHelper.OpenConnection();
        var num = conn.QueryFirstOrDefault<int>(
            "SELECT ISNULL(NumLanEst, 0) FROM Parametros WHERE CdEmpresaDef = 1");
        return num + 1;
    }

    public void AtualizarNumeroLancamento(int numLanEst)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("UPDATE Parametros SET NumLanEst = @numLanEst WHERE CdEmpresaDef = 1",
            new { numLanEst });
    }

    public MovEstoque? BuscarPorLancamento(int numLanEst)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<MovEstoque>(
            "SELECT * FROM MtMovEst WHERE NumLanEst = @numLanEst",
            new { numLanEst });
    }

    public List<MovEstoque> ListarPorMateriaPrima(string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MovEstoque>(
            @"SELECT e.*, mp.DscMatPri
              FROM MtMovEst e
              INNER JOIN MtMatPri mp ON e.CdMatPri = mp.CdMatPri
              WHERE e.CdMatPri = @cdMatPri
              ORDER BY e.DtMov DESC",
            new { cdMatPri }).AsList();
    }

    public List<MovEstoque> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MovEstoque>(
            @"SELECT TOP 500 e.*, mp.DscMatPri
              FROM MtMovEst e
              INNER JOIN MtMatPri mp ON e.CdMatPri = mp.CdMatPri
              ORDER BY e.DtMov DESC").AsList();
    }

    public void Gravar(MovEstoque mov)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM MtMovEst WHERE NumLanEst = @NumLanEst)
                UPDATE MtMovEst SET DtMov = @DtMov, CdMatPri = @CdMatPri, CdTpMov = @CdTpMov,
                    QtdMov = @QtdMov, NumRAS = @NumRAS, ObsMov = @ObsMov,
                    UserName = @UserName, DataHora = GETDATE()
                WHERE NumLanEst = @NumLanEst
            ELSE
                INSERT INTO MtMovEst (NumLanEst, DtMov, CdMatPri, CdTpMov, QtdMov, NumRAS, ObsMov, UserName, DataHora)
                VALUES (@NumLanEst, @DtMov, @CdMatPri, @CdTpMov, @QtdMov, @NumRAS, @ObsMov, @UserName, GETDATE())", mov);
    }

    public void Excluir(int numLanEst)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM MtMovEst WHERE NumLanEst = @numLanEst",
            new { numLanEst });
    }

    // ═══ MATÉRIA PRIMA — MtMatPri ═══
    public MateriaPrimaEstoque? BuscarMateriaPrima(string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<MateriaPrimaEstoque>(
            "SELECT CdMatPri, DscMatPri, SldEst, Densidade FROM MtMatPri WHERE CdMatPri = @cdMatPri",
            new { cdMatPri });
    }

    public List<MateriaPrimaEstoque> ListarMateriasPrimas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MateriaPrimaEstoque>(
            "SELECT CdMatPri, DscMatPri, SldEst FROM MtMatPri ORDER BY CdMatPri ASC").AsList();
    }

    public void AtualizarSaldo(string cdMatPri, decimal sldEst)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("UPDATE MtMatPri SET SldEst = @sldEst WHERE CdMatPri = @cdMatPri",
            new { cdMatPri, sldEst });
    }

    // ═══ TIPO DE MOVIMENTO — MtTpMov ═══
    public List<TipoMovimento> ListarTiposMovimento()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<TipoMovimento>(
            "SELECT CdTpMov, DscTpMov, IndEntSaiTpMov, IndAtvTpMov FROM MtTpMov ORDER BY CdTpMov ASC").AsList();
    }

    public TipoMovimento? BuscarTipoMovimento(byte cdTpMov)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<TipoMovimento>(
            "SELECT CdTpMov, DscTpMov, IndEntSaiTpMov, IndAtvTpMov FROM MtTpMov WHERE CdTpMov = @cdTpMov",
            new { cdTpMov });
    }

    // ═══ NAVEGAÇÃO ═══
    public List<MovEstoque> ListarAPartir(int numLanEst, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MovEstoque>(
            @"SELECT e.*, mp.DscMatPri
              FROM MtMovEst e
              INNER JOIN MtMatPri mp ON e.CdMatPri = mp.CdMatPri
              WHERE e.NumLanEst >= @numLanEst
              ORDER BY e.NumLanEst ASC
              OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { numLanEst, skip }).AsList();
    }

    public List<MovEstoque> ListarAte(int numLanEst, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MovEstoque>(
            @"SELECT e.*, mp.DscMatPri
              FROM MtMovEst e
              INNER JOIN MtMatPri mp ON e.CdMatPri = mp.CdMatPri
              WHERE e.NumLanEst <= @numLanEst
              ORDER BY e.NumLanEst DESC
              OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { numLanEst, skip }).AsList();
    }
}

// ═══ MODELOS ═══

public class MovEstoque
{
    public int NumLanEst { get; set; }
    public DateTime? DtMov { get; set; }
    public string CdMatPri { get; set; } = string.Empty;
    public string? DscMatPri { get; set; }
    public byte CdTpMov { get; set; }
    public decimal? QtdMov { get; set; }
    public string? NumRAS { get; set; }
    public string? ObsMov { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

public class MateriaPrimaEstoque
{
    public string CdMatPri { get; set; } = string.Empty;
    public string? DscMatPri { get; set; }
    public decimal? SldEst { get; set; }
    public double? Densidade { get; set; }
}

public class TipoMovimento
{
    public byte CdTpMov { get; set; }
    public string? DscTpMov { get; set; }
    public string? IndEntSaiTpMov { get; set; }
    public string? IndAtvTpMov { get; set; }
}