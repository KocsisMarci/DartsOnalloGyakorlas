using System.Net.Http;
using System.Net.Http.Json;
using System.Printing;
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

namespace DartsOnalloGyakorlas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        public class Jatekos {
            public int id { get; set; }

            public string name { get; set; }

            public string birth_date { get; set; }

            public int world_ch_won { get; set; }

            public string profile_url { get; set; }

            public string image_url { get; set; }

            public Jatekos(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url) {
                this.id = id;
                this.name = name;
                this.birth_date = birth_date;
                this.world_ch_won = world_ch_won;
                this.profile_url = profile_url;
                this.image_url = image_url;
            }
        };

        public readonly string baseUrl = "https://darts.sulla.hu/darts";

        public HttpClient client = new HttpClient();

        List<Jatekos> jatekosok;

        private async void betoltes(object sender, RoutedEventArgs e) {
            jatekosok = await client.GetFromJsonAsync<List<Jatekos>>(baseUrl);

            dataGrid.ItemsSource = jatekosok;
        }

        private void hozzaadas(object sender, RoutedEventArgs e) { 
       
        }


        private void modositas(object sender, RoutedEventArgs e) { 
        
        }

        private void torles(object sender, RoutedEventArgs e) { 
        
        }


        private void kivalasztottValtva(object sender, RoutedEventArgs e) {
            if (dataGrid.SelectedItem is Jatekos) {
                Jatekos adott = (Jatekos)dataGrid.SelectedItem;
                kep.Source = new BitmapImage(new Uri(adott.image_url));
            }

        }
    }
}