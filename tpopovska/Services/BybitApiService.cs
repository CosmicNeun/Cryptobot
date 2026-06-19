using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using tpopovska.Core.DTO;
using tpopovska.Core.Interfaces;
using tpopovska.Core.Models;

namespace tpopovska.Services
{
    public class BybitApiService : IBybitApiService
    {
        private readonly HttpClient _httpKlijent;
        private readonly string _apiKljuc;
        private readonly string _apiTajniKljuc;
        private readonly string _osnovnaAdresa;

        public BybitApiService(string apiKljuc, string apiTajniKljuc, bool koristiTestnuMrezu = true)
        {
            _httpKlijent = new HttpClient();
            _apiKljuc = apiKljuc;
            _apiTajniKljuc = apiTajniKljuc;
            _osnovnaAdresa = "https://api-demo.bybit.com";
        }
         
        private string GenerisiPotpis(string tajna, string poruka)
        {
            byte[] bajtoviKljuca = Encoding.UTF8.GetBytes(tajna);
            byte[] bajtoviPoruke = Encoding.UTF8.GetBytes(poruka);
            using (var hmac = new HMACSHA256(bajtoviKljuca))
            {
                return BitConverter.ToString(hmac.ComputeHash(bajtoviPoruke)).Replace("-", "").ToLower();
            }
        }

        public async Task<long> GetServerTimeAsync()
        {
            string url = _osnovnaAdresa + "/v5/market/time";

            string json = await _httpKlijent.GetStringAsync(url);

            var response = JsonConvert.DeserializeObject<ServerTimeResponse>(json);

            return response.Time;
        }

        private async Task<HttpRequestMessage> KreirajZahtev(HttpMethod method, string endpoint, string queryOrBody)
        {
            long serverTime = await GetServerTimeAsync();

            string timestamp = serverTime.ToString();
            string recvWindow = "20000";

            string signaturePayload = timestamp + _apiKljuc + recvWindow + queryOrBody;
            string signature = GenerisiPotpis(_apiTajniKljuc, signaturePayload);

            string fullUrl = _osnovnaAdresa + endpoint;

            if (method == HttpMethod.Get && !string.IsNullOrEmpty(queryOrBody))
            {
                fullUrl += "?" + queryOrBody;
            }

            var request = new HttpRequestMessage(method, fullUrl);

            request.Headers.Add("X-BAPI-API-KEY", _apiKljuc);
            request.Headers.Add("X-BAPI-SIGN", signature);
            request.Headers.Add("X-BAPI-TIMESTAMP", timestamp);
            request.Headers.Add("X-BAPI-RECV-WINDOW", recvWindow);
            request.Headers.Add("X-BAPI-SIGN-TYPE", "2");

            if (method == HttpMethod.Post)
            {
                request.Content = new StringContent(queryOrBody, Encoding.UTF8, "application/json");
            }

            return request;
        }

        public async Task<BybitResponse<T>> GetAsync<T>(string krajnjaTacka, string tekstUpita, bool jePrivatno)
        {
            if (!jePrivatno)
            {
                string adresa = _osnovnaAdresa + krajnjaTacka + (string.IsNullOrEmpty(tekstUpita) ? "" : "?" + tekstUpita);
                string siroviJson = await _httpKlijent.GetStringAsync(adresa);
                return JsonConvert.DeserializeObject<BybitResponse<T>>(siroviJson);
            }
            else
            {
                var zahtev = await KreirajZahtev(HttpMethod.Get, krajnjaTacka, tekstUpita);
                var odgovor = await _httpKlijent.SendAsync(zahtev);
                string siroviJson = await odgovor.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<BybitResponse<T>>(siroviJson);
            }
        }

        public async Task<string> PostAsync(string krajnjaTacka, string jsonTelo)
        {
            System.Diagnostics.Debug.WriteLine(jsonTelo);

            var zahtev = await KreirajZahtev(HttpMethod.Post, krajnjaTacka, jsonTelo);
            var odgovor = await _httpKlijent.SendAsync(zahtev);
            return await odgovor.Content.ReadAsStringAsync();
        }
    }
}