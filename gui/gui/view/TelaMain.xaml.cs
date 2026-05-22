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

namespace gui.view
{
    /// <summary>
    /// Lógica interna para Window1.xaml
    /// </summary>
    public partial class TelaMain : Window
    {
        public TelaMain()
        {
            InitializeComponent();
        }

        private void Sair(object sender, RoutedEventArgs e)
        {

            MessageBoxResult rs = MessageBox.Show(
            "Tem certeza que deseja sair?",
            "Confirmação",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

            if (rs == MessageBoxResult.Yes)
            {
                TelaLog log = new TelaLog();
                log.Show();

                this.Close();
            }
        }

        private void IrCad(object sender, RoutedEventArgs e)
        {
            TelaCad cad = new TelaCad();
            cad.Show();

            this.Close();
        }
    }
}
