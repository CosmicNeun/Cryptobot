using System;
using System.Threading.Tasks;
using System.Globalization;
using Newtonsoft.Json;
using tpopovska.Core.DTO;
using tpopovska.Core.Interfaces;
using tpopovska.Core.Models;

namespace tpopovska.Services
{
    public class TradeService : ITradeService
    {
        private readonly IBybitApiService _apiServis;
        private readonly ICsvRepository _csvRepozitorijum;

        public TradeService(IBybitApiService apiServis, ICsvRepository csvRepozitorijum)
        {
            _apiServis = apiServis;
            _csvRepozitorijum = csvRepozitorijum;
        }

        public async Task<string> SetLeverageAsync(string simbol, string poluga)
        {
            var teloZahteva = new { category = "linear", symbol = simbol, buyLeverage = poluga, sellLeverage = poluga };
            return await _apiServis.PostAsync("/v5/position/set-leverage", JsonConvert.SerializeObject(teloZahteva));
        }

        public async Task<string> SetMarginModeAsync(string simbol, string tipMargine, string poluga)
        {
            int mod = tipMargine.ToLower() == "isolated" ? 1 : 0;
            var teloZahteva = new { category = "linear", symbol = simbol, tradeMode = mod, buyLeverage = poluga, sellLeverage = poluga };
            return await _apiServis.PostAsync("/v5/position/switch-isolated", JsonConvert.SerializeObject(teloZahteva));
        }

        public async Task<string> OpenPositionAsync(
            string simbol,
            string smer,
            string tipNaloga,
            string kolicina,
            string cena = "",
            string category = "linear")
        {
            var objekatTela = new
            {
                category = category,
                symbol = simbol,
                side = smer,
                orderType = tipNaloga,
                qty = kolicina,
                price = tipNaloga == "Limit" ? cena : null,
                timeInForce = tipNaloga == "Limit" ? "GTC" : null,
                marketUnit = category == "spot" && tipNaloga == "Market" && smer == "Buy"
                    ? "baseCoin"
                    : null,
                isLeverage = category == "spot" ? 0 : (int?)null
            };

            string siroviRezultat = await _apiServis.PostAsync(
                "/v5/order/create",
                JsonConvert.SerializeObject(
                    objekatTela,
                    new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    }
                )
            );

            dynamic odgovor = JsonConvert.DeserializeObject(siroviRezultat);

            if (odgovor == null || odgovor.retCode != 0)
            {
                throw new Exception($"Bybit greška: {odgovor?.retMsg ?? "Nepoznat odgovor"}");
            }

            _csvRepozitorijum.SaveTrade(new CsvTrade
            {
                TradeId = Guid.NewGuid().ToString().Substring(0, 8),
                SymbolId = simbol,
                Side = smer,
                Quantity = kolicina,
                EntryPrice = string.IsNullOrEmpty(cena) ? "MARKET" : cena,
                ExitPrice = "0",
                Profit = "0"
            });

            return siroviRezultat;
        }

        public decimal CalculateProfit(string smerPozicije, decimal kolicina, decimal ulaznaCena, decimal izlaznaCena)
        {
            if (smerPozicije.ToUpper() == "BUY" || smerPozicije.ToUpper() == "LONG") return (izlaznaCena - ulaznaCena) * kolicina;
            else return (ulaznaCena - izlaznaCena) * kolicina;
        }

        public async Task<string> RunSimpleStrategyAsync(
            string simbol,
            string kolicina,
            string category = "linear")
        {
            var trenutniTiker = await _apiServis.GetAsync<TickerContainer>(
                "/v5/market/tickers",
                $"category={category}&symbol={simbol}",
                false
            );

            if (trenutniTiker?.Result?.List == null || trenutniTiker.Result.List.Count == 0)
                return "Greška: Nema trenutne cene.";

            decimal trenutnaCena = decimal.Parse(
                trenutniTiker.Result.List[0].LastPrice,
                CultureInfo.InvariantCulture
            );

            var svecice = await _apiServis.GetAsync<KlineContainer>(
                "/v5/market/kline",
                $"category={category}&symbol={simbol}&interval=60&limit=2",
                false
            );

            if (svecice?.Result?.List == null || svecice.Result.List.Count < 2)
                return "Greška: Nema istorijskih podataka.";

            decimal istorijskaCena = decimal.Parse(
                svecice.Result.List[1][4],
                CultureInfo.InvariantCulture
            );

            string smer;

            if (trenutnaCena < istorijskaCena)
                smer = "Buy";
            else if (trenutnaCena > istorijskaCena)
                smer = category == "spot" ? "Sell" : "Sell";
            else
                return $"Cena se nije promenila ({trenutnaCena}). Nema akcije.";

            await OpenPositionAsync(simbol, smer, "Market", kolicina, "", category);

            return $"Category: {category}\nIstorijska: {istorijskaCena}\nTrenutna: {trenutnaCena}\nIzvršen nalog: {smer} {kolicina} {simbol}";
        }
    }
}