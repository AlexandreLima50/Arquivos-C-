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
        conn.Execute(
            "EXEC BsUndMedfrm02 @CdUndMed, @DscUndMed, @UserName",
            und);
    }

    public void Excluir(string cdUndMed)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("EXEC BsUndMedfrm03 @cdUndMed", new { cdUndMed });
    }
}

public class UnidadeMedida
{
    public string CdUndMed { get; set; } = string.Empty;
    public string? DscUndMed { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}
