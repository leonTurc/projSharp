using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using gui.DAO;
using gui.DTO;

namespace gui.view
{
    /// <summary>
    /// Lógica interna para TelaCad.xaml
    /// </summary>
    public partial class TelaCad : Window
    {
        public TelaCad()
        {
            InitializeComponent();
        }

        private void Voltar(object sender, RoutedEventArgs e)
        {
            TelaMain main = new TelaMain();
            main.Show();

            this.Close();
        }

        private void Cadastrar(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLog.Text))
            {
                MessageBox.Show("Preencha o campo login");

            } else if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("Preencha o campo nome");
            } else if (string.IsNullOrEmpty(txtPass.Text))
            {
                MessageBox.Show("Preencha o campo senha");
            } else
            {
                UsuarioDTO dto = new UsuarioDTO();

                dto.login = txtLog.Text;
                dto.nome = txtNome.Text;
                dto.senha = txtPass.Text;

                UsuarioDAO dao = new UsuarioDAO();

               if(dao.Cadastrar(dto))
                {
                    txtLog.Clear();
                    txtPass.Clear();
                    txtNome.Clear();
                }
                
            }
        }
    }
}
