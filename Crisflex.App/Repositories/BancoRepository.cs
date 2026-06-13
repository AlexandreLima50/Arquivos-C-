using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class BancoRepository
{
    public Banco? BuscarPorCodigo(string cdBan)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Banco>(
            "SELECT * FROM FiBanco WHERE CdBan = @cdBan",
            new { cdBan });
    }

    public List<Banco> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Banco>(
            "SELECT * FROM FiBanco ORDER BY CdBan ASC").AsList();
    }

    public List<Banco> ListarAPartir(string cdBan, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Banco>(
            "SELECT * FROM FiBanco WHERE CdBan >= @cdBan ORDER BY CdBan ASC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdBan, skip }).AsList();
    }

    public List<Banco> ListarAte(string cdBan, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Banco>(
            "SELECT * FROM FiBanco WHERE CdBan <= @cdBan ORDER BY CdBan DESC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { cdBan, skip }).AsList();
    }

    public void Gravar(Banco banco)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM FiBanco WHERE CdBan = @CdBan)
                UPDATE FiBanco SET RazSocBan = @RazSocBan, NumCtaBan = @NumCtaBan, UserName = @UserName, DataHora = GETDATE()
                WHERE CdBan = @CdBan
            ELSE
                INSERT INTO FiBanco (CdBan, RazSocBan, NumCtaBan, UserName, DataHora)
                VALUES (@CdBan, @RazSocBan, @NumCtaBan, @UserName, GETDATE())", banco);
    }

    public void Excluir(string cdBan)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM FiBanco WHERE CdBan = @cdBan", new { cdBan });
    }

    public List<PlanoContaRed> ListarPlanoContas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<PlanoContaRed>(
            "SELECT NumCtaRed, DscCta FROM FiPlaCta ORDER BY NumCtaRed ASC").AsList();
    }

    public string? BuscarDscConta(string numCtaRed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT DscCta FROM FiPlaCta WHERE NumCtaRed = @numCtaRed",
            new { numCtaRed });
    }
}

public class Banco
{
    public string CdBan { get; set; } = string.Empty;
    public string? RazSocBan { get; set; }
    public string? NumCtaBan { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

public class PlanoContaRed
{
    public string NumCtaRed { get; set; } = string.Empty;
    public string? DscCta { get; set; }
}