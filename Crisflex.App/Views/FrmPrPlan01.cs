using Crisflex.App.Repositories;

namespace Crisflex.App.Views;

public partial class FrmPrPlan01 : Form
{
    private readonly PlanejamentoProducaoRepository _repo = new();

    public FrmPrPlan01()
    {
        InitializeComponent();
        SubstituirAbasNativas();
        ConfigurarColunas();
        VincularEventos();

        Load += async (_, _) =>
        {
            await CarregarCombos();
            await CarregarPedidos();
            await CarregarPlanejamento();
            cbCdCli.Focus();
        };
    }

    private void SubstituirAbasNativas()
    {
        var host = new Panel
        {
            Name = "pnlPlanejamentoHost",
            Location = tabPlanejamento.Location,
            Size = tabPlanejamento.Size,
            BackColor = BackColor,
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };

        var btnPedidosTab = CriarBotaoAba("Pedidos", 0);
        var btnPrPlanTab = CriarBotaoAba("PrPlan", 70);
        var pageArea = new Panel
        {
            Name = "pnlPlanejamentoPageArea",
            Location = new Point(0, 24),
            Size = new Size(host.Width, host.Height - 24),
            BackColor = BackColor
        };

        tabPedidos.Controls.Remove(pnlPedidoGrid);
        tabPrPlan.Controls.Remove(pnlPlanejamentoGrid);

        pnlPedidoGrid.Location = new Point(0, 0);
        pnlPedidoGrid.Size = pageArea.ClientSize;
        pnlPedidoGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        pnlPlanejamentoGrid.Location = new Point(0, 0);
        pnlPlanejamentoGrid.Size = pageArea.ClientSize;
        pnlPlanejamentoGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlPlanejamentoGrid.Visible = false;

        grdPedido.ScrollBars = ScrollBars.Vertical;
        grdPlanejamento.ScrollBars = ScrollBars.Vertical;

        pageArea.Controls.Add(pnlPlanejamentoGrid);
        pageArea.Controls.Add(pnlPedidoGrid);
        host.Controls.Add(btnPedidosTab);
        host.Controls.Add(btnPrPlanTab);
        host.Controls.Add(pageArea);

        void Selecionar(bool pedidos)
        {
            pnlPedidoGrid.Visible = pedidos;
            pnlPlanejamentoGrid.Visible = !pedidos;
            btnPedidosTab.BackColor = pedidos ? Color.FromArgb(48, 53, 61) : Color.FromArgb(32, 36, 42);
            btnPrPlanTab.BackColor = pedidos ? Color.FromArgb(32, 36, 42) : Color.FromArgb(48, 53, 61);
        }

        btnPedidosTab.Click += (_, _) => Selecionar(true);
        btnPrPlanTab.Click += (_, _) => Selecionar(false);

        Controls.Remove(tabPlanejamento);
        tabPlanejamento.Dispose();
        Controls.Add(host);
        host.BringToFront();
        Selecionar(true);
    }

    private static Button CriarBotaoAba(string texto, int left)
    {
        var button = new Button
        {
            Text = texto,
            Location = new Point(left, 0),
            Size = new Size(70, 24),
            FlatStyle = FlatStyle.Flat,
            TabStop = false
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(55, 60, 68);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 53, 61);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 78, 88);
        return button;
    }

    private void ConfigurarColunas()
    {
        grdPedido.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "NumPed", HeaderText = "Pedido", DataPropertyName = "NumPed", Width = 70 },
            new DataGridViewTextBoxColumn { Name = "NumPedCli", HeaderText = "Pedido Cliente", DataPropertyName = "NumPedCli", Width = 90 },
            new DataGridViewTextBoxColumn { Name = "CdCli", HeaderText = "Cliente", DataPropertyName = "CdCli", Width = 65 },
            new DataGridViewTextBoxColumn { Name = "RazSocCli", HeaderText = "Razao Social", DataPropertyName = "RazSocCli", Width = 170 },
            new DataGridViewTextBoxColumn { Name = "CdPro", HeaderText = "Produto", DataPropertyName = "CdPro", Width = 95 },
            new DataGridViewTextBoxColumn { Name = "DscPro", HeaderText = "Descricao", DataPropertyName = "DscPro", Width = 220 },
            new DataGridViewTextBoxColumn { Name = "NumPecaPro", HeaderText = "Produto Cliente", DataPropertyName = "NumPecaPro", Width = 110 },
            new DataGridViewTextBoxColumn { Name = "DataPed", HeaderText = "Dt.Pedido", DataPropertyName = "DataPed", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yy" } },
            new DataGridViewTextBoxColumn { Name = "DataEnt", HeaderText = "Previsao Entrega", DataPropertyName = "DataEnt", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yy" } },
            new DataGridViewTextBoxColumn { Name = "QtdPed", HeaderText = "Qtd Pedido", DataPropertyName = "QtdPed", Width = 90 },
            new DataGridViewTextBoxColumn { Name = "QtdEnt", HeaderText = "Qtd Entregue", DataPropertyName = "QtdEnt", Width = 90 },
            new DataGridViewTextBoxColumn { Name = "QtdSaldo", HeaderText = "Qtd Saldo", DataPropertyName = "QtdSaldo", Width = 90 }
        );

        grdPlanejamento.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Tipo", HeaderText = "Tipo", DataPropertyName = "Tipo", Width = 130 },
            new DataGridViewTextBoxColumn { Name = "CdOpe", HeaderText = "Oper.", DataPropertyName = "CdOpe", Width = 55 },
            new DataGridViewTextBoxColumn { Name = "Cliente", HeaderText = "Cliente", DataPropertyName = "Cliente", Width = 70 },
            new DataGridViewTextBoxColumn { Name = "Produto", HeaderText = "Produto", DataPropertyName = "Produto", Width = 95 },
            new DataGridViewTextBoxColumn { Name = "Descricao", HeaderText = "Descricao", DataPropertyName = "Descricao", Width = 210 },
            new DataGridViewTextBoxColumn { Name = "Saldo_Pedido", HeaderText = "Saldo Pedido", DataPropertyName = "Saldo_Pedido", Width = 95 },
            new DataGridViewTextBoxColumn { Name = "Estoque", HeaderText = "Estoque", DataPropertyName = "Estoque", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "EstoqueExp", HeaderText = "Estoque Exp", DataPropertyName = "EstoqueExp", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "Cav", HeaderText = "Cav", DataPropertyName = "Cav", Width = 55 },
            new DataGridViewTextBoxColumn { Name = "Massa", HeaderText = "Massa", DataPropertyName = "Massa", Width = 85 },
            new DataGridViewTextBoxColumn { Name = "TempoOpe", HeaderText = "Tempo Ope", DataPropertyName = "TempoOpe", Width = 85, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "DataEnt", HeaderText = "Data Ent", DataPropertyName = "DataEnt", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yy" } }
        );
    }

    private void VincularEventos()
    {
        btnProcessar.Click += async (_, _) => await ProcessarSelecionado();
        btnLimpar.Click += async (_, _) => await Limpar();
        btnSair.Click += (_, _) => Close();
        btnPedidos.Click += async (_, _) => await CarregarPedidos();

        btnExtrudado.Click += async (_, _) => await ProcessarOperacao("EXTRUDADOS", "040");
        btnPrensado.Click += async (_, _) => await ProcessarOperacao("PRENSADO", "050");
        btnCorte.Click += async (_, _) => await ProcessarOperacao("CORTE", "060");
        btnMaqCorte.Click += async (_, _) => await ProcessarOperacao("MAQ.CORTE", "060");
        btnColagem.Click += async (_, _) => await ProcessarOperacao("COLAGEM", "070");
        btnAplFita.Click += async (_, _) => await ProcessarOperacao("APLFITA", "075");
        btnInspPrens.Click += async (_, _) => await ProcessarOperacao("INSP.PRENSADOS", "080");

        cbCdCli.LostFocus += (_, _) => BuscarCliente();
        cbCdPro.LostFocus += (_, _) => BuscarProduto();
        cbNumPecaPro.LostFocus += (_, _) => BuscarProdutoPorNumeroPeca();
        txtSubProcesso.LostFocus += (_, _) => BuscarSubProcesso();

        KeyPress += (_, e) =>
        {
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
                e.Handled = true;
            }
        };
    }

    private async Task CarregarCombos()
    {
        try
        {
            var clientes = await Task.Run(_repo.ListarClientesAtivos);
            cbCdCli.Items.Clear();
            cbCdCli.Items.Add("");
            cbCdCli.Items.AddRange(clientes.Cast<object>().ToArray());

            var produtos = await Task.Run(_repo.ListarProdutosAtivos);
            cbCdPro.Items.Clear();
            cbCdPro.Items.Add("");
            cbCdPro.Items.AddRange(produtos.Cast<object>().ToArray());

            var chapas = await Task.Run(_repo.ListarChapas);
            cbChapa.Items.Clear();
            cbChapa.Items.Add("");
            cbChapa.Items.AddRange(chapas.Cast<object>().ToArray());
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao carregar combos: " + ex.Message;
        }
    }

    private PlanejamentoFiltro CriarFiltro()
    {
        return new PlanejamentoFiltro
        {
            CdCli = string.IsNullOrWhiteSpace(cbCdCli.Text) ? null : cbCdCli.Text.Trim(),
            CdPro = string.IsNullOrWhiteSpace(cbCdPro.Text) ? null : cbCdPro.Text.Trim(),
            DataInicial = DateTime.TryParse(txtDtPrevIni.Text, out var ini) ? ini : null,
            DataFinal = DateTime.TryParse(txtDtPrevFim.Text, out var fim) ? fim : null,
            OrdenarPorCliente = rbCliente.Checked
        };
    }

    private async Task CarregarPedidos()
    {
        try
        {
            stbLabel.Text = "Aguarde... Pedidos";
            var lista = await Task.Run(() => _repo.ListarPedidosPendentes(CriarFiltro()));
            grdPedido.DataSource = null;
            grdPedido.DataSource = lista;
            stbLabel.Text = $"{lista.Count} pedido(s) pendente(s).";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao carregar pedidos: " + ex.Message;
        }
    }

    private async Task CarregarPlanejamento()
    {
        try
        {
            var lista = await Task.Run(_repo.ListarPlanejamento);
            grdPlanejamento.DataSource = null;
            grdPlanejamento.DataSource = lista;
            lblCarregamento.Text = "";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao carregar planejamento: " + ex.Message;
        }
    }

    private async Task ProcessarSelecionado()
    {
        await ProcessarOperacao("EXTRUDADOS", "040");
    }

    private async Task ProcessarOperacao(string tipo, string operacao)
    {
        try
        {
            if (!chkProgramado.Checked)
            {
                MessageBox.Show("Marque Programado para gerar o planejamento.", "Planejamento",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblCarregamento.Text = "Aguarde...";
            var inseridos = await Task.Run(() => _repo.MontarPlanejamento(tipo, operacao, CriarFiltro()));
            await CarregarPlanejamento();
            stbLabel.Text = $"{inseridos} registro(s) gerado(s) em PrPlan para {tipo}.";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao processar: " + ex.Message;
        }
        finally
        {
            lblCarregamento.Text = "";
        }
    }

    private async Task Limpar()
    {
        cbCdCli.Text = "";
        txtRazSocCli.Text = "";
        cbCdPro.Text = "";
        txtDscPro.Text = "";
        cbNumPecaPro.Text = "";
        txtDtPrevIni.Text = "";
        txtDtPrevFim.Text = "";
        txtSubProcesso.Text = "";
        txtSubProcessoDsc.Text = "";
        txtNomeFunc.Text = "";
        cbChapa.Text = "";
        await CarregarPedidos();
        await CarregarPlanejamento();
    }

    private void BuscarCliente()
    {
        if (string.IsNullOrWhiteSpace(cbCdCli.Text))
        {
            txtRazSocCli.Text = "";
            return;
        }

        try
        {
            var cliente = _repo.BuscarCliente(cbCdCli.Text.Trim());
            txtRazSocCli.Text = cliente?.RazSocCli ?? "";
            if (cliente is null)
                stbLabel.Text = "Cliente nao cadastrado.";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao buscar cliente: " + ex.Message;
        }
    }

    private void BuscarProduto()
    {
        if (string.IsNullOrWhiteSpace(cbCdPro.Text))
        {
            txtDscPro.Text = "";
            return;
        }

        try
        {
            var produto = _repo.BuscarProduto(cbCdPro.Text.Trim(), cbCdCli.Text.Trim());
            AplicarProduto(produto);
            if (produto is null)
                stbLabel.Text = "Produto nao cadastrado.";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao buscar produto: " + ex.Message;
        }
    }

    private void BuscarProdutoPorNumeroPeca()
    {
        if (string.IsNullOrWhiteSpace(cbNumPecaPro.Text))
            return;

        try
        {
            var produto = _repo.BuscarProdutoPorNumeroPeca(cbNumPecaPro.Text.Trim(), cbCdCli.Text.Trim());
            AplicarProduto(produto);
            if (produto is null)
                stbLabel.Text = "Produto cliente nao cadastrado.";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao buscar produto: " + ex.Message;
        }
    }

    private void AplicarProduto(ProdutoPlanejamento? produto)
    {
        if (produto is null)
        {
            txtDscPro.Text = "";
            txtSubProcesso.Text = "";
            txtSubProcessoDsc.Text = "";
            return;
        }

        cbCdPro.Text = produto.CdPro;
        txtDscPro.Text = produto.DscPro ?? "";
        cbNumPecaPro.Text = produto.NumPecaPro ?? "";
        txtSubProcesso.Text = produto.SubProcesso?.ToString() ?? "";
        BuscarSubProcesso();
    }

    private void BuscarSubProcesso()
    {
        if (!int.TryParse(txtSubProcesso.Text, out var subProcesso) || subProcesso <= 0)
        {
            txtSubProcessoDsc.Text = "";
            return;
        }

        try
        {
            var item = _repo.BuscarSubProcesso(subProcesso);
            txtSubProcessoDsc.Text = item?.SubProcessoDsc ?? "";
        }
        catch (Exception ex)
        {
            stbLabel.Text = "Erro ao buscar subprocesso: " + ex.Message;
        }
    }
}
