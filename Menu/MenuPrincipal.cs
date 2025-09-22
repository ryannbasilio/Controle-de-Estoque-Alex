using System;
//using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Controle_de_Estoque
{
    public partial class MenuPrincipal : Form
    {
        #region Constructor
        public MenuPrincipal()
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
            txtPreco.Clear();
            txtTipoDeProduto.Clear();
            rdbLiberado.Checked = true;
        }

        //Validação dos Campos
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo Nome é obrigatório.");
                txtNome.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtQuantidade.Text) || !int.TryParse(txtQuantidade.Text, out _))
            {
                MessageBox.Show("Informe uma quantidade válida.");
                txtQuantidade.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPreco.Text) || !decimal.TryParse(txtPreco.Text, out _))
            {
                MessageBox.Show("Informe um preço válido.");
                txtPreco.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTipoDeProduto.Text))
            {
                MessageBox.Show("O campo Tipo de Produto é obrigatório.");
                txtTipoDeProduto.Focus();
                return false;
            }

            if (!rdbLiberado.Checked && !rdbBloqueado.Checked)
            {
                MessageBox.Show("Por favor, selecione o status do alimento (Liberado ou Bloqueado).");
                return false;
            }

            return true;
        }


        #endregion

        #region Events
        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {

                //Validação dos Campos
                if (!ValidarCampos())
                    return;

                //Coleta de Dados do Formulário
                string nome = txtNome.Text;
                int quantidade = int.Parse(txtQuantidade.Text);
                decimal preco = decimal.Parse(txtPreco.Text);
                string tipoproduto = txtTipoDeProduto.Text;
                bool status = rdbLiberado.Checked;


                //String de Conexão e Inserção no Banco de Dados
                string connectionString = "Data Source=DESKTOP-R08IBT4;Initial Catalog=Teste;Integrated Security=True;TrustServerCertificate=True";
                using (var coon = new SqlConnection(connectionString))
                {
                    coon.Open();

                    string sql = @"INSERT INTO alimento
                                        (nome, quantidade, preco, tipoproduto, status)
                                        VALUES (@Nome, @Quantidade, @Preco, @TipoProduto, @Status)";

                    using (SqlCommand cmd = new SqlCommand(sql, coon))
                    {
                        cmd.CommandTimeout = 60;
                        cmd.Parameters.AddWithValue("@Nome", nome);
                        cmd.Parameters.AddWithValue("@Quantidade", quantidade);
                        cmd.Parameters.AddWithValue("@Preco", preco);
                        cmd.Parameters.AddWithValue("@TipoProduto", tipoproduto);
                        cmd.Parameters.AddWithValue("@Status", status);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Produto adicionado com sucesso");
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Cadastrar o produto " + ex.Message);
            }
        }


        //Cancelar o Cadastro de Produto
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            Incremento formIncremento = new Incremento();
            formIncremento.Show();
            this.Hide();
        }

        #endregion

    }
}

