using FriendlyServerlessApi.Repository.DbRepository;
using FriendlyServerlessApi.Validation;

namespace FriendlyServerlessApi.Repository.DbServices
{
    public interface IDbService
    {
        Task<long> LogZahtevP2PAsync(long msisdn, string kratakBroj, string dolaznaPoruka);
        Task<string?> Regex(string kratakBroj);
        Task<string?> GetPorukaTekstAsync(int porukaID, decimal? limit);
        Task<long> ZahtevInsertAsync(long? zahtevLogP2PID, string? KratakBroj, int? porukaIdSa, int? porukaIdNa, int? blackListaId, int? tipKorisnikaIDSa,
            int? tipKorisnikaIDNa, long? msisdnSa, long? msisdnNa, int? statusAuthorize, int? statusRecharge, int? statusCapture, long? transactionIDAuthorize, long? transactionIDRecharge,
            decimal? iznosDopune, bool? transakcioniDnevniLimitP2P, bool? transakcioniMesecniLimitP2P, bool? mesecniLimitP2P, bool? dnevniLimitP2P, bool? nedovoljnoKredita, bool? uspesnoDopunjen);
        Task<ValidationResult> FailAsync(PorukaID id);
        Task<decimal?> GetLimitOd(string kratakBroj);
        Task<decimal?> GetLimitDo(string kratakBroj);
        Task<int?> LimitMesecno(string kratakBroj); //(int tipKorisnikaID);
        Task<decimal?> MesecniIznos(long msisdnSa);
        Task<long?> BlackListFDO(long msisdnSa);
        Task<string?> GetMerchantID(string kratakBroj);
        Task<string?> GetAccessFrontendID(string kratakBroj);
        Task<long?> GetTransactionID();
        Task<decimal?> IznosNadoknade(string kratakBroj);
        Task<string?> GetPurpose(string kratakBroj);
        Task<string?> GetProductId(string kratakBroj);
        Task<long> ErrorLogInsert(ErrorLog errorLog);
        Task<int> DopunaInsertAsync(long msisdn, long? zahtevP2PID, decimal? iznos);
        Task<int> PcooLogP2PInsert(int pcooMetodaId, long? zahtevLogP2PId, long? transactionId, int? status, long msisdn, decimal? iznos);

    }
}
