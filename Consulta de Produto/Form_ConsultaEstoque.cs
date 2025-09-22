using System;
using System.Data;
//using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Controle_de_Estoque.Consulta_de_Produto
{

    public partial class Form_ConsultaEstoque : Form
    {

        // Connection string para o banco de dados SQL Server
        string connectionString = "Data Source=DESKTOP-R08IBT4;Initial Catalog=Teste;Integrated Security=True;TrustServerCertificate=True";

        // Método que retorna lista de Alimento
        private List<Alimento> ObterEstoque(string filtroSql = "", SqlParameter[] parametros = null)
        {
            var lista = new List<Alimento>();

            try
            {
                using (SqlConnection conexao = new SqlConnection(connectionString))
                {
                    conexao.Open();
                    string sql = "SELECT id_alimento, nome, quantidade, preco, tipoProduto, status FROM alimento " + filtroSql;

                    using (SqlCommand cmd = new SqlCommand(sql, conexao))
                    {
                        if (parametros != null)
                            cmd.Parameters.AddRange(parametros);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Alimento
                                {
                                    id_alimento = reader.GetInt32(reader.GetOrdinal("id_alimento")),
                                    nome = reader.GetString(reader.GetOrdinal("nome")),
                                    quantidade = reader.GetInt32(reader.GetOrdinal("quantidade")),
                                    preco = reader.GetDecimal(reader.GetOrdinal("preco")),
                                    tipoProduto = reader.GetString(reader.GetOrdinal("tipoProduto")),
                                    status = reader.GetBoolean(reader.GetOrdinal("status"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar estoque: " + ex.Message);
            }

            return lista;
        }


        #region Fields

        public class Alimento
        {
            public int id_alimento { get; set; }
            public string nome { get; set; }
            public string tipoProduto { get; set; }
            public decimal preco { get; set; }
            public int quantidade { get; set; }
            public bool status { get; set; }
        }


        #endregion

        #region Constructor
        public Form_ConsultaEstoque()
        {
            InitializeComponent();
        }
        #endregion

        #region Methods
        private void Form_ConsultaEstoque_Load(object sender, EventArgs e)
        {
            dgvConsulta.AutoGenerateColumns = true; // Deixa criar colunas automático
            dgvConsulta.DataSource = ObterEstoque(); // joga a lista direto no grid
            CarregarEstoque();
        }

        //Limpar Campos do Formulário
        private void CarregarEstoque()
        {
            try
            {
                using (SqlConnection conexao = new SqlConnection(connectionString))
                {
                    conexao.Open();
                    string sql = "SELECT id_alimento, nome, quantidade, preco, tipoProduto, status FROM alimento";
                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conexao);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvConsulta.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar estoque: " + ex.Message);
            }
        }

        //Limpar Campos do Formulário
        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtNome.Clear();
            txtPreco.Clear();
            txtQuantidade.Clear();
            txtTipoProduto.Clear();
            chkStatus.Checked = false;
        }

        #endregion

        #region Events

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string filtro = "WHERE 1=1";
            List<SqlParameter> parametros = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                filtro += " AND id_alimento = @Id";
                parametros.Add(new SqlParameter("@Id", txtCodigo.Text));
            }
            if (!string.IsNullOrWhiteSpace(txtNome.Text))
            {
                filtro += " AND nome LIKE @Nome";
                parametros.Add(new SqlParameter("@Nome", "%" + txtNome.Text + "%"));
            }
            if (!string.IsNullOrWhiteSpace(txtQuantidade.Text))
            {
                filtro += " AND quantidade = @Quantidade";
                parametros.Add(new SqlParameter("@Quantidade", txtQuantidade.Text));
            }
            if (!string.IsNullOrWhiteSpace(txtPreco.Text))
            {
                filtro += " AND preco = @Preco";
                parametros.Add(new SqlParameter("@Preco", txtPreco.Text));
            }
            if (!string.IsNullOrWhiteSpace(txtTipoProduto.Text))
            {
                filtro += " AND tipoProduto = @TipoProduto";
                parametros.Add(new SqlParameter("@TipoProduto", txtTipoProduto.Text));
            }
            if (chkStatus.Checked)
            {
                filtro += " AND status = 1";
            }

            dgvConsulta.DataSource = ObterEstoque(filtro, parametros.ToArray());
        }


        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            CarregarEstoque();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {

            Incremento consultaEstoque = new Incremento();
            consultaEstoque.Show();
            this.Hide();
        }

        #endregion


    }
}
