using System;
using System.Windows.Forms;
using tpopovska.Core.Interfaces;
using System.Globalization;

namespace tpopovska.UI
{
    public partial class TradingForm : Form
    {
        private readonly ITradeService _trgovackiServis;
        private readonly IWalletService _novcanikServis;

        private ComboBox padajuciMeniParovi;
        private ComboBox padajuciMeniTrziste;
        private TextBox unosKolicina;
        private TextBox unosPoluga;
        private Button dugmeKupi;
        private Button dugmeProdaj;
        private Button dugmeStrategija;

        public TradingForm(ITradeService trgovackiServis)
        {
            InitializeComponent();
            _trgovackiServis = trgovackiServis;
            PodesiInterfejs();
        }

        public TradingForm(ITradeService trgovackiServis, IWalletService novcanikServis)
        {
            InitializeComponent();
            _trgovackiServis = trgovackiServis;
            _novcanikServis = novcanikServis;
            PodesiInterfejs();
        }

        private void PodesiInterfejs()
        {
            this.Text = "Trading i Bot Terminal";
            this.Size = new System.Drawing.Size(370, 370);

            Label oznakaTrziste = new Label { Top = 20, Left = 20, Text = "Tržište:", Width = 80 };
            padajuciMeniTrziste = new ComboBox { Top = 20, Left = 120, Width = 150 };
            padajuciMeniTrziste.Items.AddRange(new string[] { "linear", "spot" });
            padajuciMeniTrziste.SelectedIndex = 0;
            padajuciMeniTrziste.SelectedIndexChanged += PadajuciMeniTrziste_SelectedIndexChanged;

            Label oznakaPar = new Label { Top = 60, Left = 20, Text = "Par:", Width = 80 };
            padajuciMeniParovi = new ComboBox { Top = 60, Left = 120, Width = 150 };
            padajuciMeniParovi.Items.AddRange(new string[] { "BTCUSDT", "ETHUSDT" });
            padajuciMeniParovi.SelectedIndex = 0;

            Label oznakaKolicina = new Label { Top = 100, Left = 20, Text = "Količina:", Width = 80 };
            unosKolicina = new TextBox { Top = 100, Left = 120, Width = 150, Text = "0.01" };

            Label oznakaPoluga = new Label { Top = 140, Left = 20, Text = "Leverage:", Width = 80 };
            unosPoluga = new TextBox { Top = 140, Left = 120, Width = 150, Text = "10" };

            dugmeKupi = new Button
            {
                Top = 190,
                Left = 20,
                Text = "BUY",
                Width = 120,
                Height = 40,
                BackColor = System.Drawing.Color.LightGreen
            };
            dugmeKupi.Click += async (s, e) => await IzvrsiTrgovinu("Buy");

            dugmeProdaj = new Button
            {
                Top = 190,
                Left = 150,
                Text = "SELL",
                Width = 120,
                Height = 40,
                BackColor = System.Drawing.Color.LightCoral
            };
            dugmeProdaj.Click += async (s, e) => await IzvrsiTrgovinu("Sell");

            dugmeStrategija = new Button
            {
                Top = 250,
                Left = 20,
                Text = "Pokreni Auto-Strategiju",
                Width = 250,
                Height = 40,
                BackColor = System.Drawing.Color.LightSkyBlue
            };
            dugmeStrategija.Click += DugmeStrategija_Click;

            this.Controls.Add(oznakaTrziste);
            this.Controls.Add(padajuciMeniTrziste);
            this.Controls.Add(oznakaPar);
            this.Controls.Add(padajuciMeniParovi);
            this.Controls.Add(oznakaKolicina);
            this.Controls.Add(unosKolicina);
            this.Controls.Add(oznakaPoluga);
            this.Controls.Add(unosPoluga);
            this.Controls.Add(dugmeKupi);
            this.Controls.Add(dugmeProdaj);
            this.Controls.Add(dugmeStrategija);
        }

        private void PadajuciMeniTrziste_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = padajuciMeniTrziste.SelectedItem.ToString();

            bool futures = category == "linear";

            unosPoluga.Enabled = futures;
            unosPoluga.Text = futures ? "10" : "";
            dugmeProdaj.Text = futures ? "SELL (Short)" : "SELL";
            dugmeKupi.Text = futures ? "BUY (Long)" : "BUY";
        }

        private async System.Threading.Tasks.Task IzvrsiTrgovinu(string smer)
        {
            string simbol = padajuciMeniParovi.SelectedItem.ToString();
            string category = padajuciMeniTrziste.SelectedItem.ToString();

            try
            {
                if (string.IsNullOrWhiteSpace(unosKolicina.Text))
                {
                    MessageBox.Show("Unesi količinu.");
                    return;
                }

                decimal kolicina = decimal.Parse(
                    unosKolicina.Text,
                    System.Globalization.CultureInfo.InvariantCulture
                );

                if (kolicina <= 0)
                {
                    MessageBox.Show("Količina mora biti veća od 0.");
                    return;
                }

                if (category == "linear")
                {
                    if (string.IsNullOrWhiteSpace(unosPoluga.Text))
                    {
                        MessageBox.Show("Unesi leverage.");
                        return;
                    }

                    await _trgovackiServis.SetLeverageAsync(simbol, unosPoluga.Text);
                }

                string rezultat = await _trgovackiServis.OpenPositionAsync(
                    simbol,
                    smer,
                    "Market",
                    unosKolicina.Text,
                    "",
                    category
                );

                MessageBox.Show(
                    $"Uspešno izvršen {smer} nalog.\n\n" +
                    $"Par: {simbol}\n" +
                    $"Tržište: {category}\n" +
                    $"Količina: {unosKolicina.Text}\n\n" +
                    $"Odgovor:\n{rezultat}"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri trgovanju:\n\n" +
                    ex.Message
                );
            }
        }

        private async void DugmeStrategija_Click(object sender, EventArgs e)
        {
            string simbol = padajuciMeniParovi.SelectedItem.ToString();
            string kolicina = unosKolicina.Text;
            string category = padajuciMeniTrziste.SelectedItem.ToString();

            try
            {
                if (category == "linear")
                {
                    await _trgovackiServis.SetLeverageAsync(simbol, unosPoluga.Text);
                }

                string rezultat = await _trgovackiServis.RunSimpleStrategyAsync(
                    simbol,
                    kolicina,
                    category
                );

                MessageBox.Show(
                    rezultat,
                    "Rezultat Strategije",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška u strategiji: " + ex.Message);
            }
        }

        private void TradingForm_Load(object sender, EventArgs e) { }
    }
}