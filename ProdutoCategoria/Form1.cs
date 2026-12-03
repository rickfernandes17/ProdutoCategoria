using System.Drawing;
using System.Windows.Forms;

namespace ProdutoCategoria
{
    public partial class Form1 : Form
    {
        private readonly ComboBox _categoriaCombo = new();
        private readonly TextBox _nomeTextBox = new();
        private readonly FlowLayoutPanel _atributosPanel = new();
        private readonly DataGridView _grid = new();

        public Form1()
        {
            InitializeComponent();

            Database.Inicializar();
            MontarTela();
            CarregarCategorias();
            CarregarProdutos();
        }

        private void MontarTela()
        {
            Text = "Cadastro de Produtos - Atributos Dinamicos";
            ClientSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(8)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));

            layout.Controls.Add(MontarTopo(), 0, 0);
            layout.Controls.Add(MontarAtributos(), 0, 1);
            layout.Controls.Add(MontarBotoes(), 0, 2);
            layout.Controls.Add(MontarGrid(), 0, 3);

            Controls.Add(layout);
        }

        private Control MontarTopo()
        {
            var topo = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false
            };

            topo.Controls.Add(new Label
            {
                Text = "Categoria:",
                AutoSize = true,
                Margin = new Padding(0, 14, 6, 0)
            });

            _categoriaCombo.Width = 200;
            _categoriaCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _categoriaCombo.Margin = new Padding(0, 10, 30, 0);
            _categoriaCombo.SelectedIndexChanged += (_, _) => CarregarAtributos();
            topo.Controls.Add(_categoriaCombo);

            topo.Controls.Add(new Label
            {
                Text = "Nome do produto:",
                AutoSize = true,
                Margin = new Padding(0, 14, 6, 0)
            });

            _nomeTextBox.Width = 300;
            _nomeTextBox.Margin = new Padding(0, 10, 0, 0);
            topo.Controls.Add(_nomeTextBox);

            return topo;
        }

        private Control MontarAtributos()
        {
            _atributosPanel.Dock = DockStyle.Fill;
            _atributosPanel.FlowDirection = FlowDirection.TopDown;
            _atributosPanel.WrapContents = false;
            _atributosPanel.AutoScroll = true;
            _atributosPanel.Padding = new Padding(10);

            var grupo = new GroupBox
            {
                Text = "Atributos da categoria",
                Dock = DockStyle.Fill
            };
            grupo.Controls.Add(_atributosPanel);
            return grupo;
        }

        private Control MontarBotoes()
        {
            var painel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0)
            };

            var btnSalvar = new Button { Text = "Salvar", Width = 120, Height = 32 };
            btnSalvar.Click += (_, _) => Salvar();
            painel.Controls.Add(btnSalvar);

            var btnLimpar = new Button { Text = "Limpar", Width = 120, Height = 32 };
            btnLimpar.Click += (_, _) => Limpar();
            painel.Controls.Add(btnLimpar);

            var btnAtributos = new Button { Text = "Gerenciar atributos", Width = 150, Height = 32 };
            btnAtributos.Click += (_, _) =>
            {
                using var form = new FormAtributos();
                form.ShowDialog(this);
                CarregarCategorias();
            };
            painel.Controls.Add(btnAtributos);

            return painel;
        }

        private Control MontarGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.RowHeadersVisible = false;

            _grid.Columns.Add("Id", "Id");
            _grid.Columns.Add("Produto", "Produto");
            _grid.Columns.Add("Categoria", "Categoria");
            _grid.Columns.Add("Atributos", "Atributos");
            _grid.Columns["Id"]!.FillWeight = 10;
            _grid.Columns["Produto"]!.FillWeight = 25;
            _grid.Columns["Categoria"]!.FillWeight = 20;
            _grid.Columns["Atributos"]!.FillWeight = 70;

            return _grid;
        }

        private void CarregarCategorias(int? selecionarId = null)
        {
            var categorias = Database.GetCategorias();
            var idAtual = selecionarId ?? (_categoriaCombo.SelectedItem as Categoria)?.Id;

            _categoriaCombo.DataSource = null;
            _categoriaCombo.DataSource = categorias;
            _categoriaCombo.DisplayMember = nameof(Categoria.Nome);

            var indice = idAtual is int id ? categorias.FindIndex(c => c.Id == id) : -1;
            _categoriaCombo.SelectedIndex = indice >= 0 ? indice : (categorias.Count > 0 ? 0 : -1);
        }

        private void CarregarAtributos()
        {
            _atributosPanel.SuspendLayout();
            _atributosPanel.Controls.Clear();

            if (_categoriaCombo.SelectedItem is Categoria categoria)
            {
                foreach (var atributo in Database.GetAtributos(categoria.Id))
                    _atributosPanel.Controls.Add(CriarCampo(atributo));
            }

            _atributosPanel.ResumeLayout();
        }

        private Control CriarCampo(Atributo atributo)
        {
            var linha = new Panel
            {
                Width = Math.Max(500, _atributosPanel.ClientSize.Width - 40),
                Height = 34,
                Margin = new Padding(0, 4, 0, 4)
            };

            var rotulo = new Label
            {
                Text = atributo.Nome + (atributo.Obrigatorio ? " *" : ""),
                ForeColor = atributo.Obrigatorio ? Color.Firebrick : SystemColors.ControlText,
                Width = 220,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(0, 4)
            };
            linha.Controls.Add(rotulo);

            Control entrada = atributo.Tipo switch
            {
                "numero" => new NumericUpDown
                {
                    Width = 200,
                    Maximum = 1_000_000,
                    Location = new Point(230, 2)
                },
                "lista" => CriarCombo(atributo),
                _ => new TextBox
                {
                    Width = 320,
                    Location = new Point(230, 2)
                }
            };

            entrada.Tag = atributo;
            linha.Controls.Add(entrada);
            return linha;
        }

        private static ComboBox CriarCombo(Atributo atributo)
        {
            var combo = new ComboBox
            {
                Width = 320,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(230, 2)
            };
            combo.Items.Add("");
            foreach (var opcao in atributo.Opcoes)
                combo.Items.Add(opcao);
            combo.SelectedIndex = 0;
            return combo;
        }

        private void Salvar()
        {
            if (_categoriaCombo.SelectedItem is not Categoria categoria)
            {
                MessageBox.Show("Selecione uma categoria.");
                return;
            }

            var nome = _nomeTextBox.Text.Trim();
            if (nome.Length == 0)
            {
                MessageBox.Show("Informe o nome do produto.");
                return;
            }

            var valores = new Dictionary<int, string>();

            foreach (Control linha in _atributosPanel.Controls)
            {
                foreach (Control entrada in linha.Controls)
                {
                    if (entrada.Tag is not Atributo atributo)
                        continue;

                    var valor = LerValor(entrada);

                    if (atributo.Obrigatorio && valor.Length == 0)
                    {
                        MessageBox.Show($"O atributo \"{atributo.Nome}\" e obrigatorio.");
                        return;
                    }

                    if (valor.Length > 0)
                        valores[atributo.Id] = valor;
                }
            }

            Database.SalvarProduto(nome, categoria.Id, valores);
            CarregarProdutos();
            Limpar();
            MessageBox.Show("Produto salvo com sucesso!");
        }

        private static string LerValor(Control entrada) => entrada switch
        {
            TextBox texto => texto.Text.Trim(),
            ComboBox combo => combo.SelectedItem?.ToString()?.Trim() ?? "",
            NumericUpDown numero => numero.Value.ToString(),
            _ => ""
        };

        private void Limpar()
        {
            _nomeTextBox.Clear();
            CarregarAtributos();
        }

        private void CarregarProdutos()
        {
            _grid.Rows.Clear();

            foreach (var produto in Database.GetProdutos())
            {
                var detalhes = string.Join(" | ",
                    produto.Valores.Select(v => $"{v.Key}: {v.Value}"));

                _grid.Rows.Add(produto.Id, produto.Nome, produto.CategoriaNome, detalhes);
            }
        }
    }
}
