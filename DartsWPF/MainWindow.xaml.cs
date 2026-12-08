using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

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
            public string name { get; set; } = string.Empty;
            public string birth_date { get; set; } = string.Empty;
            public int world_ch_won { get; set; }
            public string profile_url { get; set; } = string.Empty;
            public string image_url { get; set; } = string.Empty;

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

        private readonly string url = "https://darts.sulla.hu/darts";
        private readonly HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            _ = LoadPlayers();
        }
        private async Task LoadPlayers()
        {
            try
            {
                List<Player> jatekosok = await client.GetFromJsonAsync<List<Player>>(url) ?? new List<Player>();
                DataGrid.ItemsSource = jatekosok;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (DataGrid.SelectedItem is not Player p)
            {
                return;
            }

            kep.Source = new BitmapImage(new Uri(p.image_url));
            nevv.Content = p.name;
            gyozelem.Content = p.world_ch_won.ToString();

        }

        private async void hozzaadas_click(object sender, RoutedEventArgs e)
        {
            Player player = new Player(-1, "Beluscsák Zsolt", "2008-01-29", 0,
                "https://hu.wikipedia.org/wiki/Beluscs%C3%A1k_Zsolt",
                "https://adatbank.mlsz.hu/img/SzemelyFoto/Foto/1749/1748606.jpg");

            try
            {
                using HttpResponseMessage response = await client.PostAsJsonAsync(url, player);
                response.EnsureSuccessStatusCode();
                await LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}