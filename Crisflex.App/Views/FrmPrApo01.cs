using Crisflex.App.Repositories;
using Crisflex.App.Services;
using Crisflex.App.Infrastructure;

namespace Crisflex.App.Views;

public partial class FrmPrApo01 : Form
{
    private readonly ApontamentoRepository _repo = new();
    private ThemeManager.ThemeType _currentTheme;

    public FrmPrApo01()
    {
        _currentTheme = ThemeManager.LoadTheme();
        InitializeComponent();
        ConfigurarColunasGrid();
        VincularEventos();
        Load += async (_, _) =>
        {
            Novo();
            await CarregarGridDoDia();
            txtChapa.Focus();
        };
    }

    #region Configuração

    private void ConfigurarColunasGrid()
    {
        grdApontamentos.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "NumApo", HeaderText = "Nº", Width = 60, DataPropertyName = "NumApo" },
            new DataGridViewTextBoxColumn { Name = "ApoEnt", HeaderText = "Data", Width = 130, DataPropertyName = "ApoEnt", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
            new DataGridViewTextBoxColumn { Name = "Chapa", HeaderText = "Chapa", Width = 70, DataPropertyName = "Chapa" },
            new DataGridViewTextBoxColumn { Name = "NomeFunc", HeaderText = "Operador", Width = 150, DataPropertyName = "NomeFunc" },
            new DataGridViewTextBoxColumn { Name = "CdPro", HeaderText = "Produto", Width = 90, DataPropertyName = "CdPro" },
            new DataGridViewTextBoxColumn { Name = "DscPro", HeaderText = "Descrição", Width = 180, DataPropertyName = "DscPro" },
            new DataGridViewTextBoxColumn { Name = "QtdProd", HeaderText = "Qtde", Width = 90, DataPropertyName = "QtdProd", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "CdSet", HeaderText = "Setor", Width = 70, DataPropertyName = "CdSet" }
        );
    }

    private void VincularEventos()
    {
        btnNovo.Click += (_, _) => Novo();
        btnGravar.Click += async (_, _) => await Gravar();
        btnLimpar.Click += (_, _) => LimparTela();
        btnExcluir.Click += async (_, _) => await Excluir();
        btnSair.Click += (_, _) => Close();
        btnAv1.Click += (_, _) => Navegar(-5);
        btnAv2.Click += (_, _) => Navegar(-1);
        btnAv3.Click += (_, _) => Navegar(1);
        btnAv4.Click += (_, _) => Navegar(5);

        // Lose focus nos campos de código -> valida e preenche descrição
        txtChapa.LostFocus += (_, _) => BuscarFuncionario();
        txtCdPro.LostFocus += (_, _) => BuscarProduto();
        txtCdOperacao.LostFocus += (_, _) => BuscarOperacao();
        txtCdSet.LostFocus += (_, _) => BuscarSetor();

        // Enter no grid -> carrega registro selecionado
        grdApontamentos.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && grdApontamentos.CurrentRow?.DataBoundItem is ApontamentoProducao apo)
                CarregarRegistro(apo);
        };
        grdApontamentos.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && grdApontamentos.Rows[e.RowIndex].DataBoundItem is ApontamentoProducao apo)
                CarregarRegistro(apo);
        };

        // Enter -> Tab
        KeyPress += (_, e) => { if (e.KeyChar == 13) { SendKeys.Send("{TAB}"); e.Handled = true; } };
    }

    #endregion

    #region Buscas / Validações

    private void BuscarFuncionario()
    {
        if (!int.TryParse(txtChapa.Text.Trim(), out var chapa) || chapa == 0)
        { txtNomeFunc.Text = ""; return; }

        try
        {
            var func = _repo.BuscarFuncionario(chapa);
            if (func is null)
            {
                stbLabel.Text = "Funcionário não encontrado";
                txtNomeFunc.Text = "";
                txtCdSet.Text = "";
                txtDscSet.Text = "";
            }
            else
            {
                txtNomeFunc.Text = func.NomeFunc ?? "";
                // Se o setor estiver vazio, preenche com o do funcionário
                if (string.IsNullOrWhiteSpace(txtCdSet.Text))
                {
                    txtCdSet.Text = func.CdSet ?? "";
                    BuscarSetor();
                }
                stbLabel.Text = "Funcionário localizado.";
            }
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarProduto()
    {
        var cd = txtCdPro.Text.Trim();
        if (string.IsNullOrEmpty(cd)) { txtDscPro.Text = ""; return; }

        try
        {
            var pro = _repo.BuscarProduto(cd);
            if (pro is null)
            {
                stbLabel.Text = "Produto não encontrado ou inativo";
                txtDscPro.Text = "";
            }
            else
            {
                txtDscPro.Text = pro.DscPro ?? "";
                stbLabel.Text = $"Produto: {pro.DscPro}";
            }
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarOperacao()
    {
        var cd = txtCdOperacao.Text.Trim();
        if (string.IsNullOrEmpty(cd)) { txtDscOperacao.Text = ""; return; }

        try
        {
            var op = _repo.BuscarOperacao(cd);
            txtDscOperacao.Text = op?.DscOperacao ?? "";
            if (op is null) stbLabel.Text = "Operação não encontrada";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void BuscarSetor()
    {
        var cd = txtCdSet.Text.Trim();
        if (string.IsNullOrEmpty(cd)) { txtDscSet.Text = ""; return; }

        try
        {
            var set = _repo.BuscarSetor(cd);
            txtDscSet.Text = set?.DscSet ?? "";
            if (set is null) stbLabel.Text = "Setor não encontrado";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private async Task CarregarGridDoDia()
    {
        try
        {
            var hoje = DateTime.TryParse(txtDtApo.Text, out var dt) ? dt : DateTime.Now;
            var lista = await Task.Run(() => _repo.ListarPorData(hoje));
            grdApontamentos.DataSource = null;
            grdApontamentos.DataSource = lista;
            AtualizarTotais(hoje);
            stbLabel.Text = $"{lista.Count} apontamento(s) no dia.";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void AtualizarTotais(DateTime data)
    {
        try
        {
            var (qtd, peso) = _repo.ObterTotaisDoDia(data);
            txtTotPecas.Text = qtd.ToString("N0");
            txtTotPeso.Text = peso.ToString("N3");
        }
        catch
        {
            txtTotPecas.Text = "0";
            txtTotPeso.Text = "0.000";
        }
    }

    #endregion

    #region CRUD

    private void Novo()
    {
        try
        {
            var prox = _repo.ObterProximoNumero();
            txtNumApo.Text = prox.ToString();
            txtDtApo.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            txtChapa.Text = "";
            txtNomeFunc.Text = "";
            txtCdPro.Text = "";
            txtDscPro.Text = "";
            txtLoteProducao.Text = "";
            txtCdOperacao.Text = "";
            txtDscOperacao.Text = "";
            txtCdSet.Text = "";
            txtDscSet.Text = "";
            txtPrateleiraCod.Text = "";
            txtQtdProd.Text = "";
            stbLabel.Text = $"Novo apontamento: {prox}";
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private async Task Gravar()
    {
        if (!int.TryParse(txtNumApo.Text, out var numApo)) { stbLabel.Text = "Número inválido"; return; }
        if (string.IsNullOrWhiteSpace(txtCdPro.Text)) { stbLabel.Text = "Informe o produto"; return; }
        if (string.IsNullOrWhiteSpace(txtQtdProd.Text)) { stbLabel.Text = "Informe a quantidade"; return; }

        if (!int.TryParse(txtChapa.Text.Trim(), out var chapa) || chapa == 0) chapa = 0;

        try
        {
            var apo = new ApontamentoProducao
            {
                NumApo = numApo,
                LoteProducao = int.TryParse(txtLoteProducao.Text.Trim(), out var lote) ? lote : null,
                ApoEnt = DateTime.TryParse(txtDtApo.Text, out var dtEnt) ? dtEnt : DateTime.Now,
                ApoSai = dtEnt,
                CdSet = string.IsNullOrWhiteSpace(txtCdSet.Text) ? null : txtCdSet.Text.Trim(),
                PrateleiraCod = string.IsNullOrWhiteSpace(txtPrateleiraCod.Text) ? null : txtPrateleiraCod.Text.Trim(),
                Chapa = chapa > 0 ? chapa : null,
                CdPro = txtCdPro.Text.Trim(),
                CdOperacao = string.IsNullOrWhiteSpace(txtCdOperacao.Text) ? null : txtCdOperacao.Text.Trim(),
                QtdProd = double.TryParse(txtQtdProd.Text, out var qtd) ? qtd : 0
            };

            await Task.Run(() => _repo.Gravar(apo));

            stbLabel.Text = $"Apontamento {numApo} gravado com sucesso.";
            await CarregarGridDoDia();
            Novo();
        }
        catch (Exception ex) { stbLabel.Text = "Erro ao gravar: " + ex.Message; }
    }

    private async Task Excluir()
    {
        if (!int.TryParse(txtNumApo.Text, out var numApo)) return;
        if (MessageBox.Show($"Deseja excluir o apontamento {numApo}?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            await Task.Run(() => _repo.Excluir(numApo));
            stbLabel.Text = $"Apontamento {numApo} excluído.";
            LimparTela();
            await CarregarGridDoDia();
        }
        catch (Exception ex) { stbLabel.Text = "Erro: " + ex.Message; }
    }

    private void LimparTela()
    {
        txtNumApo.Text = "";
        txtDtApo.Text = "";
        txtChapa.Text = "";
        txtNomeFunc.Text = "";
        txtCdPro.Text = "";
        txtDscPro.Text = "";
        txtLoteProducao.Text = "";
        txtCdOperacao.Text = "";
        txtDscOperacao.Text = "";
        txtCdSet.Text = "";
        txtDscSet.Text = "";
        txtPrateleiraCod.Text = "";
        txtQtdProd.Text = "";
        txtTotPecas.Text = "";
        txtTotPeso.Text = "";
        grdApontamentos.DataSource = null;
        stbLabel.Text = "Tela limpa.";
    }

    private void CarregarRegistro(ApontamentoProducao apo)
    {
        txtNumApo.Text = apo.NumApo.ToString();
        txtDtApo.Text = apo.ApoEnt?.ToString("dd/MM/yyyy HH:mm") ?? "";
        txtChapa.Text = apo.Chapa?.ToString() ?? "";
        txtNomeFunc.Text = apo.NomeFunc ?? "";
        txtCdPro.Text = apo.CdPro ?? "";
        txtDscPro.Text = apo.DscPro ?? "";
        txtLoteProducao.Text = apo.LoteProducao?.ToString() ?? "";
        txtCdOperacao.Text = apo.CdOperacao ?? "";
        txtDscOperacao.Text = apo.DscOperacao ?? "";
        txtCdSet.Text = apo.CdSet ?? "";
        txtDscSet.Text = apo.DscSet ?? "";
        txtPrateleiraCod.Text = apo.PrateleiraCod ?? "";
        txtQtdProd.Text = apo.QtdProd?.ToString("N0") ?? "";
        stbLabel.Text = $"Apontamento {apo.NumApo} carregado.";
    }

    private void Navegar(int passos)
    {
        int num = int.TryParse(txtNumApo.Text, out var n) ? n : 0;
        try
        {
            var lista = passos > 0
                ? _repo.NavegarAPartir(num == 0 ? 1 : num, passos > 1 ? passos - 1 : 0)
                : _repo.NavegarAte(num == 0 ? 999999 : num, passos < -1 ? -passos - 1 : 0);
            if (lista.Count > 0)
                CarregarRegistro(lista[0]);
            else
                stbLabel.Text = "Fim da seleção.";
        }
        catch { stbLabel.Text = "Nenhum registro."; }
    }

    #endregion

    #region Tema

    private void ApplyTheme() => ThemeManager.ApplyTheme(this, _currentTheme);

    #endregion
}
