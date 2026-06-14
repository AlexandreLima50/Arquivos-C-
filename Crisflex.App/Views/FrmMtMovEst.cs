using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmMtMovEst : Form
{
    private readonly MtMovEstRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;
    private string _indEntSai = "";

    public FrmMtMovEst()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        ConfigurarColunasGrid();
        VincularEventos();
        Load += async (_, _) =>
        {
            await CarregarTiposMovimento();
            await CarregarMateriasPrimas();
            cbCdMatPri.Focus();
        };
    }

    #region Configuração

    private void ConfigurarColunasGrid()
    {
        grdMovEst.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "NumLanEst", HeaderText = "Lanc.", Width = 70, DataPropertyName = "NumLanEst" },
            new DataGridViewTextBoxColumn { Name = "DtMov", HeaderText = "Dt.Mov", Width = 130, DataPropertyName = "DtMov", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
            new DataGridViewTextBoxColumn { Name = "CdTpMov", HeaderText = "Tp", Width = 45, DataPropertyName = "CdTpMov" },
            new DataGridViewTextBoxColumn { Name = "QtdMov", HeaderText = "Qtde", Width = 90, DataPropertyName = "QtdMov", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "NumRAS", HeaderText = "Rastr.", Width = 100, DataPropertyName = "NumRAS" },
            new DataGridViewTextBoxColumn { Name = "ObsMov", HeaderText = "Observação", Width = 280, DataPropertyName = "ObsMov" },
            new DataGridViewTextBoxColumn { Name = "UserName", HeaderText = "Usuário", Width = 100, DataPropertyName = "UserName" }
        );
    }

    private void VincularEventos()
    {
        btnNovoLanc.Click += (_, _) => NovoLancamento();
        btnGravar.Click += (_, _) => Gravar();
        btnLimpar.Click += (_, _) => LimparTela();
        btnExcluir.Click += (_, _) => Excluir();
        btnSair.Click += (_, _) => Close();
        btnAv1.Click += (_, _) => Navegar(-5);
        btnAv2.Click += (_, _) => Navegar(-1);
        btnAv3.Click += (_, _) => Navegar(1);
        btnAv4.Click += (_, _) => Navegar(5);

        cbCdMatPri.SelectedIndexChanged += (_, _) => BuscarMateriaPrima();
        cbCdTpMov.SelectedIndexChanged += (_, _) => BuscarTipoMovimento();
        txtQtdMov.LostFocus += (_, _) => AtualizarSaldoDisplay();

        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
    }

    #endregion

    #region Carregamento

    private async Task CarregarTiposMovimento()
    {
        try
        {
            var tipos = await Task.Run(() => _repo.ListarTiposMovimento());
            cbCdTpMov.Items.Clear();
            foreach (var t in tipos)
                cbCdTpMov.Items.Add($"{t.CdTpMov} - {t.DscTpMov}");
        }
        catch { }
    }

    private async Task CarregarMateriasPrimas()
    {
        try
        {
            var mps = await Task.Run(() => _repo.ListarMateriasPrimas());
            cbCdMatPri.Items.Clear();
            foreach (var m in mps)
                cbCdMatPri.Items.Add($"{m.CdMatPri} - {m.DscMatPri}");
        }
        catch { }
    }

    #endregion

    #region Busca

    private void BuscarMateriaPrima()
    {
        var txt = cbCdMatPri.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(txt)) { txtDscMatPri.Text = ""; txtSldEst.Text = ""; return; }
        try
        {
            var cd = txt.Split('-')[0].Trim();
            var mp = _repo.BuscarMateriaPrima(cd);
            if (mp is null) { stbLabel.Text = "Matéria Prima não encontrada"; return; }
            txtDscMatPri.Text = mp.DscMatPri ?? "";
            txtSldEst.Text = mp.SldEst?.ToString("N4") ?? "0";
            CarregarGridMovimentacoes();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarTipoMovimento()
    {
        var txt = cbCdTpMov.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(txt)) { txtDscTpMov.Text = ""; _indEntSai = ""; return; }
        try
        {
            var cd = txt.Split('-')[0].Trim();
            if (!byte.TryParse(cd, out var cdTpMov)) return;
            var tp = _repo.BuscarTipoMovimento(cdTpMov);
            if (tp is null) { txtDscTpMov.Text = ""; _indEntSai = ""; return; }
            if (tp.IndAtvTpMov == "N")
            {
                MessageBox.Show("Movimento não foi autorizado", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbCdTpMov.SelectedIndex = -1;
                return;
            }
            txtDscTpMov.Text = tp.DscTpMov ?? "";
            _indEntSai = tp.IndEntSaiTpMov ?? "";
            txtQtdMov.Text = "";
            txtNumRAS.Text = "";
            txtObsMov.Text = "";
        }
        catch { }
    }

    private void AtualizarSaldoDisplay()
    {
        if (!decimal.TryParse(txtQtdMov.Text, out var qtd)) return;
        if (!decimal.TryParse(txtSldEst.Text, out var saldo)) saldo = 0;

        if (_indEntSai == "E")
            txtSldEst.Text = (saldo + qtd).ToString("N4");
        else if (_indEntSai == "S")
            txtSldEst.Text = (saldo - qtd).ToString("N4");
    }

    private void CarregarGridMovimentacoes()
    {
        var cd = cbCdMatPri.SelectedItem?.ToString()?.Split('-')[0].Trim();
        if (string.IsNullOrWhiteSpace(cd)) return;
        try
        {
            var lista = _repo.ListarPorMateriaPrima(cd);
            grdMovEst.DataSource = null;
            grdMovEst.DataSource = lista;
            stbLabel.Text = $"{lista.Count} movimentação(ões).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    #endregion

    #region CRUD

    private void NovoLancamento()
    {
        try
        {
            var prox = _repo.ObterProximoLancamento();
            txtNumLanEst.Text = prox.ToString();
            txtDtMov.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            txtQtdMov.Text = "";
            txtNumRAS.Text = "";
            txtObsMov.Text = "";
            if (cbCdTpMov.Items.Count > 0) cbCdTpMov.SelectedIndex = -1;
            txtDscTpMov.Text = "";
            stbLabel.Text = $"Novo lançamento: {prox}";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void Gravar()
    {
        if (string.IsNullOrWhiteSpace(txtNumLanEst.Text)) { stbLabel.Text = "Necessário o nº do lançamento"; return; }
        var cdTxt = cbCdTpMov.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(cdTxt)) { stbLabel.Text = "Necessário o tipo de movimento"; return; }
        if (string.IsNullOrWhiteSpace(txtQtdMov.Text)) { stbLabel.Text = "Necessário a quantidade"; return; }

        if (DataHelpers.TryParseDecimal(txtSldEst.Text, out var saldo) && saldo < 0)
        {
            if (MessageBox.Show("Saldo Negativo, confirma a inclusão?", "Crisflex",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
        }

        var cdMat = cbCdMatPri.SelectedItem?.ToString()?.Split('-')[0].Trim();
        if (string.IsNullOrWhiteSpace(cdMat)) return;

        try
        {
            var mov = new MovEstoque
            {
                NumLanEst = int.TryParse(txtNumLanEst.Text, out var numLanEst) ? numLanEst : 0,
                DtMov = DateTime.TryParse(txtDtMov.Text, out var dt) ? dt : DateTime.Now,
                CdMatPri = cdMat,
                CdTpMov = byte.TryParse(cdTxt.Split('-')[0].Trim(), out var cdTpMov) ? cdTpMov : (byte)0,
                QtdMov = DataHelpers.ToDecimalOrZero(txtQtdMov.Text),
                NumRAS = txtNumRAS.Text,
                ObsMov = txtObsMov.Text,
                UserName = SessionManager.Ini.Usuario
            };

            // Grava movimentação
            _repo.Gravar(mov);

            // Atualiza número do lançamento nos parâmetros
            _repo.AtualizarNumeroLancamento(mov.NumLanEst);

            // Atualiza saldo
            _repo.AtualizarSaldo(cdMat, DataHelpers.ToDecimalOrZero(txtSldEst.Text));

            stbLabel.Text = $"Lançamento {mov.NumLanEst} gravado com sucesso.";
            BuscarMateriaPrima();
            NovoLancamento();
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private void Excluir()
    {
        if (!int.TryParse(txtNumLanEst.Text, out var numLan)) return;
        if (MessageBox.Show("Deseja apagar este registro?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _repo.Excluir(numLan);
            stbLabel.Text = "Registro excluído.";
            LimparTela();
            BuscarMateriaPrima();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void LimparTela()
    {
        cbCdMatPri.SelectedIndex = -1;
        txtDscMatPri.Text = ""; txtSldEst.Text = "";
        txtNumLanEst.Text = ""; txtDtMov.Text = "";
        cbCdTpMov.SelectedIndex = -1; txtDscTpMov.Text = "";
        txtQtdMov.Text = ""; txtNumRAS.Text = ""; txtObsMov.Text = "";
        grdMovEst.DataSource = null;
        cbCdMatPri.Focus();
    }

    private void Navegar(int passos)
    {
        int num = int.TryParse(txtNumLanEst.Text, out var n) ? n : 0;
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(num == 0 ? 1 : num, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(num == 0 ? 999999 : num, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0)
            {
                var mov = lista[0];
                txtNumLanEst.Text = mov.NumLanEst.ToString();
                txtDtMov.Text = mov.DtMov?.ToString("dd/MM/yyyy HH:mm") ?? "";
                cbCdMatPri.Text = $"{mov.CdMatPri} - {mov.DscMatPri}";
                cbCdTpMov.Text = $"{mov.CdTpMov}";
                txtQtdMov.Text = mov.QtdMov?.ToString("N4") ?? "";
                txtNumRAS.Text = mov.NumRAS ?? "";
                txtObsMov.Text = mov.ObsMov ?? "";
                BuscarMateriaPrima();
                BuscarTipoMovimento();
            }
            else stbLabel.Text = "Fim da seleção.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    #endregion

    #region Tema

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}
