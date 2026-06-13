using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

/// <summary>
/// Repositório de acesso à tabela CmCliente.
/// CRUD completo com Dapper e busca híbrida inteligente.
/// CdCli é varchar(5) no banco, não int.
/// </summary>
public class ClienteRepository
{
    public Cliente? BuscarPorCodigo(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<Cliente>(
            "SELECT * FROM CmCliente WHERE CdCli = @cdCli", new { cdCli });
    }

    public List<Cliente> ListarTodos()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Cliente>(
            "SELECT * FROM CmCliente ORDER BY CdCli ASC").AsList();
    }

    /// <summary>
    /// Busca inteligente: filtra por Código, Razão Social ou CNPJ/CPF.
    /// </summary>
    public List<Cliente> Buscar(string filtro)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Cliente>(@"
            SELECT * FROM CmCliente
            WHERE CdCli LIKE @filtro OR RazSocCli LIKE @filtro OR CGCCli LIKE @filtro
            ORDER BY CdCli ASC",
            new { filtro = $"%{filtro}%" }).AsList();
    }

    public void Inserir(Cliente c)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            INSERT INTO CmCliente (
                CdCli, RazSocCli, LogradCli, NumLogradCli, xCpl,
                BairroCli, CidadeCli, UFCli, CepCli, CGCCli,
                InsEstCli, FoneCli, FaxCli, TelexCli, ConCli, DDDCli,
                CodIBGEMunicipio, CodBacen, SiglaCli, IndAtvCli,
                TipoDoc, IndIEDest, ISUF, IM,
                LimiteCreditoCli, TipoPrazoCli, PrazoCli,
                OutPrazo1Cli, OutPrazo2Cli, OutPrazo3Cli,
                IniSemPrazoCli, PgtoSemPrazoCli,
                TxObsNF1, TxObsNF2, TxObsNF3, TxObsNF4,
                NotFisCodIPI, BCIPI, IndPag, tPag, cEnq,
                TxCliEmailNFe, TxCliEmailNFeCC, TxNumPedCli,
                UserName, DataHora
            ) VALUES (
                @CdCli, @RazSocCli, @LogradCli, @NumLogradCli, @xCpl,
                @BairroCli, @CidadeCli, @UFCli, @CepCli, @CGCCli,
                @InsEstCli, @FoneCli, @FaxCli, @TelexCli, @ConCli, @DDDCli,
                @CodIBGEMunicipio, @CodBacen, @SiglaCli, @IndAtvCli,
                @TipoDoc, @IndIEDest, @ISUF, @IM,
                @LimiteCreditoCli, @TipoPrazoCli, @PrazoCli,
                @OutPrazo1Cli, @OutPrazo2Cli, @OutPrazo3Cli,
                @IniSemPrazoCli, @PgtoSemPrazoCli,
                @TxObsNF1, @TxObsNF2, @TxObsNF3, @TxObsNF4,
                @NotFisCodIPI, @BCIPI, @IndPag, @tPag, @cEnq,
                @TxCliEmailNFe, @TxCliEmailNFeCC, @TxNumPedCli,
                @UserName, @DataHora
            )", c);
    }

    public void Atualizar(Cliente c)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute(@"
            UPDATE CmCliente SET
                RazSocCli=@RazSocCli, LogradCli=@LogradCli, NumLogradCli=@NumLogradCli,
                xCpl=@xCpl, BairroCli=@BairroCli, CidadeCli=@CidadeCli, UFCli=@UFCli,
                CepCli=@CepCli, CGCCli=@CGCCli, InsEstCli=@InsEstCli,
                FoneCli=@FoneCli, FaxCli=@FaxCli, TelexCli=@TelexCli,
                ConCli=@ConCli, DDDCli=@DDDCli, CodIBGEMunicipio=@CodIBGEMunicipio,
                CodBacen=@CodBacen, SiglaCli=@SiglaCli, IndAtvCli=@IndAtvCli,
                TipoDoc=@TipoDoc, IndIEDest=@IndIEDest, ISUF=@ISUF, IM=@IM,
                LimiteCreditoCli=@LimiteCreditoCli, TipoPrazoCli=@TipoPrazoCli,
                PrazoCli=@PrazoCli, OutPrazo1Cli=@OutPrazo1Cli,
                OutPrazo2Cli=@OutPrazo2Cli, OutPrazo3Cli=@OutPrazo3Cli,
                IniSemPrazoCli=@IniSemPrazoCli, PgtoSemPrazoCli=@PgtoSemPrazoCli,
                TxObsNF1=@TxObsNF1, TxObsNF2=@TxObsNF2, TxObsNF3=@TxObsNF3,
                TxObsNF4=@TxObsNF4, NotFisCodIPI=@NotFisCodIPI, BCIPI=@BCIPI,
                IndPag=@IndPag, tPag=@tPag, cEnq=@cEnq,
                TxCliEmailNFe=@TxCliEmailNFe, TxCliEmailNFeCC=@TxCliEmailNFeCC,
                TxNumPedCli=@TxNumPedCli, UserName=@UserName, DataHora=@DataHora
            WHERE CdCli = @CdCli", c);
    }

    public void Excluir(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Execute("DELETE FROM CmCliente WHERE CdCli = @cdCli", new { cdCli });
    }

    public bool Existe(string cdCli)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM CmCliente WHERE CdCli = @cdCli", new { cdCli }) > 0;
    }

    public List<Cliente> ListarAPartir(string cdCli, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Cliente>(@"
            SELECT * FROM CmCliente WHERE CdCli >= @cdCli ORDER BY CdCli ASC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { cdCli, offset, limite }).AsList();
    }

    public List<Cliente> ListarAte(string cdCli, int offset, int limite = 1)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<Cliente>(@"
            SELECT * FROM CmCliente WHERE CdCli <= @cdCli ORDER BY CdCli DESC
            OFFSET @offset ROWS FETCH NEXT @limite ROWS ONLY",
            new { cdCli, offset, limite }).AsList();
    }
}

/// <summary>
/// Representa um registro completo da tabela CmCliente.
/// CdCli é varchar no banco.
/// </summary>
public class Cliente
{
    public string CdCli { get; set; } = "";
    public string? RazSocCli { get; set; }
    public string? LogradCli { get; set; }
    public string? NumLogradCli { get; set; }
    public string? xCpl { get; set; }
    public string? BairroCli { get; set; }
    public string? CidadeCli { get; set; }
    public string? UFCli { get; set; }
    public string? CepCli { get; set; }
    public string? CGCCli { get; set; }
    public string? InsEstCli { get; set; }
    public string? FoneCli { get; set; }
    public string? FaxCli { get; set; }
    public string? TelexCli { get; set; }
    public string? ConCli { get; set; }
    public string? DDDCli { get; set; }
    public string? CodIBGEMunicipio { get; set; }
    public string? CodBacen { get; set; }
    public string? SiglaCli { get; set; }
    public string? IndAtvCli { get; set; }
    public string? TipoDoc { get; set; }
    public string? IndIEDest { get; set; }
    public string? ISUF { get; set; }
    public string? IM { get; set; }
    public decimal? LimiteCreditoCli { get; set; }
    public string? TipoPrazoCli { get; set; }
    public string? PrazoCli { get; set; }
    public string? OutPrazo1Cli { get; set; }
    public string? OutPrazo2Cli { get; set; }
    public string? OutPrazo3Cli { get; set; }
    public string? IniSemPrazoCli { get; set; }
    public string? PgtoSemPrazoCli { get; set; }
    public string? TxObsNF1 { get; set; }
    public string? TxObsNF2 { get; set; }
    public string? TxObsNF3 { get; set; }
    public string? TxObsNF4 { get; set; }
    public string? NotFisCodIPI { get; set; }
    public string? BCIPI { get; set; }
    public string? IndPag { get; set; }
    public string? tPag { get; set; }
    public string? cEnq { get; set; }
    public string? TxCliEmailNFe { get; set; }
    public string? TxCliEmailNFeCC { get; set; }
    public string? TxNumPedCli { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}