
using FriendlyServerlessApi.Repository.DbServices;
using FriendlyServerlessApi.SDP.SendSMS;

namespace FriendlyServerlessApi.Validation
{
    public class HandleFailure
    {
        private readonly DbService _dbService;
        private readonly SendSms _sendSms;

        public HandleFailure(DbService dbService, SendSms sendSms)
        {
            _dbService = dbService;
            _sendSms = sendSms;
        }
        public async Task<notifySmsReceptionResponse> HandleFailureAsync(ReceptionContext context, ValidationResult result)
        {
            var smsMessage = result.Message ?? string.Empty;

            await _sendSms.SendSmsAsync(context, context.MsisdnSa, smsMessage);

            await _dbService.ZahtevInsertAsync(context.ZahtevLogP2PId, context.KratakBroj, context.PorukaID, context.PorukaIdNa, context.BlackListaID, 
                context.MsisdnTypeSa,context.MsisdnTypeNa, context.MsisdnSa, context.MsisdnNa, context.StatusAuthorize, context.StatusRecharge, context.StatusCapture,
                context.TransactionIDAuthorize, context.TransactionIDRecharge, context.IznosDopune, context.TransakcioniDnevniLimitP2P, context.TransakcioniMesecniLimitP2P,
                context.MesecniLimitP2P, context.DnevniLimitP2P, context.NedovoljnoKredita, context.UspesnoDopunjen);

            return new notifySmsReceptionResponse();
        }
    }
}
