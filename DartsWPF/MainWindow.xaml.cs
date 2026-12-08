using System.Net.Http;
using System.Net.Http.Json;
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

namespace DartsWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //[
        //{"id":1,
        //"name":"Phil Taylor",
        //"birth_date":"1960-08-10",
        //"world_ch_won":16,
        //"profile_url":"https://hu.wikipedia.org/wiki/Phil_Taylor_(dartsj%C3%A1t%C3%A9kos)",
        //"image_url":"https://www.sulla.hu/Phil_Taylor.jpg"},

        public class Player
        {
            public int id { get; set; }
            public string name { get; set; }
            public string birth_date { get; set; }
            public int world_ch_won { get; set; }
            public string profile_url { get; set; }
            public string image_url { get; set; }

            public Player(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
            {
                this.id = id;
                this.name = name;
                this.birth_date = birth_date;
                this.world_ch_won = world_ch_won;
                this.profile_url = profile_url;
                this.image_url = image_url;
            }
        }

        private readonly string url= "https://darts.sulla.hu/darts";
        private HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }
        private async Task LoadPlayers()
        {
            try
            {
                List<Player> jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
                DataGrid.ItemsSource = jatekosok;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            Player p =DataGrid.SelectedItem as Player;
            if (p != null)
            {
                kep.Source = new BitmapImage(new Uri(p.image_url));
            }
        }

        private async void hozzaadas_click(object sender, RoutedEventArgs e)
        {
            Player player=new Player(-1,"Beluscsák Zsolt", "2008-01-29", 0,
                "https://hu.wikipedia.org/wiki/Beluscs%C3%A1k_Zsolt",
                "https://adatbank.mlsz.hu/img/SzemelyFoto/Foto/1749/1748606.jpg");
            var t = await client.PostAsJsonAsync(url, player);
            LoadPlayers();

        }
    }
}