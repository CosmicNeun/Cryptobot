using System.Collections.Generic;
using System.Threading.Tasks;
using tpopovska.Core.DTO;
using tpopovska.Core.Interfaces;
using tpopovska.Core.Models;
using Newtonsoft.Json;

namespace tpopovska.Services
{
    public class WalletService : IWalletService
    {
        private readonly IBybitApiService _apiServis;

        public WalletService(IBybitApiService apiServis)
        {
            _apiServis = apiServis;
        }

        public async Task<List<CoinBalanceDto>> GetBalancesAsync(string tipNaloga = "UNIFIED")
        {
            var odgovor = await _apiServis.GetAsync<WalletContainer>("/v5/account/wallet-balance", $"accountType={tipNaloga}", true);

            if (odgovor?.Result?.List != null && odgovor.Result.List.Count > 0)
            {
                return odgovor.Result.List[0].Coin;
            }
            return new List<CoinBalanceDto>();
        }

        public async Task<string> RequestDemoFundsAsync(string iznos)
        {
            string body =
                "{ " +
                "\"adjustType\":0," +
                "\"utaDemoApplyMoney\":[{\"coin\":\"USDT\",\"amountStr\":\"" + iznos + "\"}]" +
                "}";

            return await _apiServis.PostAsync(
                "/v5/account/demo-apply-money",
                body
            );
        }

        public async Task<string> WithdrawDemoFundsAsync(string iznos)
        {
            string body =
                "{ " +
                "\"adjustType\":1," +
                "\"utaDemoApplyMoney\":[{\"coin\":\"USDT\",\"amountStr\":\"" + iznos + "\"}]" +
                "}";

            return await _apiServis.PostAsync(
                "/v5/account/demo-apply-money",
                body
            );
        }
    }
}