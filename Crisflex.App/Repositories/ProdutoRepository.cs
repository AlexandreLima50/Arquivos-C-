using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

/// <summary>
/// Repositório de acesso à tabela CmProduto.
/// CRUD completo com Dapper e busca híbrida inteligente.
/// </summary>
public class ProdutoRepository
{
    public Produto? BuscarPorCodigo(string cdPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Produto>(
            "SELECT * FROM CmProduto WHERE CdPro = @cdPro", new { cdPro });
    }

    public List<Produto> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Produto>(
            "SELECT * FROM CmProduto ORDER BY CdPro ASC").AsList();
    }

    /// <summary>
    /// Busca híbrida: filtra por CdPro OU DscPro.
    /// </summary>
    public List<Produto> Buscar(string filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Produto>(@"
            SELECT * FROM CmProduto
            WHERE CdPro LIKE @filtro OR DscPro LIKE @filtro
            ORDER BY CdPro ASC",
            new { filtro = $"%{filtro}%" }).AsList();
    }

    public void Gravar(Produto p, string tipoProduto)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
        conn.Execute(@"
            UPDATE CmProduto SET
                SubProcesso=@SubProcesso, DscPro=@DscPro, NumPecaPro=@NumPecaPro,
                IndAtvPro=@IndAtvPro, CdCliPro=@CdCliPro, CdUndMed=@CdUndMed,
                CdGrpPro=@CdGrpPro, PesLiqUniPro=@PesLiqUniPro, CompPro=@CompPro,
                CdFerPro=@CdFerPro, CdCpPro=@CdCpPro, CdClaFisPro=@CdClaFisPro,
                NumCtaPro=@NumCtaPro, PesBruUniPro=@PesBruUniPro, PreVenPro=@PreVenPro,
                AliICMPro=@AliICMPro, AliIPIPro=@AliIPIPro, QtdePorEmbalagem=@QtdePorEmbalagem,
                CdBarraPro=@CdBarraPro, Desenvolvimento=@Desenvolvimento,
                PreRebarba=@PreRebarba, PreVenProDol=@PreVenProDol,
                UserName=@UserName, DataHora=GETDATE()
            WHERE CdPro = @CdPro;

            IF @@ROWCOUNT = 0
                INSERT INTO CmProduto (
                    SubProcesso, CdPro, DscPro, NumPecaPro, IndAtvPro,
                    CdCliPro, CdUndMed, CdGrpPro, PesLiqUniPro, CompPro,
                    CdFerPro, CdCpPro, CdClaFisPro, NumCtaPro, PesBruUniPro,
                    PreVenPro, AliICMPro, AliIPIPro, QtdePorEmbalagem,
                    CdBarraPro, Desenvolvimento, PreRebarba, PreVenProDol,
                    UserName, DataHora
                ) VALUES (
                    @SubProcesso, @CdPro, @DscPro, @NumPecaPro, @IndAtvPro,
                    @CdCliPro, @CdUndMed, @CdGrpPro, @PesLiqUniPro, @CompPro,
                    @CdFerPro, @CdCpPro, @CdClaFisPro, @NumCtaPro, @PesBruUniPro,
                    @PreVenPro, @AliICMPro, @AliIPIPro, @QtdePorEmbalagem,
                    @CdBarraPro, @Desenvolvimento, @PreRebarba, @PreVenProDol,
                    @UserName, GETDATE()
                );", p, tran);

        conn.Execute(@"
            EXEC MtMatPrifrm02
                @CdMatPri, @DscMatPri, @NomTecMatPri, @CdTpMatPri, @CdUndMatPri,
                @CdFor, @PreMatPri, @SldEst, @UserName, @SldMin, @IndCritico",
            new
            {
                CdMatPri = p.CdPro,
                DscMatPri = p.DscPro ?? "",
                NomTecMatPri = p.NumPecaPro ?? "",
                CdTpMatPri = tipoProduto,
                CdUndMatPri = p.CdUndMed ?? "",
                CdFor = 998,
                PreMatPri = 0,
                SldEst = 0,
                UserName = p.UserName ?? "",
                SldMin = 0,
                IndCritico = "N"
            }, tran);

        tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public void Excluir(string cdPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("EXEC CmProdutofrm03 @cdPro", new { cdPro });
    }

    public bool Existe(string cdPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM CmProduto WHERE CdPro = @cdPro", new { cdPro }) > 0;
    }

    public string? BuscarRazaoSocialCliente(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT RazSocCli FROM CmCliente WHERE CdCli = @cdCli", new { cdCli });
    }

    public string? BuscarDescricaoGrupo(string cdGrpPro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT DscGrpPro FROM CmGrpPro WHERE CdGrpPro = @cdGrpPro", new { cdGrpPro });
    }

    public string? BuscarDescricaoClassificacaoFiscal(string cdClaFis)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT DscClaFis FROM FiClaFis WHERE CdClaFis = @cdClaFis", new { cdClaFis });
    }

    public string? BuscarDescricaoContaContabil(string numCtaRed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT DscCta FROM FiPlaCta WHERE NumCtaRed = @numCtaRed", new { numCtaRed });
    }

    public (string? DscFer, short? NumCavFer)? BuscarFerramenta(string cdFer)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<(string? DscFer, short? NumCavFer)>(
            "SELECT DscFer, NumCavFer FROM EpFerramenta WHERE CdFer = @cdFer", new { cdFer });
    }

    /// <summary>
    /// Navegação: registros seguintes.
    /// </summary>
    public List<Produto> ListarAPartir(string cdPro, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Produto>(@"
            SELECT * FROM CmProduto WHERE CdPro >= @cdPro ORDER BY CdPro ASC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { cdPro, offset, limite }).AsList();
    }

    /// <summary>
    /// Navegação: registros anteriores.
    /// </summary>
    public List<Produto> ListarAte(string cdPro, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Produto>(@"
            SELECT * FROM CmProduto WHERE CdPro <= @cdPro ORDER BY CdPro DESC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { cdPro, offset, limite }).AsList();
    }
}

/// <summary>
/// Representa um registro da tabela CmProduto.
/// </summary>
public class Produto
{
    public int SubProcesso { get; set; }
    public string CdPro { get; set; } = "";
    public string? DscPro { get; set; }
    public string? NumPecaPro { get; set; }
    public string? IndAtvPro { get; set; }
    public string? CdCliPro { get; set; }
    public string? CdUndMed { get; set; }
    public string? CdGrpPro { get; set; }
    public double? PesLiqUniPro { get; set; }
    public double? CompPro { get; set; }
    public string? CdFerPro { get; set; }
    public string? CdCpPro { get; set; }
    public string? CdClaFisPro { get; set; }
    public string? NumCtaPro { get; set; }
    public double? PesBruUniPro { get; set; }
    public double? TempoProcPro { get; set; }
    public byte? NumCavPro { get; set; }
    public double? QtdLotEcoPro { get; set; }
    public double? PreVenPro { get; set; }
    public double? AliICMPro { get; set; }
    public double? AliIPIPro { get; set; }
    public double? QtdePorEmbalagem { get; set; }
    public string? CdBarraPro { get; set; }
    public string? Desenvolvimento { get; set; }
    public double? PreRebarba { get; set; }
    public double? PreVenProDol { get; set; }
    public string? xPed { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
    public DateTime? DtUltVenPro { get; set; }
}
