using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class PagarRepository
{
    public DuplicataPagar? BuscarPorChave(string cdFor, string numDup, DateTime dtVen)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<DuplicataPagar>(
            "SELECT d.*, f.RazSocFor FROM FiDupPag d LEFT JOIN BsFornecedor f ON d.CdFor = f.CdFor WHERE d.CdFor = @cdFor AND d.NumDupPag = @numDup AND d.DtVenDupPag = @dtVen",
            new { cdFor, numDup, dtVen });
    }

    public List<DuplicataPagar> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<DuplicataPagar>(
            "SELECT TOP 200 d.*, f.RazSocFor FROM FiDupPag d LEFT JOIN BsFornecedor f ON d.CdFor = f.CdFor ORDER BY d.DtVenDupPag DESC").AsList();
    }

    public List<DuplicataPagar> ListarAPartir(string cdFor, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<DuplicataPagar>(
            "SELECT d.*, f.RazSocFor FROM FiDupPag d LEFT JOIN BsFornecedor f ON d.CdFor = f.CdFor WHERE d.CdFor >= @cdFor ORDER BY d.CdFor ASC, d.DtVenDupPag ASC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdFor, skip }).AsList();
    }

    public List<DuplicataPagar> ListarAte(string cdFor, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<DuplicataPagar>(
            "SELECT d.*, f.RazSocFor FROM FiDupPag d LEFT JOIN BsFornecedor f ON d.CdFor = f.CdFor WHERE d.CdFor <= @cdFor ORDER BY d.CdFor DESC, d.DtVenDupPag DESC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdFor, skip }).AsList();
    }

    public void Gravar(DuplicataPagar pag)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM FiDupPag WHERE CdFor = @CdFor AND NumDupPag = @NumDupPag AND DtVenDupPag = @DtVenDupPag)
                UPDATE FiDupPag SET NFFor = @NFFor, NumBor = @NumBor, DtEmiDupPag = @DtEmiDupPag,
                    DtPgmDupPag = @DtPgmDupPag, ValDupPag = @ValDupPag, ValPagDupPag = @ValPagDupPag,
                    ObsDupPag = @ObsDupPag, CdBan = @CdBan, NumCC = @NumCC,
                    Multa = @Multa, JurosAD = @JurosAD, ValTotTit = @ValTotTit,
                    ValTotAcr = @ValTotAcr, ValAcr = @ValAcr, RecebeBoleto = @RecebeBoleto,
                    UserName = @UserName, DataHora = GETDATE()
                WHERE CdFor = @CdFor AND NumDupPag = @NumDupPag AND DtVenDupPag = @DtVenDupPag
            ELSE
                INSERT INTO FiDupPag (CdFor, NumDupPag, DtVenDupPag, NFFor, NumBor, DtEmiDupPag,
                    DtPgmDupPag, ValDupPag, ValPagDupPag, ObsDupPag, CdBan, NumCC,
                    Multa, JurosAD, ValTotTit, ValTotAcr, ValAcr, RecebeBoleto, UserName, DataHora)
                VALUES (@CdFor, @NumDupPag, @DtVenDupPag, @NFFor, @NumBor, @DtEmiDupPag,
                    @DtPgmDupPag, @ValDupPag, @ValPagDupPag, @ObsDupPag, @CdBan, @NumCC,
                    @Multa, @JurosAD, @ValTotTit, @ValTotAcr, @ValAcr, @RecebeBoleto, @UserName, GETDATE())", pag);
    }

    public void Excluir(string cdFor, string numDup, DateTime dtVen)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM FiDupPag WHERE CdFor = @cdFor AND NumDupPag = @numDup AND DtVenDupPag = @dtVen",
            new { cdFor, numDup, dtVen });
    }

    public List<FornecedorItem> ListarFornecedores()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<FornecedorItem>(
            "SELECT CdFor, RazSocFor FROM BsFornecedor ORDER BY CdFor ASC").AsList();
    }

    public string? BuscarRazaoFornecedor(string cdFor)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT RazSocFor FROM BsFornecedor WHERE CdFor = @cdFor", new { cdFor });
    }

    public List<BancoItem> ListarBancos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<BancoItem>(
            "SELECT CdBan, RazSocBan FROM FiBanco ORDER BY CdBan ASC").AsList();
    }
}

public class DuplicataPagar
{
    public string CdFor { get; set; } = string.Empty;
    public string NumDupPag { get; set; } = string.Empty;
    public DateTime DtVenDupPag { get; set; }
    public int? NFFor { get; set; }
    public int? NumBor { get; set; }
    public DateTime? DtEmiDupPag { get; set; }
    public DateTime? DtPgmDupPag { get; set; }
    public decimal? ValDupPag { get; set; }
    public decimal? ValPagDupPag { get; set; }
    public string? ObsDupPag { get; set; }
    public string? RazSocFor { get; set; }
    public string? CdBan { get; set; }
    public string? NumCC { get; set; }
    public decimal? Multa { get; set; }
    public decimal? JurosAD { get; set; }
    public decimal? ValTotTit { get; set; }
    public decimal? ValTotAcr { get; set; }
    public decimal? ValAcr { get; set; }
    public string? RecebeBoleto { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

public class FornecedorItem
{
    public string CdFor { get; set; } = string.Empty;
    public string? RazSocFor { get; set; }
}