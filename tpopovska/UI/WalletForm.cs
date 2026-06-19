using System;
using System.Windows.Forms;
using tpopovska.Core.Interfaces;
using tpopovska.Database;

namespace tpopovska.UI
{
    public partial class WalletForm : Form
    {
        private readonly IWalletService _novcanikServis;

        private ListBox listaBalansa;
        private Label oznakaProfit;
        private Button dugmeOsvezi;

        private TextBox txtDemoAmount;
        private Button dugmeDemoFunds;
        private Button dugmeWithdrawDemoFunds;

        public WalletForm(IWalletService novcanikServis)
        {
            InitializeComponent();
            _novcanikServis = novcanikServis;
            PodesiInterfejs();
        }

        private void PodesiInterfejs()
        {
            this.Text = "Novcanik & PnL";
            this.Size = new System.Drawing.Size(380, 420);

            dugmeOsvezi = new Button
            {
                Top = 20,
                Left = 20,
                Text = "Učitaj Balans i Profit",
                Width = 300,
                Height = 30
            };
            dugmeOsvezi.Click += DugmeOsvezi_Click;

            oznakaProfit = new Label
            {
                Top = 65,
                Left = 20,
                Width = 320,
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold),
                Text = "Ukupan PnL: 0.00 USDT"
            };

            Label oznakaBalans = new Label
            {
                Top = 105,
                Left = 20,
                Width = 300,
                Text = "Stanje na Demo nalogu:"
            };

            listaBalansa = new ListBox
            {
                Top = 130,
                Left = 20,
                Width = 300,
                Height = 130
            };

            Label oznakaDemoAmount = new Label
            {
                Top = 275,
                Left = 20,
                Width = 300,
                Text = "Iznos Demo USDT:"
            };

            txtDemoAmount = new TextBox
            {
                Top = 300,
                Left = 20,
                Width = 300,
                Text = "10000"
            };

            dugmeDemoFunds = new Button
            {
                Top = 335,
                Left = 20,
                Width = 145,
                Height = 30,
                Text = "Dodaj Demo USDT"
            };
            dugmeDemoFunds.Click += DugmeDemoFunds_Click;

            dugmeWithdrawDemoFunds = new Button
            {
                Top = 335,
                Left = 175,
                Width = 145,
                Height = 30,
                Text = "Skini Demo USDT"
            };
            dugmeWithdrawDemoFunds.Click += DugmeWithdrawDemoFunds_Click;

            this.Controls.Add(dugmeOsvezi);
            this.Controls.Add(oznakaProfit);
            this.Controls.Add(oznakaBalans);
            this.Controls.Add(listaBalansa);
            this.Controls.Add(oznakaDemoAmount);
            this.Controls.Add(txtDemoAmount);
            this.Controls.Add(dugmeDemoFunds);
            this.Controls.Add(dugmeWithdrawDemoFunds);
        }

        private async void DugmeOsvezi_Click(object sender, EventArgs e)
        {
            listaBalansa.Items.Clear();

            try
            {
                var csvRepozitorijum = new CsvRepository();
                var transakcije = csvRepozitorijum.LoadTrades();

                decimal ukupanProfit = 0;

                foreach (var t in transakcije)
                {
                    decimal p;

                    if (decimal.TryParse(
                        t.Profit,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out p))
                    {
                        ukupanProfit += p;
                    }
                }

                oznakaProfit.Text = "Ukupan PnL: " + ukupanProfit + " USDT";

                var stanja = await _novcanikServis.GetBalancesAsync("UNIFIED");

                if (stanja != null && stanja.Count > 0)
                {
                    foreach (var b in stanja)
                    {
                        listaBalansa.Items.Add(
                            "Valuta: " + b.Coin +
                            " | Dostupno: " + b.WalletBalance
                        );
                    }
                }
                else
                {
                    listaBalansa.Items.Add("Nema dostupnih sredstava na Demo nalogu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
            }
        }

        private async void DugmeDemoFunds_Click(object sender, EventArgs e)
        {
            try
            {
                string iznos = txtDemoAmount.Text.Trim();

                if (string.IsNullOrWhiteSpace(iznos))
                {
                    MessageBox.Show("Unesi iznos.");
                    return;
                }

                decimal provera;
                if (!decimal.TryParse(
                    iznos,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out provera))
                {
                    MessageBox.Show("Iznos nije ispravan. Primer: 10000");
                    return;
                }

                string response = await _novcanikServis.RequestDemoFundsAsync(iznos);

                System.Diagnostics.Debug.WriteLine(response);

                MessageBox.Show("Demo sredstva zatražena.\n\n" + response);

                DugmeOsvezi_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri dodavanju demo sredstava: " + ex.Message);
            }
        }

        private async void DugmeWithdrawDemoFunds_Click(object sender, EventArgs e)
        {
            try
            {
                string iznos = txtDemoAmount.Text.Trim();

                if (string.IsNullOrWhiteSpace(iznos))
                {
                    MessageBox.Show("Unesi iznos.");
                    return;
                }

                decimal provera;
                if (!decimal.TryParse(
                    iznos,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out provera))
                {
                    MessageBox.Show("Iznos nije ispravan. Primer: 10000");
                    return;
                }

                string response = await _novcanikServis.WithdrawDemoFundsAsync(iznos);

                System.Diagnostics.Debug.WriteLine(response);

                MessageBox.Show("Demo sredstva uklonjena.\n\n" + response);

                DugmeOsvezi_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri uklanjanju demo sredstava: " + ex.Message);
            }
        }

        private void WalletForm_Load(object sender, EventArgs e) { }
    }
}