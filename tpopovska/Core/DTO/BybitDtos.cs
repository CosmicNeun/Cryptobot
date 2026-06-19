using Newtonsoft.Json;
using System.Collections.Generic;

namespace tpopovska.Core.DTO
{
    public class BybitResponse<T>
    {
        [JsonProperty("retCode")] public int RetCode { get; set; }
        [JsonProperty("retMsg")] public string RetMsg { get; set; }
        [JsonProperty("result")] public T Result { get; set; }
    }

    public class InstrumentContainer { [JsonProperty("list")] public List<InstrumentDto> List { get; set; } }

    public class InstrumentDto
    {
        [JsonProperty("symbol")] public string Symbol { get; set; }
        [JsonProperty("baseCoin")] public string BaseCoin { get; set; }
        [JsonProperty("quoteCoin")] public string QuoteCoin { get; set; }
        [JsonProperty("status")] public string Status { get; set; }
    }

    public class TickerContainer { [JsonProperty("list")] public List<TickerDto> List { get; set; } }

    public class TickerDto
    {
        [JsonProperty("symbol")] public string Symbol { get; set; }
        [JsonProperty("lastPrice")] public string LastPrice { get; set; }
        [JsonProperty("volume24h")] public string Volume24h { get; set; }
    }

    public class OrderBookDto
    {
        [JsonProperty("s")] public string Symbol { get; set; }
        [JsonProperty("b")] public List<List<string>> Bids { get; set; }
        [JsonProperty("a")] public List<List<string>> Asks { get; set; }
    }

    public class WalletContainer { [JsonProperty("list")] public List<WalletAccountDto> List { get; set; } }

    public class WalletAccountDto
    {
        [JsonProperty("accountType")] public string AccountType { get; set; }
        [JsonProperty("coin")] public List<CoinBalanceDto> Coin { get; set; }
    }

    public class CoinBalanceDto
    {
        [JsonProperty("coin")] public string Coin { get; set; }
        [JsonProperty("equity")] public string Equity { get; set; }
        [JsonProperty("walletBalance")] public string WalletBalance { get; set; }
    }

    public class KlineContainer
    {
        [JsonProperty("symbol")] public string Symbol { get; set; }
        [JsonProperty("list")] public List<List<string>> List { get; set; }
    }

    public class CancelOrderContainer
    {
        [JsonProperty("orderId")] public string OrderId { get; set; }
    }

    public class ServerTimeResponse
    {
        public long Time { get; set; }
    }
}