using Dapper;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Repositories;

public class RecebimentoNotaRepository
{
    // ═══ CABEÇALHO NF ENTRADA — RcNF ═══

    public int ObterProximoNumeroNF()
    {
        using var conn = DatabaseHelper.OpenConnection();
        var num = conn.QueryFirstOrDefault<int>(
            "SELECT ISNULL(MAX(NF), 0) + 1 FROM RcNF");
        return num == 0 ? 1 : num;
    }

    public RcNotaFiscal? BuscarNF(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<RcNotaFiscal>(
            "SELECT * FROM RcNF WHERE NF = @nf", new { nf });
    }

    public List<RcNotaFiscal> ListarTodas()
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<RcNotaFiscal>(
            @"SELECT TOP 200 * FROM RcNF ORDER BY DtEmiNF DESC").AsList();
    }

    public List<RcNotaFiscal> ListarAPartir(int nf, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<RcNotaFiscal>(
            "SELECT * FROM RcNF WHERE NF >= @nf ORDER BY NF ASC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { nf, skip }).AsList();
    }

    public List<RcNotaFiscal> ListarAte(int nf, int skip = 0)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<RcNotaFiscal>(
            "SELECT * FROM RcNF WHERE NF <= @nf ORDER BY NF DESC OFFSET @skip ROWS FETCH NEXT 6 ROWS ONLY",
            new { nf, skip }).AsList();
    }

    // ═══ ITENS — RcItNF ═══

    public List<RcItemNota> ListarItens(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.Query<RcItemNota>(
            "SELECT * FROM RcItNF WHERE NF = @nf ORDER BY ItNF ASC", new { nf }).AsList();
    }

    // ═══ GRAVAÇÃO COM TRANSAÇÃO ═══

    public void GravarNFCompleta(RcNotaFiscal cab, List<RcItemNota> itens)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            // Upsert cabeçalho
            conn.Execute(@"
                IF EXISTS (SELECT 1 FROM RcNF WHERE NF = @NF)
                    UPDATE RcNF SET ChaveNFe = @ChaveNFe, DtEmiNF = @DtEmiNF, DtEntNF = @DtEntNF,
                        CNPJFor = @CNPJFor, RazSocFor = @RazSocFor, IeFor = @IeFor,
                        VProd = @VProd, VICMS = @VICMS, VIPI = @VIPI, VPIS = @VPIS,
                        VCOFINS = @VCOFINS, VNF = @VNF, UserName = @UserName, DataHora = GETDATE()
                    WHERE NF = @NF
                ELSE
                    INSERT INTO RcNF (NF, ChaveNFe, DtEmiNF, DtEntNF, CNPJFor, RazSocFor, IeFor,
                        VProd, VICMS, VIPI, VPIS, VCOFINS, VNF, UserName, DataHora)
                    VALUES (@NF, @ChaveNFe, @DtEmiNF, @DtEntNF, @CNPJFor, @RazSocFor, @IeFor,
                        @VProd, @VICMS, @VIPI, @VPIS, @VCOFINS, @VNF, @UserName, GETDATE())",
                cab, tx);

            // Remove itens antigos
            conn.Execute("DELETE FROM RcItNF WHERE NF = @NF", new { cab.NF }, tx);

            // Insere itens
            foreach (var item in itens)
            {
                item.NF = cab.NF;
                conn.Execute(@"
                    INSERT INTO RcItNF (NF, ItNF, CdProFor, XProd, NCM, CFOP, UCom, QCom, VUnCom, VProd,
                        AliICMS, VICMS, AliIPI, VIPI, AliPIS, VPIS, AliCOFINS, VCOFINS)
                    VALUES (@NF, @ItNF, @CdProFor, @XProd, @NCM, @CFOP, @UCom, @QCom, @VUnCom, @VProd,
                        @AliICMS, @VICMS, @AliIPI, @VIPI, @AliPIS, @VPIS, @AliCOFINS, @VCOFINS)",
                    item, tx);
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void ExcluirNF(int nf)
    {
        using var conn = DatabaseHelper.OpenConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            conn.Execute("DELETE FROM RcItNF WHERE NF = @nf", new { nf }, tx);
            conn.Execute("DELETE FROM RcNF WHERE NF = @nf", new { nf }, tx);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // ═══ FORNECEDOR — MtFornecedor ═══

    public string? BuscarRazaoFornecedor(string cnpj)
    {
        using var conn = DatabaseHelper.OpenConnection();
        return conn.QueryFirstOrDefault<string>(
            "SELECT RazSocFor FROM MtFornecedor WHERE CGCCPFFor = @cnpj",
            new { cnpj });
    }
}

// ═══ MODELOS ═══

public class RcNotaFiscal
{
    public int NF { get; set; }
    public string? ChaveNFe { get; set; }
    public DateTime? DtEmiNF { get; set; }
    public DateTime? DtEntNF { get; set; }
    public string? CNPJFor { get; set; }
    public string? RazSocFor { get; set; }
    public string? IeFor { get; set; }
    public decimal? VProd { get; set; }
    public decimal? VICMS { get; set; }
    public decimal? VIPI { get; set; }
    public decimal? VPIS { get; set; }
    public decimal? VCOFINS { get; set; }
    public decimal? VNF { get; set; }
    public string? UserName { get; set; }
    public DateTime? DataHora { get; set; }
}

public class RcItemNota
{
    public int NF { get; set; }
    public int ItNF { get; set; }
    public string? CdProFor { get; set; }
    public string? XProd { get; set; }
    public string? NCM { get; set; }
    public string? CFOP { get; set; }
    public string? UCom { get; set; }
    public decimal? QCom { get; set; }
    public decimal? VUnCom { get; set; }
    public decimal? VProd { get; set; }
    public decimal? AliICMS { get; set; }
    public decimal? VICMS { get; set; }
    public decimal? AliIPI { get; set; }
    public decimal? VIPI { get; set; }
    public decimal? AliPIS { get; set; }
    public decimal? VPIS { get; set; }
    public decimal? AliCOFINS { get; set; }
    public decimal? VCOFINS { get; set; }
}