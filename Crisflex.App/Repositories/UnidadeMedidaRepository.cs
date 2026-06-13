using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class UnidadeMedidaRepository
{
    public UnidadeMedida? BuscarPorCodigo(string cdUndMed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<UnidadeMedida>(
            "SELECT * FROM BsUndMed WHERE CdUndMed = @cdUndMed",
            new { cdUndMed });
    }

    public List<UnidadeMedida> ListarTodas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<UnidadeMedida>(
            "SELECT * FROM BsUndMed ORDER BY CdUndMed ASC").AsList();
    }

    public void Gravar(UnidadeMedida und)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            IF EXISTS (SELECT 1 FROM BsUndMed WHERE CdUndMed = @CdUndMed)
                UPDATE BsUndMed SET DscUndMed = @DscUndMed, UserName = @UserName, DataHora = GETDATE()
                WHERE CdUndMed = @CdUndMed
            ELSE
                INSERT INTO BsUndMed (CdUndMed, DscUndMed, UserName, DataHora)
                VALUES (@CdUndMed, @DscUndMed, @UserName, GETDATE())", und);
    }

    public void Excluir(string cdUndMed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM BsUndMed WHERE CdUndMed = @cdUndMed", new { cdUndMed });
    }
}

public class UnidadeMedida
{
    public string CdUndMed { get; set; } = string.Empty;
    public string? DscUndMed { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}