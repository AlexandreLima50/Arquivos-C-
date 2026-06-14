using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmEpPlaCom : Form
{
    private readonly PlanoCompostoRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;

    // Listas de dados
    private List<FormulaItem> _itensFormula = new();
    private List<PlaOpeItem> _itensOpe = new();
    private List<PlaCtlItem> _itensCtl = new();
    private List<PlaRevItem> _itensRev = new();

    // Controles mapeados atuais
    private string _cdCpAtual = "";
    private byte _cdPlaProAtual = 1;

    public FrmEpPlaCom()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        SubstituirAbasNativas(tabMain);
        ConfigurarColunasGrids();
        VincularEventos();
        Load += async (_, _) =>
        {
            await CarregarPlanos();
            await CarregarCompostos();
            await CarregarMateriasPrimas();
            cbCdPlaPro.Focus();
        };
    }

    // OnHandleCreated removido — maximização migrada para Shown

    #region Configuração de Grids

    private void ConfigurarColunasGrids()
    {
        // Grid Fórmula
        grdFormula.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "NControle", HeaderText = "No.", Width = 50, DataPropertyName = "NControle" },
            new DataGridViewTextBoxColumn { Name = "CdMatPri", HeaderText = "MP/SA", Width = 100, DataPropertyName = "CdMatPri" },
            new DataGridViewTextBoxColumn { Name = "DscMatPri", HeaderText = "Descrição", Width = 400, DataPropertyName = "DscMatPri" },
            new DataGridViewTextBoxColumn { Name = "PesoFormula", HeaderText = "Peso", Width = 100, DataPropertyName = "PesoFormula", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "TolFormula", HeaderText = "Tolerância", Width = 100, DataPropertyName = "TolFormula" }
        );

        // Grid Operação
        grdOperacao.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdOpe", HeaderText = "Oper", Width = 60, DataPropertyName = "CdOpe" },
            new DataGridViewTextBoxColumn { Name = "DscOpe", HeaderText = "Descrição", Width = 700, DataPropertyName = "DscOpe" },
            new DataGridViewTextBoxColumn { Name = "TempoOpe", HeaderText = "Tempo", Width = 100, DataPropertyName = "TempoOpe", DefaultCellStyle = new DataGridViewCellStyle { Format = "N3" } }
        );

        // Grid Controle
        grdControle.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdIns", HeaderText = "No.", Width = 50, DataPropertyName = "CdIns" },
            new DataGridViewTextBoxColumn { Name = "CdOpe", HeaderText = "Op.", Width = 50, DataPropertyName = "CdOpe" },
            new DataGridViewTextBoxColumn { Name = "Caracteristica", HeaderText = "Característica", Width = 250, DataPropertyName = "Caracteristica" },
            new DataGridViewTextBoxColumn { Name = "Especificacao", HeaderText = "Especificação", Width = 250, DataPropertyName = "Especificacao" },
            new DataGridViewTextBoxColumn { Name = "Frequencia", HeaderText = "Frequência", Width = 150, DataPropertyName = "Frequencia" },
            new DataGridViewTextBoxColumn { Name = "Instrumento", HeaderText = "Instrumento", Width = 150, DataPropertyName = "Instrumento" }
        );

        // Grid Revisão
        grdRevisao.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdRev", HeaderText = "Rev.", Width = 50, DataPropertyName = "CdRev" },
            new DataGridViewTextBoxColumn { Name = "DtRev", HeaderText = "Data", Width = 100, DataPropertyName = "DtRev", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yy" } },
            new DataGridViewTextBoxColumn { Name = "DscRev", HeaderText = "Descrição", Width = 500, DataPropertyName = "DscRev" },
            new DataGridViewTextBoxColumn { Name = "ResRev", HeaderText = "Responsável", Width = 120, DataPropertyName = "ResRev" }
        );
    }

    #endregion

    #region Eventos

    private void VincularEventos()
    {
        // Toolbar principal
        btnGravar.Click += (_, _) => GravarComposto();
        btnLimpar.Click += (_, _) => LimparTela();
        btnExcluir.Click += (_, _) => ExcluirComposto();
        btnSair.Click += (_, _) => Close();
        btnAv1.Click += (_, _) => Navegar(-5);
        btnAv2.Click += (_, _) => Navegar(-1);
        btnAv3.Click += (_, _) => Navegar(1);
        btnAv4.Click += (_, _) => Navegar(5);
        btnRefresh.Click += (_, _) => AtualizarTudo();

        // Plano e Composto
        cbCdPlaPro.SelectedIndexChanged += (_, _) => OnPlanoChanged();
        cbCdCp.LostFocus += (_, _) => BuscarComposto();
        cbCdCp.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarComposto(); };

        // Tab Fórmula
        btnGravarFormula.Click += (_, _) => GravarItemFormula();
        btnLimparFormula.Click += (_, _) => LimparCamposFormula();
        btnExcluirFormula.Click += (_, _) => ExcluirItemFormula();
        btnAv1F.Click += (_, _) => NavegarFormula(-5);
        btnAv2F.Click += (_, _) => NavegarFormula(-1);
        btnAv3F.Click += (_, _) => NavegarFormula(1);
        btnAv4F.Click += (_, _) => NavegarFormula(5);
        cbCdMatPri.LostFocus += (_, _) => BuscarMateriaPrima();
        grdFormula.CellDoubleClick += (_, e) => CarregarFormulaDoGrid(e.RowIndex);

        // Tab Operação
        btnGravarOpe.Click += (_, _) => GravarOperacao();
        btnLimparOpe.Click += (_, _) => LimparCamposOperacao();
        btnExcluirOpe.Click += (_, _) => ExcluirOperacao();
        btnAv1O.Click += (_, _) => NavegarOperacao(-5);
        btnAv2O.Click += (_, _) => NavegarOperacao(-1);
        btnAv3O.Click += (_, _) => NavegarOperacao(1);
        btnAv4O.Click += (_, _) => NavegarOperacao(5);
        txtCdOpe.LostFocus += (_, _) => BuscarOperacao();
        grdOperacao.CellDoubleClick += (_, e) => CarregarOperacaoDoGrid(e.RowIndex);

        // Tab Controle
        btnGravarCtl.Click += (_, _) => GravarControle();
        btnLimparCtl.Click += (_, _) => LimparCamposControle();
        btnExcluirCtl.Click += (_, _) => ExcluirControle();
        btnAv1C.Click += (_, _) => NavegarControle(-5);
        btnAv2C.Click += (_, _) => NavegarControle(-1);
        btnAv3C.Click += (_, _) => NavegarControle(1);
        btnAv4C.Click += (_, _) => NavegarControle(5);
        txtCdIns.LostFocus += (_, _) => BuscarControle();
        grdControle.CellDoubleClick += (_, e) => CarregarControleDoGrid(e.RowIndex);

        // Tab Revisão
        btnGravarRev.Click += (_, _) => GravarRevisao();
        btnLimparRev.Click += (_, _) => LimparCamposRevisao();
        btnExcluirRev.Click += (_, _) => ExcluirRevisao();
        btnAv1R.Click += (_, _) => NavegarRevisao(-5);
        btnAv2R.Click += (_, _) => NavegarRevisao(-1);
        btnAv3R.Click += (_, _) => NavegarRevisao(1);
        btnAv4R.Click += (_, _) => NavegarRevisao(5);
        txtCdRev.LostFocus += (_, _) => BuscarRevisao();
        grdRevisao.CellDoubleClick += (_, e) => CarregarRevisaoDoGrid(e.RowIndex);

        // ENTER p/ TAB
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
    }

    #endregion

    #region Carregamento de Dados

    private async Task CarregarPlanos()
    {
        try
        {
            var planos = await Task.Run(() => _repo.ListarPlanos());
            cbCdPlaPro.Items.Clear();
            foreach (var p in planos)
                cbCdPlaPro.Items.Add(p.CdPlaPro.ToString());
            if (cbCdPlaPro.Items.Count > 0) cbCdPlaPro.SelectedIndex = 0;
        }
        catch { stbLabel.Text = "Erro ao carregar planos"; }
    }

    private async Task CarregarCompostos()
    {
        try
        {
            var comps = await Task.Run(() => _repo.ListarCompostos());
            cbCdCp.Items.Clear();
            foreach (var c in comps)
                cbCdCp.Items.Add(c.CdCp);
        }
        catch { }
    }

    private async Task CarregarMateriasPrimas()
    {
        try
        {
            var mats = await Task.Run(() => _repo.ListarMateriasPrimas());
            cbCdMatPri.Items.Clear();
            foreach (var m in mats)
                cbCdMatPri.Items.Add($"{m.CdMatPri} - {m.DscMatPri}");
        }
        catch { }
    }

    private void AtualizarTudo()
    {
        _ = CarregarPlanos();
        _ = CarregarCompostos();
        _ = CarregarMateriasPrimas();
        stbLabel.Text = "Dados atualizados.";
    }

    #endregion

    #region Busca Plano / Composto

    private void OnPlanoChanged()
    {
        if (cbCdPlaPro.SelectedItem is string s && byte.TryParse(s, out var cd))
        {
            _cdPlaProAtual = cd;
            try
            {
                var plano = _repo.BuscarPlano(cd);
                txtDscPlaPro.Text = plano?.DscPlaPro ?? "";
            }
            catch { txtDscPlaPro.Text = ""; }
        }
    }

    private void BuscarComposto()
    {
        var cd = cbCdCp.Text.Trim();
        if (string.IsNullOrWhiteSpace(cd)) return;
        _cdCpAtual = cd;
        try
        {
            var c = _repo.BuscarComposto(cd, _cdPlaProAtual);
            if (c is null) { stbLabel.Text = "Composto não cadastrado"; txtDscCp.Text = ""; txtPesoCp.Text = ""; return; }
            txtDscCp.Text = c.DscCp ?? "";
            txtPesoCp.Text = c.PesoCp?.ToString("N4") ?? "";
            CarregarTodasAsGrades();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarTodasAsGrades()
    {
        CarregarGradeFormula();
        CarregarGradeOperacao();
        CarregarGradeControle();
        CarregarGradeRevisao();
    }

    #endregion

    #region CRUD Composto (Mestre)

    private void GravarComposto()
    {
        if (string.IsNullOrWhiteSpace(cbCdCp.Text)) { stbLabel.Text = "Informe o Composto"; return; }
        try
        {
            var c = new Composto
            {
                CdCp = cbCdCp.Text.Trim(),
                CdPlaPro = _cdPlaProAtual,
                DscCp = txtDscCp.Text,
                PesoCp = DataHelpers.ToNullableDouble(txtPesoCp.Text),
                UserName = SessionManager.Ini.Usuario
            };
            _repo.GravarComposto(c);
            stbLabel.Text = "Composto gravado com sucesso.";
            _ = CarregarCompostos();
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private void ExcluirComposto()
    {
        if (string.IsNullOrWhiteSpace(cbCdCp.Text)) return;
        if (MessageBox.Show("Deseja excluir todo o composto e seus dados?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _repo.ExcluirComposto(cbCdCp.Text.Trim(), _cdPlaProAtual);
            stbLabel.Text = "Composto excluído.";
            LimparTela();
            _ = CarregarCompostos();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void LimparTela()
    {
        cbCdCp.Text = ""; txtDscCp.Text = ""; txtPesoCp.Text = "";
        txtDscPlaPro.Text = "";
        LimparCamposFormula();
        LimparCamposOperacao();
        LimparCamposControle();
        LimparCamposRevisao();
        _itensFormula.Clear(); _itensOpe.Clear(); _itensCtl.Clear(); _itensRev.Clear();
        AtualizarGrids();
        cbCdCp.Focus();
    }

    private void Navegar(int passos)
    {
        var cd = cbCdCp.Text;
        if (string.IsNullOrWhiteSpace(cd)) cd = passos > 0 ? "" : "ZZZZZ";
        try
        {
            var lista = passos > 0
                ? _repo.ListarCompostosAPartir(cd, passos > 1 ? passos - 1 : 0)
                : _repo.ListarCompostosAte(cd == "" ? "ZZZZZ" : cd, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0) { cbCdCp.Text = lista[0].CdCp; BuscarComposto(); }
            else stbLabel.Text = "Fim da seleção.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    #endregion

    #region TAB FÓRMULA

    private void CarregarGradeFormula()
    {
        try
        {
            _itensFormula = _repo.ListarItensFormula(_cdCpAtual, _cdPlaProAtual);
            AtualizarGridFormula();
            AtualizarPesoAcumulado();
            stbLabel.Text = $"Fórmula: {_itensFormula.Count} item(ns).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarMateriaPrima()
    {
        var txt = cbCdMatPri.Text;
        if (string.IsNullOrWhiteSpace(txt)) { txtDscMatPri.Text = ""; return; }
        try
        {
            var cd = txt.Split('-')[0].Trim();
            var mp = _repo.BuscarMateriaPrima(cd);
            txtDscMatPri.Text = mp?.DscMatPri ?? "";
        }
        catch { txtDscMatPri.Text = ""; }
    }

    private void GravarItemFormula()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) { stbLabel.Text = "Selecione o Composto"; return; }
        var txt = cbCdMatPri.Text;
        if (string.IsNullOrWhiteSpace(txt)) { stbLabel.Text = "Selecione a Matéria Prima"; return; }
        if (!double.TryParse(txtPesoFormula.Text, out var peso)) { stbLabel.Text = "Informe o Peso"; return; }
        byte.TryParse(txtNControle.Text, out var nControle);

        var cdMat = txt.Split('-')[0].Trim();
        try
        {
            var item = new FormulaItem
            {
                CdCp = _cdCpAtual,
                CdPlaPro = _cdPlaProAtual,
                NControle = nControle,
                CdMatPri = cdMat,
                PesoFormula = peso,
                TolFormula = txtTolFormula.Text,
                UserName = SessionManager.Ini.Usuario
            };
            _repo.GravarItemFormula(item);
            stbLabel.Text = "Item da fórmula gravado.";
            LimparCamposFormula();
            CarregarGradeFormula();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void ExcluirItemFormula()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) return;
        if (string.IsNullOrWhiteSpace(cbCdMatPri.Text)) return;
        byte.TryParse(txtNControle.Text, out var nControle);
        var cdMat = cbCdMatPri.Text.Split('-')[0].Trim();
        try
        {
            _repo.ExcluirItemFormula(_cdCpAtual, _cdPlaProAtual, nControle, cdMat);
            LimparCamposFormula();
            CarregarGradeFormula();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarFormulaDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _itensFormula.Count) return;
        var item = _itensFormula[rowIndex];
        txtNControle.Text = item.NControle.ToString();
        cbCdMatPri.Text = $"{item.CdMatPri} - {item.DscMatPri}";
        txtDscMatPri.Text = item.DscMatPri ?? "";
        txtPesoFormula.Text = item.PesoFormula?.ToString("N4") ?? "";
        txtTolFormula.Text = item.TolFormula ?? "";
    }

    private void NavegarFormula(int passos)
    {
        // Navegação simplificada: pular no grid
        if (_itensFormula.Count == 0) return;
        var idx = grdFormula.CurrentRow?.Index ?? 0;
        idx = Math.Clamp(idx + passos, 0, _itensFormula.Count - 1);
        grdFormula.CurrentCell = grdFormula.Rows[idx].Cells[0];
        CarregarFormulaDoGrid(idx);
    }

    private void LimparCamposFormula()
    {
        txtNControle.Text = "1";
        cbCdMatPri.Text = ""; txtDscMatPri.Text = "";
        txtPesoFormula.Text = ""; txtTolFormula.Text = "";
    }

    private void AtualizarGridFormula()
    {
        grdFormula.DataSource = null;
        grdFormula.DataSource = _itensFormula;
    }

    private void AtualizarPesoAcumulado()
    {
        var total = _itensFormula.Sum(i => i.PesoFormula ?? 0);
        lblPesoAcum.Text = $"Peso Acum.: {total:N4}";
        txtPesoCp.Text = total.ToString("N4");
    }

    #endregion

    #region TAB OPERAÇÃO

    private void CarregarGradeOperacao()
    {
        try
        {
            _itensOpe = _repo.ListarOperacoes(_cdCpAtual, _cdPlaProAtual);
            AtualizarGridOperacao();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarOperacao()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) return;
        if (!byte.TryParse(txtCdOpe.Text, out var cdOpe)) return;
        try
        {
            var ope = _repo.BuscarOperacao(_cdCpAtual, _cdPlaProAtual, cdOpe);
            if (ope != null)
            {
                txtDscOpe.Text = ope.DscOpe ?? "";
                txtTempoOpe.Text = ope.TempoOpe?.ToString("N3") ?? "";
            }
            else { txtDscOpe.Text = ""; txtTempoOpe.Text = ""; }
        }
        catch { }
    }

    private void GravarOperacao()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) { stbLabel.Text = "Selecione o Composto"; return; }
        if (!byte.TryParse(txtCdOpe.Text, out var cdOpe)) { stbLabel.Text = "Informe a Operação"; return; }
        double.TryParse(txtTempoOpe.Text, out var tempo);
        try
        {
            var item = new PlaOpeItem
            {
                CdCp = _cdCpAtual,
                CdPlaPro = _cdPlaProAtual,
                CdOpe = cdOpe,
                DscOpe = txtDscOpe.Text,
                TempoOpe = tempo
            };
            _repo.GravarOperacao(item);
            stbLabel.Text = "Operação gravada.";
            LimparCamposOperacao();
            CarregarGradeOperacao();
            txtCdOpe.Focus();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void ExcluirOperacao()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) return;
        if (!byte.TryParse(txtCdOpe.Text, out var cdOpe)) return;
        try
        {
            _repo.ExcluirOperacao(_cdCpAtual, _cdPlaProAtual, cdOpe);
            LimparCamposOperacao();
            CarregarGradeOperacao();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarOperacaoDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _itensOpe.Count) return;
        var item = _itensOpe[rowIndex];
        txtCdOpe.Text = item.CdOpe.ToString();
        txtDscOpe.Text = item.DscOpe ?? "";
        txtTempoOpe.Text = item.TempoOpe?.ToString("N3") ?? "";
    }

    private void NavegarOperacao(int passos)
    {
        if (_itensOpe.Count == 0) return;
        var idx = grdOperacao.CurrentRow?.Index ?? 0;
        idx = Math.Clamp(idx + passos, 0, _itensOpe.Count - 1);
        grdOperacao.CurrentCell = grdOperacao.Rows[idx].Cells[0];
        CarregarOperacaoDoGrid(idx);
    }

    private void LimparCamposOperacao()
    {
        txtCdOpe.Text = ""; txtDscOpe.Text = ""; txtTempoOpe.Text = "";
    }

    private void AtualizarGridOperacao()
    {
        grdOperacao.DataSource = null;
        grdOperacao.DataSource = _itensOpe;
    }

    #endregion

    #region TAB CONTROLE

    private void CarregarGradeControle()
    {
        try
        {
            _itensCtl = _repo.ListarControles(_cdCpAtual, _cdPlaProAtual);
            AtualizarGridControle();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarControle()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) return;
        if (!byte.TryParse(txtCdIns.Text, out var cdIns)) return;
        try
        {
            var ctl = _repo.BuscarControle(_cdCpAtual, _cdPlaProAtual, cdIns);
            if (ctl != null)
            {
                txtCdOpeCtl.Text = ctl.CdOpe?.ToString() ?? "";
                txtCaracteristica.Text = ctl.Caracteristica ?? "";
                txtEspecificacao.Text = ctl.Especificacao ?? "";
                txtFrequencia.Text = ctl.Frequencia ?? "";
                txtInstrumento.Text = ctl.Instrumento ?? "";
            }
            else { LimparCamposControle(); }
        }
        catch { }
    }

    private void GravarControle()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) { stbLabel.Text = "Selecione o Composto"; return; }
        if (!byte.TryParse(txtCdIns.Text, out var cdIns)) { stbLabel.Text = "Informe o Número"; return; }
        byte.TryParse(txtCdOpeCtl.Text, out var cdOpe);
        try
        {
            var item = new PlaCtlItem
            {
                CdCp = _cdCpAtual,
                CdPlaPro = _cdPlaProAtual,
                CdIns = cdIns,
                CdOpe = cdOpe,
                Caracteristica = txtCaracteristica.Text,
                Especificacao = txtEspecificacao.Text,
                Frequencia = txtFrequencia.Text,
                Instrumento = txtInstrumento.Text
            };
            _repo.GravarControle(item);
            stbLabel.Text = "Controle gravado.";
            LimparCamposControle();
            CarregarGradeControle();
            txtCdIns.Focus();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void ExcluirControle()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) return;
        if (!byte.TryParse(txtCdIns.Text, out var cdIns)) return;
        try
        {
            _repo.ExcluirControle(_cdCpAtual, _cdPlaProAtual, cdIns);
            LimparCamposControle();
            CarregarGradeControle();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarControleDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _itensCtl.Count) return;
        var item = _itensCtl[rowIndex];
        txtCdIns.Text = item.CdIns.ToString();
        txtCdOpeCtl.Text = item.CdOpe?.ToString() ?? "";
        txtCaracteristica.Text = item.Caracteristica ?? "";
        txtEspecificacao.Text = item.Especificacao ?? "";
        txtFrequencia.Text = item.Frequencia ?? "";
        txtInstrumento.Text = item.Instrumento ?? "";
    }

    private void NavegarControle(int passos)
    {
        if (_itensCtl.Count == 0) return;
        var idx = grdControle.CurrentRow?.Index ?? 0;
        idx = Math.Clamp(idx + passos, 0, _itensCtl.Count - 1);
        grdControle.CurrentCell = grdControle.Rows[idx].Cells[0];
        CarregarControleDoGrid(idx);
    }

    private void LimparCamposControle()
    {
        txtCdIns.Text = ""; txtCdOpeCtl.Text = "";
        txtCaracteristica.Text = ""; txtEspecificacao.Text = "";
        txtFrequencia.Text = ""; txtInstrumento.Text = "";
    }

    private void AtualizarGridControle()
    {
        grdControle.DataSource = null;
        grdControle.DataSource = _itensCtl;
    }

    #endregion

    #region TAB REVISÃO

    private void CarregarGradeRevisao()
    {
        try
        {
            _itensRev = _repo.ListarRevisoes(_cdCpAtual, _cdPlaProAtual);
            AtualizarGridRevisao();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarRevisao()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) return;
        if (!byte.TryParse(txtCdRev.Text, out var cdRev)) return;
        try
        {
            var rev = _repo.BuscarRevisao(_cdCpAtual, _cdPlaProAtual, cdRev);
            if (rev != null)
            {
                txtDtRev.Text = rev.DtRev?.ToString("dd/MM/yyyy") ?? "";
                txtDscRev.Text = rev.DscRev ?? "";
                txtResRev.Text = rev.ResRev ?? "";
            }
            else { LimparCamposRevisao(); }
        }
        catch { }
    }

    private void GravarRevisao()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) { stbLabel.Text = "Selecione o Composto"; return; }
        if (!byte.TryParse(txtCdRev.Text, out var cdRev)) { stbLabel.Text = "Informe o Número da Revisão"; return; }
        DateTime.TryParse(txtDtRev.Text, out var dtRev);
        try
        {
            var item = new PlaRevItem
            {
                CdCp = _cdCpAtual,
                CdPlaPro = _cdPlaProAtual,
                CdRev = cdRev,
                DtRev = dtRev == default ? DateTime.Now : dtRev,
                DscRev = txtDscRev.Text,
                ResRev = txtResRev.Text
            };
            _repo.GravarRevisao(item);
            stbLabel.Text = "Revisão gravada.";
            LimparCamposRevisao();
            CarregarGradeRevisao();
            txtCdRev.Focus();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void ExcluirRevisao()
    {
        if (string.IsNullOrWhiteSpace(_cdCpAtual)) return;
        if (!byte.TryParse(txtCdRev.Text, out var cdRev)) return;
        try
        {
            _repo.ExcluirRevisao(_cdCpAtual, _cdPlaProAtual, cdRev);
            LimparCamposRevisao();
            CarregarGradeRevisao();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarRevisaoDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _itensRev.Count) return;
        var item = _itensRev[rowIndex];
        txtCdRev.Text = item.CdRev.ToString();
        txtDtRev.Text = item.DtRev?.ToString("dd/MM/yyyy") ?? "";
        txtDscRev.Text = item.DscRev ?? "";
        txtResRev.Text = item.ResRev ?? "";
    }

    private void NavegarRevisao(int passos)
    {
        if (_itensRev.Count == 0) return;
        var idx = grdRevisao.CurrentRow?.Index ?? 0;
        idx = Math.Clamp(idx + passos, 0, _itensRev.Count - 1);
        grdRevisao.CurrentCell = grdRevisao.Rows[idx].Cells[0];
        CarregarRevisaoDoGrid(idx);
    }

    private void LimparCamposRevisao()
    {
        txtCdRev.Text = ""; txtDtRev.Text = "";
        txtDscRev.Text = ""; txtResRev.Text = "";
    }

    private void AtualizarGridRevisao()
    {
        grdRevisao.DataSource = null;
        grdRevisao.DataSource = _itensRev;
    }

    #endregion

    #region Utilidades

    private void SubstituirAbasNativas(TabControl tabControl)
    {
        if (tabControl.Parent is null)
            return;

        var parent = tabControl.Parent;
        var childIndex = parent.Controls.GetChildIndex(tabControl);
        var host = new Panel
        {
            Name = "pnl" + tabControl.Name,
            Location = tabControl.Location,
            Size = tabControl.Size,
            Anchor = tabControl.Anchor
        };
        var pageArea = new Panel
        {
            Location = new Point(0, 24),
            Size = new Size(tabControl.Width, tabControl.Height - 24),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Padding = new Padding(1)
        };

        var pages = new List<(TabPage Tab, Panel Panel, Button Button)>();
        var left = 0;
        foreach (TabPage tabPage in tabControl.TabPages)
        {
            var pagePanel = new Panel
            {
                Location = Point.Empty,
                Size = pageArea.ClientSize,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            while (tabPage.Controls.Count > 0)
            {
                var control = tabPage.Controls[0];
                tabPage.Controls.Remove(control);
                pagePanel.Controls.Add(control);
            }

            var buttonWidth = Math.Max(70, TextRenderer.MeasureText(tabPage.Text, Font).Width + 18);
            var button = new Button
            {
                Text = tabPage.Text,
                Location = new Point(left, 0),
                Size = new Size(buttonWidth, 24),
                FlatStyle = FlatStyle.Flat,
                TabStop = false
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(55, 60, 68);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 53, 61);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 78, 88);
            left += buttonWidth;

            pages.Add((tabPage, pagePanel, button));
            pageArea.Controls.Add(pagePanel);
            host.Controls.Add(button);
        }

        void Selecionar(TabPage selectedTab)
        {
            foreach (var page in pages)
            {
                var selected = page.Tab == selectedTab;
                page.Panel.Visible = selected;
                page.Button.BackColor = selected ? Color.FromArgb(48, 53, 61) : Color.FromArgb(32, 36, 42);
                page.Button.ForeColor = Color.White;
            }
        }

        foreach (var page in pages)
        {
            page.Button.Click += (_, _) =>
            {
                tabControl.SelectedTab = page.Tab;
                Selecionar(page.Tab);
            };
        }

        host.Controls.Add(pageArea);
        parent.Controls.Remove(tabControl);
        parent.Controls.Add(host);
        parent.Controls.SetChildIndex(host, childIndex);
        Selecionar(tabControl.SelectedTab ?? pages[0].Tab);
    }

    private void AtualizarGrids()
    {
        AtualizarGridFormula();
        AtualizarGridOperacao();
        AtualizarGridControle();
        AtualizarGridRevisao();
    }

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}
