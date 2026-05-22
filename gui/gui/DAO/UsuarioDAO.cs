using gui.DTO; //importando DTO
using MySql.Data.MySqlClient; //Importando configurações para contato com mySql
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace gui.DAO
{
    public class UsuarioDAO
    {
        private readonly string connector =
        "Server=localhost;" +
        "Database=bancosharp;" +
        "User=root;" +
        "Password=080108leo;" +
        "Port=3306;";

        public bool Logar(UsuarioDTO dto)
        {
            try
            {
                using var conn = new MySqlConnection(connector);
                conn.Open();

                string query = "SELECT * FROM usuario WHERE login = @login AND senha = @senha";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", dto.login);
                cmd.Parameters.AddWithValue("@senha", dto.senha);

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return true;
                }

                MessageBox.Show("Login ou Senha incorretos");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro no login: " + ex.Message);
                return false;
            }
        }

        public bool Cadastrar(UsuarioDTO dto)
        {
            try
            {
                using var conn = new MySqlConnection(connector);
                conn.Open();

                string query = "insert into usuario(login, nome, senha) values(@login, @nome, @senha)";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", dto.login);
                cmd.Parameters.AddWithValue("@nome", dto.nome);
                cmd.Parameters.AddWithValue("@senha", dto.senha);

                int go = cmd.ExecuteNonQuery();

                if (go > 0)
                {
                    MessageBox.Show("Usuario cadastrado com sucesso!");
                    return true;
                }
                return false;
            } catch (Exception ex)
            {
                if (ex.Message.Contains("usuario.login_UNIQUE"))
                {
                    MessageBox.Show("erro ao cadastrar: este login ja existe");
                    return false;
                }
                else
                {
                    MessageBox.Show("erro ao cadastrar: " + ex.Message);
                    return false;
                }
            }
        }
    }
}
