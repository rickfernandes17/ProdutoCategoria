using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace ProdutoCategoria
{
    public class FormAtributos : Form
    {
        private readonly ComboBox _categoriaCombo = new();
        private readonly TextBox _novaCategoria = new();
        private readonly DataGridView _grid = new();
        private readonly TextBox _nomeAtributo = new();
        private readonly ComboBox _tipoCombo = new();
        private readonly CheckBox _obrigatorioCheck = new();
        private readonly TextBox _opcoesTexto = new();

        public FormAtributos()
        {
            MontarTela();
            CarregarCategorias();
        }

        private void MontarTela()
        {
            Text = "Atributos por Categoria";
            ClientSize = new Size(840, 600);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(8)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            layout.Controls.Add(MontarTopo(), 0, 0);
            layout.Controls.Add(MontarGrupoGrid(), 0, 1);
            layout.Controls.Add(MontarNovoAtributo(), 0, 2);
            layout.Controls.Add(MontarBotoes(), 0, 3);

            Controls.Add(layout);
        }

        private Control MontarTopo()
        {
            var topo = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };

            topo.Controls.Add(new Label
            {
                Text = "Categoria:",
                AutoSize = true,
                Margin = new Padding(0, 12, 6, 0)
            });

            _categoriaCombo.Width = 190;
            _categoriaCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _categoriaCombo.Margin = new Padding(0, 7, 25, 0);
            _categoriaCombo.SelectedIndexChanged += (_, _) => CarregarAtributos();
            topo.Controls.Add(_categoriaCombo);

            topo.Controls.Add(new Label
            {
                Text = "Nova categoria:",
                AutoSize = true,
                Margin = new Padding(0, 12, 6, 0)
            });

            _novaCategoria.Width = 170;
            _novaCategoria.Margin = new Padding(0, 7, 6, 0);
            topo.Controls.Add(_novaCategoria);

            var btnCriar = new Button
            {
                Text = "Criar",
                Width = 80,
                Height = 26,
                Margin = new Padding(0, 7, 0, 0)
            };
            btnCriar.Click += (_, _) => CriarCategoria();
            topo.Controls.Add(btnCriar);

            return topo;
        }

        private Control MontarGrupoGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.RowHeadersVisible = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            _grid.Columns.Add("Id", "Id");
            _grid.Columns["Id"]!.Visible = false;
            _grid.Columns.Add("Ordem", "Ordem");
            _grid.Columns.Add("Nome", "Atributo");
            _grid.Columns.Add("Tipo", "Tipo");
            _grid.Columns.Add("Obrigatorio", "Obrigatório");
            _grid.Columns.Add("Opcoes", "Opções");
            _grid.Columns["Ordem"]!.FillWeight = 10;
            _grid.Columns["Nome"]!.FillWeight = 25;
            _grid.Columns["Tipo"]!.FillWeight = 15;
            _grid.Columns["Obrigatorio"]!.FillWeight = 15;
            _grid.Columns["Opcoes"]!.FillWeight = 45;

            var grupo = new GroupBox { Text = "Atributos da categoria", Dock = DockStyle.Fill };
            grupo.Controls.Add(_grid);
            return grupo;
        }

        private Control MontarNovoAtributo()
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(8)
            };

            flow.Controls.Add(new Label
            {
                Text = "Nome:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0)
            });

            _nomeAtributo.Width = 180;
            _nomeAtributo.Margin = new Padding(0, 4, 15, 0);
            flow.Controls.Add(_nomeAtributo);

            flow.Controls.Add(new Label
            {
                Text = "Tipo:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0)
            });

            _tipoCombo.Width = 110;
            _tipoCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _tipoCombo.Items.AddRange(new object[] { "texto", "numero", "lista" });
            _tipoCombo.SelectedIndex = 0;
            _tipoCombo.Margin = new Padding(0, 4, 15, 0);
            _tipoCombo.SelectedIndexChanged += (_, _) =>
                _opcoesTexto.Enabled = _tipoCombo.SelectedItem?.ToString() == "lista";
            flow.Controls.Add(_tipoCombo);

            _obrigatorioCheck.Text = "Obrigatório";
            _obrigatorioCheck.AutoSize = true;
            _obrigatorioCheck.Margin = new Padding(0, 8, 15, 0);
            flow.Controls.Add(_obrigatorioCheck);

            flow.Controls.Add(new Label
            {
                Text = "Opções (separadas por vírgula):",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0)
            });

            _opcoesTexto.Width = 300;
            _opcoesTexto.Enabled = false;
            _opcoesTexto.PlaceholderText = "Ryzen 5, Ryzen 7, Intel Core i5";
            _opcoesTexto.Margin = new Padding(0, 4, 15, 0);
            flow.Controls.Add(_opcoesTexto);

            var btnAdicionar = new Button
            {
                Text = "Adicionar atributo",
                Width = 140,
                Height = 28,
                Margin = new Padding(0, 4, 0, 0)
            };
            btnAdicionar.Click += (_, _) => AdicionarAtributo();
            flow.Controls.Add(btnAdicionar);

            var grupo = new GroupBox { Text = "Novo atributo", Dock = DockStyle.Fill };
            grupo.Controls.Add(flow);
            return grupo;
        }

        private Control MontarBotoes()
        {
            var painel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };

            var btnExcluir = new Button { Text = "Excluir atributo", Width = 140, Height = 30 };
            btnExcluir.Click += (_, _) => ExcluirAtributo();
            painel.Controls.Add(btnExcluir);

            var btnSubir = new Button { Text = "Subir", Width = 90, Height = 30 };
            btnSubir.Click += (_, _) => Mover(-1);
            painel.Controls.Add(btnSubir);

            var btnDescer = new Button { Text = "Descer", Width = 90, Height = 30 };
            btnDescer.Click += (_, _) => Mover(1);
            painel.Controls.Add(btnDescer);

            var btnFechar = new Button { Text = "Fechar", Width = 100, Height = 30 };
            btnFechar.Click += (_, _) => Close();
            painel.Controls.Add(btnFechar);

            return painel;
        }

        private void CarregarCategorias(int? selecionarId = null)
        {
            var categorias = Database.GetCategorias();

            _categoriaCombo.DataSource = null;
            _categoriaCombo.DataSource = categorias;
            _categoriaCombo.DisplayMember = nameof(Categoria.Nome);

            if (selecionarId is int id)
            {
                var indice = categorias.FindIndex(c => c.Id == id);
                if (indice >= 0)
                    _categoriaCombo.SelectedIndex = indice;
            }

            if (_categoriaCombo.SelectedIndex < 0 && categorias.Count > 0)
                _categoriaCombo.SelectedIndex = 0;

            CarregarAtributos();
        }

        private void CarregarAtributos(int? selecionarId = null)
        {
            _grid.Rows.Clear();

            if (_categoriaCombo.SelectedItem is not Categoria categoria)
                return;

            foreach (var atributo in Database.GetAtributos(categoria.Id))
            {
                _grid.Rows.Add(
                    atributo.Id,
                    atributo.Ordem,
                    atributo.Nome,
                    atributo.Tipo,
                    atributo.Obrigatorio ? "Sim" : "Não",
                    string.Join(", ", atributo.Opcoes));
            }

            if (selecionarId is not int id)
                return;

            foreach (DataGridViewRow linha in _grid.Rows)
            {
                if (Convert.ToInt32(linha.Cells["Id"].Value) == id)
                {
                    linha.Selected = true;
                    _grid.CurrentCell = linha.Cells["Nome"];
                    break;
                }
            }
        }

        private void CriarCategoria()
        {
            var nome = _novaCategoria.Text.Trim();
            if (nome.Length == 0)
            {
                MessageBox.Show("Informe o nome da nova categoria.");
                return;
            }

            try
            {
                var id = Database.CriarCategoria(nome);
                _novaCategoria.Clear();
                CarregarCategorias(id);
            }
            catch (SqliteException)
            {
                MessageBox.Show("Já existe uma categoria com esse nome.");
            }
        }

        private void AdicionarAtributo()
        {
            if (_categoriaCombo.SelectedItem is not Categoria categoria)
            {
                MessageBox.Show("Selecione uma categoria.");
                return;
            }

            var nome = _nomeAtributo.Text.Trim();
            if (nome.Length == 0)
            {
                MessageBox.Show("Informe o nome do atributo.");
                return;
            }

            var tipo = _tipoCombo.SelectedItem?.ToString() ?? "texto";

            var opcoes = _opcoesTexto.Text
                .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(opcao => opcao.Trim())
                .Where(opcao => opcao.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (tipo == "lista" && opcoes.Count == 0)
            {
                MessageBox.Show("Informe ao menos uma opção para o atributo do tipo lista.");
                return;
            }

            try
            {
                Database.CriarAtributo(categoria.Id, nome, tipo, _obrigatorioCheck.Checked, opcoes);
            }
            catch (SqliteException)
            {
                MessageBox.Show("Já existe um atributo com esse nome nesta categoria.");
                return;
            }

            _nomeAtributo.Clear();
            _opcoesTexto.Clear();
            _obrigatorioCheck.Checked = false;

            CarregarAtributos();
        }

        private void ExcluirAtributo()
        {
            if (_grid.CurrentRow is null)
                return;

            var id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
            var nome = _grid.CurrentRow.Cells["Nome"].Value?.ToString();

            var resposta = MessageBox.Show(
                $"Excluir o atributo \"{nome}\"?\n\nOs valores já gravados nos produtos também serão removidos.",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resposta != DialogResult.Yes)
                return;

            Database.ExcluirAtributo(id);
            CarregarAtributos();
        }

        private void Mover(int direcao)
        {
            if (_grid.CurrentRow is null)
                return;

            var id = Convert.ToInt32(_grid.CurrentRow.Cells["Id"].Value);
            Database.MoverAtributo(id, direcao);
            CarregarAtributos(id);
        }
    }
}
