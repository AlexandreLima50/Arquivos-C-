using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class SetorRepository
{
    public Setor? BuscarPorCodigo(byte cdEmp, string cdSet)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Setor>(
            "SELECT * FROM BsSetor WHERE CdEmp = @cdEmp AND CdSet = @cdSet",
            new { cdEmp, cdSet });
    }

    public List<Setor> ListarPorEmpresa(byte cdEmp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Setor>(
            "SELECT * FROM BsSetor WHERE CdEmp = @cdEmp ORDER BY CdSet ASC",
            new { cdEmp }).AsList();
    }

    public List<Setor> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Setor>(
            "SELECT * FROM BsSetor ORDER BY CdEmp, CdSet ASC").AsList();
    }

    public void Gravar(Setor setor)
    {
        using var conn = DatabaseHelper.OpenConnection();
        using var tran = conn.BeginTransaction();
        try
        {
            conn.Execute(
                "EXEC BsSetorfrm02 @CdEmp, @CdSet, @DscSet, @UserName",
                setor, tran);
            conn.Execute(
                "UPDATE BsSetor SET SetDayPrg = @SetDayPrg WHERE CdEmp = @CdEmp AND CdSet = @CdSet",
                setor, tran);
            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public void Excluir(byte cdEmp, string cdSet)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("EXEC BsSetorfrm03 @cdEmp, @cdSet", new { cdEmp, cdSet });
    }
}

public class Setor
{
    public byte CdEmp { get; set; }
    public string CdSet { get; set; } = string.Empty;
    public string? DscSet { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
    public byte? SetDayPrg { get; set; }
}
