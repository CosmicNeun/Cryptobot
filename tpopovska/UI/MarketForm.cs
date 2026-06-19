using System;
using System.Windows.Forms;
using tpopovska.Core.Interfaces;

namespace tpopovska.UI
{
    public partial class MarketForm : Form
    {
        private readonly IMarketService _marketServis;
        private ComboBox padajuciMeniParovi;
        private Label oznakaCena;
        private ListBox listaKnjigaNaloga;
        private Button dugmeOsvezi;
        private Button dugmeSacuvajIstoriju;

        public MarketForm(IMarketService marketServis)
        {
            InitializeComponent();
            _marketServis = marketServis;
            PodesiInterfejs();
        }

        private void PodesiInterfejs()
        {
            this.Text = "Podaci i istorija";
            this.Size = new System.Drawing.Size(350, 480);

            padajuciMeniParovi = new ComboBox { Top = 20, Left = 20, Width = 120 };
            padajuciMeniParovi.Items.AddRange(new string[] { "BTCUSDT", "ETHUSDT", "SOLUSDT" });
            padajuciMeniParovi.SelectedIndex = 0;

            dugmeOsvezi = new Button { Top = 20, Left = 150, Text = "Učitaj Market", Width = 150 };
            dugmeOsvezi.Click += DugmeOsvezi_Click;

            oznakaCena = new Label { Top = 60, Left = 20, Width = 300, Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold), Text = "Cena: ---" };

            dugmeSacuvajIstoriju = new Button { Top = 90, Left = 20, Text = "Sačuvaj Istoriju u CSV", Width = 280, Height = 30, BackColor = System.Drawing.Color.LightGoldenrodYellow };
            dugmeSacuvajIstoriju.Click += DugmeSacuvajIstoriju_Click;

            Label oznakaLikvidnost = new Label { Top = 130, Left = 20, Width = 300, Text = "OrderBook (Likvidnost):" };
            listaKnjigaNaloga = new ListBox { Top = 150, Left = 20, Width = 280, Height = 250 };

            this.Controls.Add(padajuciMeniParovi);
            this.Controls.Add(dugmeOsvezi);
            this.Controls.Add(dugmeSacuvajIstoriju);
            this.Controls.Add(oznakaCena);
            this.Controls.Add(oznakaLikvidnost);
            this.Controls.Add(listaKnjigaNaloga);
        }

        private async void DugmeOsvezi_Click(object sender, EventArgs e)
        {
            string simbol = padajuciMeniParovi.SelectedItem.ToString();
            try
            {
                var tiker = await _marketServis.GetCurrentPriceAsync("linear", simbol);
                if (tiker != null) oznakaCena.Text = $"Cena za {simbol}: {tiker.LastPrice}";

                var knjigaNaloga = await _marketServis.GetOrderBookAsync("linear", simbol);
                listaKnjigaNaloga.Items.Clear();
                if (knjigaNaloga != null && knjigaNaloga.Bids != null)
                {
                    listaKnjigaNaloga.Items.Add("--- BIDS (Kupci) ---");
                    foreach (var ponuda in knjigaNaloga.Bids) listaKnjigaNaloga.Items.Add($"Cena: {ponuda[0]} | Količina: {ponuda[1]}");
                }
            }
            catch (Exception ex) { MessageBox.Show("Greška: " + ex.Message); }
        }

        private async void DugmeSacuvajIstoriju_Click(object sender, EventArgs e)
        {
            string simbol = padajuciMeniParovi.SelectedItem.ToString();
            try
            {
                await _marketServis.GetKlinesAsync("linear", simbol, "60", 20);
                MessageBox.Show($"Istorijski podaci za {simbol} su uspešno sačuvani u CSV fajl!");
            }
            catch (Exception ex) { MessageBox.Show("Greška pri čuvanju istorije: " + ex.Message); }
        }

        private void MarketForm_Load(object sender, EventArgs e) { }
    }
}