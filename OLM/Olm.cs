namespace FriendlyServerlessApi.OLM
{
    public class Olm
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public Olm(HttpClient httpClient, string baseUrl)
        {
            _httpClient = httpClient;
            _baseUrl = baseUrl;
        }

        public async Task<(decimal Balance, decimal Storno)> GetConsumerUncancelledAmountsAsync(long msisdn, string accessFrontendId, long? transactionId)
        {
            var requestUrl = $"{_baseUrl}?RequestType=getConsumerUncancelledAmounts&ConsumerId={msisdn}&TransactionId={transactionId}&AccessFrontendId={accessFrontendId}";

            try
            {
                var response = await _httpClient.GetStringAsync(requestUrl);

                // Parsiranje odgovora
                var balance = ParseDecimalFromResponse(response, "UncancelledExpressCredit=", ",") +
                              ParseDecimalFromResponse(response, "UncancelledExpressCreditFee=", ",");
                var storno = ParseDecimalFromResponse(response, "UncancelledBalance.1=", ",");

                return (balance, storno);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data from OLM: {ex.Message}");
                return (-1, -1); // Vraćamo -1 za grešku
            }
        }

        private static decimal ParseDecimalFromResponse(string response, string key, string delimiter)
        {
            try
            {
                var startIndex = response.IndexOf(key, StringComparison.Ordinal) + key.Length;
                var endIndex = response.IndexOf(delimiter, startIndex, StringComparison.Ordinal);
                var value = response[startIndex..endIndex];
                return decimal.Parse(value) / 100000;
            }
            catch
            {
                return -1; // Vraćamo -1 ako parsiranje nije uspelo
            }
        }

        public async Task<bool> canBeRechargedAsync(string user, string pin, long msisdn, string AccessFrontendId, long? transactionID)
        {
            //var requestUrl = $"{_baseUrl}?RequestType=getConsumerAccountList&User={user}&Pin={pin}&ConsumerId={msisdn}&AccessFrontendId={AccessFrontendId}";
            //if (transactionID.HasValue)
            //{
            //    requestUrl += $"&TransactionId={transactionID.Value}";
            //}
            var requestUrl = $"{_baseUrl}?RequestType=getConsumerAccountList" +
                             $"&TransactionId={transactionID}" +
                             $"&ReqCred.Role=1" +
                             $"&ReqCred.UserId={msisdn}" +
                             $"&ReqCred.PIN={pin}" +
                             $"&AccessFrontendId={AccessFrontendId}" +
                             $"&UserIdList={msisdn}" +
                             "&AccountIdList=0&PINList=";

            try
            {
                var response = await _httpClient.GetStringAsync(requestUrl);
                // Parsiranje odgovora
                var expiryDateIndex = response.IndexOf("ExpiryDate.1", StringComparison.Ordinal);
                if (expiryDateIndex == -1)
                {
                    return false; // Ako ne postoji ExpiryDate, dopuna nije dozvoljena
                }

                var commaAfterExpiryDate = response.IndexOf(",", expiryDateIndex, StringComparison.Ordinal);
                var expiryDateRaw = response.Substring(expiryDateIndex, commaAfterExpiryDate - expiryDateIndex);
                var expiryDateValue = double.Parse(expiryDateRaw.Split('=')[1]);

                // Konvertovanje Unix timestamp-a u DateTime
                var expiryDate = DateTimeOffset.FromUnixTimeMilliseconds((long)expiryDateValue).UtcDateTime;
                expiryDate = expiryDate.AddDays(-365).AddDays(90); // Prilagođavanje datuma

                return DateTime.UtcNow.Date < expiryDate.Date;
            }
            catch (Exception ex)
            {
                // Logovanje greške (zamenite sa vašim mehanizmom za logovanje)
                Console.WriteLine($"Error in CanBeRechargedAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<decimal> GetBalanceAsync(string user, string pin, long msisdn, string accessFrontendId, long? transactionId)
        {
            var requestUrl = $"{_baseUrl}?RequestType=getConsumerAccountList" +
                            $"&TransactionId={transactionId}" +
                            $"&ReqCred.Role=1" +
                            $"&ReqCred.UserId={msisdn}" +
                            $"&ReqCred.PIN={pin}" +
                            $"&AccessFrontendId={accessFrontendId}" +
                            $"&UserIdList={msisdn}" +
                            "&AccountIdList=0&PINList=";
            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetStringAsync(requestUrl);

                // Parsiranje odgovora za "Balance"
                var balance = ParseBalanceFromResponse(response);
                return balance;
            }
            catch (Exception ex)
            {
                // Logovanje greške (zamenite sa vašim mehanizmom za logovanje)
                Console.WriteLine($"Error in GetBalanceAsync: {ex.Message}");
                return -1; // Vraćamo -1 u slučaju greške
            }

        }

        private static decimal ParseBalanceFromResponse(string response)
        {
            // var responseTrimed = response.Trim();
            var balanceIndex = response.IndexOf("Balance.", StringComparison.Ordinal);
            if (balanceIndex == -1)
            {
                return -1; // Ako "Balance" ne postoji, vraćamo -1
            }

            var balanceStart = response.IndexOf("=", balanceIndex, StringComparison.Ordinal) + 1;
            var balanceEnd = response.IndexOf(",", balanceStart, StringComparison.Ordinal);
            var balanceValue = decimal.Parse(response.Substring(balanceStart, balanceEnd - balanceStart)) / 100000;

            while (response.Contains("AccountId."))
            {
                int accountIdIndex = response.IndexOf("AccountId.", StringComparison.Ordinal); //response.IndexOf("AccountId.", StringComparison.Ordinal) + "AccountId.".Length;
                if (accountIdIndex > 0)
                {
                    response = response.Substring(accountIdIndex); // Pomera string za sledeću iteraciju, dodato +1
                    response = response.Substring(response.IndexOf("=", StringComparison.Ordinal) + 1);
                    int accountIdValue = int.Parse(response.Substring(0, response.IndexOf(",", StringComparison.Ordinal)));
                    if (accountIdValue == 1)
                    {
                        int nextBalanceIndex = response.IndexOf("Balance.", StringComparison.Ordinal);
                        response = response.Substring(nextBalanceIndex); // Pomera string za sledeću iteraciju, dodato +1
                        response = response.Substring(response.IndexOf("=", StringComparison.Ordinal) + 1);
                        balanceValue += decimal.Parse(response.Substring(0, response.IndexOf(",", StringComparison.Ordinal))) / 100000;
                        break;
                    }
                }
                else break;
            }

            return balanceValue; // decimal.Parse(balanceRaw) / 100000; // Konvertovanje u decimal
        }

    }

}
