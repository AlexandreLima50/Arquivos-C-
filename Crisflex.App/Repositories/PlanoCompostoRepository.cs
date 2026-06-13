using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class PlanoCompostoRepository
{
    // ═══ PLANOS DE PRODUÇÃO — EpPlaPro ═══
    public List<PlanoProducao> ListarPlanos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PlanoProducao>(
            "SELECT CdPlaPro, DscPlaPro FROM EpPlaPro ORDER BY CdPlaPro ASC").AsList();
    }

    public PlanoProducao? BuscarPlano(byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<PlanoProducao>(
            "SELECT CdPlaPro, DscPlaPro FROM EpPlaPro WHERE CdPlaPro = @cdPlaPro",
            new { cdPlaPro });
    }

    // ═══ MESTRE — EpComposto ═══
    public Composto? BuscarComposto(string cdCp, byte cdPlaPro)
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

    public void GravarComposto(Composto comp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpComposto WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro)
                UPDATE EpComposto SET DscCp = @DscCp, PesoCp = @PesoCp,
                    UserName = @UserName, DataHora = GETDATE()
                WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro
            ELSE
                INSERT INTO EpComposto (CdCp, CdPlaPro, DscCp, PesoCp, UserName, DataHora)
                VALUES (@CdCp, @CdPlaPro, @DscCp, @PesoCp, @UserName, GETDATE())", comp);
    }

    public void ExcluirComposto(string cdCp, byte cdPlaPro = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM EpFormula WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro", new { cdCp, cdPlaPro });
        conn.Execute("DELETE FROM EpPlaOpe2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro", new { cdCp, cdPlaPro });
        conn.Execute("DELETE FROM EpPlaCtl2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro", new { cdCp, cdPlaPro });
        conn.Execute("DELETE FROM EpPlaRev2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro", new { cdCp, cdPlaPro });
        conn.Execute("DELETE FROM EpComposto WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro", new { cdCp, cdPlaPro });
    }

    // ═══ FÓRMULA — EpFormula ═══
    public List<FormulaItem> ListarItensFormula(string cdCp, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FormulaItem>(
            @"SELECT f.*, m.DscMatPri, m.NomTecMatPri
              FROM EpFormula f
              LEFT JOIN MtMatPri m ON f.CdMatPri = m.CdMatPri
              WHERE f.CdCp = @cdCp AND f.CdPlaPro = @cdPlaPro
              ORDER BY f.NControle ASC",
            new { cdCp, cdPlaPro }).AsList();
    }

    public void GravarItemFormula(FormulaItem item)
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

    public void ExcluirItemFormula(string cdCp, byte cdPlaPro, byte nControle, string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpFormula WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND NControle = @nControle AND CdMatPri = @cdMatPri",
            new { cdCp, cdPlaPro, nControle, cdMatPri });
    }

    public decimal? CalcularPesoTotal(string cdCp, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<decimal?>(
            "SELECT SUM(PesoFormula) FROM EpFormula WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro",
            new { cdCp, cdPlaPro });
    }

    // ═══ OPERAÇÃO — EpPlaOpe2 ═══
    public List<PlaOpeItem> ListarOperacoes(string cdCp, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PlaOpeItem>(
            "SELECT CdPlaPro, CdOpe, DscOpe, TempoOpe FROM EpPlaOpe2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro ORDER BY CdOpe ASC",
            new { cdCp, cdPlaPro }).AsList();
    }

    public PlaOpeItem? BuscarOperacao(string cdCp, byte cdPlaPro, byte cdOpe)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<PlaOpeItem>(
            "SELECT CdPlaPro, CdOpe, DscOpe, TempoOpe FROM EpPlaOpe2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND CdOpe = @cdOpe",
            new { cdCp, cdPlaPro, cdOpe });
    }

    public void GravarOperacao(PlaOpeItem item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpPlaOpe2 WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND CdOpe = @CdOpe)
                UPDATE EpPlaOpe2 SET DscOpe = @DscOpe, TempoOpe = @TempoOpe
                WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND CdOpe = @CdOpe
            ELSE
                INSERT INTO EpPlaOpe2 (CdCp, CdPlaPro, CdOpe, DscOpe, TempoOpe)
                VALUES (@CdCp, @CdPlaPro, @CdOpe, @DscOpe, @TempoOpe)", item);
    }

    public void ExcluirOperacao(string cdCp, byte cdPlaPro, byte cdOpe)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpPlaOpe2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND CdOpe = @cdOpe",
            new { cdCp, cdPlaPro, cdOpe });
    }

    // ═══ CONTROLE — EpPlaCtl2 ═══
    public List<PlaCtlItem> ListarControles(string cdCp, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PlaCtlItem>(
            "SELECT CdPlaPro, CdIns, CdOpe, Caracteristica, Especificacao, Frequencia, Instrumento FROM EpPlaCtl2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro ORDER BY CdIns ASC",
            new { cdCp, cdPlaPro }).AsList();
    }

    public PlaCtlItem? BuscarControle(string cdCp, byte cdPlaPro, byte cdIns)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<PlaCtlItem>(
            "SELECT CdPlaPro, CdIns, CdOpe, Caracteristica, Especificacao, Frequencia, Instrumento FROM EpPlaCtl2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND CdIns = @cdIns",
            new { cdCp, cdPlaPro, cdIns });
    }

    public void GravarControle(PlaCtlItem item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpPlaCtl2 WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND CdIns = @CdIns)
                UPDATE EpPlaCtl2 SET CdOpe = @CdOpe, Caracteristica = @Caracteristica,
                    Especificacao = @Especificacao, Frequencia = @Frequencia, Instrumento = @Instrumento
                WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND CdIns = @CdIns
            ELSE
                INSERT INTO EpPlaCtl2 (CdCp, CdPlaPro, CdIns, CdOpe, Caracteristica, Especificacao, Frequencia, Instrumento)
                VALUES (@CdCp, @CdPlaPro, @CdIns, @CdOpe, @Caracteristica, @Especificacao, @Frequencia, @Instrumento)", item);
    }

    public void ExcluirControle(string cdCp, byte cdPlaPro, byte cdIns)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpPlaCtl2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND CdIns = @cdIns",
            new { cdCp, cdPlaPro, cdIns });
    }

    // ═══ REVISÃO — EpPlaRev2 ═══
    public List<PlaRevItem> ListarRevisoes(string cdCp, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PlaRevItem>(
            "SELECT CdPlaPro, CdRev, DtRev, DscRev, ResRev FROM EpPlaRev2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro ORDER BY CdRev ASC",
            new { cdCp, cdPlaPro }).AsList();
    }

    public PlaRevItem? BuscarRevisao(string cdCp, byte cdPlaPro, byte cdRev)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<PlaRevItem>(
            "SELECT CdPlaPro, CdRev, DtRev, DscRev, ResRev FROM EpPlaRev2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND CdRev = @cdRev",
            new { cdCp, cdPlaPro, cdRev });
    }

    public void GravarRevisao(PlaRevItem item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpPlaRev2 WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND CdRev = @CdRev)
                UPDATE EpPlaRev2 SET DtRev = @DtRev, DscRev = @DscRev, ResRev = @ResRev
                WHERE CdCp = @CdCp AND CdPlaPro = @CdPlaPro AND CdRev = @CdRev
            ELSE
                INSERT INTO EpPlaRev2 (CdCp, CdPlaPro, CdRev, DtRev, DscRev, ResRev)
                VALUES (@CdCp, @CdPlaPro, @CdRev, @DtRev, @DscRev, @ResRev)", item);
    }

    public void ExcluirRevisao(string cdCp, byte cdPlaPro, byte cdRev)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpPlaRev2 WHERE CdCp = @cdCp AND CdPlaPro = @cdPlaPro AND CdRev = @cdRev",
            new { cdCp, cdPlaPro, cdRev });
    }

    // ═══ MATÉRIA PRIMA — MtMatPri ═══
    public List<MateriaPrimaItem> ListarMateriasPrimas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MateriaPrimaItem>(
            "SELECT CdMatPri, DscMatPri, NomTecMatPri FROM MtMatPri ORDER BY CdMatPri ASC").AsList();
    }

    public MateriaPrimaItem? BuscarMateriaPrima(string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<MateriaPrimaItem>(
            "SELECT CdMatPri, DscMatPri, NomTecMatPri FROM MtMatPri WHERE CdMatPri = @cdMatPri",
            new { cdMatPri });
    }
}

// ═══ MODELOS ═══

public class PlanoProducao
{
    public byte CdPlaPro { get; set; }
    public string? DscPlaPro { get; set; }
}

public class PlaOpeItem
{
    public string CdCp { get; set; } = string.Empty;
    public byte CdPlaPro { get; set; }
    public byte CdOpe { get; set; }
    public string? DscOpe { get; set; }
    public double? TempoOpe { get; set; }
}

public class PlaCtlItem
{
    public string CdCp { get; set; } = string.Empty;
    public byte CdPlaPro { get; set; }
    public byte CdIns { get; set; }
    public byte? CdOpe { get; set; }
    public string? Caracteristica { get; set; }
    public string? Especificacao { get; set; }
    public string? Frequencia { get; set; }
    public string? Instrumento { get; set; }
}

public class PlaRevItem
{
    public string CdCp { get; set; } = string.Empty;
    public byte CdPlaPro { get; set; }
    public byte CdRev { get; set; }
    public DateTime? DtRev { get; set; }
    public string? DscRev { get; set; }
    public string? ResRev { get; set; }
}
