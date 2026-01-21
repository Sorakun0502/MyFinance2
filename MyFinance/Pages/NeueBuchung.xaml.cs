using System;
using System.Collections.Generic;
using System.Linq;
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

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für NeueBuchung.xaml
    /// </summary>
    public partial class NeueBuchung : Page
    {
        public NeueBuchung()
        {
            InitializeComponent();
        }

        private void NewBookingSave_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Abbrechen_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
