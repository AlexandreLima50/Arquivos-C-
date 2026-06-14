using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmEpFicTec : Form
{
    private readonly FichaTecnicaRepository _repo = new();
    private readonly ProdutoRepository _prodRepo = new();
    private ThemeManager.ThemeType _currentTheme;

    // Dados atuais
    private string _cdProAtual = "";
    private byte _cdPlaProAtual = 1;
    private byte _cdPlaProCpAtual = 1;

    // Listas
    private List<FicTecOpe> _itensOpe = new();
    private List<FicTecCtl> _itensCtl = new();
    private List<FicTecRev> _itensRev = new();
    private List<FicTecMRP> _itensMRP = new();
    private List<FicTecProdCp> _itensProdCp = new();

    public FrmEpFicTec()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        SubstituirAbasNativas(tabMain);
        SubstituirAbasNativas(tabPlanoSub);
        ConfigurarColunasGrids();
        VincularEventos();
        Load += async (_, _) =>
        {
            await CarregarClientes();
            await CarregarFerramentas();
            await CarregarPlanos();
            await CarregarCompostos();
            await CarregarMateriasPrimas();
            txtCdPro.Focus();
        };
    }

    #region Configuração de Grids

    private void ConfigurarColunasGrids()
    {
        // Grid Produto x Composto
        grdProdCp.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdPlaPro", HeaderText = "Plano Prod.", Width = 80, DataPropertyName = "CdPlaPro" },
            new DataGridViewTextBoxColumn { Name = "CdCp", HeaderText = "Composto/Aceleração", Width = 200, DataPropertyName = "CdCp" },
            new DataGridViewTextBoxColumn { Name = "RelApl", HeaderText = "Relação Apl.", Width = 120, DataPropertyName = "RelApl", DefaultCellStyle = new DataGridViewCellStyle { Format = "N3", Alignment = DataGridViewContentAlignment.MiddleRight } }
        );

        // Grid Operação
        grdOperacao.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdOpe", HeaderText = "Oper", Width = 60, DataPropertyName = "CdOpe" },
            new DataGridViewTextBoxColumn { Name = "DscOpe", HeaderText = "Descrição", Width = 750, DataPropertyName = "DscOpe" },
            new DataGridViewTextBoxColumn { Name = "TempoOpe", HeaderText = "Tempo", Width = 100, DataPropertyName = "TempoOpe", DefaultCellStyle = new DataGridViewCellStyle { Format = "N3" } }
        );

        // Grid Controle
        grdControle.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdIns", HeaderText = "No.", Width = 50, DataPropertyName = "CdIns" },
            new DataGridViewTextBoxColumn { Name = "CdOpe", HeaderText = "Op.", Width = 50, DataPropertyName = "CdOpe" },
            new DataGridViewTextBoxColumn { Name = "Caracteristica", HeaderText = "Característica", Width = 280, DataPropertyName = "Caracteristica" },
            new DataGridViewTextBoxColumn { Name = "Especificacao", HeaderText = "Especificação", Width = 280, DataPropertyName = "Especificacao" },
            new DataGridViewTextBoxColumn { Name = "Frequencia", HeaderText = "Frequência", Width = 150, DataPropertyName = "Frequencia" },
            new DataGridViewTextBoxColumn { Name = "Instrumento", HeaderText = "Instrumento", Width = 150, DataPropertyName = "Instrumento" }
        );

        // Grid Revisão
        grdRevisao.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdRev", HeaderText = "Rev.", Width = 50, DataPropertyName = "CdRev" },
            new DataGridViewTextBoxColumn { Name = "DtRev", HeaderText = "Data", Width = 100, DataPropertyName = "DtRev", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yy" } },
            new DataGridViewTextBoxColumn { Name = "DscRev", HeaderText = "Descrição", Width = 550, DataPropertyName = "DscRev" },
            new DataGridViewTextBoxColumn { Name = "ResRev", HeaderText = "Responsável", Width = 120, DataPropertyName = "ResRev" }
        );

        // Grid MRP
        grdMRP.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdMatPri", HeaderText = "Mat. Prima", Width = 120, DataPropertyName = "CdMatPri" },
            new DataGridViewTextBoxColumn { Name = "DscMatPri", HeaderText = "Descrição", Width = 700, DataPropertyName = "DscMatPri" },
            new DataGridViewTextBoxColumn { Name = "QtdMatPri", HeaderText = "Quantidade", Width = 120, DataPropertyName = "QtdMatPri", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } }
        );
    }

    #endregion

    #region Eventos

    private void VincularEventos()
    {
        // Toolbar principal
        btnGravar.Click += (_, _) => GravarFicha();
        btnLimpar.Click += (_, _) => LimparTela();
        btnExcluir.Click += (_, _) => ExcluirFicha();
        btnSair.Click += (_, _) => Close();
        btnAv1.Click += (_, _) => Navegar(-5);
        btnAv2.Click += (_, _) => Navegar(-1);
        btnAv3.Click += (_, _) => Navegar(1);
        btnAv4.Click += (_, _) => Navegar(5);
        btnRefresh.Click += (_, _) => AtualizarTudo();

        // Topo
        txtCdPro.LostFocus += (_, _) => BuscarProduto();
        txtCdPro.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarProduto(); };

        // Tab Ficha — Cliente
        cbCdCli.LostFocus += (_, _) => BuscarCliente();
        cbCdCli.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarCliente(); };

        // Tab Ficha — Ferramenta
        cbCdFer.LostFocus += (_, _) => BuscarFerramenta();
        cbCdFer.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarFerramenta(); };

        // Tab Ficha — Composto
        cbCdCp.LostFocus += (_, _) => BuscarComposto();
        cbCdCp.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarComposto(); };

        // Tab Ficha — Produto x Composto
        btnGravarProdCp.Click += (_, _) => GravarProdCp();
        btnLimparProdCp.Click += (_, _) => LimparCamposProdCp();
        btnExcluirProdCp.Click += (_, _) => ExcluirProdCp();
        btnAv1PC.Click += (_, _) => NavegarProdCp(-5);
        btnAv2PC.Click += (_, _) => NavegarProdCp(-1);
        btnAv3PC.Click += (_, _) => NavegarProdCp(1);
        btnAv4PC.Click += (_, _) => NavegarProdCp(5);
        cbCdPlaProCp.SelectedIndexChanged += (_, _) => OnPlanoCpChanged();
        cbCdCpPro.LostFocus += (_, _) => BuscarCompostoCp();
        grdProdCp.CellDoubleClick += (_, e) => CarregarProdCpDoGrid(e.RowIndex);

        // Tab Plano de Produção
        cbCdPlaPro.SelectedIndexChanged += (_, _) => OnPlanoChanged();
        tabPlanoSub.SelectedIndexChanged += (_, e) => OnPlanoSubTabChanged();

        // Tab Operação
        btnGravarOpe.Click += (_, _) => GravarOperacao();
        btnLimparOpe.Click += (_, _) => LimparCamposOperacao();
        btnExcluirOpe.Click += (_, _) => ExcluirOperacao();
        btnAv1O.Click += (_, _) => NavegarOperacao(-5);
        btnAv2O.Click += (_, _) => NavegarOperacao(-1);
        btnAv3O.Click += (_, _) => NavegarOperacao(1);
        btnAv4O.Click += (_, _) => NavegarOperacao(5);
        txtCdOpe.LostFocus += (_, _) => BuscarOperacao();
        txtCdOpe.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarOperacao(); };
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
        txtCdIns.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarControle(); };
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
        txtCdRev.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarRevisao(); };
        grdRevisao.CellDoubleClick += (_, e) => CarregarRevisaoDoGrid(e.RowIndex);

        // Tab MRP
        btnGravarMRP.Click += (_, _) => GravarMRP();
        btnLimparMRP.Click += (_, _) => LimparCamposMRP();
        btnExcluirMRP.Click += (_, _) => ExcluirMRP();
        btnAv1M.Click += (_, _) => NavegarMRP(-5);
        btnAv2M.Click += (_, _) => NavegarMRP(-1);
        btnAv3M.Click += (_, _) => NavegarMRP(1);
        btnAv4M.Click += (_, _) => NavegarMRP(5);
        cbCdMatPri.LostFocus += (_, _) => BuscarMateriaPrima();
        cbCdMatPri.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarMateriaPrima(); };
        grdMRP.CellDoubleClick += (_, e) => CarregarMRPDoGrid(e.RowIndex);

        // ENTER → TAB
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
    }

    #endregion

    #region Carregamento de Dados

    private async Task CarregarClientes()
    {
        try
        {
            var clientes = await Task.Run(() => _repo.ListarClientes());
            cbCdCli.Items.Clear();
            foreach (var c in clientes)
                cbCdCli.Items.Add(c.CdCli);
        }
        catch { stbLabel.Text = "Erro ao carregar clientes"; }
    }

    private async Task CarregarFerramentas()
    {
        try
        {
            var ferrs = await Task.Run(() => _repo.ListarFerramentas());
            cbCdFer.Items.Clear();
            foreach (var f in ferrs)
                cbCdFer.Items.Add(f.CdFer);
        }
        catch { stbLabel.Text = "Erro ao carregar ferramentas"; }
    }

    private async Task CarregarPlanos()
    {
        try
        {
            var planos = await Task.Run(() => _repo.ListarPlanos());
            cbCdPlaPro.Items.Clear();
            cbCdPlaProCp.Items.Clear();
            foreach (var p in planos)
            {
                cbCdPlaPro.Items.Add(p.CdPlaPro.ToString());
                cbCdPlaProCp.Items.Add(p.CdPlaPro.ToString());
            }
            if (cbCdPlaPro.Items.Count > 0) cbCdPlaPro.SelectedIndex = 0;
            if (cbCdPlaProCp.Items.Count > 0) cbCdPlaProCp.SelectedIndex = 0;
        }
        catch { stbLabel.Text = "Erro ao carregar planos"; }
    }

    private async Task CarregarCompostos()
    {
        try
        {
            var comps = await Task.Run(() => _repo.ListarCompostos());
            cbCdCp.Items.Clear();
            cbCdCpPro.Items.Clear();
            foreach (var c in comps)
            {
                cbCdCp.Items.Add($"{c.CdCp} - {c.DscCp}");
                cbCdCpPro.Items.Add(c.CdCp);
            }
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
        _ = CarregarClientes();
        _ = CarregarFerramentas();
        _ = CarregarPlanos();
        _ = CarregarCompostos();
        _ = CarregarMateriasPrimas();
        stbLabel.Text = "Dados atualizados.";
    }

    #endregion

    #region Busca Produto (Mestre)

    private void BuscarProduto()
    {
        var cd = txtCdPro.Text.Trim();
        if (string.IsNullOrWhiteSpace(cd)) return;
        _cdProAtual = cd;
        try
        {
            var prod = _repo.BuscarProduto(cd);
            if (prod is null) { stbLabel.Text = "Produto não encontrado"; txtDscPro.Text = ""; LimparCamposFicha(); return; }
            txtDscPro.Text = prod.DscPro ?? "";
            txtNumPecaPro.Text = prod.NumPecaPro ?? "";
            cbCdCli.Text = prod.CdCliPro ?? "";
            txtRazSocCli.Text = "";
            txtTempoProcPro.Text = prod.TempoProcPro?.ToString() ?? "";
            txtCompPro.Text = prod.CompPro?.ToString() ?? "";
            txtNumCavPro.Text = prod.NumCavPro?.ToString() ?? "";
            txtPesLiqUniPro.Text = prod.PesLiqUniPro?.ToString() ?? "";
            txtQtdLotEcoPro.Text = prod.QtdLotEcoPro?.ToString() ?? "";
            txtIndAtvPro.Text = prod.IndAtvPro ?? "";
            cbCdFer.Text = prod.CdFerPro ?? "";
            cbCdCp.Text = prod.CdCpPro ?? "";
            txtCdCpPro.Text = prod.CdCpPro ?? "";
            txtDscFer.Text = "";
            // Buscar descrições adicionais
            if (!string.IsNullOrWhiteSpace(prod.CdCliPro)) BuscarCliente();
            if (!string.IsNullOrWhiteSpace(prod.CdFerPro)) BuscarFerramenta();
            if (!string.IsNullOrWhiteSpace(prod.CdCpPro)) BuscarComposto();
            OnPlanoChanged();
            CarregarGradeProdCp();
            OnPlanoSubTabChanged();
            stbLabel.Text = $"Produto {cd} carregado.";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void LimparCamposFicha()
    {
        txtDscPro.Text = "";
        txtNumPecaPro.Text = ""; txtIndAtvPro.Text = "";
        cbCdCli.Text = ""; txtRazSocCli.Text = "";
        txtTempoProcPro.Text = ""; txtCompPro.Text = "";
        cbCdFer.Text = ""; txtDscFer.Text = "";
        txtNumCavPro.Text = ""; txtPesLiqUniPro.Text = "";
        txtQtdLotEcoPro.Text = "";
        cbCdCp.Text = ""; txtCdCpPro.Text = "";
    }

    #endregion

    #region Busca Cliente, Ferramenta, Composto

    private void BuscarCliente()
    {
        var cd = cbCdCli.Text.Trim();
        if (string.IsNullOrWhiteSpace(cd)) { txtRazSocCli.Text = ""; return; }
        try
        {
            var cli = _repo.BuscarCliente(cd);
            txtRazSocCli.Text = cli?.RazSocCli ?? "";
        }
        catch { txtRazSocCli.Text = ""; }
    }

    private void BuscarFerramenta()
    {
        var cd = cbCdFer.Text.Trim();
        if (string.IsNullOrWhiteSpace(cd)) { txtDscFer.Text = ""; txtNumCavPro.Text = ""; return; }
        try
        {
            var fer = _repo.BuscarFerramenta(cd);
            txtDscFer.Text = fer?.DscFer ?? "";
            if (fer?.NumCavFer != null) txtNumCavPro.Text = fer.NumCavFer.ToString();
        }
        catch { txtDscFer.Text = ""; }
    }

    private void BuscarComposto()
    {
        var txt = cbCdCp.Text.Trim();
        if (string.IsNullOrWhiteSpace(txt)) { txtCdCpPro.Text = ""; return; }
        var cd = ObterCodigoCombo(txt);
        txtCdCpPro.Text = cd;
    }

    private static string ObterCodigoCombo(string texto)
    {
        var valor = texto.Trim();
        var separador = valor.IndexOf(" - ", StringComparison.Ordinal);
        return separador >= 0 ? valor[..separador].Trim() : valor;
    }

    #endregion

    #region CRUD Mestre (Ficha Técnica)

    private void GravarFicha()
    {
        if (string.IsNullOrWhiteSpace(txtCdPro.Text)) { stbLabel.Text = "Informe o Produto"; return; }
        try
        {
            var p = new Produto
            {
                CdPro = txtCdPro.Text.Trim(),
                DscPro = txtDscPro.Text,
                NumPecaPro = txtNumPecaPro.Text,
                CdCliPro = cbCdCli.Text.Trim(),
                IndAtvPro = txtIndAtvPro.Text,
                TempoProcPro = DataHelpers.ToNullableDouble(txtTempoProcPro.Text),
                CompPro = DataHelpers.ToNullableDouble(txtCompPro.Text),
                NumCavPro = byte.TryParse(txtNumCavPro.Text, out var numCav) ? numCav : null,
                PesLiqUniPro = DataHelpers.ToNullableDouble(txtPesLiqUniPro.Text),
                QtdLotEcoPro = DataHelpers.ToNullableDouble(txtQtdLotEcoPro.Text),
                CdFerPro = cbCdFer.Text.Trim(),
                CdCpPro = ObterCodigoCombo(cbCdCp.Text),
                UserName = SessionManager.Ini.Usuario
            };
            _repo.GravarFichaTecnica(p);
            stbLabel.Text = "Ficha técnica gravada com sucesso.";
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private void ExcluirFicha()
    {
        if (string.IsNullOrWhiteSpace(txtCdPro.Text)) return;
        if (MessageBox.Show("Deseja excluir a ficha técnica deste produto?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            _prodRepo.Excluir(txtCdPro.Text.Trim());
            stbLabel.Text = "Produto excluído.";
            LimparTela();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void LimparTela()
    {
        txtCdPro.Text = ""; LimparCamposFicha();
        _cdProAtual = "";
        LimparCamposOperacao();
        LimparCamposControle();
        LimparCamposRevisao();
        LimparCamposMRP();
        LimparCamposProdCp();
        _itensOpe.Clear(); _itensCtl.Clear(); _itensRev.Clear(); _itensMRP.Clear(); _itensProdCp.Clear();
        AtualizarGrids();
        txtCdPro.Focus();
    }

    private void Navegar(int passos)
    {
        var cd = txtCdPro.Text.Trim();
        if (string.IsNullOrWhiteSpace(cd)) cd = passos > 0 ? "" : "ZZZZZ";
        try
        {
            var lista = passos > 0
                ? _repo.ListarProdutosAPartir(cd, passos > 1 ? passos - 1 : 0)
                : _repo.ListarProdutosAte(cd == "" ? "ZZZZZ" : cd, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0) { txtCdPro.Text = lista[0].CdPro; BuscarProduto(); }
            else stbLabel.Text = "Fim da seleção.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    #endregion

    #region Produto x Composto

    private void OnPlanoCpChanged()
    {
        if (cbCdPlaProCp.SelectedItem is string s && byte.TryParse(s, out var cd))
            _cdPlaProCpAtual = cd;
    }

    private void BuscarCompostoCp()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        var cd = cbCdCpPro.Text.Trim();
        if (string.IsNullOrWhiteSpace(cd)) return;
        try
        {
            var comp = new PlanoCompostoRepository().BuscarComposto(cd, _cdPlaProCpAtual);
            txtDscCpPro.Text = comp?.DscCp ?? "";
        }
        catch { txtDscCpPro.Text = ""; }
    }

    private void CarregarGradeProdCp()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        try
        {
            _itensProdCp = _repo.ListarProdCp(_cdProAtual, _cdPlaProCpAtual);
            AtualizarGridProdCp();
        }
        catch { }
    }

    private void GravarProdCp()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) { stbLabel.Text = "Selecione o Produto"; return; }
        if (string.IsNullOrWhiteSpace(cbCdCpPro.Text)) { stbLabel.Text = "Informe o Composto"; return; }
        double.TryParse("0", out var relApl);
        try
        {
            var item = new FicTecProdCp
            {
                CdPro = _cdProAtual,
                CdPlaPro = _cdPlaProCpAtual,
                CdCp = cbCdCpPro.Text.Trim(),
                RelApl = relApl
            };
            _repo.GravarProdCp(item);
            stbLabel.Text = "Composto vinculado ao produto.";
            LimparCamposProdCp();
            CarregarGradeProdCp();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void ExcluirProdCp()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        if (string.IsNullOrWhiteSpace(cbCdCpPro.Text)) return;
        try
        {
            _repo.ExcluirProdCp(_cdProAtual, _cdPlaProCpAtual, cbCdCpPro.Text.Trim());
            LimparCamposProdCp();
            CarregarGradeProdCp();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarProdCpDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _itensProdCp.Count) return;
        var item = _itensProdCp[rowIndex];
        cbCdPlaProCp.Text = item.CdPlaPro.ToString();
        cbCdCpPro.Text = item.CdCp;
        txtDscCpPro.Text = item.CdCp;
    }

    private void NavegarProdCp(int passos)
    {
        if (_itensProdCp.Count == 0) return;
        var idx = grdProdCp.CurrentRow?.Index ?? 0;
        idx = Math.Clamp(idx + passos, 0, _itensProdCp.Count - 1);
        grdProdCp.CurrentCell = grdProdCp.Rows[idx].Cells[0];
        CarregarProdCpDoGrid(idx);
    }

    private void LimparCamposProdCp()
    {
        cbCdCpPro.Text = ""; txtDscCpPro.Text = "";
    }

    private void AtualizarGridProdCp()
    {
        grdProdCp.DataSource = null;
        grdProdCp.DataSource = _itensProdCp;
    }

    #endregion

    #region Plano de Produção

    private void OnPlanoChanged()
    {
        if (cbCdPlaPro.SelectedItem is string s && byte.TryParse(s, out var cd))
        {
            _cdPlaProAtual = cd;
            try
            {
                var planos = _repo.ListarPlanos();
                var plano = planos.FirstOrDefault(p => p.CdPlaPro == cd);
                txtDscPlaPro.Text = plano?.DscPlaPro ?? "";
            }
            catch { txtDscPlaPro.Text = ""; }
        }
    }

    private void OnPlanoSubTabChanged()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        var sel = tabPlanoSub.SelectedTab;
        if (sel == tabOperacao) CarregarGradeOperacao();
        else if (sel == tabControle) CarregarGradeControle();
        else if (sel == tabRevisao) CarregarGradeRevisao();
        else if (sel == tabMRP) CarregarGradeMRP();
    }

    #endregion

    #region TAB OPERAÇÃO

    private void BuscarOperacao()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        if (!byte.TryParse(txtCdOpe.Text, out var cdOpe)) return;
        try
        {
            var ope = _repo.BuscarOperacao(_cdProAtual, _cdPlaProAtual, cdOpe);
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
        if (string.IsNullOrWhiteSpace(_cdProAtual)) { stbLabel.Text = "Selecione o Produto"; return; }
        if (!byte.TryParse(txtCdOpe.Text, out var cdOpe)) { stbLabel.Text = "Informe a Operação"; return; }
        double.TryParse(txtTempoOpe.Text, out var tempo);
        try
        {
            var item = new FicTecOpe
            {
                CdPro = _cdProAtual,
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
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        if (!byte.TryParse(txtCdOpe.Text, out var cdOpe)) return;
        try
        {
            _repo.ExcluirOperacao(_cdProAtual, _cdPlaProAtual, cdOpe);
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

    private void CarregarGradeOperacao()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        try
        {
            _itensOpe = _repo.ListarOperacoes(_cdProAtual, _cdPlaProAtual);
            AtualizarGridOperacao();
            stbLabel.Text = $"Operações: {_itensOpe.Count} item(ns).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    #endregion

    #region TAB CONTROLE

    private void BuscarControle()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        if (!byte.TryParse(txtCdIns.Text, out var cdIns)) return;
        try
        {
            var ctl = _repo.BuscarControle(_cdProAtual, _cdPlaProAtual, cdIns);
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
        if (string.IsNullOrWhiteSpace(_cdProAtual)) { stbLabel.Text = "Selecione o Produto"; return; }
        if (!byte.TryParse(txtCdIns.Text, out var cdIns)) { stbLabel.Text = "Informe o Número"; return; }
        byte.TryParse(txtCdOpeCtl.Text, out var cdOpe);
        try
        {
            var item = new FicTecCtl
            {
                CdPro = _cdProAtual,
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
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        if (!byte.TryParse(txtCdIns.Text, out var cdIns)) return;
        try
        {
            _repo.ExcluirControle(_cdProAtual, _cdPlaProAtual, cdIns);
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

    private void CarregarGradeControle()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        try
        {
            _itensCtl = _repo.ListarControles(_cdProAtual, _cdPlaProAtual);
            AtualizarGridControle();
            stbLabel.Text = $"Controles: {_itensCtl.Count} item(ns).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    #endregion

    #region TAB REVISÃO

    private void BuscarRevisao()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        if (!byte.TryParse(txtCdRev.Text, out var cdRev)) return;
        try
        {
            var rev = _repo.BuscarRevisao(_cdProAtual, _cdPlaProAtual, cdRev);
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
        if (string.IsNullOrWhiteSpace(_cdProAtual)) { stbLabel.Text = "Selecione o Produto"; return; }
        if (!byte.TryParse(txtCdRev.Text, out var cdRev)) { stbLabel.Text = "Informe o Número da Revisão"; return; }
        DateTime.TryParse(txtDtRev.Text, out var dtRev);
        try
        {
            var item = new FicTecRev
            {
                CdPro = _cdProAtual,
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
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        if (!byte.TryParse(txtCdRev.Text, out var cdRev)) return;
        try
        {
            _repo.ExcluirRevisao(_cdProAtual, _cdPlaProAtual, cdRev);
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

    private void CarregarGradeRevisao()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        try
        {
            _itensRev = _repo.ListarRevisoes(_cdProAtual, _cdPlaProAtual);
            AtualizarGridRevisao();
            stbLabel.Text = $"Revisões: {_itensRev.Count} item(ns).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    #endregion

    #region TAB MRP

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

    private void GravarMRP()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) { stbLabel.Text = "Selecione o Produto"; return; }
        var txt = cbCdMatPri.Text;
        if (string.IsNullOrWhiteSpace(txt)) { stbLabel.Text = "Selecione a Matéria Prima"; return; }
        double.TryParse(txtQtdMatPri.Text, out var qtd);
        var cdMat = txt.Split('-')[0].Trim();
        try
        {
            var item = new FicTecMRP
            {
                CdPro = _cdProAtual,
                CdPlaPro = _cdPlaProAtual,
                CdMatPri = cdMat,
                QtdMatPri = qtd
            };
            _repo.GravarMRP(item);
            stbLabel.Text = "MRP gravado.";
            LimparCamposMRP();
            CarregarGradeMRP();
            cbCdMatPri.Focus();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void ExcluirMRP()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        var txt = cbCdMatPri.Text;
        if (string.IsNullOrWhiteSpace(txt)) return;
        var cdMat = txt.Split('-')[0].Trim();
        try
        {
            _repo.ExcluirMRP(_cdProAtual, _cdPlaProAtual, cdMat);
            LimparCamposMRP();
            CarregarGradeMRP();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarMRPDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _itensMRP.Count) return;
        var item = _itensMRP[rowIndex];
        cbCdMatPri.Text = $"{item.CdMatPri} - {item.DscMatPri}";
        txtDscMatPri.Text = item.DscMatPri ?? "";
        txtQtdMatPri.Text = item.QtdMatPri?.ToString("N4") ?? "";
    }

    private void NavegarMRP(int passos)
    {
        if (_itensMRP.Count == 0) return;
        var idx = grdMRP.CurrentRow?.Index ?? 0;
        idx = Math.Clamp(idx + passos, 0, _itensMRP.Count - 1);
        grdMRP.CurrentCell = grdMRP.Rows[idx].Cells[0];
        CarregarMRPDoGrid(idx);
    }

    private void LimparCamposMRP()
    {
        cbCdMatPri.Text = ""; txtDscMatPri.Text = ""; txtQtdMatPri.Text = "";
    }

    private void AtualizarGridMRP()
    {
        grdMRP.DataSource = null;
        grdMRP.DataSource = _itensMRP;
    }

    private void CarregarGradeMRP()
    {
        if (string.IsNullOrWhiteSpace(_cdProAtual)) return;
        try
        {
            _itensMRP = _repo.ListarMRP(_cdProAtual, _cdPlaProAtual);
            AtualizarGridMRP();
            stbLabel.Text = $"MRP: {_itensMRP.Count} item(ns).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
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
        AtualizarGridProdCp();
        AtualizarGridOperacao();
        AtualizarGridControle();
        AtualizarGridRevisao();
        AtualizarGridMRP();
    }

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}
