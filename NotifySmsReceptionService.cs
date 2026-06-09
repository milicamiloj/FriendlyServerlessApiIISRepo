using FriendlyServerlessApi.eVoucher;
using FriendlyServerlessApi.Repository.DbServices;
using FriendlyServerlessApi.SDP.Charge;
using FriendlyServerlessApi.SDP.SendSMS;
using FriendlyServerlessApi.Validation;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;

namespace FriendlyServerlessApi
{
    public class NotifySmsReceptionService : SmsNotification
    {
        private readonly DbService _dbService;
        private readonly ValidateRequest _validateRequest;
        private readonly HandleFailure _handleFailure;
        private readonly ResCommService _resCommService;
        private readonly eVoucherService _eVoucherService;
        private readonly SendSms _sendSms;
        public NotifySmsReceptionService(DbService dbService, ValidateRequest validateRequest, HandleFailure handleFailure,
            ResCommService resCommService, eVoucherService eVoucherService, SendSms sendSms)
        {
            _dbService = dbService;
            _validateRequest = validateRequest;
            _handleFailure = handleFailure;
            _resCommService = resCommService;
            _eVoucherService = eVoucherService;
            _sendSms = sendSms;
        }
        public async Task<notifySmsReceptionResponse> notifySmsReception(notifySmsReceptionRequest request)
        {
            var context = ReceptionContext.BuildContext(request);

            context.ZahtevLogP2PId = await _dbService.LogZahtevP2PAsync(context.MsisdnSa, context.KratakBroj, context.Message); // (msisdnSa, kratakBrojValue, message);

            var validationResult = await _validateRequest.CheckDBLimitsAsync(context);
            if (!validationResult.IsSuccess) return await _handleFailure.HandleFailureAsync(context, validationResult);

            validationResult = await _validateRequest.ValidateRequestLDAPAsync(context);
            if (!validationResult.IsSuccess) return await _handleFailure.HandleFailureAsync(context, validationResult);

            validationResult = await _validateRequest.CheckDbBlackList(context, false, true);
            if (!validationResult.IsSuccess) return await _handleFailure.HandleFailureAsync(context, validationResult);

            validationResult = await _validateRequest.CheckBalanceAsync(context);
            if (!validationResult.IsSuccess) return await _handleFailure.HandleFailureAsync(context, validationResult);

            validationResult = await _validateRequest.CheckDbBlackList(context, true, false);
            if (!validationResult.IsSuccess) return await _handleFailure.HandleFailureAsync(context, validationResult);

            validationResult = await _resCommService.ReserveAsync(context);
            if (!validationResult.IsSuccess) return await _handleFailure.HandleFailureAsync(context, validationResult);

            validationResult = await _eVoucherService.RechargeEVoucherAsync(context);
            if (!validationResult.IsSuccess)
            {
                validationResult = await _resCommService.ReleaseReservationAsync(context); // Call reserve to release the reservation
                // if (!validationResult.IsSuccess) 
                return await _handleFailure.HandleFailureAsync(context, validationResult);
            }
            else
            {
                validationResult = await _resCommService.CommitAsync(context);
                if (!validationResult.IsSuccess) return await _handleFailure.HandleFailureAsync(context, validationResult);
                //}

                var rez = await _sendSms.SendSmsAsync(context, context.MsisdnSa, await _sendSms.BuildSmsMessageAsync(context, true));
                rez = await _sendSms.SendSmsAsync(context, context.MsisdnNa, await _sendSms.BuildSmsMessageAsync(context, false));

                context.ZahtevP2PId = await _dbService.ZahtevInsertAsync(context.ZahtevLogP2PId, context.KratakBroj, context.PorukaID, context.PorukaIdNa, context.BlackListaID,
                                       context.MsisdnTypeSa, context.MsisdnTypeNa, context.MsisdnSa, context.MsisdnNa, context.StatusAuthorize, context.StatusRecharge, context.StatusCapture,
                                       context.TransactionIDAuthorize, context.TransactionIDRecharge, context.IznosDopune, context.TransakcioniDnevniLimitP2P, context.TransakcioniMesecniLimitP2P,
                                       context.MesecniLimitP2P, context.DnevniLimitP2P, context.NedovoljnoKredita, context.UspesnoDopunjen);

                await _dbService.DopunaInsertAsync(context.MsisdnSa, context.ZahtevP2PId, context.IznosDopune);

            }
            return new notifySmsReceptionResponse();
        }
        public Task<notifySmsDeliveryReceiptResponse1> notifySmsDeliveryReceiptAsync(notifySmsDeliveryReceiptRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<notifySmsReceptionResponse1> notifySmsReceptionAsync(notifySmsReceptionRequest request)
        {
            var response = notifySmsReception(request).Result;
            return Task.FromResult(new notifySmsReceptionResponse1(response));
        }
    }
}
