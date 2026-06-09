using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace FriendlyServerlessApi.SDP.Charge
{
    public class ReserveCommitRequest
    {
        public string msisdn { get; set; } = string.Empty;
        public decimal price { get; set; } = 0;
        public string purpose { get; set; } = string.Empty;
        public string productID { get; set; } = string.Empty;
    }

    public class CommitReservation
    {
        [Required]
        public string transactionID { get; set; } = string.Empty;

        [Required]
        public string purpose { get; set; } = string.Empty;
    }
    public class ReserveCommitCredentialsOptions
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string EndpointBSS { get; set; } = string.Empty; // Dodato

    }

    public class ReserveCommit
    {
        // ne želim da mi credentials budu u kodu, već da ih uzmem iz appsettings.json
        private readonly ReserveCommitCredentialsOptions _credentials;
        public ReserveCommit(IOptions<ReserveCommitCredentialsOptions> options)
        {
            _credentials = options.Value;
            //var endpoint = _credentials.Endpoint;
        }

        public async Task<long> ReserveAsync(ReserveCommitRequest request)
        {
            // Response:
            //< soap:Envelope xmlns:soap = "http://schemas.xmlsoap.org/soap/envelope/" >
            //    < soap:Body >
            //        < ns2:chargingResponse xmlns:ns2 = "http://www.ericsson.com/schema/ts_sdp/bss_manager/v1_0/local" xmlns: ns3 = "http://www.ericsson.com/schema/ts_sdp/common/v1_0" >
            //            < ns2:transactionID > 10000000078769 </ ns2:transactionID >
            //        </ ns2:chargingResponse >
            //    </ soap:Body >
            //</ soap:Envelope >

            //var soapRequest = $@"<?xml version=""1.0"" encoding=""utf-8""?>
            //<Envelope xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
            //  <Header>
            //   <wsse:Security 
            //     xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd""
            //     xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd""
            //     xmlns:p4=""http://schemas.xmlsoap.org/soap/envelope/""
            //        p4:mustUnderstand=""1"">
            // <wsse:UsernameToken>
            // <wsse:Username>S-VBQNQU17201_S-VBQNQU17201-1_1@P-eJXDU0TgZo0</wsse:Username>
            // <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText"">telekom1.</wsse:Password>
            // </wsse:UsernameToken>
            // </wsse:Security>
            // </Header>
            // <Body>
            //   <reserveChargingRequest xmlns=""http://www.csapi.org/schema/parlayx/sms/send/v2_1/local"">
            //      <msisdn>{System.Security.SecurityElement.Escape(request.msisdn)}</msisdn >
            //      <price>{System.Security.SecurityElement.Escape(request.price.ToString())}</price>
            //      <purpose>{System.Security.SecurityElement.Escape(request.purpose)}</purpose>
            //      <productID>{System.Security.SecurityElement.Escape(request.productID)}</productID>
            //   </reserveChargingRequest>
            // </Body>
            //</Envelope>";
            var soapRequest = $@"<soapenv:Envelope xmlns:loc=""http://www.ericsson.com/schema/ts_sdp/bss_manager/v1_0/local"" xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
                 <soapenv:Header>
                 <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"" xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                 <wsse:UsernameToken wsu:Id=""UsernameToken-389484B1D5AC9445B917513651544963"">
                 <wsse:Username>{_credentials.Username}</wsse:Username>
                 <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest"">{_credentials.Password}</wsse:Password>
                 <wsse:Nonce EncodingType=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"">dlKRHkJyMrVnPFr9COj89A==</wsse:Nonce>
                 <wsu:Created>2025-07-01T10:19:14.495Z</wsu:Created>
                 </wsse:UsernameToken>
                 </wsse:Security>
                 </soapenv:Header>
                 <soapenv:Body>
                 <loc:reserveChargingRequest>
                 <loc:msisdn>{System.Security.SecurityElement.Escape(request.msisdn)}</loc:msisdn>
                 <loc:price>{System.Security.SecurityElement.Escape(request.price.ToString())}</loc:price>
                 <loc:purpose>{System.Security.SecurityElement.Escape(request.purpose)}</loc:purpose>
                 <loc:productID>{System.Security.SecurityElement.Escape(request.productID)}</loc:productID>
                 </loc:reserveChargingRequest>
                 </soapenv:Body>
                 </soapenv:Envelope>";

            var endpoint = _credentials.EndpointBSS;  //"http://vassdp.telekom.rs:8280/BSS/services/traffic";
            var content = new StringContent(soapRequest, Encoding.UTF8, "text/xml");

            content.Headers.Clear();
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/xml");
            content.Headers.Add("SOAPAction", "");

            var client = new HttpClient();

            try
            {
                var response = await client.PostAsync(endpoint, content);
                var result = await response.Content.ReadAsStringAsync();
                // parse result as substring of length 14
                //result = result.Substring(result.IndexOf("<loc:transactionID>") + 258, 14);

                if (response.IsSuccessStatusCode)
                {
                    //return Results.Ok(new { Response = result });
                    //return long.TryParse(result, out long transactionId) ? transactionId : 0;
                    var match = Regex.Match(result, @"<ns2:transactionID>(.*?)</ns2:transactionID>");
                    if (match.Success && long.TryParse(match.Groups[1].Value, out long transactionId))
                    {
                        return transactionId;
                    }
                    else
                    {
                        return 0; // Return 0 if parsing fails
                    }
                }
                else
                {
                    // return Results.BadRequest(new { Error = result });
                    var match = Regex.Match(result, @"<messageId>(.*?)</messageId>");
                    if (match.Success)
                    {
                        string messageId = match.Groups[1].Value;
                        if (messageId == "POL0001_9510")
                        {
                            return 4; // Return 0 for POL0001_9510 error
                        }
                        else
                        {
                            return 2; // Return 2 for other errors
                        }
                    }
                    return 2; // Return 2 for other errors
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<long> CommitReservationAsync(CommitReservation request)
        {
            var soapRequest = $@"<soapenv:Envelope xmlns:loc=""http://www.ericsson.com/schema/ts_sdp/bss_manager/v1_0/local"" xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
            <soapenv:Header>
            <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"" xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
            <wsse:UsernameToken wsu:Id=""UsernameToken-389484B1D5AC9445B917513651544963"">
            <wsse:Username>{_credentials.Username}</wsse:Username>
            <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest"">{_credentials.Password}</wsse:Password>
            <wsse:Nonce EncodingType=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"">dlKRHkJyMrVnPFr9COj89A==</wsse:Nonce>
            <wsu:Created>2025-07-01T10:19:14.495Z</wsu:Created>
            </wsse:UsernameToken>
            </wsse:Security>
            </soapenv:Header>
               <soapenv:Body>
                  <loc:commitChargingRequest>
                     <loc:transactionID>{System.Security.SecurityElement.Escape(request.transactionID)}</loc:transactionID>
                     <loc:purpose>{System.Security.SecurityElement.Escape(request.purpose)}</loc:purpose>
                  </loc:commitChargingRequest>
               </soapenv:Body>
            </soapenv:Envelope>";

            var endpoint = _credentials.EndpointBSS;
            // "http://vassdpqa.telekom.rs:8280/BSS/services/traffic";  //"http://vassdp.telekom.rs:8280/BSS/services/traffic";
            var content = new StringContent(soapRequest, Encoding.UTF8, "text/xml");

            content.Headers.Clear();
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/xml");
            content.Headers.Add("SOAPAction", "");

            var client = new HttpClient();

            try
            {
                var response = await client.PostAsync(endpoint, content);
                var result = await response.Content.ReadAsStringAsync();
                // parse result as substring of length 14
                //result = result.Substring(result.IndexOf("<loc:transactionID>") + 258, 14);

                if (response.IsSuccessStatusCode)
                {
                    //return Results.Ok(new { Response = result });
                    //return long.TryParse(result, out long transactionId) ? transactionId : 0;
                    var match = Regex.Match(result, @"<ns2:transactionID>(.*?)</ns2:transactionID>");
                    if (match.Success && long.TryParse(match.Groups[1].Value, out long transactionId))
                    {
                        return transactionId;
                    }
                    else
                    {
                        return 0; // Return 0 if parsing fails
                    }
                }
                else
                {
                    // return Results.BadRequest(new { Error = result });
                    var match = Regex.Match(result, @"<messageId>(.*?)</messageId>");
                    if (match.Success)
                    {
                        string messageId = match.Groups[1].Value;
                        // servis može da vrati POL0001_22 - No transaction found/Transaction already committed
                        // ili POL0001_9510 - End user is out-of-credit
                        // ili POL0001_9511 - Other charging error
                        if (messageId == "POL0001_9510")
                        {
                            return 4; // Return 0 for POL0001_9510 error
                        }
                        else
                        {
                            return 2; // Return 2 for other errors
                        }
                    }
                    return 2; // Return 2 for other errors
                }
            }
            catch (Exception)
            {
                return 0;
                // return Results.Problem($"Exception occurred: {ex.Message}");
            }
        }

        public async Task<long> ReleaseReservationAsync(CommitReservation request)
        {
            var soapRequest = $@"<soapenv:Envelope xmlns:loc=""http://www.ericsson.com/schema/ts_sdp/bss_manager/v1_0/local"" xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"">
            <soapenv:Header>
            <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"" xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
            <wsse:UsernameToken wsu:Id=""UsernameToken-389484B1D5AC9445B917513651544963"">
            <wsse:Username>{_credentials.Username}</wsse:Username>
            <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest"">{_credentials.Password}</wsse:Password>
            <wsse:Nonce EncodingType=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"">dlKRHkJyMrVnPFr9COj89A==</wsse:Nonce>
            <wsu:Created>2025-07-01T10:19:14.495Z</wsu:Created>
            </wsse:UsernameToken>
            </wsse:Security>
            </soapenv:Header>
            <soapenv:Body>
              <loc:releaseChargingRequest>
                 <loc:transactionID>{System.Security.SecurityElement.Escape(request.transactionID)}</loc:transactionID>
                 <loc:purpose>{System.Security.SecurityElement.Escape(request.purpose)}</loc:purpose>
              </loc:releaseChargingRequest>
           </soapenv:Body>
           </soapenv:Envelope>";

            var endpoint = _credentials.EndpointBSS;
            // "http://vassdpqa.telekom.rs:8280/BSS/services/traffic";  //"http://vassdp.telekom.rs:8280/BSS/services/traffic";
            var content = new StringContent(soapRequest, Encoding.UTF8, "text/xml");

            content.Headers.Clear();
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/xml");
            content.Headers.Add("SOAPAction", "");

            var client = new HttpClient();

            try
            {
                var response = await client.PostAsync(endpoint, content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var match = Regex.Match(result, @"<ns2:transactionID>(.*?)</ns2:transactionID>");
                    if (match.Success && long.TryParse(match.Groups[1].Value, out long transactionId))
                    {
                        return transactionId;
                    }
                    else
                    {
                        return 0; // Return 0 if parsing fails
                    }
                }
                else
                {
                    var match = Regex.Match(result, @"<messageId>(.*?)</messageId>");
                    if (match.Success)
                    {
                        string messageId = match.Groups[1].Value;
                        // servis može da vrati POL0001_22 - No transaction found/Transaction already committed
                        // ili POL0001_9510 - End user is out-of-credit
                        // ili POL0001_9511 - Other charging error
                        if (messageId == "POL0001_9510")
                        {
                            return 4; // Return 0 for POL0001_9510 error
                        }
                        else
                        {
                            return 2; // Return 2 for other errors
                        }
                    }
                    return 2; // Return 2 for other errors
                }
            }
            catch (Exception)
            {
                return 0;
                // return Results.Problem($"Exception occurred: {ex.Message}");
            }
        }
    }


}
