using FriendlyServerlessApi.LDAP;
using FriendlyServerlessApi.OLM;
using FriendlyServerlessApi.Repository.DbRepository;
using FriendlyServerlessApi.Repository.DbServices;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FriendlyServerlessApi.Validation
{
    public class ValidateRequest
    {
        private readonly DbService _dbService;
        private readonly Konekcija _konekcija;
        private readonly Olm _olm;
        public ValidateRequest(DbService dbService, Konekcija konekcija, Olm olm)
        {
            _dbService = dbService;
            _konekcija = konekcija;
            _olm = olm;
        }

        public async Task<ValidationResult> CheckDBLimitsAsync(ReceptionContext ctx)
        {
            var regex = await _dbService.Regex(ctx.KratakBroj);
            if (!string.IsNullOrEmpty(regex) && !Regex.IsMatch(ctx.Message, regex))
            {
                ctx.PorukaID = (int)PorukaID.RegexNeuspesan;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.RegexNeuspesan, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.RegexNeuspesan, message); // 1
            }

            var limitOd = await _dbService.GetLimitOd(ctx.KratakBroj);
            var limitDo = await _dbService.GetLimitDo(ctx.KratakBroj);

            if (decimal.TryParse(ctx.Message.Split(new char[] { ' ' })[0], out decimal iznosDopune))
            {
                if ((limitOd.HasValue && iznosDopune < limitOd.Value) || (limitDo.HasValue && iznosDopune > limitDo.Value))
                {
                    ctx.PorukaID = (int)PorukaID.PrekoracenIznos;
                    var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.PrekoracenIznos, limitOd.HasValue ? limitOd : limitDo) ?? string.Empty;
                    return ValidationResult.Fail(PorukaID.PrekoracenIznos, message);
                }
            }

            ctx.IznosDopune = iznosDopune;
            return ValidationResult.Success();
        }

        public async Task<ValidationResult> ValidateRequestLDAPAsync(ReceptionContext ctx)
        {
            ctx.MsisdnTypeSa = await _konekcija.GetFl1Async(ctx.MsisdnSa.ToString());

            if (ctx.MsisdnTypeSa != 1)
            {
                ctx.PorukaID = (int)PorukaID.NevalidanPosiljalac;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NevalidanPosiljalac, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.NevalidanPosiljalac, message); // 10
            }

            //  ctx.MsisdnNa = long.Parse("381" + ctx.Message.Substring(1));
            if (long.TryParse(ctx.Message.Split(new char[] { ' ' })[1], out long msisdnNa))
                ctx.MsisdnNa = long.Parse("381" + msisdnNa);
            ctx.MsisdnTypeNa = await _konekcija.GetFl1Async(ctx.MsisdnNa.ToString());

            if (ctx.MsisdnTypeNa == 4) //Nije nas korisnik
            {
                ctx.PorukaID = (int)PorukaID.NijeMtsKorisnik;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NijeMtsKorisnik, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.NijeMtsKorisnik, message); // 2
            }

            if (ctx.MsisdnTypeNa == 2) // Postpaid 
            {
                ctx.PorukaID = (int)PorukaID.NijePrepaid;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NijePrepaid, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.NijePrepaid, message); // 11
            }



            return ValidationResult.Success();
        }

        public async Task<ValidationResult> CheckDbBlackList(ReceptionContext ctx, bool checkNa, bool skipLimitCheck)
        {
            if (skipLimitCheck)
            {
                var limitMesecno = await _dbService.LimitMesecno(ctx.KratakBroj); //(ctx.MsisdnTypeSa ?? 0);  // 10 transakcija mesecno
                var dopunaUMesecu = await _dbService.MesecniIznos(ctx.MsisdnSa);

                // if (limitMesecno.HasValue && dopunaUMesecu.HasValue && ((dopunaUMesecu.Value + ctx.IznosDopune) > (decimal)limitMesecno.Value))
                if (limitMesecno.HasValue && dopunaUMesecu.HasValue && ctx.IznosDopune.HasValue)
                {
                    decimal suma = dopunaUMesecu.Value + ctx.IznosDopune.Value;

                    if (suma > (decimal)limitMesecno.Value)
                    {
                        ctx.MesecniLimitP2P = true;
                        ctx.PorukaID = (int)PorukaID.LimitMesecnoPrekoracen;
                        var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.LimitMesecnoPrekoracen, limitMesecno) ?? string.Empty;
                        return ValidationResult.Fail(PorukaID.LimitMesecnoPrekoracen, message); // 3
                    }
                }
            }

            var msisdnToCheck = checkNa ? ctx.MsisdnNa : ctx.MsisdnSa;

            var blackListFDO = await _dbService.BlackListFDO(msisdnToCheck); //(ctx.MsisdnSa);
            if (blackListFDO.HasValue) // && blackListFDO.Value == 1)
            {
                ctx.BlackListaID = (int)BlackListReason.FDO; //9;
                ctx.PorukaID = (int)PorukaID.BlackListed;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.BlackListed, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.BlackListed, message); // 4
            }

            var blackListKT = await _dbService.BlackListKT(msisdnToCheck); //(ctx.MsisdnSa);
            if (blackListKT.HasValue) // && blackListKT.Value == 1)
            {
                ctx.BlackListaID = (int)BlackListReason.KT; //2;
                ctx.PorukaID = (int)PorukaID.BlackListed;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.BlackListed, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.BlackListed, message); // 4
            }

            // await Task.CompletedTask;
            return ValidationResult.Success();
        }

        public async Task<ValidationResult> CheckBalanceAsync(ReceptionContext ctx)
        {
            var user = await _dbService.GetMerchantID(ctx.KratakBroj);
            var pin = await _dbService.GetPinID(ctx.KratakBroj);
            var accessFrontendId = await _dbService.GetAccessFrontendID(ctx.KratakBroj) ?? string.Empty;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pin) || string.IsNullOrEmpty(accessFrontendId))
            {
                ctx.PorukaID = (int)PorukaID.SistemskaGreska;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.SistemskaGreska, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.SistemskaGreska, message);
            }

            ctx.TransactionIdOLM = await _dbService.GetTransactionID();

            var (dug, storno) = _olm.GetConsumerUncancelledAmountsAsync(ctx.MsisdnSa, accessFrontendId, ctx.TransactionIdOLM).Result;

            if (dug == -1 || storno == -1)
            {
                ctx.PorukaID = (int)PorukaID.SistemskaGreska;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.SistemskaGreska, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.SistemskaGreska, message);
            }

            if (dug > 0)
            {
                ctx.PorukaID = (int)PorukaID.NedozvoljenDug;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NedozvoljenDug, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.NedozvoljenDug, message);
            }

            if (storno > 0)
            {
                ctx.PorukaID = (int)PorukaID.NedozvoljenoStorno;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.NedozvoljenoStorno, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.NedozvoljenoStorno, message);
            }

            ctx.TransactionId = await _dbService.GetTransactionID();

            ctx.canRecharge = _olm.canBeRechargedAsync(user, pin, ctx.MsisdnSa, accessFrontendId, ctx.TransactionId).Result;

            if (ctx.canRecharge == false)
            {
                ctx.PorukaID = (int)PorukaID.IstekaoSIM;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.IstekaoSIM, ctx.MsisdnNa) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.IstekaoSIM, message); // 8
            }

            ctx.TransactionId = await _dbService.GetTransactionID();

            ctx.StanjeNaRacunu = _olm.GetBalanceAsync(user, pin, ctx.MsisdnSa, accessFrontendId, ctx.TransactionId).Result;

            await _dbService.PcooLogP2PInsert((int)PcooMetodaIdEnum.GetConsumerAccountList, ctx.ZahtevLogP2PId, ctx.TransactionId, null, ctx.MsisdnSa, ctx.StanjeNaRacunu);

            if (ctx.StanjeNaRacunu < 0)
            {
                ctx.PorukaID = (int)PorukaID.SistemskaGreska;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.SistemskaGreska, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.SistemskaGreska, message); // 9
            }

            decimal iznosDopune = 0;
            var iznos = (ctx.Message ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (!string.IsNullOrEmpty(iznos))
            {
                decimal.TryParse(iznos, out iznosDopune);
                ctx.IznosDopune = iznosDopune;
            }

            ctx.IznosNadoknade = await _dbService.IznosNadoknade(ctx.KratakBroj);
            ctx.IznosNadoknade = Math.Ceiling(ctx.IznosNadoknade ?? 0m);

            if (ctx.StanjeNaRacunu < (ctx.IznosDopune + ctx.IznosNadoknade))
            {
                ctx.NedovoljnoKredita = true;
                ctx.PorukaID = (int)PorukaID.LimitStanjaPrekoracen;
                var message = await _dbService.GetPorukaTekstAsync((int)PorukaID.LimitStanjaPrekoracen, null) ?? string.Empty;
                return ValidationResult.Fail(PorukaID.LimitStanjaPrekoracen, message); // 4
            }
            // var x = ctx.IznosDopune + await _dbService.IznosNadoknade(ctx.KratakBroj);
            return ValidationResult.Success();
        }

        //public async Task<ValidationResult> CheckDBLimitsAsync1(ReceptionContext ctx)
        //{
        //    var regex = await _dbService.Regex(ctx.KratakBroj);
        //    if (!string.IsNullOrEmpty(regex) && !Regex.IsMatch(ctx.Message, regex))
        //    {
        //        ctx.PorukaID = (int)PorukaID.RegexNeuspesan;
        //        return ValidationResult.Fail(PorukaID.RegexNeuspesan, await _dbService.GetPorukaTekstAsync((int)PorukaID.RegexNeuspesan, null)); // 1
        //    }

        //    return ValidationResult.Success();
        //}
    }

}
