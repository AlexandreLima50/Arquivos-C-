using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmCmPedido : Form
{
    private readonly PedidoRepository _repo = new();
    private readonly ClienteRepository _cliRepo = new();
    private readonly ProdutoRepository _proRepo = new();
    private ThemeManager.ThemeType _currentTheme;

    private List<PedidoItem> _itens = new();

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Cabecalho
    private TextBox txtNumPed = null!, txtDataPed = null!;
    private TextBox txtCdCli = null!, txtNumPedCli = null!, txtCondPgto = null!;
    private Label lblRazSocCli = null!;

    // Meio - Itens
    private GroupBox grpItens = null!;
    private TextBox txtCdPro = null!, txtDscPro = null!, txtQtdItem = null!, txtPrecoUnit = null!, txtDataEntItem = null!;
    private Button btnAdicionarItem = null!, btnRemoverItem = null!;
    private DataGridView grdItens = null!;

    // Rodape - Totais
    private TextBox txtValorTotal = null!, txtQtdTotal = null!, txtUserName = null!;

    // Grid inferior
    private GroupBox fraGrid = null!;
    private TextBox txtBusca = null!;
    private Button btnBusca = null!;
    private DataGridView grdPedidos = null!;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    // ═══════════════════════════════════════════════════
    public FrmCmPedido()
    {
        _currentTheme = ThemeManager.LoadTheme();

        SuspendLayout();
        Text = "Cadastro de Pedidos de Venda";
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        ShowInTaskbar = false;
        KeyPreview = true;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(1100, 760);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        MdiParent = Application.OpenForms.OfType<FrmMdiMain>().FirstOrDefault();
        KeyPress += (_, e) =>
        {
            if (e.KeyChar == 13)
            { e.Handled = true; SelectNextControl(ActiveControl, true, true, true, true); }
        };
        ResumeLayout(false);
        PerformLayout();

        BuildToolbar();
        BuildCabecalho();
        BuildItens();
        BuildTotais();
        BuildGrid();
        BuildStatusBar();
        ApplyThemeNow();

        WindowState = FormWindowState.Normal;
        Size = new Size(1100, 760);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(30, 30);
        Shown += (_, _) =>
        {
            WindowState = FormWindowState.Maximized;
            ApplyThemeNow();
            txtNumPed.Focus();
            CarregarGrid();
        };
    }

    // OnHandleCreated removido — maximização migrada para Shown

    // ══ TEMA ══
    private void ApplyThemeNow()
    {
        _currentTheme = ThemeManager.LoadTheme();
        var th = ThemeManager.GetTheme(_currentTheme);
        BackColor = th.BackColor;
        ForeColor = th.ForeColor;
        AplicaTemaRecursivo(this, th);
        if (MdiParent is not null)
            foreach (Control c in MdiParent.Controls)
                if (c is MdiClient mc) mc.BackColor = th.MdiClientBackColor;
    }

    private static void AplicaTemaRecursivo(Control pai, ThemeColors th)
    {
        foreach (Control ctrl in pai.Controls)
        {
            // PULA ToolStrip para nao quebrar botoes da janela
            if (ctrl is ToolStrip or StatusStrip)
            {
                ctrl.BackColor = th.BackColor;
                ctrl.ForeColor = th.ForeColor;
                continue;
            }

            switch (ctrl)
            {
                case TextBox tb:
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = tb.ReadOnly ? th.ReadOnlyBackColor : th.TextBoxBackColor;
                    tb.ForeColor = tb.ReadOnly ? th.ReadOnlyForeColor : th.TextBoxForeColor;
                    break;
                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = th.ComboBoxBackColor;
                    cb.ForeColor = th.ComboBoxForeColor;
                    break;
                case Button btn:
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = th.BackColor;
                    btn.ForeColor = th.ForeColor;
                    break;
                case GroupBox gb:
                    gb.FlatStyle = FlatStyle.Flat;
                    gb.BackColor = th.BackColor;
                    gb.ForeColor = th.ForeColor;
                    break;
                case Panel pn:
                    pn.BackColor = th.BackColor;
                    pn.ForeColor = th.ForeColor;
                    break;
                case DataGridView dg:
                    dg.BorderStyle = BorderStyle.FixedSingle;
                    dg.BackgroundColor = th.DataGridBackColor;
                    dg.GridColor = th.DataGridGridColor;
                    dg.DefaultCellStyle.BackColor = th.DataGridBackColor;
                    dg.DefaultCellStyle.ForeColor = th.DataGridForeColor;
                    dg.DefaultCellStyle.SelectionBackColor = th.DataGridSelectionBackColor;
                    dg.DefaultCellStyle.SelectionForeColor = th.DataGridSelectionForeColor;
                    dg.ColumnHeadersDefaultCellStyle.BackColor = th.DataGridHeaderBackColor;
                    dg.ColumnHeadersDefaultCellStyle.ForeColor = th.DataGridHeaderForeColor;
                    dg.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                    dg.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                    dg.RowHeadersVisible = false;
                    dg.AlternatingRowsDefaultCellStyle.BackColor = th.DataGridAlternatingRowColor;
                    dg.EnableHeadersVisualStyles = false;
                    break;
                case Label lb:
                    // Labels herdam cor do fundo
                    lb.BackColor = th.BackColor;
                    lb.ForeColor = th.ForeColor;
                    break;
                default:
                    if (ctrl is not MdiClient)
                    {
                        ctrl.BackColor = th.BackColor;
                        ctrl.ForeColor = th.ForeColor;
                    }
                    break;
            }

            if (ctrl is not DataGridView)
                AplicaTemaRecursivo(ctrl, th);
        }
    }

    // ══ TOOLBAR ══
    private void BuildToolbar()
    {
        tspToolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Location = new Point(0, 0) };
        btnGravar = Btn("Gravar", Gravar);
        btnLimpar = Btn("Limpar", LimparTela);
        btnExcluir = Btn("Excluir", Excluir);
        btnSair = Btn("Sair", Close);
        btnAv1 = Btn("<<", () => Navegar(-5));
        btnAv2 = Btn("<", () => Navegar(-1));
        btnAv3 = Btn(">", () => Navegar(1));
        btnAv4 = Btn(">>", () => Navegar(5));
        tspToolbar.Items.AddRange([btnGravar, btnLimpar, btnExcluir, btnSair, btnAv1, btnAv2, btnAv3, btnAv4]);
        Controls.Add(tspToolbar);
    }
    private static ToolStripButton Btn(string t, Action a)
    {
        var b = new ToolStripButton(t) { DisplayStyle = ToolStripItemDisplayStyle.Text };
        b.Click += (_, _) => a();
        return b;
    }

    // ══ HELPERS ══
    private static TextBox MkTxt(int x, int y, int w, int max, string tag)
    {
        var t = new TextBox
        {
            Location = new Point(x, y),
            Width = w,
            Height = 24,
            MaxLength = max,
            Tag = tag,
            BorderStyle = BorderStyle.FixedSingle
        };
        t.GotFocus += (_, _) => t.SelectAll();
        return t;
    }

    private static Label MkLbl(int x, int y, int w, string txt, bool bold = false)
    {
        return new Label
        {
            Location = new Point(x, y),
            Width = w,
            Height = 24,
            Text = txt,
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Tahoma", bold ? 9f : 8.25f, bold ? FontStyle.Bold : FontStyle.Regular)
        };
    }

    // ═══════════════════════════════════════════════════
    // BLOCO 1: CABECALHO
    // ═══════════════════════════════════════════════════
    private void BuildCabecalho()
    {
        int top = 32;

        // Linha 0: Pedido + Data
        Controls.Add(MkLbl(4, top, 70, "Pedido :"));
        txtNumPed = MkTxt(76, top, 90, 10, "S");
        txtNumPed.Leave += (_, _) =>
        {
            if (int.TryParse(txtNumPed.Text, out var num))
            {
                try
                {
                    var p = _repo.BuscarPorNumero(num);
                    if (p != null) PreencherPedido(p);
                    else NovoPedido();
                }
                catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
            }
        };
        Controls.Add(txtNumPed);

        Controls.Add(MkLbl(200, top, 50, "Data :"));
        txtDataPed = MkTxt(252, top, 140, 10, "N");
        txtDataPed.Leave += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(txtDataPed.Text) && !DateTime.TryParse(txtDataPed.Text, out _))
                txtDataPed.BackColor = Color.Red;
        };
        Controls.Add(txtDataPed);

        // Linha 1: Cliente + Razao Social
        top += 34;
        Controls.Add(MkLbl(4, top, 70, "Cliente :"));
        txtCdCli = MkTxt(76, top, 90, 5, "S");
        txtCdCli.Leave += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtCdCli.Text)) { lblRazSocCli.Text = ""; return; }
            try
            {
                var c = _cliRepo.BuscarPorCodigo(txtCdCli.Text.Trim());
                if (c != null)
                {
                    lblRazSocCli.Text = c.RazSocCli ?? "";
                    txtCdCli.BackColor = SystemColors.Window;
                    txtCdCli.ForeColor = SystemColors.WindowText;
                }
                else
                {
                    lblRazSocCli.Text = "CLIENTE NAO ENCONTRADO!";
                    txtCdCli.BackColor = Color.Red;
                    txtCdCli.ForeColor = Color.White;
                }
            }
            catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
        };
        Controls.Add(txtCdCli);

        lblRazSocCli = new Label
        {
            Location = new Point(200, top),
            Width = 500,
            Height = 24,
            Text = "",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Tahoma", 9f, FontStyle.Bold)
        };
        Controls.Add(lblRazSocCli);

        // Linha 2: Pedido Cliente + Condicao Pgto
        top += 34;
        Controls.Add(MkLbl(4, top, 100, "Ped. Cliente :"));
        txtNumPedCli = MkTxt(106, top, 180, 20, "S");
        Controls.Add(txtNumPedCli);

        Controls.Add(MkLbl(320, top, 95, "Cond. Pgto :"));
        txtCondPgto = MkTxt(417, top, 280, 30, "S");
        Controls.Add(txtCondPgto);
    }

    // ═══════════════════════════════════════════════════
    // BLOCO 2: ITENS
    // ═══════════════════════════════════════════════════
    private void BuildItens()
    {
        grpItens = new GroupBox
        {
            Text = "Itens do Pedido",
            Location = new Point(4, 140),
            Size = new Size(1080, 310),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        // Linha de inputs
        int y = 24;
        grpItens.Controls.Add(MkLbl(8, y, 60, "Produto :", false));
        txtCdPro = MkTxt(70, y, 90, 20, "");
        txtCdPro.Leave += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtCdPro.Text)) { txtDscPro.Text = ""; return; }
            try
            {
                var pr = _proRepo.BuscarPorCodigo(txtCdPro.Text.Trim());
                if (pr != null)
                {
                    txtDscPro.Text = pr.DscPro ?? "";
                    txtPrecoUnit.Text = (pr.PreVenPro ?? 0).ToString("N2");
                    txtCdPro.BackColor = SystemColors.Window;
                    txtCdPro.ForeColor = SystemColors.WindowText;
                }
                else
                {
                    txtDscPro.Text = "PRODUTO NAO ENCONTRADO!";
                    txtCdPro.BackColor = Color.Red;
                    txtCdPro.ForeColor = Color.White;
                }
            }
            catch { }
        };
        grpItens.Controls.Add(txtCdPro);

        txtDscPro = MkTxt(166, y, 300, 100, "");
        txtDscPro.ReadOnly = true;
        grpItens.Controls.Add(txtDscPro);

        grpItens.Controls.Add(MkLbl(472, y, 45, "Qtde :", false));
        txtQtdItem = MkTxt(519, y, 65, 10, "");
        txtQtdItem.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "D");
        grpItens.Controls.Add(txtQtdItem);

        grpItens.Controls.Add(MkLbl(590, y, 70, "Preco Un :", false));
        txtPrecoUnit = MkTxt(662, y, 80, 12, "");
        txtPrecoUnit.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "F");
        grpItens.Controls.Add(txtPrecoUnit);

        grpItens.Controls.Add(MkLbl(748, y, 60, "Entrega :", false));
        txtDataEntItem = MkTxt(810, y, 85, 10, "");
        grpItens.Controls.Add(txtDataEntItem);

        btnAdicionarItem = new Button
        {
            Text = "+ Adicionar",
            Location = new Point(904, y - 1),
            Width = 85,
            Height = 26,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8f, FontStyle.Bold)
        };
        btnAdicionarItem.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtCdPro.Text))
            { MessageBox.Show("Informe o codigo do produto.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
            if (!decimal.TryParse(txtQtdItem.Text, out var q) || q <= 0)
            { MessageBox.Show("Informe uma quantidade valida.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
            if (!decimal.TryParse(txtPrecoUnit.Text, out var pr)) pr = 0;

            var it = new PedidoItem
            {
                NumPed = int.TryParse(txtNumPed.Text, out var np) ? np : 0,
                SeqItem = _itens.Count + 1,
                CdPro = txtCdPro.Text.Trim(),
                DscPro = txtDscPro.Text,
                QtdPed = q,
                PrecoUnit = pr,
                TotalItem = q * pr,
                DataEnt = DateTime.TryParse(txtDataEntItem.Text, out var de) ? de : null
            };
            _itens.Add(it);
            AtualizarGridItens();
            CalcularTotais();

            txtCdPro.Text = ""; txtDscPro.Text = ""; txtQtdItem.Text = "";
            txtPrecoUnit.Text = ""; txtDataEntItem.Text = "";
            txtCdPro.Focus();
        };
        grpItens.Controls.Add(btnAdicionarItem);

        btnRemoverItem = new Button
        {
            Text = "- Remover",
            Location = new Point(993, y - 1),
            Width = 78,
            Height = 26,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8f, FontStyle.Bold)
        };
        btnRemoverItem.Click += (_, _) =>
        {
            if (grdItens.SelectedRows.Count == 0) return;
            int i = grdItens.SelectedRows[0].Index;
            if (i >= 0 && i < _itens.Count)
            {
                _itens.RemoveAt(i);
                for (int j = 0; j < _itens.Count; j++) _itens[j].SeqItem = j + 1;
                AtualizarGridItens();
                CalcularTotais();
            }
        };
        grpItens.Controls.Add(btnRemoverItem);

        // DataGridView de itens
        grdItens = new DataGridView
        {
            Location = new Point(8, 56),
            Size = new Size(1062, 244),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
            BorderStyle = BorderStyle.FixedSingle,
            AutoGenerateColumns = false
        };
        grdItens.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "SeqItem", HeaderText = "#", Width = 30, DataPropertyName = "SeqItem" },
            new DataGridViewTextBoxColumn { Name = "CdPro", HeaderText = "Produto", Width = 75, DataPropertyName = "CdPro" },
            new DataGridViewTextBoxColumn { Name = "DscPro", HeaderText = "Descricao", Width = 380, DataPropertyName = "DscPro" },
            new DataGridViewTextBoxColumn { Name = "QtdPed", HeaderText = "Qtde", Width = 70, DataPropertyName = "QtdPed", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "PrecoUnit", HeaderText = "Preco Un.", Width = 85, DataPropertyName = "PrecoUnit", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "TotalItem", HeaderText = "Total", Width = 100, DataPropertyName = "TotalItem", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "DataEnt", HeaderText = "Entrega", Width = 85, DataPropertyName = "DataEnt" }
        );
        grpItens.Controls.Add(grdItens);

        Controls.Add(grpItens);
    }

    // ═══════════════════════════════════════════════════
    // BLOCO 3: TOTAIS
    // ═══════════════════════════════════════════════════
    private void BuildTotais()
    {
        int y = 458;
        Controls.Add(MkLbl(4, y, 90, "Valor Total :", true));
        txtValorTotal = new TextBox
        {
            Location = new Point(98, y),
            Width = 140,
            Height = 26,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Tahoma", 11f, FontStyle.Bold)
        };
        Controls.Add(txtValorTotal);

        Controls.Add(MkLbl(260, y, 85, "Qtd Total :", true));
        txtQtdTotal = new TextBox
        {
            Location = new Point(350, y),
            Width = 120,
            Height = 26,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Tahoma", 11f, FontStyle.Bold)
        };
        Controls.Add(txtQtdTotal);

        Controls.Add(MkLbl(500, y, 95, "Responsavel :", false));
        txtUserName = new TextBox
        {
            Location = new Point(600, y),
            Width = 220,
            Height = 24,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(txtUserName);
    }

    // ═══════════════════════════════════════════════════
    // BLOCO 4: GRID PEDIDOS + BUSCA
    // ═══════════════════════════════════════════════════
    private void BuildGrid()
    {
        fraGrid = new GroupBox
        {
            Text = "",
            Location = new Point(4, 490),
            Size = new Size(1080, 195),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        var lblBusca = new Label
        {
            Text = "Busca :",
            Location = new Point(8, 18),
            Size = new Size(50, 21),
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular)
        };
        fraGrid.Controls.Add(lblBusca);

        txtBusca = new TextBox
        {
            Location = new Point(60, 16),
            Width = 380,
            Height = 24,
            MaxLength = 100,
            BorderStyle = BorderStyle.FixedSingle
        };
        txtBusca.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) CarregarGrid(); };
        fraGrid.Controls.Add(txtBusca);

        btnBusca = new Button
        {
            Text = "Buscar",
            Location = new Point(450, 14),
            Width = 65,
            Height = 26,
            FlatStyle = FlatStyle.Flat
        };
        btnBusca.Click += (_, _) => CarregarGrid();
        fraGrid.Controls.Add(btnBusca);

        grdPedidos = new DataGridView
        {
            Location = new Point(8, 46),
            Size = new Size(1062, 138),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
            BorderStyle = BorderStyle.FixedSingle,
            AutoGenerateColumns = false
        };
        grdPedidos.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "NumPed", HeaderText = "Pedido", Width = 65, DataPropertyName = "NumPed" },
            new DataGridViewTextBoxColumn { Name = "DataPed", HeaderText = "Data", Width = 140, DataPropertyName = "DataPed", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
            new DataGridViewTextBoxColumn { Name = "CdCli", HeaderText = "Cliente", Width = 70, DataPropertyName = "CdCli" },
            new DataGridViewTextBoxColumn { Name = "RazSocCli", HeaderText = "Razao Social", Width = 350, DataPropertyName = "RazSocCli" },
            new DataGridViewTextBoxColumn { Name = "ValorTotal", HeaderText = "Valor Total", Width = 110, DataPropertyName = "ValorTotal", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } }
        );
        grdPedidos.CellDoubleClick += (_, e) => CarregarPedidoDoGrid(e.RowIndex);
        fraGrid.Controls.Add(grdPedidos);

        Controls.Add(fraGrid);
    }

    // ═══════════════════════════════════════════════════
    private void BuildStatusBar()
    {
        stbBar = new StatusStrip { SizingGrip = false, Location = new Point(0, 688) };
        stbLabel = new ToolStripStatusLabel { Spring = true, Text = "Pronto", TextAlign = ContentAlignment.MiddleLeft };
        stbBar.Items.Add(stbLabel);
        Controls.Add(stbBar);
    }

    // ═══════════════════════════════════════════════════
    // GRID PEDIDOS: DUPLO CLIQUE
    // ═══════════════════════════════════════════════════
    private void CarregarPedidoDoGrid(int rowIndex)
    {
        try
        {
            if (rowIndex < 0 || grdPedidos.Rows.Count == 0) return;
            var row = grdPedidos.Rows[rowIndex];
            if (row?.Cells["NumPed"]?.Value == null) return;
            if (!int.TryParse(row.Cells["NumPed"].Value?.ToString(), out var numPed)) return;

            var ped = _repo.BuscarPorNumero(numPed);
            if (ped != null) PreencherPedido(ped);
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    // ═══════════════════════════════════════════════════
    // CRUD
    // ═══════════════════════════════════════════════════
    private void CarregarGrid()
    {
        try
        {
            List<Pedido> lista;
            if (string.IsNullOrWhiteSpace(txtBusca.Text))
                lista = _repo.ListarTodos();
            else
                lista = _repo.Buscar(txtBusca.Text.Trim());

            grdPedidos.DataSource = null;
            grdPedidos.DataSource = lista;
            stbLabel.Text = $"{(lista?.Count ?? 0)} registro(s).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao buscar: " + ex.Message; }
    }

    private void NovoPedido()
    {
        try
        {
            var prox = _repo.ObterProximoNumero();
            txtNumPed.Text = prox.ToString();
            txtDataPed.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            txtCdCli.Text = "";
            lblRazSocCli.Text = "";
            txtNumPedCli.Text = "";
            txtCondPgto.Text = "";
            _itens.Clear();
            AtualizarGridItens();
            CalcularTotais();
            txtUserName.Text = SessionManager.Ini.Usuario;
            txtCdCli.Focus();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void PreencherPedido(Pedido ped)
    {
        try
        {
            txtNumPed.Text = ped.NumPed.ToString();
            txtDataPed.Text = ped.DataPed?.ToString("dd/MM/yyyy HH:mm") ?? "";
            txtCdCli.Text = ped.CdCli ?? "";
            lblRazSocCli.Text = ped.RazSocCli ?? "";
            txtNumPedCli.Text = ped.NumPedCli ?? "";
            txtCondPgto.Text = ped.CondPgto ?? "";
            txtUserName.Text = ped.UserName ?? "";

            // CARREGA ITENS DO BANCO - BLOCO BLINDADO
            try
            {
                _itens = _repo.ListarItens(ped.NumPed) ?? new List<PedidoItem>();
            }
            catch
            {
                _itens = new List<PedidoItem>();
                stbLabel.Text = "Aviso: nao foi possivel carregar os itens.";
            }

            AtualizarGridItens();
            CalcularTotais();

            txtCdCli.BackColor = SystemColors.Window;
            txtCdCli.ForeColor = SystemColors.WindowText;
            stbLabel.Text = _itens.Count > 0
                ? $"Pedido {ped.NumPed} carregado com {_itens.Count} item(ns)."
                : $"Pedido {ped.NumPed} carregado (sem itens).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao preencher: " + ex.Message; }
    }

    private void AtualizarGridItens()
    {
        grdItens.DataSource = null;
        grdItens.DataSource = _itens.Select(i => new
        {
            i.SeqItem,
            i.CdPro,
            DscPro = i.DscPro ?? "",
            i.QtdPed,
            i.PrecoUnit,
            i.TotalItem,
            DataEnt = i.DataEnt?.ToString("dd/MM/yyyy") ?? ""
        }).ToList();

        SetCol("SeqItem", 30); SetCol("CdPro", 75); SetCol("DscPro", 380);
        SetCol("QtdPed", 70); SetCol("PrecoUnit", 85); SetCol("TotalItem", 100);
        SetCol("DataEnt", 85);
    }

    private void SetCol(string n, int w) { if (grdItens.Columns[n] is DataGridViewColumn c) c.Width = w; }

    private void CalcularTotais()
    {
        var total = _itens.Sum(i => i.TotalItem);
        var qtd = _itens.Sum(i => i.QtdPed);
        txtValorTotal.Text = total.ToString("N2");
        txtQtdTotal.Text = qtd.ToString("N0");
    }

    private void Gravar()
    {
        if (string.IsNullOrWhiteSpace(txtNumPed.Text))
        { MessageBox.Show("Informe o numero do pedido.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
        if (string.IsNullOrWhiteSpace(txtCdCli.Text))
        { MessageBox.Show("Informe o codigo do cliente.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
        if (_itens.Count == 0)
        { MessageBox.Show("Adicione pelo menos um item ao pedido.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }

        try
        {
            var cab = new Pedido
            {
                NumPed = int.Parse(txtNumPed.Text),
                DataPed = DateTime.TryParse(txtDataPed.Text, out var dp) ? dp : DateTime.Now,
                CdCli = txtCdCli.Text.Trim(),
                RazSocCli = lblRazSocCli.Text,
                NumPedCli = txtNumPedCli.Text,
                CondPgto = txtCondPgto.Text,
                CdStPed = 10,
                ValorTotal = decimal.TryParse(txtValorTotal.Text, out var vt) ? vt : 0,
                QtdTotal = decimal.TryParse(txtQtdTotal.Text, out var qt) ? qt : 0,
                UserName = SessionManager.Ini.Usuario
            };

            foreach (var item in _itens) item.NumPed = cab.NumPed;
            _repo.GravarPedidoCompleto(cab, _itens);

            MessageBox.Show("Pedido gravado com sucesso!", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
            NovoPedido();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao gravar: " + ex.Message, "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Excluir()
    {
        if (!int.TryParse(txtNumPed.Text, out var numPed)) return;
        if (MessageBox.Show($"Confirma exclusao do Pedido {numPed}?", "Crisflex",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try
        {
            _repo.Excluir(numPed);
            MessageBox.Show("Pedido excluido.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
            CarregarGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao excluir: " + ex.Message, "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LimparTela()
    {
        txtNumPed.Text = ""; txtDataPed.Text = ""; txtCdCli.Text = "";
        lblRazSocCli.Text = ""; txtNumPedCli.Text = ""; txtCondPgto.Text = "";
        txtValorTotal.Text = ""; txtQtdTotal.Text = ""; txtUserName.Text = "";
        txtCdPro.Text = ""; txtDscPro.Text = ""; txtQtdItem.Text = "";
        txtPrecoUnit.Text = ""; txtDataEntItem.Text = "";
        _itens.Clear();
        AtualizarGridItens();
        CalcularTotais();
        txtNumPed.Focus();
        CarregarGrid();
    }

    private void Navegar(int passos)
    {
        int num = int.TryParse(txtNumPed.Text, out var n) ? n : 0;
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(num, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(num == 0 ? 999999 : num, passos < -1 ? -passos - 1 : 0);

            if (lista.Count > 0)
                PreencherPedido(lista[0]);
            else
                stbLabel.Text = "Fim da selecao.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }
}