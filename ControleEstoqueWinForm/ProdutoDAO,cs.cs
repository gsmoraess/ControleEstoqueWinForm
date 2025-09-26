using Npgsql;
using System.Collections.Generic;

namespace ControleEstoqueWinForms
{
    public class ProdutoDAO
    {
        // Ajuste Host/Port/Database/Username/Password conforme seu ambiente
        private string connectionString = "Host=localhost;Port=5432;Database=estoque_db;Username=postgres;Password=senha";

        public List<Produto> Listar()
        {
            var lista = new List<Produto>();
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT * FROM produto ORDER BY id_produto", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Produto
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id_produto")),
                            Nome = reader.GetString(reader.GetOrdinal("nome")),
                            Preco = reader.GetDecimal(reader.GetOrdinal("preco")),
                            Quantidade = reader.GetInt32(reader.GetOrdinal("quantidade"))
                        });
                    }
                }
            }
            return lista;
        }

        public void Criar(Produto p)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("INSERT INTO produto (nome, preco, quantidade) VALUES (@nome,@preco,@qtd)", conn))
                {
                    cmd.Parameters.AddWithValue("@nome", p.Nome);
                    cmd.Parameters.AddWithValue("@preco", p.Preco);
                    cmd.Parameters.AddWithValue("@qtd", p.Quantidade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AlterarQuantidade(int id, int delta)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("UPDATE produto SET quantidade = quantidade + @delta WHERE id_produto = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@delta", delta);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
