using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace League1
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        

        private void buttonaffichercacher_Click(object sender, RoutedEventArgs e)
        { 
            if (buttonaffichercacher.Content.ToString() == "Afficher les logos")
            {
                buttonOL.Visibility = Visibility.Visible;
                buttonOM.Visibility = Visibility.Visible;
                buttonPSG.Visibility = Visibility.Visible;

                buttonaffichercacher.Content = "Cacher les logos";
                imagebox.Source = new BitmapImage(new Uri("/Resources/LogoOL.png", UriKind.Relative));
                TextBlockInfo.Text = "Olympique Lyonnais \n Créé en 1950";


            }
            else
            {

                buttonOL.Visibility = Visibility.Hidden;
                buttonOM.Visibility = Visibility.Hidden;
                buttonPSG.Visibility = Visibility.Hidden;
                buttonaffichercacher.Content = "Afficher les logos";
                imagebox.Source = new BitmapImage(new Uri("/Resources/LogoLigue1.png", UriKind.Relative));
                TextBlockInfo.Text = "Ligue 1 de football";

            }
        }

        private void buttonOL_Click(object sender, RoutedEventArgs e)
        {
            imagebox.Source = new BitmapImage(new Uri("/Resources/LogoOL.png", UriKind.Relative));
            TextBlockInfo.Text = "Olympique Lyonnais \nCréé en 1950";
        }
        private void buttonPSG_Click(object sender, RoutedEventArgs e)
        {
            imagebox.Source = new BitmapImage(new Uri("/Resources/LogoPSG.png", UriKind.Relative));
            TextBlockInfo.Text = "Paris Saint germain \nCréé en 1970";
        }

        private void buttonOM_Click(object sender, RoutedEventArgs e)
        {
            imagebox.Source = new BitmapImage(new Uri("/Resources/LogoOM.png", UriKind.Relative));
            TextBlockInfo.Text = "Olympique de Marseille \nCréé en 1899";
        }
    }
}
