namespace FriendlyServerlessApi.Repository.DbRepository
{
    public interface IDbRepository
    {
        Task<long> AddAsync(ZahtevLogP2P log);
        Task<long> AddAsync(ZahtevP2P zahtev);
        Task<string?> Regex(string kratakBroj);
        Task<string?> GetPorukaTekstAsync(int porukaID, decimal? limit);
        Task<decimal?> GetLimitOd(string kratakBroj);
        Task<decimal?> GetLimitDo(string kratakBroj);
        Task<int?> LimitMesecno(string kratakBroj); //(int tipKorisnikaID);
        Task<decimal?> MesecniIznos(long msisdnSa);
        Task<long?> BlackListFDO(long msisdnSa);
        Task<long?> BlackListKT(long msisdnSa);
        Task<string?> GetMerchantID(string kratakBroj);
        Task<string?> GetPinID(string kratakBroj);
        Task<string?> GetAccessFrontendID(string kratakBroj);
        Task<long?> GetTransactionID();
        Task<decimal?> IznosNadoknade(string kratakBroj);
        Task<string?> GetPurpose(string kratakBroj);
        Task<string?> GetProductId(string kratakBroj);
        Task<long> ErrorLogInsert(ErrorLog errorLog);
        Task<int> DopunaInsertAsync(Dopuna dopuna);
        Task<int> PcooLogP2PInsert(PcooLogP2P pcooLogP2P);
    }
}
