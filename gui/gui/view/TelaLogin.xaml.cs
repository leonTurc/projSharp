using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using gui.DAO;
using gui.DTO;

namespace gui.view
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class TelaLog : Window
    {
        public TelaLog()
        {
            InitializeComponent();
            TestarConexao();
        }
        private void TestarConexao()
        {
            var db = new ConexaoDAO();
            if (db.TestConnection())
            {
                MessageBox.Show(
                    "Conectado com sucesso no MySQL!",
                    "Sucesso",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    "Falha ao conectar no banco de dados!\n\nVerifique se o MySQL está ligado e os dados estão corretos.",
                    "Erro de Conexão",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Logar(object sender, RoutedEventArgs e)
        {
            UsuarioDTO dto = new UsuarioDTO();

            dto.login = txtLog.Text;
            dto.senha = txtPass.Text;

            UsuarioDAO dao = new UsuarioDAO();

            if(dao.Logar(dto)){
                TelaMain main = new TelaMain();
                main.Show();

                this.Close();
            }
        }
    }
}