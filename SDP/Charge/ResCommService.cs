using FriendlyServerlessApi.Repository.DbServices;
using FriendlyServerlessApi.Validation;

namespace FriendlyServerlessApi.SDP.Charge
{
    public class ResCommService
    {
        private readonly ReserveCommit _reserveCommit;
        private readonly DbService _dbService;
        private long _reserveResult; // Dodaj kao polje klase

        public ResCommService(ReserveCommit reserveCommit, DbService dbService)
        {
            _reserveCommit = reserveCommit;
            _dbService = dbService;
        }

        public async Task<ValidationResult> ReserveAsync(ReceptionContext context)
        {
            context.Purpose = await _dbService.GetPurpose(context.KratakBroj) ?? string.Empty;
            context.ProductId = await _dbService.GetProductId(context.KratakBroj) ?? string.Empty;

            decimal iznosDopune = context.IznosDopune ?? 0m;
            decimal iznosNadoknade = Math.Ceiling(context.IznosNadoknade ?? 0m);

            _reserveResult = await _reserveCommit.ReserveAsync(new ReserveCommitRequest
            {
                msisdn = context.MsisdnSa.ToString(),
                price = iznosDopune + iznosNadoknade,
                purpose = context.Purpose,
                productID = context.ProductId
            });

            context.TransactionIDAuthorize = _reserveResult;

            if (_reserveResult.ToString().Length == 1)
            {
                await _dbService.PcooLogP2PInsert((int)PcooMetodaIdEnum.Authorize, context.ZahtevLogP2PId, context.TransactionIDAuthorize, _reserveResult.ToString().Length, context.MsisdnSa, iznosDopune + iznosNadoknade);

                //context.StatusCapture = (int)_reserveResult;
                if (_reserveResult == 4)
                {
                    context.StatusAuthorize = (int)StatusCode.InsufficientCredit; //4;
                    context.NedovoljnoKredita = true;
                    context.PorukaID = (int)PorukaID.NedovoljnoKredita;
                    var messageNedovoljno = await _dbService.GetPorukaTekstAsync((int)PorukaID.NedovoljnoKredita, null) ?? string.Empty;
                    return ValidationResult.Fail(PorukaID.NedovoljnoKredita, messageNedovoljno);
                }
                else
                {
                    context.StatusAuthorize = (int)StatusCode.Failure; //2;
                    context.PorukaID = (int)PorukaID.NeuspesanReserve;
                    var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NeuspesanReserve, null) ?? string.Empty;
                    return ValidationResult.Fail(PorukaID.NeuspesanReserve, message);
                }
            }

            context.StatusAuthorize = (int)StatusCode.Success; //1;

            await _dbService.PcooLogP2PInsert((int)PcooMetodaIdEnum.Authorize, context.ZahtevLogP2PId, context.TransactionIDAuthorize, context.StatusAuthorize, context.MsisdnSa, iznosDopune + iznosNadoknade);

            return new ValidationResult { IsSuccess = true };
        }

        public async Task<ValidationResult> CommitAsync(ReceptionContext context)
        {
            var commitResult = _reserveCommit.CommitReservationAsync(new CommitReservation
            {
                transactionID = _reserveResult.ToString() ?? string.Empty,
                purpose = context.Purpose ?? string.Empty,
            });

            if (commitResult.Result.ToString().Length == 1)
            {
                context.StatusCapture = (int)StatusCode.FailureCapture; //0;

                await _dbService.PcooLogP2PInsert((int)PcooMetodaIdEnum.Capture, context.ZahtevLogP2PId, context.TransactionIDAuthorize, context.StatusCapture, context.MsisdnSa, 0);

                context.PorukaID = (int)PorukaID.NeuspesanReserve;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NeuspesanReserve, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.NeuspesanReserve, message);
            }

            context.StatusCapture = (int)StatusCode.Success; //1;

            await _dbService.PcooLogP2PInsert((int)PcooMetodaIdEnum.Capture, context.ZahtevLogP2PId, context.TransactionIDAuthorize, context.StatusCapture, context.MsisdnSa, context.IznosDopune + context.IznosNadoknade);

            context.UspesnoDopunjen = true;
            return new ValidationResult { IsSuccess = true };
        }

        public async Task<ValidationResult> ReleaseReservationAsync(ReceptionContext context)
        {
            context.Purpose = await _dbService.GetPurpose(context.KratakBroj) ?? string.Empty;

            var releaseResult = _reserveCommit.ReleaseReservationAsync(new CommitReservation
            {
                transactionID = _reserveResult.ToString() ?? string.Empty,
                purpose = context.Purpose,
            });

            if (releaseResult.Result.ToString().Length == 1)
            {
                context.PorukaID = (int)PorukaID.NeuspesanReserve;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NeuspesanReserve, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.NeuspesanReserve, message);
            }

            return new ValidationResult { IsSuccess = true };
        }
    }

}
