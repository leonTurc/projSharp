using MySql.Data.MySqlClient;
using System;

namespace gui.DAO
{
    internal class ConexaoDAO
    {
        private readonly string connectionString =
            "Server=localhost;" +
            "Database= bancosharp;" +
            "User=root;" +
            "Password= INSIRA SUA SENHA;" + //INSIRA A SENHA DO SEU DB AQUI
            "Port=3306;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    Console.WriteLine("✅ Conectado com sucesso!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Erro: " + ex.Message);
                return false;
            }
        }

    }
}
