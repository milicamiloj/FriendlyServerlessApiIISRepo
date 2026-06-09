using System.Text.RegularExpressions;

namespace FriendlyServerlessApi.eVoucher
{
    public class eVoucherRecharge
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public eVoucherRecharge(HttpClient httpClient, string baseUrl)
        {
            _httpClient = httpClient;
            _baseUrl = baseUrl;
        }

        public async Task<TResult> rechargeAmountTAsync(long transactionId, decimal amount, string user, string pin, long msisdn, string accessFrontendId, string purpose)
        {
            var requestUrl = $"{_baseUrl}?RequestType=rechargeAmount" +
                                $"&Money.Currency=DIN" +
                                $"&TransactionId={transactionId}" +
                                $"&Money.Amount={amount}" +
                                //$"&Money.Amount=10000000" +
                                $"&ReqCred.Role=4" +
                                $"&ReqCred.UserId={user}" +
                                //$"&ReqCred.UserId=TelekomTest" +
                                $"&ReqCred.PIN={pin}" +
                                //$"&ReqCred.PIN=Telekom1." +
                                $"&AccessFrontendId={accessFrontendId}" + // accessFrontendId is hardcoded as per original code, can be parameterized if needed
                                $"&ConsumerId={msisdn}" +
                                $"&Purpose={purpose}";

            var result = await _httpClient.GetFromJsonAsync<TResult>(requestUrl);
            if (result is null)
                throw new InvalidOperationException("Failed to deserialize response to TResult.");
            return result;
            //return await _httpClient.GetFromJsonAsync<TResult>(requestUrl);


        }
        // kako da mi task vrati više od jedne vrednosti

        public async Task<(long TransactionID, int ExecutionStatus)> rechargeAmountAsyncT(
                           long transactionId, decimal amount, string user, string pin, long msisdn, string accessFrontendId, string purpose)
        {
            var requestUrl = $"{_baseUrl}?RequestType=rechargeAmount" +
                                $"&Money.Currency=DIN" +
                                $"&TransactionId={transactionId}" +
                                $"&Money.Amount={amount}" +
                                $"&ReqCred.Role=4" +
                                $"&ReqCred.UserId={user}" +
                                $"&ReqCred.PIN={pin}" +
                                $"&AccessFrontendId={accessFrontendId}" +
                                $"&ConsumerId={msisdn}" +
                                $"&Purpose={purpose}";

            try
            {
                var response = await _httpClient.GetStringAsync(requestUrl);

                // Primer response-a: "TransactionID=15505900000017 ExecutionStatus=1"
                var match = Regex.Match(response, @"TransactionID=(\d+)\s+ExecutionStatus=(\d+)");
                if (match.Success &&
                    long.TryParse(match.Groups[1].Value, out long extractedTransactionId) &&
                    int.TryParse(match.Groups[2].Value, out int executionStatus))
                {
                    return (extractedTransactionId, executionStatus);
                }

                Console.WriteLine("TransactionID or ExecutionStatus not found or invalid.");
                return (0, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data from eVoucher: {ex.Message}");
                return (-1, -1);
            }
        }


        public async Task<long> rechargeAmountAsync(long transactionId, decimal amount, string user, string pin, long msisdn, string accessFrontendId, string purpose)
        {
            var requestUrl = $"{_baseUrl}?RequestType=rechargeAmount" +
                                $"&Money.Currency=DIN" +
                                $"&TransactionId={transactionId}" +
                                $"&Money.Amount={amount}" +
                                //$"&Money.Amount=10000000" +
                                $"&ReqCred.Role=4" +
                                $"&ReqCred.UserId={user}" +
                                //$"&ReqCred.UserId=TelekomTest" +
                                $"&ReqCred.PIN={pin}" +
                                //$"&ReqCred.PIN=Telekom1." +
                                $"&AccessFrontendId={accessFrontendId}" + // accessFrontendId is hardcoded as per original code, can be parameterized if needed
                                $"&ConsumerId={msisdn}" +
                                $"&Purpose={purpose}";

            //if (transactionId.HasValue)
            //{
            //    requestUrl += $"&TransactionId={transactionId.Value}";
            //}
            try
            {
                var response = await _httpClient.GetStringAsync(requestUrl);

                // Primer response-a: "TransactionID=15505900000017 ExecutionStatus=1"
                var match = Regex.Match(response, @"TransactionID=(\d+)");
                if (match.Success && long.TryParse(match.Groups[1].Value, out long extractedTransactionId))
                {
                    return extractedTransactionId;
                }

                Console.WriteLine("TransactionID not found or invalid.");
                return 0; // Ili: throw new Exception("TransactionID not found.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data from eVoucher: {ex.Message}");
                return 0;
            }
        }
    }

    public class EVoucherRequest
    {
        public string? requestType { get; set; }
        public string? currency { get; set; }
        public long transactionId { get; set; }
        public long amount { get; set; }
        public int role { get; set; }
        public string? userId { get; set; }
        public string? pin { get; set; }
        public string? accessFrontendId { get; set; }
        public string? consumerId { get; set; }
        public string? purpose { get; set; }
    }

}
