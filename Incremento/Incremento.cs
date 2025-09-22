using System;
//using System.Data.SqlClient;
using System.Windows.Forms;
using Controle_de_Estoque.Consulta_de_Produto;
using Microsoft.Data.SqlClient;

namespace Controle_de_Estoque
{
    public partial class Incremento : Form
    {
        #region Constructor
        public Incremento()
        {
            InitializeComponent();
        }
        #endregion

        #region Methods

        //Limpar Campos do Formulário
        private void LimparCampos()
        {
            txtNome.Clear();
            txtQuantidade.Clear();
        }

        //Validação dos Campos
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do alimento.");
                txtNome.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtQuantidade.Text) || !int.TryParse(txtQuantidade.Text, out int quantidadeAlterada) || quantidadeAlterada <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida (maior que 0).");
                txtQuantidade.Focus();
                return false;
            }

            if (!rdbtnIncremento.Checked && !rdbntDecremento.Checked)
            {
                MessageBox.Show("Escolha se deseja incrementar ou decrementar.");
                return false;
            }

            return true;

        }

        #endregion

        #region Events

        //Concluir Ação
        private void btnConcluir_Click(object sender, EventArgs e)
        {
            try
            {
                int quantidadeAlterada = int.Parse(txtQuantidade.Text);
                if (!ValidarCampos())
                    return;

                //Conexão com o Banco e Consulta do Alimento
                string connectionString = "Data Source=DESKTOP-R08IBT4;Initial Catalog=Teste;Integrated Security=True;TrustServerCertificate=True";
                int quantidadeAtual = 0;
                int idAlimento = 0;

                using (SqlConnection coon = new SqlConnection(connectionString))
                {
                    coon.Open();

                    // Verifica se o alimento existe
                    string sqlConsulta = "SELECT id_alimento, quantidade FROM alimento WHERE nome = @Nome";
                    using (SqlCommand cmdConsulta = new SqlCommand(sqlConsulta, coon))
                    {
                        cmdConsulta.Parameters.AddWithValue("@Nome", txtNome.Text);
                        using (SqlDataReader reader = cmdConsulta.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                idAlimento = Convert.ToInt32(reader["id_alimento"]);
                                quantidadeAtual = Convert.ToInt32(reader["quantidade"]);
                            }
                            else
                            {
                                MessageBox.Show("Alimento não encontrado no banco de dados.");
                                return;
                            }
                        }
                    }

                    // Calcula a nova quantidade
                    int novaQuantidade = quantidadeAtual;
                    if (rdbtnIncremento.Checked)
                        novaQuantidade += quantidadeAlterada;
                    else if (rdbntDecremento.Checked)
                    {
                        novaQuantidade -= quantidadeAlterada;
                        if (novaQuantidade < 0)
                        {
                            MessageBox.Show("Não é possível ter quantidade negativa.");
                            return;
                        }
                    }

                    // Atualiza o banco
                    string sqlUpdate = "UPDATE alimento SET quantidade = @Quantidade WHERE id_alimento = @Id";
                    using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, coon))
                    {
                        cmdUpdate.CommandTimeout = 60;
                        cmdUpdate.Parameters.AddWithValue("@Quantidade", novaQuantidade);
                        cmdUpdate.Parameters.AddWithValue("@Id", idAlimento);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }

                #region Feedback e Limpeza
                MessageBox.Show("Quantidade atualizada com sucesso!");
                LimparCampos();
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar a quantidade: " + ex.Message);
            }
        }

        //Cancelar o Cadastro de Produto
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            Form_ConsultaEstoque consultarProduto = new Form_ConsultaEstoque();
            consultarProduto.Show();
            this.Hide();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            MenuPrincipal menuPrincipal = new MenuPrincipal();
            menuPrincipal.Show();
            this.Hide();
        }

        #endregion



    }
}
