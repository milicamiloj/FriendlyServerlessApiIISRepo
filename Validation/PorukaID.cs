namespace FriendlyServerlessApi.Validation
{
    public enum PorukaID
    {
        RegexNeuspesan = 24,
        PrekoracenIznos = 14,
        NevalidanPosiljalac = 26,
        NijeMtsKorisnik = 32,
        NijePrepaid = 22,
        LimitMesecnoPrekoracen = 21,
        BlackListed = 26,
        SistemskaGreska = 17,
        LimitStanjaPrekoracen = 16,
        NedozvoljenDug = 4,
        NedozvoljenoStorno = 30,
        IstekaoSIM = 31,
        NeuspesanReserve = 17,
        NedovoljnoKredita = 16,
        UspesnaObradaNa = 25,
        UspesnaObradaSa = 27
        //UspesnaObradaPre = 6,
        //UspesnaObradaPost = 8,

        //NevalidanPosiljalac = 10,
    }
    public enum PcooMetodaIdEnum
    {
        GetConsumerAccountList = 1,
        Charge = 2,
        Recharge = 3,
        Authorize = 4,
        Capture = 5
    }
    public enum StatusCode
    {
        FailureCapture = 0,
        Success = 1,
        Failure = 2,
        InsufficientCredit = 4,
        // Add other status codes as needed
    }

    public enum BlackListReason
    {
        FDO = 9,
        KT = 2
        // Add other blacklist reasons as needed
    }
}
