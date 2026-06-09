
using FriendlyServerlessApi.Repository.DbRepository;
using FriendlyServerlessApi.Validation;

namespace FriendlyServerlessApi.Repository.DbServices
{
    public class DbService : IDbService
    {
        private readonly IDbRepository _dbRepository;
        public DbService(IDbRepository dbRepository)
        {
            _dbRepository = dbRepository;
        }

        public async Task<long> LogZahtevP2PAsync(long msisdn, string kratakBroj, string dolaznaPoruka)
        {
            var zahtevLog = new ZahtevLogP2P
            {
                MSISDN = msisdn,
                KratakBroj = kratakBroj,
                DolaznaPoruka = dolaznaPoruka
            };

            return await _dbRepository.AddAsync(zahtevLog);
        }

        public async Task<long> ZahtevInsertAsync(long? zahtevLogP2PID, string? KratakBroj, int? porukaIdSa, int? porukaIdNa, int? blackListaId, int? tipKorisnikaIDSa,
    int? tipKorisnikaIDNa, long? msisdnSa, long? msisdnNa, int? statusAuthorize, int? statusRecharge, int? statusCapture, long? transactionIDAuthorize, long? transactionIDRecharge,
    decimal? iznosDopune, bool? transakcioniDnevniLimitP2P, bool? transakcioniMesecniLimitP2P, bool? mesecniLimitP2P, bool? dnevniLimitP2P, bool? nedovoljnoKredita, bool? uspesnoDopunjen)
        {
            var zahtev = new ZahtevP2P
            {
                ZahtevLogP2PID = zahtevLogP2PID,
                KratakBroj = KratakBroj,
                PorukaIDSa = porukaIdSa,
                PorukaIDNa = porukaIdNa,
                BlackListaID = blackListaId,
                TipKorisnikaIDSa = tipKorisnikaIDSa,
                TipKorisnikaIDNa = tipKorisnikaIDNa,
                MSISDNsa = msisdnSa,
                MSISDNna = msisdnNa,
                StatusAuthorize = statusAuthorize,
                StatusRecharge = statusRecharge,
                StatusCapture = statusCapture,
                TransactionIDAuthorize = transactionIDAuthorize,
                TransactionIDRecharge = transactionIDRecharge,
                IznosDopune = iznosDopune,
                TransakcioniDnevniLimitP2P = transakcioniDnevniLimitP2P,
                TransakcioniMesecniLimitP2P = transakcioniMesecniLimitP2P,
                MesecniLimitP2P = mesecniLimitP2P,
                DnevniLimitP2P = dnevniLimitP2P,
                NedovoljnoKredita = nedovoljnoKredita,
                UspesnoDopunjen = uspesnoDopunjen
            };

            return await _dbRepository.AddAsync(zahtev);

        }



        public async Task<string?> Regex(string kratakBroj)
        {
            return await _dbRepository.Regex(kratakBroj);
        }

        public async Task<string?> GetPorukaTekstAsync(int porukaID, decimal? limit)
        {
            var result = await _dbRepository.GetPorukaTekstAsync(porukaID, limit);

            if (limit.HasValue && !string.IsNullOrEmpty(result))
                result = string.Format(result, limit.Value);

            return result ?? string.Empty;
        }

        public async Task<ValidationResult> FailAsync(PorukaID id)
        {
            var text = await GetPorukaTekstAsync((int)id, null) ?? string.Empty;
            return ValidationResult.Fail(id, text);
        }

        public async Task<decimal?> GetLimitOd(string kratakBroj)
        {
            return await _dbRepository.GetLimitOd(kratakBroj);
        }
        public async Task<decimal?> GetLimitDo(string kratakBroj)
        {
            return await _dbRepository.GetLimitDo(kratakBroj);
        }

        public async Task<int?> LimitMesecno(string kratakBroj) //(int tipKorisnikaID)
        {
            return await _dbRepository.LimitMesecno(kratakBroj); //(tipKorisnikaID);
        }

        public async Task<decimal?> MesecniIznos(long msisdnSa)
        {
            return await _dbRepository.MesecniIznos(msisdnSa);
        }

        public async Task<long?> BlackListFDO(long msisdnSa)
        {
            return await _dbRepository.BlackListFDO(msisdnSa);
        }

        public async Task<long?> BlackListKT(long msisdnSa)
        {
            return await _dbRepository.BlackListKT(msisdnSa);
        }

        public async Task<string?> GetMerchantID(string kratakBroj)
        {
            return await _dbRepository.GetMerchantID(kratakBroj);
        }

        public async Task<string?> GetPinID(string kratakBroj)
        {
            return await _dbRepository.GetPinID(kratakBroj);
        }
        public async Task<string?> GetAccessFrontendID(string kratakBroj)
        {
            return await _dbRepository.GetAccessFrontendID(kratakBroj);
        }

        public async Task<long?> GetTransactionID()
        {
            return await _dbRepository.GetTransactionID();
        }
        public async Task<decimal?> IznosNadoknade(string kratakBroj)
        {
            return await _dbRepository.IznosNadoknade(kratakBroj);
        }
        public async Task<string?> GetPurpose(string kratakBroj)
        {
            return await _dbRepository.GetPurpose(kratakBroj);
        }
        public async Task<string?> GetProductId(string kratakBroj)
        {
            return await _dbRepository.GetProductId(kratakBroj);
        }
        public async Task<long> ErrorLogInsert(ErrorLog errorLog)//(long? MSISDN, long? zahtevID, string? greskaOpis, string? greskaSistem, string? metod, string? greska)
        {
            return await _dbRepository.ErrorLogInsert(errorLog);

        }
        public async Task<int> DopunaInsertAsync(long msisdn, long? zahtevP2PID, decimal? iznos)
        {
            var dopuna = new Dopuna
            {
                MSISDN = msisdn,
                ZahtevP2PID = zahtevP2PID,
                Iznos = iznos
            };

            return await _dbRepository.DopunaInsertAsync(dopuna);
        }

        public Task<int> PcooLogP2PInsert(int pcooMetodaId, long? zahtevLogP2PId, long? transactionId, int? status, long msisdn, decimal? iznos)
        {
            var pcooLogP2P = new PcooLogP2P
            {
                PcooMetodaID = pcooMetodaId,
                ZahtevLogP2PID = zahtevLogP2PId,
                TransactionID = transactionId,
                Status = status,
                MSISDN = msisdn,
                Iznos = iznos
            };

            return _dbRepository.PcooLogP2PInsert(pcooLogP2P);
        }
    }
}
