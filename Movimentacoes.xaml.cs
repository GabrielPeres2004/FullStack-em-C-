using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MySql.Data.MySqlClient; // Namespace do MySQL
namespace SistemaFullStackApp
{
    public partial class Movimentacoes : Page
    {
        public Movimentacoes()
        {
            InitializeComponent();
            CarregarMovimentacoesDoMySQL();
        }
        private void CarregarMovimentacoesDoMySQL()
        {
            List<Movimentacao> lista = new List<Movimentacao>();

            using (MySqlConnection conn = ConexaoMySQL.ObterConexao())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT Id, Data, tipo_movimentacao, qtd_movimentacao, produtos_Id FROM Movimentacoes";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Movimentacao
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Data = Convert.ToDateTime(reader["Data"]),
                                    TipoMovimentacao = reader["tipo_movimentacao"].ToString(),
                                    QtdMovimentacao = Convert.ToInt32(reader["qtd_movimentacao"]),
                                    ProdutosId = Convert.ToInt32(reader["produtos_Id"])
                                });
                            }
                        }
                    }
                    dgMovimentacao.ItemsSource = lista;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro de Conexão MySQL: {ex.Message}");
                }
            }
        }

        // 2. MÉTODOS DE ESCRITA (INSERT com Parâmetros)
        private void SalvarProdutoMySQL(string nome, decimal preco, int estoque)
        {
            string query = "INSERT INTO Produtos (Nome, Preco, Estoque) VALUES (@nome, @preco, @estoque)";

            using (MySqlConnection conn = ConexaoMySQL.ObterConexao())
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Parâmetros para evitar SQL Injection
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@preco", preco);
                        cmd.Parameters.AddWithValue("@estoque", estoque);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Produto salvo com sucesso no MySQL!");
                        CarregarMovimentacoesDoMySQL();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao salvar no MySQL: {ex.Message}");
                }
            }
        }
    }
}