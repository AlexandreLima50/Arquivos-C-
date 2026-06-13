using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

/// <summary>
/// Formulação / Estrutura de Produtos — migrado do EpFormula.frm (VB6).
/// Tabelas: EpComposto (mestre) + EpFormula (detalhe). MDI Child com CRUD mestre/detalhe.
/// </summary>
public partial class FrmEpFormula : Form
{
    private readonly FormulaRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;
    private List<FormulaItem> _itens = new();

    // Toolbar mestre
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Composto
    private ComboBox cbCdCp = null!;
    private TextBox txtDscCp = null!, txtPesoCp = null!;

    // Frame Detalhe - Matéria Prima
    private GroupBox fraDetalhe = null!;
    private ComboBox cbCdMatPri = null!;
    private TextBox txtDscMatPri = null!, txtPesoFormula = null!;
    private ToolStrip tspDetalhe = null!;
    private ToolStripButton btnAddItem = null!, btnDelItem = null!, btnLimparItem = null!;

    // Grid de itens
    private DataGridView grdItens = null!;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    public FrmEpFormula()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeForm();
        InitializeToolbar();
        BuildComposto();
        BuildFrameDetalhe();
        BuildGrid();
        BuildStatusBar();
        ApplyTheme();
        WindowState = FormWindowState.Normal;
        Size = new Size(1100, 760);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(30, 30);
        Shown += (_, _) => { WindowState = FormWindowState.Maximized; ApplyTheme(); };
        Load += async (_, _) =>
        {
            await CarregarCompostos();
            await CarregarMateriasPrimas();
            cbCdCp.Focus();
        };
    }

    // OnHandleCreated removido — maximização migrada para Shown

    #region Form

    private void InitializeForm()
    {
        SuspendLayout();
        Text = "Formulação / Estrutura de Produtos";
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true; MaximizeBox = true; MinimizeBox = true;
        ShowInTaskbar = false; KeyPreview = true;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(1100, 760);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        MdiParent = Application.OpenForms.OfType<FrmMdiMain>().FirstOrDefault();
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
        ResumeLayout(false); PerformLayout();
    }

    #endregion

    #region Toolbar mestre

    private void InitializeToolbar()
    {
        tspToolbar = new ToolStrip { Name = "tspToolbar", GripStyle = ToolStripGripStyle.Hidden, Location = new Point(0, 0) };
        btnGravar = MkBtn("Gravar", GravarComposto);
        btnLimpar = MkBtn("Limpar", () => LimparTela());
        btnExcluir = MkBtn("Excluir", ExcluirComposto);
        btnSair = MkBtn("Sair", () => Close());
        btnAv1 = MkBtn("<<", () => Navegar(-5));
        btnAv2 = MkBtn("<", () => Navegar(-1));
        btnAv3 = MkBtn(">", () => Navegar(1));
        btnAv4 = MkBtn(">>", () => Navegar(5));
        tspToolbar.Items.AddRange([btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4]);
        Controls.Add(tspToolbar);
    }

    private static ToolStripButton MkBtn(string text, Action action)
    {
        var b = new ToolStripButton(text) { DisplayStyle = ToolStripItemDisplayStyle.Text };
        b.Click += (_, _) => action();
        return b;
    }

    #endregion

    #region Composto (mestre)

    private void BuildComposto()
    {
        int top = 34;

        Controls.Add(MkLbl(4, top, 70, "Composto :"));
        cbCdCp = new ComboBox { Location = new Point(78, top), Width = 140, Tag = "N", DropDownStyle = ComboBoxStyle.DropDown, FlatStyle = FlatStyle.Flat };
        cbCdCp.LostFocus += (_, _) => BuscarComposto();
        Controls.Add(cbCdCp);

        Controls.Add(MkLbl(228, top, 55, "Desc. :"));
        txtDscCp = new TextBox { Location = new Point(286, top), Width = 350, ReadOnly = true, BackColor = SystemColors.Control, BorderStyle = BorderStyle.FixedSingle };
        Controls.Add(txtDscCp);

        Controls.Add(MkLbl(646, top, 40, "Peso :"));
        txtPesoCp = new TextBox { Location = new Point(690, top), Width = 120, ReadOnly = true, BackColor = SystemColors.Control, BorderStyle = BorderStyle.FixedSingle, TextAlign = HorizontalAlignment.Right };
        Controls.Add(txtPesoCp);
    }

    #endregion

    #region Frame Detalhe (Matéria Prima)

    private void BuildFrameDetalhe()
    {
        fraDetalhe = new GroupBox
        {
            Text = "Matéria Prima",
            Location = new Point(4, 70),
            Size = new Size(1084, 80),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        // Toolbar detalhe
        tspDetalhe = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Location = new Point(0, 0), Dock = DockStyle.None, Size = new Size(400, 25) };
        btnAddItem = new ToolStripButton("+ Add") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnAddItem.Click += (_, _) => AdicionarItem();
        btnDelItem = new ToolStripButton("- Del") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnDelItem.Click += (_, _) => RemoverItem();
        btnLimparItem = new ToolStripButton("Clear") { DisplayStyle = ToolStripItemDisplayStyle.Text };
        btnLimparItem.Click += (_, _) => LimparCamposItem();
        tspDetalhe.Items.AddRange([btnAddItem, btnDelItem, btnLimparItem]);
        tspDetalhe.Location = new Point(4, 16);
        fraDetalhe.Controls.Add(tspDetalhe);

        int y = 42;

        var lblMatPri = new Label { Text = "Mat.Prima :", Location = new Point(8, y), Size = new Size(75, 21), TextAlign = ContentAlignment.MiddleRight };
        cbCdMatPri = new ComboBox { Location = new Point(88, y), Width = 140, Tag = "N", DropDownStyle = ComboBoxStyle.DropDown, FlatStyle = FlatStyle.Flat };
        cbCdMatPri.LostFocus += (_, _) => BuscarMateriaPrima();
        fraDetalhe.Controls.AddRange([lblMatPri, cbCdMatPri]);

        txtDscMatPri = new TextBox { Location = new Point(236, y), Width = 350, ReadOnly = true, BackColor = SystemColors.Control, BorderStyle = BorderStyle.FixedSingle };
        fraDetalhe.Controls.Add(txtDscMatPri);

        var lblPeso = new Label { Text = "Peso :", Location = new Point(596, y), Size = new Size(45, 21), TextAlign = ContentAlignment.MiddleRight };
        txtPesoFormula = new TextBox { Location = new Point(646, y), Width = 120, BorderStyle = BorderStyle.FixedSingle, TextAlign = HorizontalAlignment.Right };
        txtPesoFormula.GotFocus += (_, _) => txtPesoFormula.SelectAll();
        fraDetalhe.Controls.AddRange([lblPeso, txtPesoFormula]);

        Controls.Add(fraDetalhe);
    }

    #endregion

    #region Grid de Itens

    private void BuildGrid()
    {
        grdItens = new DataGridView
        {
            Location = new Point(8, 160),
            Size = new Size(1068, 510),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
            BorderStyle = BorderStyle.FixedSingle,
            AutoGenerateColumns = false
        };
        grdItens.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CdMatPri", HeaderText = "Mat.Prima", Width = 100, DataPropertyName = "CdMatPri" },
            new DataGridViewTextBoxColumn { Name = "DscMatPri", HeaderText = "Descrição", Width = 450, DataPropertyName = "DscMatPri" },
            new DataGridViewTextBoxColumn { Name = "PesoFormula", HeaderText = "Peso", Width = 120, DataPropertyName = "PesoFormula", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "TolFormula", HeaderText = "Tolerância", Width = 100, DataPropertyName = "TolFormula" }
        );
        grdItens.CellDoubleClick += (_, e) => CarregarItemDoGrid(e.RowIndex);
        Controls.Add(grdItens);
    }

    #endregion

    #region Status

    private void BuildStatusBar()
    {
        stbBar = new StatusStrip { SizingGrip = false };
        stbLabel = new ToolStripStatusLabel { Spring = true, Text = "Pronto", TextAlign = ContentAlignment.MiddleLeft };
        stbBar.Items.Add(stbLabel);
        Controls.Add(stbBar);
    }

    #endregion

    #region Helpers

    private static Label MkLbl(int x, int y, int w, string text) =>
        new Label { Location = new Point(x, y), Width = w, Height = 24, Text = text, TextAlign = ContentAlignment.MiddleRight };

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

    #endregion

    #region CRUD Mestre (Composto)

    private void BuscarComposto()
    {
        if (string.IsNullOrWhiteSpace(cbCdCp.Text)) return;
        try
        {
            var c = _repo.BuscarComposto(cbCdCp.Text.Trim());
            if (c is null) { stbLabel.Text = "Composto não cadastrado"; txtDscCp.Text = ""; txtPesoCp.Text = ""; return; }
            txtDscCp.Text = c.DscCp ?? "";
            txtPesoCp.Text = c.PesoCp?.ToString("N4") ?? "";
            CarregarItens();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarItens()
    {
        try
        {
            _itens = _repo.ListarItens(cbCdCp.Text.Trim());
            AtualizarGrid();
            AtualizarPesoTotal();
            stbLabel.Text = $"{_itens.Count} item(ns).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void GravarComposto()
    {
        if (string.IsNullOrWhiteSpace(cbCdCp.Text)) { stbLabel.Text = "Informe o Composto"; cbCdCp.Focus(); return; }
        try
        {
            var c = new Composto
            {
                CdCp = cbCdCp.Text.Trim(),
                CdPlaPro = 1,
                DscCp = txtDscCp.Text,
                PesoCp = string.IsNullOrWhiteSpace(txtPesoCp.Text) ? null : double.Parse(txtPesoCp.Text),
                UserName = SessionManager.Ini.Usuario
            };
            _repo.GravarComposto(c);
            stbLabel.Text = "Composto gravado com sucesso.";
            CarregarCompostos();
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private void ExcluirComposto()
    {
        if (string.IsNullOrWhiteSpace(cbCdCp.Text)) return;
        try
        {
            _repo.ExcluirComposto(cbCdCp.Text.Trim());
            stbLabel.Text = "Composto excluído.";
            LimparTela();
            CarregarCompostos();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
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

    private void LimparTela()
    {
        cbCdCp.Text = ""; txtDscCp.Text = ""; txtPesoCp.Text = "";
        LimparCamposItem();
        _itens.Clear(); AtualizarGrid();
        cbCdCp.Focus();
    }

    #endregion

    #region CRUD Detalhe (Itens)

    private void BuscarMateriaPrima()
    {
        var txt = cbCdMatPri.Text;
        if (string.IsNullOrWhiteSpace(txt)) { txtDscMatPri.Text = ""; return; }
        try
        {
            var cd = txt.Split('-')[0].Trim();
            var dsc = _repo.BuscarDscMateriaPrima(cd);
            txtDscMatPri.Text = dsc ?? "";
        }
        catch { txtDscMatPri.Text = ""; }
    }

    private void AdicionarItem()
    {
        var txt = cbCdMatPri.Text;
        if (string.IsNullOrWhiteSpace(txt)) { stbLabel.Text = "Selecione a Matéria Prima"; return; }
        if (string.IsNullOrWhiteSpace(cbCdCp.Text)) { stbLabel.Text = "Selecione o Composto primeiro"; return; }
        var cdMat = txt.Split('-')[0].Trim();
        if (!double.TryParse(txtPesoFormula.Text, out var peso)) { stbLabel.Text = "Informe o Peso"; return; }

        var existente = _itens.FirstOrDefault(i => i.CdMatPri == cdMat);
        if (existente != null)
            existente.PesoFormula = peso;
        else
            _itens.Add(new FormulaItem
            {
                CdCp = cbCdCp.Text.Trim(),
                CdPlaPro = 1,
                NControle = 1,
                CdMatPri = cdMat,
                DscMatPri = txtDscMatPri.Text,
                PesoFormula = peso,
                UserName = SessionManager.Ini.Usuario
            });

        AtualizarGrid();
        AtualizarPesoTotal();
        LimparCamposItem();
        stbLabel.Text = "Item adicionado. Clique em Gravar para salvar.";
    }

    private void RemoverItem()
    {
        if (grdItens.SelectedRows.Count == 0) return;
        var row = grdItens.SelectedRows[0];
        var cdMat = row.Cells["CdMatPri"].Value?.ToString();
        if (string.IsNullOrEmpty(cdMat)) return;
        _itens.RemoveAll(i => i.CdMatPri == cdMat);
        AtualizarGrid();
        AtualizarPesoTotal();
        stbLabel.Text = "Item removido da lista.";
    }

    private void CarregarItemDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _itens.Count) return;
        var item = _itens[rowIndex];
        cbCdMatPri.Text = $"{item.CdMatPri} - {item.DscMatPri}";
        txtDscMatPri.Text = item.DscMatPri ?? "";
        txtPesoFormula.Text = item.PesoFormula?.ToString("N4") ?? "";
    }

    private void LimparCamposItem()
    {
        cbCdMatPri.Text = ""; txtDscMatPri.Text = ""; txtPesoFormula.Text = "";
    }

    private void GravarItens()
    {
        if (string.IsNullOrWhiteSpace(cbCdCp.Text)) return;
        try
        {
            foreach (var item in _itens)
            {
                item.CdCp = cbCdCp.Text.Trim();
                item.UserName = SessionManager.Ini.Usuario;
                _repo.GravarItem(item);
            }
            stbLabel.Text = $"{_itens.Count} item(ns) gravados.";
            CarregarItens();
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar itens: " + ex.Message; }
    }

    private void AtualizarGrid()
    {
        grdItens.DataSource = null;
        grdItens.DataSource = _itens;
    }

    private void AtualizarPesoTotal()
    {
        var total = _itens.Sum(i => i.PesoFormula ?? 0);
        txtPesoCp.Text = total.ToString("N4");
    }

    #endregion

    #region Tema

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}