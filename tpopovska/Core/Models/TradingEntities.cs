using System;

namespace tpopovska.Core.Models
{
    public class CsvSymbol
    {
        public string SymbolId { get; set; }
        public string SymbolName { get; set; }
        public string BaseAsset { get; set; }
        public string QuoteAsset { get; set; }
    }

    public class CsvMarketPrice
    {
        public string PriceId { get; set; }
        public string SymbolId { get; set; }
        public DateTime Timestamp { get; set; }
        public string LastPrice { get; set; }
        public string BidPrice { get; set; }
        public string AskPrice { get; set; }
        public string Volume { get; set; }
    }

    public class CsvTrade
    {
        public string TradeId { get; set; }
        public string SymbolId { get; set; }
        public string Side { get; set; }
        public string Quantity { get; set; }
        public string EntryPrice { get; set; }
        public string ExitPrice { get; set; }
        public string Profit { get; set; }
    }

    public class CsvWalletBalance
    {
        public string BalanceId { get; set; }
        public string Asset { get; set; }
        public string TotalBalance { get; set; }
        public string AvailableBalance { get; set; }
    }
}