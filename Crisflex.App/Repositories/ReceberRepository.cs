using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class ReceberRepository
{
    public DuplicataReceber? BuscarPorChave(int nf, DateTime dtVen, string numDup)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<DuplicataReceber>(
            "SELECT r.*, c.RazSocCli FROM FiDupRec r LEFT JOIN CmCliente c ON r.CdCli = c.CdCli WHERE r.NF = @nf AND r.DtVenDupRec = @dtVen AND r.NumDupRec = @numDup",
            new { nf, dtVen, numDup });
    }

    public List<DuplicataReceber> ListarPorCliente(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<DuplicataReceber>(
            "SELECT r.*, c.RazSocCli FROM FiDupRec r LEFT JOIN CmCliente c ON r.CdCli = c.CdCli WHERE r.CdCli = @cdCli ORDER BY r.DtVenDupRec DESC",
            new { cdCli }).AsList();
    }

    public List<DuplicataReceber> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<DuplicataReceber>(
            "SELECT TOP 200 r.*, c.RazSocCli FROM FiDupRec r LEFT JOIN CmCliente c ON r.CdCli = c.CdCli ORDER BY r.DtVenDupRec DESC").AsList();
    }

    public List<DuplicataReceber> ListarAPartir(int nf, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<DuplicataReceber>(
            "SELECT r.*, c.RazSocCli FROM FiDupRec r LEFT JOIN CmCliente c ON r.CdCli = c.CdCli WHERE r.NF >= @nf ORDER BY r.NF ASC, r.DtVenDupRec ASC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { nf, skip }).AsList();
    }

    public List<DuplicataReceber> ListarAte(int nf, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<DuplicataReceber>(
            "SELECT r.*, c.RazSocCli FROM FiDupRec r LEFT JOIN CmCliente c ON r.CdCli = c.CdCli WHERE r.NF <= @nf ORDER BY r.NF DESC, r.DtVenDupRec DESC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { nf, skip }).AsList();
    }

    public void Gravar(DuplicataReceber rec)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM FiDupRec WHERE NF = @NF AND DtVenDupRec = @DtVenDupRec AND NumDupRec = @NumDupRec)
                UPDATE FiDupRec SET DtEmiDupRec = @DtEmiDupRec, DtRecDupRec = @DtRecDupRec, ValDupRec = @ValDupRec,
                    ValRecDupRec = @ValRecDupRec, ObsDupRec = @ObsDupRec, CdCli = @CdCli, CdBan = @CdBan,
                    TpCobranca = @TpCobranca, NumCC = @NumCC, UserName = @UserName, DataHora = GETDATE()
                WHERE NF = @NF AND DtVenDupRec = @DtVenDupRec AND NumDupRec = @NumDupRec
            ELSE
                INSERT INTO FiDupRec (NF, DtVenDupRec, NumDupRec, DtEmiDupRec, DtRecDupRec, ValDupRec,
                    ValRecDupRec, ObsDupRec, CdCli, CdBan, TpCobranca, NumCC, UserName, DataHora)
                VALUES (@NF, @DtVenDupRec, @NumDupRec, @DtEmiDupRec, @DtRecDupRec, @ValDupRec,
                    @ValRecDupRec, @ObsDupRec, @CdCli, @CdBan, @TpCobranca, @NumCC, @UserName, GETDATE())", rec);
    }

    public void Excluir(int nf, DateTime dtVen, string numDup)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM FiDupRec WHERE NF = @nf AND DtVenDupRec = @dtVen AND NumDupRec = @numDup",
            new { nf, dtVen, numDup });
    }

    public List<BancoItem> ListarBancos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<BancoItem>(
            "SELECT CdBan, RazSocBan FROM FiBanco ORDER BY CdBan ASC").AsList();
    }
}

public class DuplicataReceber
{
    public int NF { get; set; }
    public DateTime DtVenDupRec { get; set; }
    public string NumDupRec { get; set; } = string.Empty;
    public DateTime? DtEmiDupRec { get; set; }
    public DateTime? DtRecDupRec { get; set; }
    public decimal? ValDupRec { get; set; }
    public decimal? ValRecDupRec { get; set; }
    public string? ObsDupRec { get; set; }
    public string? CdCli { get; set; }
    public string? RazSocCli { get; set; }
    public string? CdBan { get; set; }
    public string? TpCobranca { get; set; }
    public string? NumCC { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

public class BancoItem
{
    public string CdBan { get; set; } = string.Empty;
    public string? RazSocBan { get; set; }
}