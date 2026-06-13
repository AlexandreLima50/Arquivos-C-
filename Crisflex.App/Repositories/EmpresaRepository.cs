using Dapper;
using Microsoft.Data.SqlClient;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

/// <summary>
/// Repositório de acesso à tabela BsEmpresa.
/// Implementa CRUD completo com Dapper e parâmetros nomeados.
/// </summary>
public class EmpresaRepository
{
    /// <summary>
    /// Busca uma empresa pelo código (CdEmp).
    /// </summary>
    public Empresa? BuscarPorCodigo(int cdEmp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Empresa>(
            "SELECT * FROM BsEmpresa WHERE CdEmp = @cdEmp",
            new { cdEmp });
    }

    /// <summary>
    /// Lista todas as empresas.
    /// </summary>
    public List<Empresa> ListarTodas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Empresa>(
            "SELECT * FROM BsEmpresa ORDER BY CdEmp ASC").AsList();
    }

    /// <summary>
    /// Busca inteligente: filtra simultaneamente por Código (CdEmp),
    /// Razão Social (RazSocEmp) e Nome Fantasia (NomFanEmp) usando LIKE.
    /// </summary>
    public List<Empresa> BuscarPorNome(string filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Empresa>(@"
            SELECT * FROM BsEmpresa
            WHERE
                CAST(CdEmp AS VARCHAR) LIKE @filtro
                OR RazSocEmp LIKE @filtro
                OR NomFanEmp LIKE @filtro
            ORDER BY CdEmp ASC",
            new { filtro = $"%{filtro}%" }).AsList();
    }

    /// <summary>
    /// Insere uma nova empresa.
    /// </summary>
    public void Inserir(Empresa emp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            INSERT INTO BsEmpresa (
                CdEmp, RazSocEmp, NomFanEmp, LogradEmp, ComplEmp,
                NumLogradEmp, BairroEmp, CidadeEmp, UFEmp, CepEmp,
                DDDEmp, FoneEmp, FaxEmp, CGCEmp, InsEstEmp,
                DataInicioOperEmp, CaixaPostalEmp, CodIBGE, CRT,
                autXML, Mode, Serie, tpImp, tpEmis, procEmi,
                indFinal, indPres, indIntermed, cUF, cPais, xPais,
                gCBS_pCBS, gIBSUF_pIBSUF, gIBSMun_pIBSMun,
                pPIS, pCOFINS, pTotTrib, pIS
            ) VALUES (
                @CdEmp, @RazSocEmp, @NomFanEmp, @LogradEmp, @ComplEmp,
                @NumLogradEmp, @BairroEmp, @CidadeEmp, @UFEmp, @CepEmp,
                @DDDEmp, @FoneEmp, @FaxEmp, @CGCEmp, @InsEstEmp,
                @DataInicioOperEmp, @CaixaPostalEmp, @CodIBGE, @CRT,
                @autXML, @Mode, @Serie, @tpImp, @tpEmis, @procEmi,
                @indFinal, @indPres, @indIntermed, @cUF, @cPais, @xPais,
                @gCBS_pCBS, @gIBSUF_pIBSUF, @gIBSMun_pIBSMun,
                @pPIS, @pCOFINS, @pTotTrib, @pIS
            )", emp);
    }

    /// <summary>
    /// Atualiza uma empresa existente.
    /// </summary>
    public void Atualizar(Empresa emp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            UPDATE BsEmpresa SET
                RazSocEmp = @RazSocEmp,
                NomFanEmp = @NomFanEmp,
                LogradEmp = @LogradEmp,
                ComplEmp = @ComplEmp,
                NumLogradEmp = @NumLogradEmp,
                BairroEmp = @BairroEmp,
                CidadeEmp = @CidadeEmp,
                UFEmp = @UFEmp,
                CepEmp = @CepEmp,
                DDDEmp = @DDDEmp,
                FoneEmp = @FoneEmp,
                FaxEmp = @FaxEmp,
                CGCEmp = @CGCEmp,
                InsEstEmp = @InsEstEmp,
                DataInicioOperEmp = @DataInicioOperEmp,
                CaixaPostalEmp = @CaixaPostalEmp,
                CodIBGE = @CodIBGE,
                CRT = @CRT,
                autXML = @autXML,
                Mode = @Mode,
                Serie = @Serie,
                tpImp = @tpImp,
                tpEmis = @tpEmis,
                procEmi = @procEmi,
                indFinal = @indFinal,
                indPres = @indPres,
                indIntermed = @indIntermed,
                cUF = @cUF,
                cPais = @cPais,
                xPais = @xPais,
                gCBS_pCBS = @gCBS_pCBS,
                gIBSUF_pIBSUF = @gIBSUF_pIBSUF,
                gIBSMun_pIBSMun = @gIBSMun_pIBSMun,
                pPIS = @pPIS,
                pCOFINS = @pCOFINS,
                pTotTrib = @pTotTrib,
                pIS = @pIS
            WHERE CdEmp = @CdEmp", emp);
    }

    /// <summary>
    /// Exclui uma empresa pelo código.
    /// </summary>
    public void Excluir(int cdEmp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(
            "DELETE FROM BsEmpresa WHERE CdEmp = @cdEmp",
            new { cdEmp });
    }

    /// <summary>
    /// Verifica se uma empresa já existe.
    /// </summary>
    public bool Existe(int cdEmp)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM BsEmpresa WHERE CdEmp = @cdEmp",
            new { cdEmp }) > 0;
    }
}

/// <summary>
/// Representa um registro completo da tabela BsEmpresa.
/// Mapeamento 100% fiel conforme PDF do banco de dados.
/// </summary>
public class Empresa
{
    public byte CdEmp { get; set; }
    public string? RazSocEmp { get; set; }
    public string? NomFanEmp { get; set; }
    public string? LogradEmp { get; set; }
    public string? ComplEmp { get; set; }
    public string? NumLogradEmp { get; set; }
    public string? BairroEmp { get; set; }
    public string? CidadeEmp { get; set; }
    public string? UFEmp { get; set; }
    public string? CepEmp { get; set; }
    public string? DDDEmp { get; set; }
    public string? FoneEmp { get; set; }
    public string? FaxEmp { get; set; }
    public string? CGCEmp { get; set; }
    public string? InsEstEmp { get; set; }
    public DateTime? DataInicioOperEmp { get; set; }
    public string? CaixaPostalEmp { get; set; }
    public string? CodIBGE { get; set; }
    public string? CRT { get; set; }
    public string? autXML { get; set; }
    public string? Mode { get; set; }
    public string? Serie { get; set; }
    public string? tpImp { get; set; }
    public string? tpEmis { get; set; }
    public string? procEmi { get; set; }
    public string? indFinal { get; set; }
    public string? indPres { get; set; }
    public string? indIntermed { get; set; }
    public string? cUF { get; set; }
    public string? cPais { get; set; }
    public string? xPais { get; set; }
    public double? gCBS_pCBS { get; set; }
    public double? gIBSUF_pIBSUF { get; set; }
    public double? gIBSMun_pIBSMun { get; set; }
    public double? pPIS { get; set; }
    public double? pCOFINS { get; set; }
    public double? pTotTrib { get; set; }
    public double? pIS { get; set; }
}