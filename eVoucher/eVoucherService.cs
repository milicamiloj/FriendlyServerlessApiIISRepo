using FriendlyServerlessApi.Repository.DbServices;
using FriendlyServerlessApi.Validation;

namespace FriendlyServerlessApi.eVoucher
{
    public class eVoucherService
    {
        private readonly eVoucherRecharge _eVoucherRecharge;
        private readonly DbService _dbService;
        public eVoucherService(eVoucherRecharge eVoucherRecharge, DbService dbService)
        {
            _eVoucherRecharge = eVoucherRecharge;
            _dbService = dbService;
        }

        public async Task<ValidationResult> RechargeEVoucherAsync(ReceptionContext context)
        {
            context.TransactionIDRecharge = await _dbService.GetTransactionID();
            var user = await _dbService.GetMerchantID(context.KratakBroj) ?? string.Empty;
            var pin = await _dbService.GetPinID(context.KratakBroj) ?? string.Empty; // Ensure pin is not null
            var accessFrontendId = await _dbService.GetAccessFrontendID(context.KratakBroj) ?? string.Empty;
            var purpose = await _dbService.GetPurpose(context.KratakBroj) ?? string.Empty;

            decimal iznosDopune = context.IznosDopune ?? 0m;
            //decimal iznosNadoknade = Math.Ceiling(context.IznosNadoknade ?? 0m);

            var (transactionID, executionStatus) = await _eVoucherRecharge.rechargeAmountAsyncT(
                (long)context.TransactionIDRecharge,
                (iznosDopune) * 100000,
                user,
                pin,
                context.MsisdnNa,
                accessFrontendId,
                purpose
            );

            await _dbService.PcooLogP2PInsert((int)PcooMetodaIdEnum.Recharge, context.ZahtevLogP2PId, context.TransactionIDRecharge, executionStatus, context.MsisdnSa, iznosDopune);

            if (executionStatus != 1)
            {
                context.StatusRecharge = executionStatus;
                context.PorukaID = (int)PorukaID.SistemskaGreska;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.SistemskaGreska, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.SistemskaGreska, message);
            }

            context.StatusRecharge = executionStatus;
            return new ValidationResult { IsSuccess = true };
        }
    }

}
