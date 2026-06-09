using FriendlyServerlessApi.Repository.DbRepository;
using FriendlyServerlessApi.Repository.DbServices;
using FriendlyServerlessApi.Validation;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

namespace FriendlyServerlessApi.SDP.SendSMS
{
    public class SendSms
    {
        private readonly DbService _dbService;
        private readonly SendSmsSDP _send;
        private readonly string _senderName;
        private readonly string _endpoint;
        public SendSms(DbService dbService, SendSmsSDP send, IOptions<SmsOptions> smsOptions)
        {
            _dbService = dbService;
            _send = send;
            _senderName = smsOptions.Value.SenderName;
            _endpoint = smsOptions.Value.Endpoint;
        }

        internal static ReceptionContext BuildContext(notifySmsReceptionRequest request)
        {
            throw new NotImplementedException();
        }

        //public async Task<bool> IsEndpointAvailableAsync()
        //{
        //    var client = new HttpClient();
        //    try
        //    {
        //        var response = await client.GetAsync("http://vassdpqa.telekom.rs:27010/ParlayXSmsAccess/services/SendSms");
        //        var available = response.IsSuccessStatusCode;
        //        _logger.LogInformation("SDP endpoint dostupan: {Available}", available);
        //        return available;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Greška pri proveri dostupnosti SDP endpointa");
        //        return false;
        //    }
        //}
        public async Task<string> BuildSmsMessageAsync(ReceptionContext ctx, bool v)
        {
            var poruka = string.Empty;

            if (v)
            {
                int porukaId = (int)PorukaID.UspesnaObradaNa;
                poruka = await _dbService.GetPorukaTekstAsync(porukaId, null);

                var brojZaPrikaz = ctx.MsisdnSa.ToString();
                brojZaPrikaz = Regex.Replace(brojZaPrikaz, @"^381", "0");

                ctx.PorukaID = porukaId;

                poruka = string.Format(poruka ?? string.Empty, ctx.IznosDopune, ctx.MsisdnNa, ctx.IznosNadoknade);
            }
            else
            {
                int porukaId = (int)PorukaID.UspesnaObradaSa;
                poruka = await _dbService.GetPorukaTekstAsync(porukaId, null);

                var brojZaPrikaz = ctx.MsisdnSa.ToString();
                brojZaPrikaz = Regex.Replace(brojZaPrikaz, @"^381", "0");

                ctx.PorukaIdNa = porukaId;

                poruka = string.Format(poruka ?? string.Empty, ctx.IznosDopune, brojZaPrikaz);
            }

            return poruka.Replace(",00", "").Replace(".00", "");
        }

        public async Task<string> SendSmsAsync(ReceptionContext ctx, long msisdn, string poruka)
        {
            //if (!await IsEndpointAvailableAsync())
            //{
            //    // Možeš logovati i vratiti poruku o nedostupnosti servisa
            //    return "SDP endpoint nije dostupan.";
            //}

            var rez = await _send.SendAsync(new SendSmsRequest
            {
                Addresses = new[] { $"tel:+{msisdn}" },
                SenderName = _senderName,
                Message = poruka
            });

            if (rez != "-1") //!= -1)
            {
                var errorLog = new ErrorLog
                {
                    MSISDN = ctx?.MsisdnSa,
                    ZahtevID = ctx?.ZahtevLogId,
                    Metod = "sendSms",
                    Greska = rez.ToString()
                    // GreskaOpis i GreskaSistem možeš izostaviti, jer su nullable
                };
                await _dbService.ErrorLogInsert(errorLog); //(context.MsisdnSa, context.ZahtevId, null, null, "sendSms", rez.ToString());
            }

            return rez;
        }

        //public async Task SendConfirmationSmsAsync(ReceptionContext context)
        //{
        //    context.PorukaNa = await BuildSmsMessageAsync(context);
        //    await SendSmsAsync(context, context.MsisdnNa, context.PorukaNa);
        //}
    }

}
