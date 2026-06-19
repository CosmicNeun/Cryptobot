using System.Threading.Tasks;
using System.Collections.Generic;
using tpopovska.Core.DTO;
using tpopovska.Core.Models;

namespace tpopovska.Core.Interfaces
{
    public interface ICsvRepository
    {
        void SaveSymbol(CsvSymbol symbol);
        void SaveMarketPrice(CsvMarketPrice price);
        void SaveTrade(CsvTrade trade);
        void SaveWalletBalance(CsvWalletBalance balance);
        List<CsvSymbol> LoadSymbols();
        List<CsvMarketPrice> LoadMarketPrices();
        List<CsvTrade> LoadTrades();
        List<CsvWalletBalance> LoadWalletBalances();
    }

    public interface IBybitApiService
    {
        Task<BybitResponse<T>> GetAsync<T>(string endpoint, string queryString, bool isPrivate);
        Task<string> PostAsync(string endpoint, string jsonBody);
    }

    public interface IMarketService
    {
        Task<List<InstrumentDto>> GetPairsAsync(string category);
        Task<TickerDto> GetCurrentPriceAsync(string category, string symbol);
        Task<OrderBookDto> GetOrderBookAsync(string category, string symbol);
        Task<KlineContainer> GetKlinesAsync(string category, string symbol, string interval, int limit = 20);
    }

    public interface ITradeService
    {
        Task<string> SetLeverageAsync(string symbol, string leverage);
        Task<string> SetMarginModeAsync(string symbol, string marginType, string leverage);
        Task<string> OpenPositionAsync(string simbol, string smer, string tipNaloga, string kolicina, string cena = "", string category = "linear");
        decimal CalculateProfit(string positionSide, decimal qty, decimal entryPrice, decimal exitPrice);
        Task<string> RunSimpleStrategyAsync(string simbol, string kolicina, string category = "linear");
    }

    public interface IWalletService
    {
        Task<List<CoinBalanceDto>> GetBalancesAsync(string accountType = "UNIFIED");
        Task<string> RequestDemoFundsAsync(string iznos);
        Task<string> WithdrawDemoFundsAsync(string iznos);
    }
}