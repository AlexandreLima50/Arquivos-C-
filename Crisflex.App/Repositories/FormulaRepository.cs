using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class FormulaRepository
{
    // ═══ MESTRE — EpComposto ═══
    public Composto? BuscarComposto(string cdCp, byte cdPlaPro = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Composto>(
            "SELECT * FROM EpComposto WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro",
            new { cdCp, cdPlaPro });
    }

    public List<Composto> ListarCompostos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Composto>(
            "SELECT * FROM EpComposto ORDER BY CdCp ASC").AsList();
    }

    public List<Composto> ListarCompostosAPartir(string cdCp, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Composto>(
            "SELECT * FROM EpComposto WHERE CdCp >= @cdCp ORDER BY CdCp ASC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdCp, skip }).AsList();
    }

    public List<Composto> ListarCompostosAte(string cdCp, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Composto>(
            "SELECT * FROM EpComposto WHERE CdCp <= @cdCp ORDER BY CdCp DESC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdCp, skip }).AsList();
    }

    // ═══ DETALHE — EpFormula ═══
    public List<FormulaItem> ListarItens(string cdCp, byte cdPlaPro = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FormulaItem>(
            @"SELECT f.*, m.DscMatPri
              FROM EpFormula f
              LEFT JOIN MtMatPri m ON f.CdMatPri = m.CdMatPri
              WHERE f.CdCp = @cdCp AND f.CdPlaPro = @cdPlaPro
              ORDER BY f.CdMatPri ASC",
            new { cdCp, cdPlaPro }).AsList();
    }

    public void GravarComposto(Composto comp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpComposto WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro)
                UPDATE EpComposto SET DscCp = @DscCp, PesoCp = @PesoCp, PrecoCp = @PrecoCp,
                    UserName = @UserName, DataHora = GETDATE()
                WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro
            ELSE
                INSERT INTO EpComposto (CdCp, CdPlaPro, DscCp, PesoCp, PrecoCp, UserName, DataHora)
                VALUES (@CdCp, @CdPlaPro, @DscCp, @PesoCp, @PrecoCp, @UserName, GETDATE())", comp);
    }

    public void GravarItem(FormulaItem item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpFormula WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND NControle = @NControle AND CdMatPri = @CdMatPri)
                UPDATE EpFormula SET PesoFormula = @PesoFormula, TolFormula = @TolFormula,
                    UserName = @UserName, DataHora = GETDATE()
                WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND NControle = @NControle AND CdMatPri = @CdMatPri
            ELSE
                INSERT INTO EpFormula (CdCp, CdPlaPro, NControle, CdMatPri, PesoFormula, TolFormula, UserName, DataHora)
                VALUES (@CdCp, @CdPlaPro, @NControle, @CdMatPri, @PesoFormula, @TolFormula, @UserName, GETDATE())", item);
    }

    public void ExcluirItem(string cdCp, byte cdPlaPro, byte nControle, string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpFormula WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND NControle = @nControle AND CdMatPri = @cdMatPri",
            new { cdCp, cdPlaPro, nControle, cdMatPri });
    }

    public void ExcluirComposto(string cdCp, byte cdPlaPro = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM EpFormula WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro", new { cdCp, cdPlaPro });
        conn.Execute("DELETE FROM EpComposto WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro", new { cdCp, cdPlaPro });
    }

    public decimal? CalcularPesoTotal(string cdCp, byte cdPlaPro = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<decimal?>(
            "SELECT SUM(PesoFormula) FROM EpFormula WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro",
            new { cdCp, cdPlaPro });
    }

    public List<MateriaPrimaItem> ListarMateriasPrimas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MateriaPrimaItem>(
            "SELECT CdMatPri, DscMatPri FROM MtMatPri ORDER BY CdMatPri ASC").AsList();
    }

    public string? BuscarDscMateriaPrima(string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT DscMatPri FROM MtMatPri WHERE CdMatPri = @cdMatPri", new { cdMatPri });
    }
}

public class Composto
{
    public string CdCp { get; set; } = string.Empty;
    public byte CdPlaPro { get; set; } = 1;
    public string? DscCp { get; set; }
    public double? PesoCp { get; set; }
    public double? PrecoCp { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

public class FormulaItem
{
    public string CdCp { get; set; } = string.Empty;
    public byte CdPlaPro { get; set; } = 1;
    public byte NControle { get; set; } = 1;
    public string CdMatPri { get; set; } = string.Empty;
    public string? DscMatPri { get; set; }
    public double? PesoFormula { get; set; }
    public string? TolFormula { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

public class MateriaPrimaItem
{
    public string CdMatPri { get; set; } = string.Empty;
    public string? DscMatPri { get; set; }
}