using System;
using System.Windows.Forms;
using tpopovska.Core;
using tpopovska.Core.Interfaces;
using tpopovska.Database;
using tpopovska.Services;
using tpopovska.UI;

namespace tpopovska
{
    public partial class Form1 : Form
    {
        private readonly ICsvRepository _csvRepozitorijum;
        private readonly IBybitApiService _apiServis;
        private readonly IMarketService _marketServis;
        private readonly ITradeService _trgovackiServis;
        private readonly IWalletService _novcanikServis;

        private Button dugmeOtvoriMarket;
        private Button dugmeOtvoriTrgovanje;
        private Button dugmeOtvoriNovcanik;

        public Form1()
        {
            InitializeComponent();
            _csvRepozitorijum = new CsvRepository();

            ConfigHelper.SaveEncryptedCredentials("YVp38SfdrfqUbCsF7R", "OGWnsufIklFAFa9SaiDsvbpUD5nziWr6yUbb");
            var podaci = ConfigHelper.LoadDecryptedCredentials();

            _apiServis = new BybitApiService(podaci.ApiKey, podaci.ApiSecret, true);
            _marketServis = new MarketService(_apiServis, _csvRepozitorijum);
            _trgovackiServis = new TradeService(_apiServis, _csvRepozitorijum);
            _novcanikServis = new WalletService(_apiServis);

            PodesiNavigaciju();
        }

        private void PodesiNavigaciju()
        {
            this.Text = "Cryptobot - Glavni Meni";
            this.Size = new System.Drawing.Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            System.Drawing.Font fontDugmeta = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);

            dugmeOtvoriMarket = new Button
            {
                Top = 70,
                Left = 135,
                Width = 300,
                Height = 60,
                Text = "1. Prikaz Marketa (Cene)",
                Font = fontDugmeta,
                BackColor = System.Drawing.Color.LightBlue
            };
            dugmeOtvoriMarket.Click += (s, e) => {
                MarketForm market = new MarketForm(_marketServis);
                market.Show();
            };

            dugmeOtvoriTrgovanje = new Button
            {
                Top = 150,
                Left = 135,
                Width = 300,
                Height = 60,
                Text = "2. Trading Terminal (Bot)",
                Font = fontDugmeta,
                BackColor = System.Drawing.Color.LightGreen
            };
            dugmeOtvoriTrgovanje.Click += (s, e) => {
                TradingForm trgovanje = new TradingForm(_trgovackiServis, _novcanikServis);
                trgovanje.Show();
            };

            dugmeOtvoriNovcanik = new Button
            {
                Top = 230,
                Left = 135,
                Width = 300,
                Height = 60,
                Text = "3. Wallet & Profit (PnL)",
                Font = fontDugmeta,
                BackColor = System.Drawing.Color.LightGoldenrodYellow
            };
            dugmeOtvoriNovcanik.Click += (s, e) => {
                WalletForm novcanik = new WalletForm(_novcanikServis);
                novcanik.Show();
            };

            this.Controls.Add(dugmeOtvoriMarket);
            this.Controls.Add(dugmeOtvoriTrgovanje);
            this.Controls.Add(dugmeOtvoriNovcanik);
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}