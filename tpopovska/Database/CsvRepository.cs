using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using tpopovska.Core.Interfaces;
using tpopovska.Core.Models;

namespace tpopovska.Database
{
    public class CsvRepository : ICsvRepository
    {
        private readonly string _osnovnaPutanja;

        public CsvRepository()
        {
            _osnovnaPutanja = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataStorage");
            if (!Directory.Exists(_osnovnaPutanja))
            {
                Directory.CreateDirectory(_osnovnaPutanja);
            }
        }

        public void SaveSymbol(CsvSymbol simbol)
        {
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "Symbols.csv");
            bool postoji = File.Exists(putanjaFajla);
            using (var pisac = new StreamWriter(putanjaFajla, true, Encoding.UTF8))
            {
                if (!postoji) pisac.WriteLine("SymbolId,SymbolName,BaseAsset,QuoteAsset");
                pisac.WriteLine($"{simbol.SymbolId},{simbol.SymbolName},{simbol.BaseAsset},{simbol.QuoteAsset}");
            }
        }

        public List<CsvSymbol> LoadSymbols()
        {
            var lista = new List<CsvSymbol>();
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "Symbols.csv");
            if (!File.Exists(putanjaFajla)) return lista;

            var linije = File.ReadAllLines(putanjaFajla);
            for (int i = 1; i < linije.Length; i++)
            {
                var delovi = linije[i].Split(',');
                if (delovi.Length >= 4)
                {
                    lista.Add(new CsvSymbol { SymbolId = delovi[0], SymbolName = delovi[1], BaseAsset = delovi[2], QuoteAsset = delovi[3] });
                }
            }
            return lista;
        }

        public void SaveMarketPrice(CsvMarketPrice cena)
        {
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "MarketPrices.csv");
            bool postoji = File.Exists(putanjaFajla);
            using (var pisac = new StreamWriter(putanjaFajla, true, Encoding.UTF8))
            {
                if (!postoji) pisac.WriteLine("PriceId,SymbolId,Timestamp,LastPrice,BidPrice,AskPrice,Volume");
                pisac.WriteLine($"{cena.PriceId},{cena.SymbolId},{cena.Timestamp:yyyy-MM-dd HH:mm:ss},{cena.LastPrice},{cena.BidPrice},{cena.AskPrice},{cena.Volume}");
            }
        }

        public List<CsvMarketPrice> LoadMarketPrices()
        {
            var lista = new List<CsvMarketPrice>();
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "MarketPrices.csv");
            if (!File.Exists(putanjaFajla)) return lista;

            var linije = File.ReadAllLines(putanjaFajla);
            for (int i = 1; i < linije.Length; i++)
            {
                var delovi = linije[i].Split(',');
                if (delovi.Length >= 7)
                {
                    lista.Add(new CsvMarketPrice
                    {
                        PriceId = delovi[0],
                        SymbolId = delovi[1],
                        Timestamp = DateTime.Parse(delovi[2]),
                        LastPrice = delovi[3],
                        BidPrice = delovi[4],
                        AskPrice = delovi[5],
                        Volume = delovi[6]
                    });
                }
            }
            return lista;
        }

        public void SaveTrade(CsvTrade transakcija)
        {
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "Trades.csv");
            bool postoji = File.Exists(putanjaFajla);
            using (var pisac = new StreamWriter(putanjaFajla, true, Encoding.UTF8))
            {
                if (!postoji) pisac.WriteLine("TradeId,SymbolId,Side,Quantity,EntryPrice,ExitPrice,Profit");
                pisac.WriteLine($"{transakcija.TradeId},{transakcija.SymbolId},{transakcija.Side},{transakcija.Quantity},{transakcija.EntryPrice},{transakcija.ExitPrice},{transakcija.Profit}");
            }
        }

        public List<CsvTrade> LoadTrades()
        {
            var lista = new List<CsvTrade>();
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "Trades.csv");
            if (!File.Exists(putanjaFajla)) return lista;

            var linije = File.ReadAllLines(putanjaFajla);
            for (int i = 1; i < linije.Length; i++)
            {
                var delovi = linije[i].Split(',');
                if (delovi.Length >= 7)
                {
                    lista.Add(new CsvTrade
                    {
                        TradeId = delovi[0],
                        SymbolId = delovi[1],
                        Side = delovi[2],
                        Quantity = delovi[3],
                        EntryPrice = delovi[4],
                        ExitPrice = delovi[5],
                        Profit = delovi[6]
                    });
                }
            }
            return lista;
        }

        public void SaveWalletBalance(CsvWalletBalance stanje)
        {
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "WalletBalances.csv");
            bool postoji = File.Exists(putanjaFajla);
            using (var pisac = new StreamWriter(putanjaFajla, true, Encoding.UTF8))
            {
                if (!postoji) pisac.WriteLine("BalanceId,Asset,TotalBalance,AvailableBalance");
                pisac.WriteLine($"{stanje.BalanceId},{stanje.Asset},{stanje.TotalBalance},{stanje.AvailableBalance}");
            }
        }

        public List<CsvWalletBalance> LoadWalletBalances()
        {
            var lista = new List<CsvWalletBalance>();
            string putanjaFajla = Path.Combine(_osnovnaPutanja, "WalletBalances.csv");
            if (!File.Exists(putanjaFajla)) return lista;

            var linije = File.ReadAllLines(putanjaFajla);
            for (int i = 1; i < linije.Length; i++)
            {
                var delovi = linije[i].Split(',');
                if (delovi.Length >= 4)
                {
                    lista.Add(new CsvWalletBalance
                    {
                        BalanceId = delovi[0],
                        Asset = delovi[1],
                        TotalBalance = delovi[2],
                        AvailableBalance = delovi[3]
                    });
                }
            }
            return lista;
        }
    }
}