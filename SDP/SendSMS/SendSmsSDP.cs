using Microsoft.Extensions.Options;
using System.Text;
using System.Text.RegularExpressions;

namespace FriendlyServerlessApi.SDP.SendSMS
{
    public class SoapCredentialsOptions
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class SendSmsRequest
    {
        public string[] Addresses { get; set; } = [];
        public string SenderName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
    public class SmsOptions
    {
        public string SenderName { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
    }
    public class SendSmsSDP
    {
        private readonly SoapCredentialsOptions _credentials;
        private readonly SmsOptions _smsOptions;

        public SendSmsSDP(IOptions<SoapCredentialsOptions> options, IOptions<SmsOptions> smsOptions)
        {
            _credentials = options.Value;
            _smsOptions = smsOptions.Value;
        }
        public async Task<string> SendAsync(SendSmsRequest request) // Task<IResult> SendAsync(SendSmsRequest request) long
        {
            var soapRequest = $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <Envelope xmlns=""http://schemas.xmlsoap.org/soap/envelope/"">
              <Header>
               <wsse:Security 
                 xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd""
                 xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd""
                 xmlns:p4=""http://schemas.xmlsoap.org/soap/envelope/""
                    p4:mustUnderstand=""1"">
             <wsse:UsernameToken>
             <wsse:Username>{_credentials.Username}</wsse:Username>
             <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText"">{_credentials.Password}</wsse:Password>
             </wsse:UsernameToken>
             </wsse:Security>
             </Header>
             <Body>
               <sendSms xmlns=""http://www.csapi.org/schema/parlayx/sms/send/v2_1/local"">
                  <addresses>{System.Security.SecurityElement.Escape(request.Addresses[0])}</addresses>
                  <senderName>{System.Security.SecurityElement.Escape(request.SenderName)}</senderName>
                  <message>{System.Security.SecurityElement.Escape(request.Message)}</message>
               </sendSms>
             </Body>
            </Envelope>";

            var endpoint = _smsOptions.Endpoint;
            // "http://vassdpqa.telekom.rs:8280/BSS/services/traffic";  //"http://vassdpqa.telekom.rs:27010/ParlayXSmsAccess/services/SendSms";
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
                    var match = Regex.Match(result, @"<ns3:result>(.*?)</ns3:result>");
                    if (match.Success && long.TryParse(match.Groups[1].Value, out long transactionId))
                    {
                        return match.Groups[1].Value; // result; // -1;
                    }
                    else
                    {
                        return match.Groups[1].Value; // result; // Return 0 if parsing fails
                    }
                }
                else
                {
                    // return Results.BadRequest(new { Error = result });
                    var match = Regex.Match(result, @"<messageId>(.*?)</messageId>");
                    var matchFault = Regex.Match(result, @"<faultstring>(.*?)</faultstring>"); //@"<messageId>(.*?)</messageId>");
                    if (match.Success)
                    {
                        string messageId = match.Groups[1].Value;
                        //if (messageId == "POL0001_9510")
                        if (messageId.StartsWith("SVC") || messageId.StartsWith("POL")) // Message Delivery Error
                        {

                            return matchFault.Groups[1].Value; // result; // Return 4 for POL0001_9510 error
                        }
                        else
                        {
                            return matchFault.Groups[1].Value;  //result; // Return 2 for other errors
                        }
                    }
                    return matchFault.Groups[1].Value;  // result; // Return 2 for other errors
                }

                //if (response.IsSuccessStatusCode)
                //{
                //    return "-1"; // Results.Ok(new { Response = result });
                //}
                //else
                //{
                //    return "0"; // Results.BadRequest(new { Error = result });
                //}
            }
            catch (Exception ex)
            {
                return ex.Message;
                // return  //  Results.Problem($"Exception occurred: {ex.Message}"); 0
            }
        }

    }

}
