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

namespace listy3pWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            List<string> owoce = new List<string>
            {
                "Mandarynki", "Banany", "Jabłka"
            };

            listaowocow.ItemsSource = owoce;

            List<Produkt> produkty = new List<Produkt>
            { new Produkt("Mleko", 3.55),
              new Produkt("Bułki", 1.25),
              new Produkt("Masło", 8.55),
              new Produkt("Ser", 12.55)
            };
            listaproduktow.ItemsSource = produkty;

            List<string> kolory = new List<string>
            {
                "Red", "Green", "Blue", "Orange", "Purple", "Teal"
            };
            listakolorow.ItemsSource = kolory;

        }
    }
}