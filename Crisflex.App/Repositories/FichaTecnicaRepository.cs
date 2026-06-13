using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

/// <summary>
/// Repositório da Ficha Técnica do Produto (EpFicTec).
/// Acessa CmProduto como tabela mestre e as tabelas filhas:
/// EpPlaOpe, EpPlaCtl, EpPlaRev, EpPlaMRP, EpProCp.
/// </summary>
public class FichaTecnicaRepository
{
    // ═══ PRODUTO (MESTRE — CmProduto) ═══
    public Produto? BuscarProduto(string cdPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Produto>(
            "SELECT * FROM CmProduto WHERE CdPro = @cdPro", new { cdPro });
    }

    public List<Produto> ListarProdutos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Produto>(
            "SELECT CdPro, DscPro FROM CmProduto ORDER BY CdPro ASC").AsList();
    }

    public void GravarFichaTecnica(Produto p)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            UPDATE CmProduto SET
                DscPro = @DscPro,
                NumPecaPro = @NumPecaPro,
                CdCliPro = @CdCliPro,
                IndAtvPro = @IndAtvPro,
                TempoProcPro = @TempoProcPro,
                CompPro = @CompPro,
                NumCavPro = @NumCavPro,
                PesLiqUniPro = @PesLiqUniPro,
                QtdLotEcoPro = @QtdLotEcoPro,
                CdFerPro = @CdFerPro,
                CdCpPro = @CdCpPro,
                UserNameFicha = @UserName,
                DataHoraFicha = GETDATE()
            WHERE CdPro = @CdPro", p);
    }

    public List<Produto> ListarProdutosAPartir(string cdPro, int offset = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Produto>(
            "SELECT * FROM CmProduto WHERE CdPro >= @cdPro ORDER BY CdPro ASC OFFSET @offset ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdPro, offset }).AsList();
    }

    public List<Produto> ListarProdutosAte(string cdPro, int offset = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Produto>(
            "SELECT * FROM CmProduto WHERE CdPro <= @cdPro ORDER BY CdPro DESC OFFSET @offset ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdPro, offset }).AsList();
    }

    // ═══ CLIENTE — CmCliente ═══
    public ClienteFicha? BuscarCliente(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<ClienteFicha>(
            "SELECT CdCli, RazSocCli FROM CmCliente WHERE CdCli = @cdCli", new { cdCli });
    }

    public List<ClienteFicha> ListarClientes()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<ClienteFicha>(
            "SELECT CdCli, RazSocCli FROM CmCliente ORDER BY CdCli ASC").AsList();
    }

    // ═══ FERRAMENTA — EpFerramenta ═══
    public FerramentaItem? BuscarFerramenta(string cdFer)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<FerramentaItem>(
            "SELECT CdFer, DscFer, NumCavFer FROM EpFerramenta WHERE CdFer = @cdFer", new { cdFer });
    }

    public List<FerramentaItem> ListarFerramentas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FerramentaItem>(
            "SELECT CdFer, DscFer, NumCavFer FROM EpFerramenta ORDER BY CdFer ASC").AsList();
    }

    // ═══ PLANO DE PRODUÇÃO — EpPlaPro ═══
    public List<PlanoFicha> ListarPlanos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PlanoFicha>(
            "SELECT CdPlaPro, DscPlaPro FROM EpPlaPro ORDER BY CdPlaPro ASC").AsList();
    }

    // ═══ OPERAÇÕES — EpPlaOpe ═══
    public List<FicTecOpe> ListarOperacoes(string cdPro, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FicTecOpe>(
            "SELECT * FROM EpPlaOpe WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro ORDER BY CdOpe ASC",
            new { cdPro, cdPlaPro }).AsList();
    }

    public FicTecOpe? BuscarOperacao(string cdPro, byte cdPlaPro, byte cdOpe)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<FicTecOpe>(
            "SELECT * FROM EpPlaOpe WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdOpe = @cdOpe",
            new { cdPro, cdPlaPro, cdOpe });
    }

    public void GravarOperacao(FicTecOpe item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpPlaOpe WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdOpe = @CdOpe)
                UPDATE EpPlaOpe SET DscOpe = @DscOpe, TempoOpe = @TempoOpe
                WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdOpe = @CdOpe
            ELSE
                INSERT INTO EpPlaOpe (CdPro, CdPlaPro, CdOpe, DscOpe, TempoOpe)
                VALUES (@CdPro, @CdPlaPro, @CdOpe, @DscOpe, @TempoOpe)", item);
    }

    public void ExcluirOperacao(string cdPro, byte cdPlaPro, byte cdOpe)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpPlaOpe WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdOpe = @cdOpe",
            new { cdPro, cdPlaPro, cdOpe });
    }

    // ═══ CONTROLE — EpPlaCtl ═══
    public List<FicTecCtl> ListarControles(string cdPro, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FicTecCtl>(
            "SELECT * FROM EpPlaCtl WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro ORDER BY CdIns ASC",
            new { cdPro, cdPlaPro }).AsList();
    }

    public FicTecCtl? BuscarControle(string cdPro, byte cdPlaPro, byte cdIns)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<FicTecCtl>(
            "SELECT * FROM EpPlaCtl WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdIns = @cdIns",
            new { cdPro, cdPlaPro, cdIns });
    }

    public void GravarControle(FicTecCtl item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpPlaCtl WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdIns = @CdIns)
                UPDATE EpPlaCtl SET CdOpe = @CdOpe, Caracteristica = @Caracteristica,
                    Especificacao = @Especificacao, Frequencia = @Frequencia, Instrumento = @Instrumento
                WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdIns = @CdIns
            ELSE
                INSERT INTO EpPlaCtl (CdPro, CdPlaPro, CdIns, CdOpe, Caracteristica, Especificacao, Frequencia, Instrumento)
                VALUES (@CdPro, @CdPlaPro, @CdIns, @CdOpe, @Caracteristica, @Especificacao, @Frequencia, @Instrumento)", item);
    }

    public void ExcluirControle(string cdPro, byte cdPlaPro, byte cdIns)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpPlaCtl WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdIns = @cdIns",
            new { cdPro, cdPlaPro, cdIns });
    }

    // ═══ REVISÃO — EpPlaRev ═══
    public List<FicTecRev> ListarRevisoes(string cdPro, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FicTecRev>(
            "SELECT * FROM EpPlaRev WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro ORDER BY CdRev ASC",
            new { cdPro, cdPlaPro }).AsList();
    }

    public FicTecRev? BuscarRevisao(string cdPro, byte cdPlaPro, byte cdRev)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<FicTecRev>(
            "SELECT * FROM EpPlaRev WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdRev = @cdRev",
            new { cdPro, cdPlaPro, cdRev });
    }

    public void GravarRevisao(FicTecRev item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpPlaRev WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdRev = @CdRev)
                UPDATE EpPlaRev SET DtRev = @DtRev, DscRev = @DscRev, ResRev = @ResRev
                WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdRev = @CdRev
            ELSE
                INSERT INTO EpPlaRev (CdPro, CdPlaPro, CdRev, DtRev, DscRev, ResRev)
                VALUES (@CdPro, @CdPlaPro, @CdRev, @DtRev, @DscRev, @ResRev)", item);
    }

    public void ExcluirRevisao(string cdPro, byte cdPlaPro, byte cdRev)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpPlaRev WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdRev = @cdRev",
            new { cdPro, cdPlaPro, cdRev });
    }

    // ═══ MRP — EpPlaMRP ═══
    public List<FicTecMRP> ListarMRP(string cdPro, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FicTecMRP>(
            @"SELECT p.*, m.DscMatPri FROM EpPlaMRP p
              LEFT JOIN MtMatPri m ON p.CdMatPri = m.CdMatPri
              WHERE p.CdPro = @cdPro AND p.CdPlaPro = @cdPlaPro
              ORDER BY p.CdMatPri ASC",
            new { cdPro, cdPlaPro }).AsList();
    }

    public FicTecMRP? BuscarMRP(string cdPro, byte cdPlaPro, string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<FicTecMRP>(
            "SELECT p.*, m.DscMatPri FROM EpPlaMRP p LEFT JOIN MtMatPri m ON p.CdMatPri = m.CdMatPri WHERE p.CdPro = @cdPro AND p.CdPlaPro = @cdPlaPro AND p.CdMatPri = @cdMatPri",
            new { cdPro, cdPlaPro, cdMatPri });
    }

    public void GravarMRP(FicTecMRP item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpPlaMRP WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdMatPri = @CdMatPri)
                UPDATE EpPlaMRP SET QtdMatPri = @QtdMatPri
                WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdMatPri = @CdMatPri
            ELSE
                INSERT INTO EpPlaMRP (CdPro, CdPlaPro, CdMatPri, QtdMatPri)
                VALUES (@CdPro, @CdPlaPro, @CdMatPri, @QtdMatPri)", item);
    }

    public void ExcluirMRP(string cdPro, byte cdPlaPro, string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpPlaMRP WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdMatPri = @cdMatPri",
            new { cdPro, cdPlaPro, cdMatPri });
    }

    // ═══ PRODUTO x COMPOSTO — EpProCp ═══
    public List<FicTecProdCp> ListarProdCp(string cdPro, byte cdPlaPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FicTecProdCp>(
            "SELECT * FROM EpProCp WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro ORDER BY CdCp ASC",
            new { cdPro, cdPlaPro }).AsList();
    }

    public void GravarProdCp(FicTecProdCp item)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM EpProCp WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdCp = @CdCp)
                UPDATE EpProCp SET RelApl = @RelApl WHERE CdPro = @CdPro AND CdPlaPro = @CdPlaPro AND CdCp = @CdCp
            ELSE
                INSERT INTO EpProCp (CdPro, CdCp, CdPlaPro, RelApl) VALUES (@CdPro, @CdCp, @CdPlaPro, @RelApl)", item);
    }

    public void ExcluirProdCp(string cdPro, byte cdPlaPro, string cdCp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM EpProCp WHERE CdPro = @cdPro AND CdPlaPro = @cdPlaPro AND CdCp = @cdCp",
            new { cdPro, cdPlaPro, cdCp });
    }

    // ═══ MATÉRIA PRIMA — MtMatPri ═══
    public List<MateriaPrimaFicha> ListarMateriasPrimas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<MateriaPrimaFicha>(
            "SELECT CdMatPri, DscMatPri FROM MtMatPri ORDER BY CdMatPri ASC").AsList();
    }

    public MateriaPrimaFicha? BuscarMateriaPrima(string cdMatPri)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<MateriaPrimaFicha>(
            "SELECT CdMatPri, DscMatPri FROM MtMatPri WHERE CdMatPri = @cdMatPri", new { cdMatPri });
    }

    // ═══ COMPOSTO — EpComposto ═══
    public List<CompostoFicha> ListarCompostos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<CompostoFicha>(
            "SELECT CdCp, DscCp FROM EpComposto ORDER BY CdCp ASC").AsList();
    }
}

// ═══ MODELOS ═══

public class ClienteFicha
{
    public string CdCli { get; set; } = "";
    public string? RazSocCli { get; set; }
}

public class FerramentaItem
{
    public string CdFer { get; set; } = "";
    public string? DscFer { get; set; }
    public short? NumCavFer { get; set; }
}

public class PlanoFicha
{
    public byte CdPlaPro { get; set; }
    public string? DscPlaPro { get; set; }
}

public class FicTecOpe
{
    public string CdPro { get; set; } = "";
    public byte CdPlaPro { get; set; }
    public byte CdOpe { get; set; }
    public string? DscOpe { get; set; }
    public double? TempoOpe { get; set; }
}

public class FicTecCtl
{
    public string CdPro { get; set; } = "";
    public byte CdPlaPro { get; set; }
    public byte CdIns { get; set; }
    public byte? CdOpe { get; set; }
    public string? Caracteristica { get; set; }
    public string? Especificacao { get; set; }
    public string? Frequencia { get; set; }
    public string? Instrumento { get; set; }
}

public class FicTecRev
{
    public string CdPro { get; set; } = "";
    public byte CdPlaPro { get; set; }
    public byte CdRev { get; set; }
    public DateTime? DtRev { get; set; }
    public string? DscRev { get; set; }
    public string? ResRev { get; set; }
}

public class FicTecMRP
{
    public string CdPro { get; set; } = "";
    public byte CdPlaPro { get; set; }
    public string CdMatPri { get; set; } = "";
    public double? QtdMatPri { get; set; }
    public string? DscMatPri { get; set; }
}

public class FicTecProdCp
{
    public string CdPro { get; set; } = "";
    public byte CdPlaPro { get; set; }
    public string CdCp { get; set; } = "";
    public double? RelApl { get; set; }
}

public class MateriaPrimaFicha
{
    public string CdMatPri { get; set; } = "";
    public string? DscMatPri { get; set; }
}

public class CompostoFicha
{
    public string CdCp { get; set; } = "";
    public string? DscCp { get; set; }
}