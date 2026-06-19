using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using tpopovska.Core.DTO;
using tpopovska.Core.Interfaces;
using tpopovska.Core.Models;

namespace tpopovska.Services
{
    public class MarketService : IMarketService
    {
        private readonly IBybitApiService _apiServis;
        private readonly ICsvRepository _csvRepozitorijum;

        public MarketService(IBybitApiService apiServis, ICsvRepository csvRepozitorijum)
        {
            _apiServis = apiServis;
            _csvRepozitorijum = csvRepozitorijum;
        }

        public async Task<List<InstrumentDto>> GetPairsAsync(string kategorija)
        {
            var odgovor = await _apiServis.GetAsync<InstrumentContainer>("/v5/market/instruments-info", $"category={kategorija}", false);
            return odgovor?.Result?.List ?? new List<InstrumentDto>();
        }

        public async Task<TickerDto> GetCurrentPriceAsync(string kategorija, string simbol)
        {
            var odgovor = await _apiServis.GetAsync<TickerContainer>("/v5/market/tickers", $"category={kategorija}&symbol={simbol}", false);
            if (odgovor?.Result?.List != null && odgovor.Result.List.Count > 0)
            {
                var tiker = odgovor.Result.List[0];

                _csvRepozitorijum.SaveMarketPrice(new CsvMarketPrice
                {
                    PriceId = Guid.NewGuid().ToString().Substring(0, 8),
                    SymbolId = simbol,
                    Timestamp = DateTime.Now,
                    LastPrice = tiker.LastPrice,
                    BidPrice = tiker.LastPrice,
                    AskPrice = tiker.LastPrice,
                    Volume = tiker.Volume24h
                });

                return tiker;
            }
            return null;
        }

        public async Task<KlineContainer> GetKlinesAsync(string kategorija, string simbol, string interval, int limit = 20)
        {
            string upit = $"category={kategorija}&symbol={simbol}&interval={interval}&limit={limit}";
            var odgovor = await _apiServis.GetAsync<KlineContainer>("/v5/market/kline", upit, false);

            if (odgovor?.Result?.List != null)
            {
                foreach (var podaciSvecice in odgovor.Result.List)
                {
                    long milisekunde = long.Parse(podaciSvecice[0]);
                    DateTime vremeOtvaranja = DateTimeOffset.FromUnixTimeMilliseconds(milisekunde).LocalDateTime;

                    _csvRepozitorijum.SaveMarketPrice(new CsvMarketPrice
                    {
                        PriceId = "KLINE_" + Guid.NewGuid().ToString().Substring(0, 4),
                        SymbolId = simbol,
                        Timestamp = vremeOtvaranja,
                        LastPrice = podaciSvecice[4],
                        BidPrice = podaciSvecice[1],
                        AskPrice = podaciSvecice[2],
                        Volume = podaciSvecice[5]
                    });
                }
                return odgovor.Result;
            }
            return null;
        }

        public async Task<OrderBookDto> GetOrderBookAsync(string kategorija, string simbol)
        {
            var odgovor = await _apiServis.GetAsync<OrderBookDto>("/v5/market/orderbook", $"category={kategorija}&symbol={simbol}&limit=15", false);
            return odgovor?.Result;
        }
    }
}