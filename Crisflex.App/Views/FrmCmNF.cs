using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmCmNF : Form
{
    private readonly NotaFiscalRepository _repo = new();
    private readonly ClienteRepository _cliRepo = new();
    private readonly ProdutoRepository _proRepo = new();
    private ThemeManager.ThemeType _currentTheme;

    private List<NotaFiscalItem> _itens = new();

    // Toolbar
    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    // Topo - Cabeçalho NF
    private TextBox txtNumNF = null!, txtSerieNF = null!, txtDatEmiNF = null!, txtModNF = null!;
    private TextBox txtNumPed = null!, txtCdCli = null!;
    private Label lblRazSocCli = null!;

    // Meio - Itens da NF
    private GroupBox grpItens = null!;
    private DataGridView grdItens = null!;

    // Rodape - Impostos e Totais
    private TextBox txtBaseCalICMS = null!, txtValICMS = null!, txtValTotIPI = null!, txtValTotNF = null!;
    private TextBox txtValTotPro = null!, txtValFrete = null!, txtValSeguro = null!, txtOutDesAce = null!, txtValDesc = null!;

    // Grid inferior
    private GroupBox fraGrid = null!;
    private TextBox txtBusca = null!;
    private Button btnBusca = null!;
    private DataGridView grdNFs = null!;
    private bool _calculandoTotais;

    // Status
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

    // ═══════════════════════════════════════════════════
    public FrmCmNF()
    {
        _currentTheme = ThemeManager.LoadTheme();

        SuspendLayout();
        Text = "Nota Fiscal / Faturamento";
        FormBorderStyle = FormBorderStyle.Sizable;
        ControlBox = true;
        MaximizeBox = true;
        MinimizeBox = true;
        ShowInTaskbar = false;
        KeyPreview = true;
        ClientSize = new Size(1100, 760);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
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

        Shown += (_, _) =>
        {
            ApplyThemeNow();
            txtNumNF.Focus();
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
                    pn.BackColor = pn.Tag as string == "GridBorder" && th == ThemeManager.Dark
                        ? th.MenuBorderColor
                        : th.BackColor;
                    pn.ForeColor = th.ForeColor;
                    break;
                case DataGridView dg:
                    dg.BorderStyle = BorderStyle.FixedSingle;
                    if (th == ThemeManager.Dark)
                        dg.BorderStyle = BorderStyle.None;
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
    // BLOCO 1: CABEÇALHO DA NF
    // ═══════════════════════════════════════════════════
    private void BuildCabecalho()
    {
        int top = 34;

        // Linha 0: Numero NF + Serie + Data Emissao + Modelo
        Controls.Add(MkLbl(4, top, 75, "Nº NF :"));
        txtNumNF = MkTxt(82, top, 95, 10, "S");
        txtNumNF.Leave += (_, _) =>
        {
            if (int.TryParse(txtNumNF.Text, out var num))
            {
                try
                {
                    var nf = _repo.BuscarPorNumero(num);
                    if (nf != null) PreencherNF(nf);
                    else NovaNF();
                }
                catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
            }
        };
        Controls.Add(txtNumNF);

        Controls.Add(MkLbl(188, top, 45, "Série :"));
        txtSerieNF = MkTxt(236, top, 60, 3, "S");
        Controls.Add(txtSerieNF);

        Controls.Add(MkLbl(308, top, 90, "Data Emissão :"));
        txtDatEmiNF = MkTxt(402, top, 110, 10, "N");
        Controls.Add(txtDatEmiNF);

        Controls.Add(MkLbl(524, top, 65, "Modelo :"));
        txtModNF = MkTxt(592, top, 65, 2, "S");
        txtModNF.Text = "55"; // Default NF-e
        Controls.Add(txtModNF);

        // Linha 1: Numero do Pedido + Codigo Cliente + Razao Social
        top += 34;
        Controls.Add(MkLbl(4, top, 75, "Pedido :"));
        txtNumPed = MkTxt(82, top, 95, 10, "S");
        txtNumPed.Leave += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtNumPed.Text)) return;
            try
            {
                if (int.TryParse(txtNumPed.Text, out var numPed))
                {
                    var ped = _repo.BuscarPedidoPorNumero(numPed);
                    if (ped != null)
                    {
                        // Preenche cliente do pedido
                        txtCdCli.Text = ped.CdCli ?? "";
                        lblRazSocCli.Text = ped.RazSocCli ?? "";
                        txtCdCli.BackColor = SystemColors.Window;
                        txtCdCli.ForeColor = SystemColors.WindowText;

                        // Carrega itens do pedido
                        try
                        {
                            _itens = _repo.CarregarItensDoPedido(numPed);
                            for (int j = 0; j < _itens.Count; j++)
                            {
                                _itens[j].ItNF = j + 1;
                                // Calcula ValIPI automaticamente
                                _itens[j].ValIPI = (decimal)((double)_itens[j].ValTotItNF * (_itens[j].AliIPI ?? 0) / 100.0);
                            }
                            AtualizarGridItens();
                            CalcularTotais();
                            stbLabel.Text = $"Pedido {numPed} carregado com {_itens.Count} item(ns).";
                        }
                        catch
                        {
                            _itens = new List<NotaFiscalItem>();
                            stbLabel.Text = "Aviso: nao foi possivel carregar os itens do pedido.";
                        }
                    }
                    else
                    {
                        stbLabel.Text = "Pedido nao encontrado!";
                    }
                }
            }
            catch (Exception ex) { stbLabel.Text = "Erro ao buscar pedido: " + ex.Message; }
        };
        Controls.Add(txtNumPed);

        Controls.Add(MkLbl(188, top, 65, "Cliente :"));
        txtCdCli = MkTxt(256, top, 75, 5, "S");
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
            Location = new Point(340, top),
            Width = 550,
            Height = 24,
            Text = "",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Tahoma", 9f, FontStyle.Bold)
        };
        Controls.Add(lblRazSocCli);
    }

    // ═══════════════════════════════════════════════════
    // BLOCO 2: ITENS DA NF
    // ═══════════════════════════════════════════════════
    private void BuildItens()
    {
        grpItens = new GroupBox
        {
            Text = "Itens da Nota Fiscal",
            Location = new Point(4, 104),
            Size = new Size(1084, 360),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };

        var gridBorder = new Panel
        {
            Tag = "GridBorder",
            Location = new Point(8, 22),
            Size = new Size(1064, 328),
            Padding = new Padding(1)
        };

        grdItens = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
            BorderStyle = BorderStyle.None,
            AutoGenerateColumns = false
        };
        grdItens.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "ItNF", HeaderText = "#", Width = 35, DataPropertyName = "ItNF" },
            new DataGridViewTextBoxColumn { Name = "CdPro", HeaderText = "Produto", Width = 85, DataPropertyName = "CdPro" },
            new DataGridViewTextBoxColumn { Name = "DscPro", HeaderText = "Descrição", Width = 320, DataPropertyName = "DscPro" },
            new DataGridViewTextBoxColumn { Name = "QtdItNF", HeaderText = "Qtde", Width = 70, DataPropertyName = "QtdItNF", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "ValUniItNF", HeaderText = "V.Unitário", Width = 85, DataPropertyName = "ValUniItNF", DefaultCellStyle = new DataGridViewCellStyle { Format = "N4", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "ValTotItNF", HeaderText = "V.Total", Width = 100, DataPropertyName = "ValTotItNF", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "AliICMS", HeaderText = "Aliq.ICMS", Width = 70, DataPropertyName = "AliICMS", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "AliIPI", HeaderText = "Aliq.IPI", Width = 65, DataPropertyName = "AliIPI", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "ValIPI", HeaderText = "V.IPI", Width = 80, DataPropertyName = "ValIPI", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "CdClaFis", HeaderText = "NCM", Width = 75, DataPropertyName = "CdClaFis" },
            new DataGridViewTextBoxColumn { Name = "CdUndMed", HeaderText = "Un", Width = 45, DataPropertyName = "CdUndMed" }
        );
        gridBorder.Controls.Add(grdItens);
        grpItens.Controls.Add(gridBorder);

        Controls.Add(grpItens);
    }

    // ═══════════════════════════════════════════════════
    // BLOCO 3: TOTAIS E IMPOSTOS
    // ═══════════════════════════════════════════════════
    private void BuildTotais()
    {
        int y = 474;
        int h = 26;
        int wVal = 130;

        // Linha 0: Valor Total Produtos | Valor Frete | Valor Seguro
        Controls.Add(MkLbl(4, y, 145, "Valor Total Produtos :", true));
        txtValTotPro = new TextBox
        {
            Location = new Point(152, y), Width = wVal, Height = h,
            ReadOnly = true, BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Tahoma", 9f, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right
        };
        Controls.Add(txtValTotPro);

        Controls.Add(MkLbl(300, y, 90, "Valor Frete :", false));
        txtValFrete = new TextBox
        {
            Location = new Point(394, y), Width = wVal, Height = 24,
            MaxLength = 15, BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Right
        };
        txtValFrete.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "F");
        txtValFrete.TextChanged += (_, _) => CalcularTotais();
        Controls.Add(txtValFrete);

        Controls.Add(MkLbl(542, y, 100, "Valor Seguro :", false));
        txtValSeguro = new TextBox
        {
            Location = new Point(646, y), Width = wVal, Height = 24,
            MaxLength = 15, BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Right
        };
        txtValSeguro.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "F");
        txtValSeguro.TextChanged += (_, _) => CalcularTotais();
        Controls.Add(txtValSeguro);

        // Linha 1: Base Calc ICMS | Valor ICMS | Valor Total IPI
        y += 30;
        Controls.Add(MkLbl(4, y, 120, "Base Cálc. ICMS :", true));
        txtBaseCalICMS = new TextBox
        {
            Location = new Point(128, y), Width = wVal, Height = h,
            ReadOnly = true, BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Tahoma", 9f, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right
        };
        Controls.Add(txtBaseCalICMS);

        Controls.Add(MkLbl(270, y, 85, "Valor ICMS :", true));
        txtValICMS = new TextBox
        {
            Location = new Point(358, y), Width = wVal, Height = h,
            ReadOnly = true, BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Tahoma", 9f, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right
        };
        Controls.Add(txtValICMS);

        Controls.Add(MkLbl(500, y, 100, "Valor Total IPI :", true));
        txtValTotIPI = new TextBox
        {
            Location = new Point(604, y), Width = wVal, Height = h,
            ReadOnly = true, BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Tahoma", 9f, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right
        };
        Controls.Add(txtValTotIPI);

        // Linha 2: Outras Desp | Desconto | Valor Total NF
        y += 30;
        Controls.Add(MkLbl(4, y, 125, "Outras Desp. Acess. :", false));
        txtOutDesAce = new TextBox
        {
            Location = new Point(132, y), Width = wVal, Height = 24,
            MaxLength = 15, BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Right
        };
        txtOutDesAce.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "F");
        txtOutDesAce.TextChanged += (_, _) => CalcularTotais();
        Controls.Add(txtOutDesAce);

        Controls.Add(MkLbl(270, y, 75, "Desconto :", false));
        txtValDesc = new TextBox
        {
            Location = new Point(348, y), Width = wVal, Height = 24,
            MaxLength = 15, BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Right
        };
        txtValDesc.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "F");
        txtValDesc.TextChanged += (_, _) => CalcularTotais();
        Controls.Add(txtValDesc);

        Controls.Add(MkLbl(500, y, 130, "Valor Total da Nota :", true));
        txtValTotNF = new TextBox
        {
            Location = new Point(638, y), Width = wVal + 30, Height = h,
            ReadOnly = true, BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Tahoma", 11f, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right
        };
        Controls.Add(txtValTotNF);
    }

    // ═══════════════════════════════════════════════════
    // BLOCO 4: GRID NFs + BUSCA
    // ═══════════════════════════════════════════════════
    private void BuildGrid()
    {
        fraGrid = new GroupBox
        {
            Text = "",
            Location = new Point(4, 568),
            Size = new Size(1084, 200),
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

        var gridBorder = new Panel
        {
            Tag = "GridBorder",
            Location = new Point(8, 46),
            Size = new Size(1064, 142),
            Padding = new Padding(1)
        };

        grdNFs = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            Font = new Font("Tahoma", 8.25f, FontStyle.Regular),
            BorderStyle = BorderStyle.None,
            AutoGenerateColumns = false
        };
        grdNFs.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "NF", HeaderText = "NF", Width = 70, DataPropertyName = "NF" },
            new DataGridViewTextBoxColumn { Name = "SerieNF", HeaderText = "Série", Width = 50, DataPropertyName = "SerieNF" },
            new DataGridViewTextBoxColumn { Name = "DatEmiNF", HeaderText = "Emissão", Width = 110, DataPropertyName = "DatEmiNF", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } },
            new DataGridViewTextBoxColumn { Name = "CdCli", HeaderText = "Cliente", Width = 70, DataPropertyName = "CdCli" },
            new DataGridViewTextBoxColumn { Name = "RazSocCli", HeaderText = "Razão Social", Width = 380, DataPropertyName = "RazSocCli" },
            new DataGridViewTextBoxColumn { Name = "NumPed", HeaderText = "Pedido", Width = 65, DataPropertyName = "NumPed" },
            new DataGridViewTextBoxColumn { Name = "ValTotNF", HeaderText = "Valor Total", Width = 120, DataPropertyName = "ValTotNF", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } }
        );
        grdNFs.CellDoubleClick += (_, e) => CarregarNFDoGrid(e.RowIndex);
        gridBorder.Controls.Add(grdNFs);
        fraGrid.Controls.Add(gridBorder);

        Controls.Add(fraGrid);
    }

    // ═══════════════════════════════════════════════════
    // STATUS BAR
    // ═══════════════════════════════════════════════════
    private void BuildStatusBar()
    {
        stbBar = new StatusStrip { SizingGrip = false, Location = new Point(0, 778) };
        stbLabel = new ToolStripStatusLabel { Spring = true, Text = "Pronto", TextAlign = ContentAlignment.MiddleLeft };
        stbBar.Items.Add(stbLabel);
        Controls.Add(stbBar);
    }

    // ═══════════════════════════════════════════════════
    // GRID DUPLO CLIQUE
    // ═══════════════════════════════════════════════════
    private void CarregarNFDoGrid(int rowIndex)
    {
        try
        {
            if (rowIndex < 0 || grdNFs.Rows.Count == 0) return;
            var row = grdNFs.Rows[rowIndex];
            if (row?.Cells["NF"]?.Value == null) return;
            if (!int.TryParse(row.Cells["NF"].Value?.ToString(), out var numNF)) return;

            var nf = _repo.BuscarPorNumero(numNF);
            if (nf != null) PreencherNF(nf);
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    // ═══════════════════════════════════════════════════
    // CRUD
    // ═══════════════════════════════════════════════════
    private async void CarregarGrid()
    {
        try
        {
            var filtro = txtBusca.Text.Trim();
            List<NotaFiscal> lista = await Task.Run(() =>
                string.IsNullOrWhiteSpace(filtro)
                    ? _repo.ListarTodos()
                    : _repo.Buscar(filtro));

            grdNFs.DataSource = null;
            grdNFs.DataSource = lista;
            stbLabel.Text = $"{(lista?.Count ?? 0)} registro(s).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao buscar: " + ex.Message; }
    }

    private void NovaNF()
    {
        try
        {
            var prox = _repo.ObterProximoNumero();
            txtNumNF.Text = prox.ToString();
            txtSerieNF.Text = "1";
            txtDatEmiNF.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtModNF.Text = "55";
            txtNumPed.Text = "";
            txtCdCli.Text = "";
            lblRazSocCli.Text = "";
            txtValFrete.Text = "";
            txtValSeguro.Text = "";
            txtOutDesAce.Text = "";
            txtValDesc.Text = "";
            _itens.Clear();
            AtualizarGridItens();
            CalcularTotais();
            txtNumPed.Focus();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void PreencherNF(NotaFiscal nf)
    {
        try
        {
            txtNumNF.Text = nf.NF.ToString();
            txtSerieNF.Text = nf.SerieNF ?? "";
            txtDatEmiNF.Text = nf.DatEmiNF?.ToString("dd/MM/yyyy") ?? "";
            txtModNF.Text = nf.ModNF ?? "";
            txtNumPed.Text = nf.NumPed?.ToString() ?? "";
            txtCdCli.Text = nf.CdCli ?? "";
            lblRazSocCli.Text = nf.RazSocCli ?? "";
            txtValFrete.Text = nf.ValFrete?.ToString("N2") ?? "";
            txtValSeguro.Text = nf.ValSeguro?.ToString("N2") ?? "";
            txtOutDesAce.Text = nf.OutDesAce?.ToString("N2") ?? "";
            txtValDesc.Text = nf.ValDesc?.ToString("N2") ?? "";

            // Carrega itens do banco
            try
            {
                _itens = _repo.ListarItens(nf.NF) ?? new List<NotaFiscalItem>();
            }
            catch
            {
                _itens = new List<NotaFiscalItem>();
                stbLabel.Text = "Aviso: nao foi possivel carregar os itens.";
            }

            AtualizarGridItens();
            CalcularTotais();

            txtCdCli.BackColor = SystemColors.Window;
            txtCdCli.ForeColor = SystemColors.WindowText;
            stbLabel.Text = _itens.Count > 0
                ? $"NF {nf.NF} carregada com {_itens.Count} item(ns)."
                : $"NF {nf.NF} carregada (sem itens).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao preencher: " + ex.Message; }
    }

    private void AtualizarGridItens()
    {
        grdItens.DataSource = null;
        grdItens.DataSource = _itens.Select(i => new
        {
            i.ItNF,
            i.CdPro,
            DscPro = i.DscPro ?? "",
            i.QtdItNF,
            i.ValUniItNF,
            i.ValTotItNF,
            i.AliICMS,
            i.AliIPI,
            i.ValIPI,
            CdClaFis = i.CdClaFis ?? "",
            CdUndMed = i.CdUndMed ?? ""
        }).ToList();
    }

    private void CalcularTotais()
    {
        if (_calculandoTotais) return;
        _calculandoTotais = true;
        try
        {

        // Valor total produtos = soma do ValTotItNF de cada item
        var totPro = _itens.Sum(i => i.ValTotItNF);
        txtValTotPro.Text = totPro.ToString("N2");

        // Base de cálculo ICMS = valor total produtos
        var baseICMS = totPro;
        txtBaseCalICMS.Text = baseICMS.ToString("N2");

        // Valor ICMS = base * (aliquota media) / 100
        decimal valICMS = 0;
        if (_itens.Count > 0)
        {
            valICMS = _itens.Sum(i => i.ValTotItNF * (decimal)(i.AliICMS ?? 0) / 100m);
        }
        txtValICMS.Text = valICMS.ToString("N2");

        // Valor total IPI = soma do ValIPI de cada item
        var totIPI = _itens.Sum(i => i.ValIPI);
        txtValTotIPI.Text = totIPI.ToString("N2");

        // Valor total NF = Total Produtos + Frete + Seguro + Outras Desp + IPI - Desconto
        decimal valFrete = DataHelpers.ToDecimalOrZero(txtValFrete.Text);
        decimal valSeguro = DataHelpers.ToDecimalOrZero(txtValSeguro.Text);
        decimal outDesAce = DataHelpers.ToDecimalOrZero(txtOutDesAce.Text);
        decimal valDesc = DataHelpers.ToDecimalOrZero(txtValDesc.Text);

        var valTotNF = totPro + valFrete + valSeguro + outDesAce + totIPI - valDesc;
        txtValTotNF.Text = valTotNF.ToString("N2");
        }
        finally
        {
            _calculandoTotais = false;
        }
    }

    private void Gravar()
    {
        if (string.IsNullOrWhiteSpace(txtNumNF.Text))
        { MessageBox.Show("Informe o numero da NF.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
        if (!int.TryParse(txtNumNF.Text, out var numNF))
        { MessageBox.Show("Numero da NF invalido.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); txtNumNF.Focus(); return; }
        if (string.IsNullOrWhiteSpace(txtCdCli.Text))
        { MessageBox.Show("Informe o codigo do cliente.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
        if (_itens.Count == 0)
        { MessageBox.Show("A NF precisa ter pelo menos um item.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }

        try
        {
            var cab = new NotaFiscal
            {
                NF = numNF,
                SerieNF = txtSerieNF.Text,
                DatEmiNF = DateTime.TryParse(txtDatEmiNF.Text, out var de) ? de : DateTime.Now,
                ModNF = txtModNF.Text,
                NumPed = int.TryParse(txtNumPed.Text, out var np) ? np : null,
                CdCli = txtCdCli.Text.Trim(),
                RazSocCli = lblRazSocCli.Text,
                DatSaiNF = DateTime.TryParse(txtDatEmiNF.Text, out var ds) ? ds : DateTime.Now,
                BaseCalICMS = DataHelpers.ToDecimalOrZero(txtBaseCalICMS.Text),
                ValICMS = DataHelpers.ToDecimalOrZero(txtValICMS.Text),
                ValTotPro = DataHelpers.ToDecimalOrZero(txtValTotPro.Text),
                ValFrete = DataHelpers.ToDecimalOrZero(txtValFrete.Text),
                ValSeguro = DataHelpers.ToDecimalOrZero(txtValSeguro.Text),
                OutDesAce = DataHelpers.ToDecimalOrZero(txtOutDesAce.Text),
                ValTotIPI = DataHelpers.ToDecimalOrZero(txtValTotIPI.Text),
                ValDesc = DataHelpers.ToDecimalOrZero(txtValDesc.Text),
                ValTotNF = DataHelpers.ToDecimalOrZero(txtValTotNF.Text),
                CdStNF = 10,
                UserName = SessionManager.Ini.Usuario
            };

            foreach (var item in _itens) item.NF = cab.NF;
            _repo.GravarNotaFiscalCompletaViaProcedures(cab, _itens);

            MessageBox.Show("Nota Fiscal gravada com sucesso!", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
            NovaNF();
            CarregarGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao gravar: " + ex.Message, "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Excluir()
    {
        if (!int.TryParse(txtNumNF.Text, out var numNF)) return;
        if (MessageBox.Show($"Confirma exclusao da NF {numNF}?", "Crisflex",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        try
        {
            _repo.Excluir(numNF);
            MessageBox.Show("Nota Fiscal excluida.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        txtNumNF.Text = ""; txtSerieNF.Text = ""; txtDatEmiNF.Text = "";
        txtModNF.Text = ""; txtNumPed.Text = ""; txtCdCli.Text = "";
        lblRazSocCli.Text = "";
        txtValFrete.Text = ""; txtValSeguro.Text = ""; txtOutDesAce.Text = "";
        txtValDesc.Text = "";
        txtBaseCalICMS.Text = ""; txtValICMS.Text = ""; txtValTotIPI.Text = "";
        txtValTotPro.Text = ""; txtValTotNF.Text = "";
        _itens.Clear();
        AtualizarGridItens();
        txtNumNF.Focus();
        CarregarGrid();
    }

    private void Navegar(int passos)
    {
        int num = int.TryParse(txtNumNF.Text, out var n) ? n : 0;
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(num, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(num == 0 ? 999999 : num, passos < -1 ? -passos - 1 : 0);

            if (lista.Count > 0)
                PreencherNF(lista[0]);
            else
                stbLabel.Text = "Fim da selecao.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }
}
