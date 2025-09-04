using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Cadastro_de_Clientes
{
    public partial class CadastroCliente : Form
    {
        public CadastroCliente()
        {
            InitializeComponent();
        }

        private void buttonFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonEnviar_Click(object sender, EventArgs e)
        {
            string nome = textBoxNome.Text;
            string email = textBoxEmail.Text;
            string sobrenome = textBoxSobrenome.Text;
            int idade = int.Parse(textBoxIdade.Text);
            string conexaoBanco = "server=localhost;user id=root;password=;database=db_clientes";

            using (MySqlConnection conexao = new MySqlConnection(conexaoBanco))
            {
                try
                {
                    conexao.Open();
                    string query = "INSERT INTO tb_clientes (nome, sobrenome, email, idade) Values (@nome, @sobrenome, @email, @idade)";

                    MySqlCommand cmd = new MySqlCommand(query, conexao);
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@sobrenome", sobrenome);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@idade", idade);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente cadasrado com sucesso!");

                    textBoxNome.Clear();
                    textBoxSobrenome.Clear();
                    textBoxEmail.Clear();
                    textBoxIdade.Clear();
                    textBoxNome.Focus();
                    conexao.Close();
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar o cliente, erro de conexão de banco de dados" + ex.Message);
                }
            }
        }

        private void CadastroCliente_Load(object sender, EventArgs e)
        {

        }
    }
}
