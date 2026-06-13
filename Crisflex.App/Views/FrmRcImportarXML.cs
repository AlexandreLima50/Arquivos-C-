using System.Xml.Linq;
using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmRcImportarXML : Form
{
    private readonly RecebimentoNotaRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;
    private List<RcItemNota> _itens = new();

    public FrmRcImportarXML()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        ConfigurarColunasGrid();
        VincularEventos();
    }

    #region Configuração

    private void ConfigurarColunasGrid()
    {
        grdItens.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "ItNF", HeaderText = "#", Width = 35, DataPropertyName = "ItNF" },
            new DataGridViewTextBoxColumn { Name = "CdProFor", HeaderText = "Cód.Fornec.", Width = 90, DataPropertyName = "CdProFor" },
            new DataGridViewTextBoxColumn { Name = "XProd", HeaderText = "Descrição", Width = 300, DataPropertyName = "XProd" },
            new DataGridViewTextBoxColumn { Name = "NCM", HeaderText = "NCM", Width = 80, DataPropertyName = "NCM" },
            new DataGridViewTextBoxColumn { Name = "QCom", HeaderText = "Qtde", Width = 80, DataPropertyName = "QCom", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "VUnCom", HeaderText = "V.Unit.", Width = 90, DataPropertyName = "VUnCom", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "VProd", HeaderText = "V.Total", Width = 100, DataPropertyName = "VProd", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "AliICMS", HeaderText = "Aliq.ICMS", Width = 70, DataPropertyName = "AliICMS", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "VICMS", HeaderText = "V.ICMS", Width = 80, DataPropertyName = "VICMS", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "AliIPI", HeaderText = "Aliq.IPI", Width = 65, DataPropertyName = "AliIPI", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "VIPI", HeaderText = "V.IPI", Width = 80, DataPropertyName = "VIPI", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } }
        );
    }

    private void VincularEventos()
    {
        btnImportarXML.Click += (_, _) => ImportarXML();
        btnGravar.Click += (_, _) => GravarNF();
        btnLimpar.Click += (_, _) => LimparTela();
        btnExcluir.Click += (_, _) => Excluir();
        btnSair.Click += (_, _) => Close();
        btnAv1.Click += (_, _) => Navegar(-5);
        btnAv2.Click += (_, _) => Navegar(-1);
        btnAv3.Click += (_, _) => Navegar(1);
        btnAv4.Click += (_, _) => Navegar(5);
        btnProcuraArquivo.Click += (_, _) => SelecionarArquivo();
        txtNF.LostFocus += (_, _) => BuscarNF();
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
    }

    #endregion

    #region Importar XML

    private void SelecionarArquivo()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Escolha o arquivo XML",
            Filter = "Arquivo XML (*.xml)|*.xml|Todos os arquivos (*.*)|*.*",
            FilterIndex = 1
        };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            txtCaminho.Text = dlg.FileName;
            ProcessarXML(dlg.FileName);
        }
    }

    private void ImportarXML()
    {
        if (string.IsNullOrWhiteSpace(txtCaminho.Text))
        {
            SelecionarArquivo();
            return;
        }
        if (!File.Exists(txtCaminho.Text))
        {
            stbLabel.Text = "Arquivo não encontrado!";
            return;
        }
        ProcessarXML(txtCaminho.Text);
    }

    private void ProcessarXML(string caminho)
    {
        try
        {
            var doc = XDocument.Load(caminho);

            // Namespace da NF-e
            var ns = doc.Root?.Name.Namespace ?? XNamespace.Get("http://www.portalfiscal.inf.br/nfe");

            // ═══ DADOS DA NOTA (ide) ═══
            var ide = doc.Descendants(ns + "ide").FirstOrDefault();
            if (ide != null)
            {
                txtNF.Text = ide.Element(ns + "nNF")?.Value ?? "";
                txtDtEmiNF.Text = FormatarDataXML(ide.Element(ns + "dEmi")?.Value);
                txtDtEntNF.Text = FormatarDataXML(ide.Element(ns + "dSaiEnt")?.Value) ?? DateTime.Now.ToString("dd/MM/yyyy");
            }

            // ═══ EMITENTE (emit) ═══
            var emit = doc.Descendants(ns + "emit").FirstOrDefault();
            if (emit != null)
            {
                txtCNPJFor.Text = emit.Element(ns + "CNPJ")?.Value ?? "";
                txtRazSocFor.Text = emit.Element(ns + "xNome")?.Value ?? "";
                txtIeFor.Text = emit.Element(ns + "IE")?.Value ?? "";
            }

            // ═══ ITENS (det) ═══
            _itens.Clear();
            var dets = doc.Descendants(ns + "det");
            int seq = 0;
            foreach (var det in dets)
            {
                seq++;
                var prod = det.Element(ns + "prod");
                if (prod == null) continue;

                var item = new RcItemNota
                {
                    ItNF = seq,
                    CdProFor = prod.Element(ns + "cProd")?.Value?.Trim(),
                    XProd = prod.Element(ns + "xProd")?.Value?.Trim(),
                    NCM = prod.Element(ns + "NCM")?.Value?.Trim(),
                    CFOP = prod.Element(ns + "CFOP")?.Value?.Trim(),
                    UCom = prod.Element(ns + "uCom")?.Value?.Trim(),
                    QCom = ParseDecimal(prod.Element(ns + "qCom")?.Value),
                    VUnCom = ParseDecimal(prod.Element(ns + "vUnCom")?.Value),
                    VProd = ParseDecimal(prod.Element(ns + "vProd")?.Value)
                };

                // Busca ICMS
                var icms00 = det.Descendants(ns + "ICMS00").FirstOrDefault();
                if (icms00 != null)
                {
                    item.AliICMS = ParseDecimal(icms00.Element(ns + "pICMS")?.Value);
                    item.VICMS = ParseDecimal(icms00.Element(ns + "vICMS")?.Value);
                }

                // Busca IPI
                var ipiTrib = det.Descendants(ns + "IPITrib").FirstOrDefault();
                if (ipiTrib != null)
                {
                    item.AliIPI = ParseDecimal(ipiTrib.Element(ns + "pIPI")?.Value);
                    item.VIPI = ParseDecimal(ipiTrib.Element(ns + "vIPI")?.Value);
                }

                // Busca PIS
                var pisAliq = det.Descendants(ns + "PISAliq").FirstOrDefault();
                if (pisAliq != null)
                {
                    item.AliPIS = ParseDecimal(pisAliq.Element(ns + "pPIS")?.Value);
                    item.VPIS = ParseDecimal(pisAliq.Element(ns + "vPIS")?.Value);
                }

                // Busca COFINS
                var cofinsAliq = det.Descendants(ns + "COFINSAliq").FirstOrDefault();
                if (cofinsAliq != null)
                {
                    item.AliCOFINS = ParseDecimal(cofinsAliq.Element(ns + "pCOFINS")?.Value);
                    item.VCOFINS = ParseDecimal(cofinsAliq.Element(ns + "vCOFINS")?.Value);
                }

                _itens.Add(item);
            }

            // ═══ TOTAIS (total / ICMSTot) ═══
            var total = doc.Descendants(ns + "ICMSTot").FirstOrDefault();
            if (total != null)
            {
                txtVProd.Text = FormatarDecimal(total.Element(ns + "vProd")?.Value);
                txtVICMS.Text = FormatarDecimal(total.Element(ns + "vICMS")?.Value);
                txtVIPI.Text = FormatarDecimal(total.Element(ns + "vIPI")?.Value);
                txtVNF.Text = FormatarDecimal(total.Element(ns + "vNF")?.Value);
            }

            // ═══ CHAVE (infProt) ═══
            var infProt = doc.Descendants(ns + "infProt").FirstOrDefault();
            if (infProt != null)
            {
                txtChaveNFe.Text = infProt.Element(ns + "chNFe")?.Value ?? "";
            }

            AtualizarGrid();
            stbLabel.Text = $"XML importado: {_itens.Count} item(ns). NF: {txtNF.Text}";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao processar XML: " + ex.Message;
        }
    }

    #endregion

    #region CRUD

    private void BuscarNF()
    {
        if (!int.TryParse(txtNF.Text, out var nf)) return;
        try
        {
            var cab = _repo.BuscarNF(nf);
            if (cab == null) { stbLabel.Text = "NF não encontrada."; return; }
            Preencher(cab);
            var itens = _repo.ListarItens(nf);
            _itens = itens;
            AtualizarGrid();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void Preencher(RcNotaFiscal cab)
    {
        txtNF.Text = cab.NF.ToString();
        txtChaveNFe.Text = cab.ChaveNFe ?? "";
        txtDtEmiNF.Text = cab.DtEmiNF?.ToString("dd/MM/yyyy") ?? "";
        txtDtEntNF.Text = cab.DtEntNF?.ToString("dd/MM/yyyy") ?? "";
        txtCNPJFor.Text = cab.CNPJFor ?? "";
        txtRazSocFor.Text = cab.RazSocFor ?? "";
        txtIeFor.Text = cab.IeFor ?? "";
        txtVProd.Text = cab.VProd?.ToString("N2") ?? "";
        txtVICMS.Text = cab.VICMS?.ToString("N2") ?? "";
        txtVIPI.Text = cab.VIPI?.ToString("N2") ?? "";
        txtVNF.Text = cab.VNF?.ToString("N2") ?? "";
    }

    private void GravarNF()
    {
        if (!int.TryParse(txtNF.Text, out var nf)) { stbLabel.Text = "Informe o número da NF"; return; }
        if (_itens.Count == 0) { stbLabel.Text = "Nenhum item para gravar"; return; }

        try
        {
            var cab = new RcNotaFiscal
            {
                NF = nf,
                ChaveNFe = txtChaveNFe.Text,
                DtEmiNF = DateTime.TryParse(txtDtEmiNF.Text, out var dtEmi) ? dtEmi : null,
                DtEntNF = DateTime.TryParse(txtDtEntNF.Text, out var dtEnt) ? dtEnt : DateTime.Now,
                CNPJFor = txtCNPJFor.Text,
                RazSocFor = txtRazSocFor.Text,
                IeFor = txtIeFor.Text,
                VProd = ParseDecimal(txtVProd.Text),
                VICMS = ParseDecimal(txtVICMS.Text),
                VIPI = ParseDecimal(txtVIPI.Text),
                VPIS = 0,
                VCOFINS = 0,
                VNF = ParseDecimal(txtVNF.Text),
                UserName = SessionManager.Ini.Usuario
            };

            _repo.GravarNFCompleta(cab, _itens);
            stbLabel.Text = $"NF {nf} gravada com sucesso! {_itens.Count} item(ns).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private void Excluir()
    {
        if (!int.TryParse(txtNF.Text, out var nf)) return;
        if (MessageBox.Show("Deseja excluir esta NF e seus itens?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _repo.ExcluirNF(nf);
            stbLabel.Text = "NF excluída.";
            LimparTela();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void LimparTela()
    {
        txtCaminho.Text = ""; txtNF.Text = ""; txtChaveNFe.Text = "";
        txtDtEmiNF.Text = ""; txtDtEntNF.Text = "";
        txtCNPJFor.Text = ""; txtRazSocFor.Text = ""; txtIeFor.Text = "";
        txtVProd.Text = ""; txtVICMS.Text = ""; txtVIPI.Text = ""; txtVNF.Text = "";
        _itens.Clear();
        AtualizarGrid();
        txtCaminho.Focus();
    }

    private void Navegar(int passos)
    {
        int nf = int.TryParse(txtNF.Text, out var n) ? n : 0;
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(nf == 0 ? 1 : nf, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(nf == 0 ? 999999 : nf, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0)
            {
                Preencher(lista[0]);
                _itens = _repo.ListarItens(lista[0].NF);
                AtualizarGrid();
            }
            else stbLabel.Text = "Fim da seleção.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    private void AtualizarGrid()
    {
        grdItens.DataSource = null;
        grdItens.DataSource = _itens;
    }

    #endregion

    #region Utilidades

    private static string? FormatarDataXML(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        // Formato XML: yyyy-MM-dd
        if (DateTime.TryParse(valor, out var dt))
            return dt.ToString("dd/MM/yyyy");
        return valor;
    }

    private static string FormatarDecimal(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return "";
        if (decimal.TryParse(valor, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var dec))
            return dec.ToString("N2");
        return valor;
    }

    private static decimal? ParseDecimal(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        if (decimal.TryParse(valor, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var dec))
            return dec;
        return null;
    }

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}
