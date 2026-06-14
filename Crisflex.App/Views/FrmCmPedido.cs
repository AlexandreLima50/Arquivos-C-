using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmCmPedido : Form
{
    private readonly PedidoRepository _repo = new();
    private readonly ClienteRepository _cliRepo = new();
    private ThemeManager.ThemeType _currentTheme;

    private ToolStrip tspToolbar = null!;
    private ToolStripButton btnGravar = null!, btnLimpar = null!, btnExcluir = null!, btnSair = null!;
    private ToolStripButton btnAv1 = null!, btnAv2 = null!, btnAv3 = null!, btnAv4 = null!;

    private TextBox txtNumPed = null!, txtDataPed = null!, txtCdCli = null!, txtNumPedCli = null!;
    private TextBox txtNumPecaCli = null!, txtDscPro = null!, txtCdStPed = null!, txtDscStPed = null!;
    private TextBox txtDataEnt = null!, txtQtdPed = null!, txtQtdProc = null!, txtQtdEnt = null!, txtQtdSaldo = null!;
    private TextBox txtUserName = null!, txtDataHora = null!, txtBusca = null!;
    private ComboBox cbCdPro = null!;
    private Label lblRazSocCli = null!;
    private GroupBox fraPedido = null!, fraGrid = null!;
    private DataGridView grdPedidos = null!;
    private Button btnBusca = null!;
    private StatusStrip stbBar = null!;
    private ToolStripStatusLabel stbLabel = null!;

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
        ClientSize = new Size(900, 610);
        Font = new Font("Tahoma", 8.25f, FontStyle.Regular);
        KeyPress += (_, e) =>
        {
            if (e.KeyChar == 13)
            {
                e.Handled = true;
                SelectNextControl(ActiveControl, true, true, true, true);
            }
        };
        ResumeLayout(false);
        PerformLayout();

        BuildToolbar();
        BuildPedido();
        BuildGrid();
        BuildStatusBar();
        ApplyThemeNow();

        Shown += (_, _) =>
        {
            ApplyThemeNow();
            CarregarGrid();
            txtNumPed.Focus();
        };
    }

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
                    dg.BorderStyle = th == ThemeManager.Dark ? BorderStyle.None : BorderStyle.FixedSingle;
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
                    ctrl.BackColor = th.BackColor;
                    ctrl.ForeColor = th.ForeColor;
                    break;
            }

            if (ctrl is not DataGridView)
                AplicaTemaRecursivo(ctrl, th);
        }
    }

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

    private static TextBox MkTxt(int x, int y, int w, int max, string tag = "")
    {
        var t = new TextBox
        {
            Location = new Point(x, y),
            Width = w,
            Height = 22,
            MaxLength = max,
            Tag = tag,
            BorderStyle = BorderStyle.FixedSingle
        };
        t.GotFocus += (_, _) => t.SelectAll();
        return t;
    }

    private static Label MkLbl(int x, int y, int w, string txt)
    {
        return new Label
        {
            Location = new Point(x, y),
            Width = w,
            Height = 22,
            Text = txt,
            TextAlign = ContentAlignment.MiddleRight
        };
    }

    private void BuildPedido()
    {
        fraPedido = new GroupBox
        {
            Text = "Pedido",
            Location = new Point(4, 30),
            Size = new Size(884, 260),
            FlatStyle = FlatStyle.Flat
        };

        int y = 24;
        fraPedido.Controls.Add(MkLbl(8, y, 80, "Pedido :"));
        txtNumPed = MkTxt(92, y, 90, 10, "S");
        txtNumPed.Leave += (_, _) => BuscarPedido();
        fraPedido.Controls.Add(txtNumPed);

        fraPedido.Controls.Add(MkLbl(210, y, 80, "Data :"));
        txtDataPed = MkTxt(294, y, 105, 10, "S");
        txtDataPed.Leave += (_, _) => ValidarData(txtDataPed);
        fraPedido.Controls.Add(txtDataPed);

        fraPedido.Controls.Add(MkLbl(430, y, 80, "Status :"));
        txtCdStPed = MkTxt(514, y, 50, 4, "S");
        txtCdStPed.Text = "10";
        fraPedido.Controls.Add(txtCdStPed);
        txtDscStPed = MkTxt(570, y, 170, 30);
        txtDscStPed.ReadOnly = true;
        txtDscStPed.Text = "ABERTO";
        fraPedido.Controls.Add(txtDscStPed);

        y += 34;
        fraPedido.Controls.Add(MkLbl(8, y, 80, "Cliente :"));
        txtCdCli = MkTxt(92, y, 90, 5, "S");
        txtCdCli.Leave += (_, _) => BuscarCliente();
        fraPedido.Controls.Add(txtCdCli);
        lblRazSocCli = new Label
        {
            Location = new Point(192, y),
            Width = 520,
            Height = 22,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Tahoma", 8.25f, FontStyle.Bold)
        };
        fraPedido.Controls.Add(lblRazSocCli);

        y += 34;
        fraPedido.Controls.Add(MkLbl(8, y, 80, "Ped. Cliente :"));
        txtNumPedCli = MkTxt(92, y, 180, 20, "S");
        fraPedido.Controls.Add(txtNumPedCli);

        fraPedido.Controls.Add(MkLbl(300, y, 90, "Peca Cliente :"));
        txtNumPecaCli = MkTxt(394, y, 180, 40, "S");
        fraPedido.Controls.Add(txtNumPecaCli);

        y += 34;
        fraPedido.Controls.Add(MkLbl(8, y, 80, "Produto :"));
        cbCdPro = new ComboBox
        {
            Location = new Point(92, y),
            Width = 140,
            Height = 22,
            DropDownStyle = ComboBoxStyle.DropDown,
            FlatStyle = FlatStyle.Flat
        };
        cbCdPro.Leave += (_, _) => BuscarProduto();
        fraPedido.Controls.Add(cbCdPro);

        txtDscPro = MkTxt(238, y, 460, 100);
        txtDscPro.ReadOnly = true;
        fraPedido.Controls.Add(txtDscPro);

        y += 34;
        fraPedido.Controls.Add(MkLbl(8, y, 80, "Entrega :"));
        txtDataEnt = MkTxt(92, y, 105, 10, "S");
        txtDataEnt.Leave += (_, _) => ValidarData(txtDataEnt);
        fraPedido.Controls.Add(txtDataEnt);

        fraPedido.Controls.Add(MkLbl(230, y, 80, "Qtd Pedido :"));
        txtQtdPed = MkTxt(314, y, 100, 15, "N");
        txtQtdPed.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "D");
        txtQtdPed.Leave += (_, _) => AtualizarSaldoPelaQuantidade();
        fraPedido.Controls.Add(txtQtdPed);

        fraPedido.Controls.Add(MkLbl(448, y, 80, "Qtd Entr. :"));
        txtQtdEnt = MkTxt(532, y, 100, 15, "N");
        txtQtdEnt.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "D");
        fraPedido.Controls.Add(txtQtdEnt);

        y += 34;
        fraPedido.Controls.Add(MkLbl(8, y, 80, "Estoque :"));
        txtQtdProc = MkTxt(92, y, 100, 15, "N");
        txtQtdProc.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "D");
        fraPedido.Controls.Add(txtQtdProc);

        fraPedido.Controls.Add(MkLbl(230, y, 80, "Qtd Saldo :"));
        txtQtdSaldo = MkTxt(314, y, 100, 15, "N");
        txtQtdSaldo.KeyPress += (_, e) => e.KeyChar = DataHelpers.FiltrarTeclaNumerica(e.KeyChar, "D");
        fraPedido.Controls.Add(txtQtdSaldo);

        y += 34;
        fraPedido.Controls.Add(MkLbl(8, y, 80, "Usuario :"));
        txtUserName = MkTxt(92, y, 150, 20);
        txtUserName.ReadOnly = true;
        fraPedido.Controls.Add(txtUserName);

        fraPedido.Controls.Add(MkLbl(270, y, 80, "Alterado :"));
        txtDataHora = MkTxt(354, y, 145, 20);
        txtDataHora.ReadOnly = true;
        fraPedido.Controls.Add(txtDataHora);

        Controls.Add(fraPedido);
    }

    private void BuildGrid()
    {
        fraGrid = new GroupBox
        {
            Text = "",
            Location = new Point(4, 296),
            Size = new Size(884, 260),
            FlatStyle = FlatStyle.Flat
        };

        fraGrid.Controls.Add(new Label { Text = "Busca :", Location = new Point(8, 18), Size = new Size(50, 22) });
        txtBusca = MkTxt(60, 16, 320, 100);
        txtBusca.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) CarregarGrid(); };
        fraGrid.Controls.Add(txtBusca);

        btnBusca = new Button
        {
            Text = "Buscar",
            Location = new Point(390, 14),
            Size = new Size(65, 25),
            FlatStyle = FlatStyle.Flat
        };
        btnBusca.Click += (_, _) => CarregarGrid();
        fraGrid.Controls.Add(btnBusca);

        var gridBorder = new Panel
        {
            Tag = "GridBorder",
            Location = new Point(8, 46),
            Size = new Size(866, 204),
            Padding = new Padding(1)
        };

        grdPedidos = new DataGridView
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
        grdPedidos.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "NumPed", HeaderText = "Pedido", Width = 65, DataPropertyName = "NumPed" },
            new DataGridViewTextBoxColumn { Name = "DataPed", HeaderText = "Data", Width = 85, DataPropertyName = "DataPed", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } },
            new DataGridViewTextBoxColumn { Name = "CdCli", HeaderText = "Cliente", Width = 60, DataPropertyName = "CdCli" },
            new DataGridViewTextBoxColumn { Name = "RazSocCli", HeaderText = "Razao Social", Width = 220, DataPropertyName = "RazSocCli" },
            new DataGridViewTextBoxColumn { Name = "CdPro", HeaderText = "Produto", Width = 90, DataPropertyName = "CdPro" },
            new DataGridViewTextBoxColumn { Name = "DscPro", HeaderText = "Descricao", Width = 190, DataPropertyName = "DscPro" },
            new DataGridViewTextBoxColumn { Name = "QtdPed", HeaderText = "Qtd Ped.", Width = 75, DataPropertyName = "QtdPed", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "QtdSaldo", HeaderText = "Saldo", Width = 75, DataPropertyName = "QtdSaldo", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } }
        );
        grdPedidos.CellDoubleClick += (_, e) => CarregarPedidoDoGrid(e.RowIndex);
        gridBorder.Controls.Add(grdPedidos);
        fraGrid.Controls.Add(gridBorder);
        Controls.Add(fraGrid);
    }

    private void BuildStatusBar()
    {
        stbBar = new StatusStrip { SizingGrip = false };
        stbLabel = new ToolStripStatusLabel { Spring = true, Text = "Pronto", TextAlign = ContentAlignment.MiddleLeft };
        stbBar.Items.Add(stbLabel);
        Controls.Add(stbBar);
    }

    private void BuscarPedido()
    {
        if (string.IsNullOrWhiteSpace(txtNumPed.Text)) return;
        if (!int.TryParse(txtNumPed.Text, out var numPed))
        {
            MarcarInvalido(txtNumPed);
            return;
        }

        try
        {
            var p = _repo.BuscarPorNumero(numPed);
            if (p is not null)
                PreencherPedido(p);
            else
                NovoPedido(numPed);
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarCliente()
    {
        if (string.IsNullOrWhiteSpace(txtCdCli.Text))
        {
            lblRazSocCli.Text = "";
            return;
        }

        try
        {
            var c = _cliRepo.BuscarPorCodigo(txtCdCli.Text.Trim());
            if (c is null)
            {
                lblRazSocCli.Text = "CLIENTE NAO ENCONTRADO";
                MarcarInvalido(txtCdCli);
                return;
            }

            RestaurarCampo(txtCdCli);
            lblRazSocCli.Text = c.RazSocCli ?? "";
            CarregarProdutosCliente(txtCdCli.Text.Trim());

            if (txtCdCli.Text.Trim() == "71" && !string.IsNullOrWhiteSpace(c.TxNumPedCli))
                txtNumPedCli.Text = c.TxNumPedCli;
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void CarregarProdutosCliente(string cdCli)
    {
        cbCdPro.Items.Clear();
        foreach (var cdPro in _repo.ListarProdutosDoCliente(cdCli))
            cbCdPro.Items.Add(cdPro);
    }

    private void BuscarProduto()
    {
        if (string.IsNullOrWhiteSpace(cbCdPro.Text)) return;

        try
        {
            var p = _repo.BuscarProdutoDoPedido(cbCdPro.Text.Trim(), txtCdCli.Text.Trim());
            if (p is null)
            {
                txtDscPro.Text = "PRODUTO NAO ENCONTRADO";
                cbCdPro.BackColor = Color.Red;
                cbCdPro.ForeColor = Color.White;
                return;
            }

            cbCdPro.BackColor = ThemeManager.GetTheme(_currentTheme).ComboBoxBackColor;
            cbCdPro.ForeColor = ThemeManager.GetTheme(_currentTheme).ComboBoxForeColor;
            txtDscPro.Text = p.DscPro ?? "";
            txtNumPecaCli.Text = p.NumPecaPro ?? "";
            if (txtCdCli.Text.Trim() == "188")
                txtNumPedCli.Text = p.xPed ?? txtNumPedCli.Text;

            var estoque = _repo.BuscarEstoqueProduto(cbCdPro.Text.Trim());
            txtQtdProc.Text = estoque?.ToString("N0") ?? "";

            if (string.IsNullOrWhiteSpace(p.NumPecaPro))
                stbLabel.Text = "Numero da peca do cliente em branco no cadastro de produtos.";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void NovoPedido(int? numeroInformado = null)
    {
        try
        {
            var numero = numeroInformado ?? _repo.ObterProximoNumero();
            LimparCampos(false);
            txtNumPed.Text = numero.ToString();
            txtDataPed.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtCdStPed.Text = "10";
            txtDscStPed.Text = "ABERTO";
            txtUserName.Text = SessionManager.Ini.Usuario;
            txtCdCli.Focus();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void PreencherPedido(Pedido p)
    {
        txtNumPed.Text = p.NumPed.ToString();
        txtDataPed.Text = p.DataPed?.ToString("dd/MM/yyyy") ?? "";
        txtCdCli.Text = p.CdCli ?? "";
        lblRazSocCli.Text = p.RazSocCli ?? "";
        txtNumPedCli.Text = p.NumPedCli ?? "";
        txtNumPecaCli.Text = p.NumPecaCli ?? "";
        cbCdPro.Text = p.CdPro ?? "";
        txtDscPro.Text = p.DscPro ?? "";
        txtCdStPed.Text = (p.CdStPed ?? 10).ToString();
        txtDscStPed.Text = (p.CdStPed ?? 10) == 10 ? "ABERTO" : "";
        txtDataEnt.Text = p.DataEnt?.ToString("dd/MM/yyyy") ?? "";
        txtQtdPed.Text = p.QtdPed?.ToString("N0") ?? "";
        txtQtdEnt.Text = p.QtdEnt?.ToString("N0") ?? "";
        txtQtdProc.Text = p.QtdProc?.ToString("N0") ?? "";
        txtQtdSaldo.Text = p.QtdSaldo?.ToString("N0") ?? "";
        txtUserName.Text = p.UserName ?? "";
        txtDataHora.Text = p.DataHora?.ToString("dd/MM/yyyy HH:mm") ?? "";

        if (!string.IsNullOrWhiteSpace(txtCdCli.Text))
            CarregarProdutosCliente(txtCdCli.Text.Trim());

        stbLabel.Text = $"Pedido {p.NumPed} carregado.";
    }

    private void CarregarPedidoDoGrid(int rowIndex)
    {
        if (rowIndex < 0 || grdPedidos.Rows.Count == 0) return;
        if (!int.TryParse(grdPedidos.Rows[rowIndex].Cells["NumPed"].Value?.ToString(), out var numPed)) return;
        var p = _repo.BuscarPorNumero(numPed);
        if (p is not null) PreencherPedido(p);
    }

    private void CarregarGrid()
    {
        try
        {
            var lista = string.IsNullOrWhiteSpace(txtBusca.Text)
                ? _repo.ListarTodos()
                : _repo.Buscar(txtBusca.Text.Trim());

            grdPedidos.DataSource = null;
            grdPedidos.DataSource = lista;
            stbLabel.Text = $"{lista.Count} registro(s).";
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao buscar: " + ex.Message; }
    }

    private void Gravar()
    {
        if (!int.TryParse(txtNumPed.Text, out var numPed))
        {
            MessageBox.Show("Informe o numero do pedido.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtNumPed.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(txtCdCli.Text))
        {
            MessageBox.Show("Informe o cliente.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtCdCli.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(txtNumPecaCli.Text))
        {
            MessageBox.Show("Numero da peca do cliente em branco, atualize no cadastro de produtos.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtNumPecaCli.Focus();
            return;
        }
        if (!DateTime.TryParse(txtDataEnt.Text, out var dataEnt))
        {
            MessageBox.Show("Data de entrega invalida.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtDataEnt.Focus();
            return;
        }
        if (!DataHelpers.TryParseDouble(txtQtdPed.Text, out var qtdPed))
        {
            MessageBox.Show("Quantidade invalida.", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            txtQtdPed.Focus();
            return;
        }

        try
        {
            var pedido = new Pedido
            {
                NumPed = numPed,
                CdCli = txtCdCli.Text.Trim(),
                NumPedCli = txtNumPedCli.Text.Trim(),
                NumPecaCli = txtNumPecaCli.Text.Trim(),
                CdPro = cbCdPro.Text.Trim(),
                CdStPed = int.TryParse(txtCdStPed.Text, out var st) ? st : 10,
                DataPed = DateTime.TryParse(txtDataPed.Text, out var dataPed) ? dataPed : DateTime.Now,
                DataEnt = dataEnt,
                QtdPed = qtdPed,
                QtdProc = DataHelpers.ToNullableDouble(txtQtdProc.Text) ?? 0,
                QtdSaldo = DataHelpers.ToNullableDouble(txtQtdSaldo.Text) ?? qtdPed,
                UserName = SessionManager.Ini.Usuario
            };

            _repo.Gravar(pedido);
            MessageBox.Show("Pedido gravado com sucesso!", "Crisflex", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparTela();
            NovoPedido();
            CarregarGrid();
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
        LimparCampos(true);
        CarregarGrid();
    }

    private void LimparCampos(bool limparNumero)
    {
        foreach (Control c in ValidationHelpers.TodosControles(this))
        {
            if (c is TextBox tb && (limparNumero || tb != txtNumPed))
                tb.Text = "";
        }
        cbCdPro.Text = "";
        cbCdPro.Items.Clear();
        lblRazSocCli.Text = "";
        txtNumPed.Focus();
    }

    private void Navegar(int passos)
    {
        var num = int.TryParse(txtNumPed.Text, out var n) ? n : 0;
        try
        {
            var lista = passos > 0
                ? _repo.ListarAPartir(num, passos > 1 ? passos - 1 : 0)
                : _repo.ListarAte(num == 0 ? 999999999 : num, passos < -1 ? -passos - 1 : 0);

            if (lista.Count > 0)
                PreencherPedido(lista[0]);
            else
                stbLabel.Text = "Fim da selecao.";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void ValidarData(TextBox campo)
    {
        if (string.IsNullOrWhiteSpace(campo.Text)) return;
        if (DateTime.TryParse(campo.Text, out _))
            RestaurarCampo(campo);
        else
            MarcarInvalido(campo);
    }

    private void AtualizarSaldoPelaQuantidade()
    {
        if (DataHelpers.TryParseDouble(txtQtdPed.Text, out var qtd))
        {
            txtQtdPed.Text = qtd.ToString("N0");
            if (string.IsNullOrWhiteSpace(txtQtdSaldo.Text))
                txtQtdSaldo.Text = qtd.ToString("N0");
        }
        else if (!string.IsNullOrWhiteSpace(txtQtdPed.Text))
        {
            MarcarInvalido(txtQtdPed);
        }
    }

    private void MarcarInvalido(Control c)
    {
        c.BackColor = Color.Red;
        c.ForeColor = Color.White;
    }

    private void RestaurarCampo(Control c)
    {
        var th = ThemeManager.GetTheme(_currentTheme);
        c.BackColor = c is ComboBox ? th.ComboBoxBackColor : th.TextBoxBackColor;
        c.ForeColor = c is ComboBox ? th.ComboBoxForeColor : th.TextBoxForeColor;
    }
}
