using Microsoft.EntityFrameworkCore;

namespace FriendlyServerlessApi.Repository.DbRepository
{
    public class DbRepository : IDbRepository
    {
        private readonly ExpressDbContext _dbContext;
        public DbRepository(ExpressDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<long> AddAsync(ZahtevLogP2P log)
        {
            _dbContext.ZahtevLogP2P.Add(log);
            await _dbContext.SaveChangesAsync();
            return log.ZahtevLogP2PID;

        }
        public async Task<long> AddAsync(ZahtevP2P zahtev)
        {
            _dbContext.ZahtevP2P.Add(zahtev);
            await _dbContext.SaveChangesAsync();
            return zahtev.ZahtevP2PID;
        }

        public Task<string?> Regex(string kratakBroj)
        {
            var reg = _dbContext.KratakBroj
                        .Where(k => k.KratakBrojValue == kratakBroj)
                        .Select(k => k.Sintaksa)
                        .FirstOrDefault();
            return Task.FromResult(reg);
        }

        public async Task<string?> GetPorukaTekstAsync(int porukaID, decimal? limit)
        {
            return await _dbContext.Poruka
            .Where(p => p.PorukaID == porukaID)
            .Select(p => p.Tekst)
            .FirstOrDefaultAsync();
        }

        public Task<decimal?> GetLimitOd(string kratakBroj)
        {
            var limit = _dbContext.PCoo
                 .Where(p => p.KratakBroj == kratakBroj)
                 .Select(p => p.IznosDopuneOdP2P)
                 .FirstOrDefaultAsync();
            return limit;
        }

        public Task<decimal?> GetLimitDo(string kratakBroj)
        {
            var limit = _dbContext.PCoo
                .Where(p => p.KratakBroj == kratakBroj)
                .Select(p => p.IznosDopuneDoP2P)
                .FirstOrDefaultAsync();
            return limit;
        }

        public Task<int?> LimitMesecno(string kratakBroj) //(int tipKorisnikaID)
        {
            var lim = _dbContext.PCoo
           // .Where(p => p.PCooID == pcooid) //2)
            .Where(p => p.KratakBroj == kratakBroj)
            .Select(p => (int?)p.MesecniLimitP2P)
            .FirstOrDefaultAsync();

            return lim;
        }

        public Task<decimal?> MesecniIznos(long msisdnSa)
        {
            var mesecniIznos = _dbContext.Dopuna
            .Where(d => d.MSISDN == msisdnSa &&
                 d.Datum.Month == DateTime.Now.Month &&
                 d.Datum.Year == DateTime.Now.Year)
            .SumAsync(d => (decimal?)d.Iznos);

            return mesecniIznos;
        }

        public Task<long?> BlackListFDO(long msisdnSa)
        {
            var msisdN = _dbContext.BlackListaFDO
                .Where(b => b.MSISDN == msisdnSa)
                .Select(b => (long?)b.MSISDN)
                .FirstOrDefaultAsync();

            return msisdN;
        }

        public Task<long?> BlackListKT(long msisdnSa)
        {
            var msisdN = _dbContext.BlackListaKT
                .Where(b => b.MSISDN == msisdnSa)
                .Select(b => (long?)b.MSISDN)
                .FirstOrDefaultAsync();

            return msisdN;
        }
        public Task<string?> GetMerchantID(string kratakBroj)
        {
            var merchantID = _dbContext.PCoo
                                .Where(p => p.KratakBroj == kratakBroj)
                                .Select(p => p.MerchantID)
                                .FirstOrDefaultAsync();
            return merchantID;
        }

        //public Task<int?> LimitMesecno(string kratakBroj) //(int tipKorisnikaID)
        //{
        //    var lim = _dbContext.PCoo
        //    // .Where(p => p.PCooID == pcooid) //2)
        //    .Where(p => p.KratakBroj == kratakBroj)
        //    .Select(p => (int?)p.MesecniLimitP2P)
        //    .FirstOrDefaultAsync();

        //    return lim;
        //}

        public Task<string?> GetPinID(string kratakBroj)
        {
            var pin = _dbContext.PCoo
                                .Where(p => p.KratakBroj == kratakBroj)
                                .Select(p => p.PinID)
                                .FirstOrDefaultAsync();
            return pin;
        }
        public Task<string?> GetAccessFrontendID(string kratakBroj)
        {
            var accessFrontendId = _dbContext.PCoo
                                .Where(p => p.KratakBroj == kratakBroj)
                                .Select(p => p.AccessFrontendID)
                                .FirstOrDefaultAsync();
            return accessFrontendId;
        }

        public async Task<long?> GetTransactionID()
        {
            var entity = await _dbContext.TransactionID.FirstOrDefaultAsync();

            if (entity == null)
                throw new InvalidOperationException("TransactionID row not found.");

            entity.TransactionIDValue += 1;

            await _dbContext.SaveChangesAsync();

            return entity.TransactionIDValue;
        }

        public Task<decimal?> IznosNadoknade(string kratakBroj)
        {
            var iznosNadoknade = _dbContext.PCoo
                        .Where(p => p.KratakBroj == kratakBroj)
                        .Select(p => p.IznosNadoknadeP2P)
                        .FirstOrDefaultAsync();
            return iznosNadoknade;
        }

        public Task<string?> GetPurpose(string kratakBroj)
        {
            var purpose = _dbContext.PCoo
                               .Where(p => p.KratakBroj == kratakBroj)
                               .Select(p => p.Purpose)
                               .FirstOrDefaultAsync();
            return purpose;
        }

        public Task<string?> GetProductId(string kratakBroj)
        {
            var productId = _dbContext.PCoo
                               .Where(p => p.KratakBroj == kratakBroj)
                               .Select(p => p.ProductID)
                               .FirstOrDefaultAsync();
            return productId;
        }

        public async Task<long> ErrorLogInsert(ErrorLog errorLog)
        {
            _dbContext.ErrorLog.Add(errorLog);
            await _dbContext.SaveChangesAsync();
            return errorLog.ErrorLogID;
        }
        public async Task<int> DopunaInsertAsync(Dopuna dopuna)
        {
            _dbContext.Dopuna.Add(dopuna);
            await _dbContext.SaveChangesAsync();
            return (int)dopuna.DopunaID;
        }
        public async Task<int> PcooLogP2PInsert(PcooLogP2P pcooLogP2P)
        {
            _dbContext.PcooLogP2P.Add(pcooLogP2P);
            await _dbContext.SaveChangesAsync();
            return (int)pcooLogP2P.PcooLogP2PValue;
        }
    }
}
