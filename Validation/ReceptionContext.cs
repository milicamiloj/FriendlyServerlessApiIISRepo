namespace FriendlyServerlessApi.Validation
{
    public class ReceptionContext
    {
        //string message = request.message.message.ToString().Trim().ToUpper();
        //int pozicija = request.message.senderAddress.ToString().Trim().IndexOf(':');
        //long msisdn = long.Parse(request.message.senderAddress.ToString().Substring(pozicija + 1));
        //string kratakBroj = request.message.smsServiceActivationNumber.ToString().Substring(4);
        //long msisdnNa = 0;
        public long? ZahtevLogP2PId { get; set; } = 0;
        public long? ZahtevP2PId { get; set; } = 0;
        public string Message { get; set; } = string.Empty;
        public string KratakBroj { get; set; } = string.Empty;
        public long MsisdnSa { get; set; }
        public long MsisdnNa { get; set; }
        public int? PorukaID { get; set; }
        public int? PorukaIdNa { get; set; }
        public int? BlackListaID { get; set; } = 0;
        public int? MsisdnTypeSa { get; set; }
        public int? MsisdnTypeNa { get; set; } 
        public int? StatusAuthorize { get; set; } 
        public int? StatusRecharge { get; set; }
        public int? StatusCapture { get; set; } 
        public long? TransactionIDAuthorize { get; set; }
        public long? TransactionIDRecharge { get; set; } 
        public decimal? IznosDopune { get; set; } 
        public bool? TransakcioniDnevniLimitP2P { get; set; } 
        public bool? TransakcioniMesecniLimitP2P { get; set; } 
        public bool? DnevniLimitP2P { get; set; } 
        public bool? MesecniLimitP2P { get; set; } 
        public bool? NedovoljnoKredita { get; set; } = false;
        public bool? UspesnoDopunjen { get; set; } = false;
        public long? TransactionIdOLM { get; set; } 
        public long? TransactionId { get; set; }
        public bool? canRecharge { get; set; } 
        public decimal? StanjeNaRacunu { get; set; }
        public bool? LimitStanja { get; set; } 
        public decimal? IznosNadoknade { get; set; } 
        public string? Purpose { get; set; } 
        public string? ProductId { get; set; } 
        public long? ZahtevLogId { get; set; } 

        //int? porukaID = null;
        //string poruka = "";
        //string porukaNa = "";
        //int? porukaIDNa = null;
        //int? blackLista = null;
        //int? tipKorisnikaSa = null;
        //int? tipKorisnikaNa = null;

        public static ReceptionContext BuildContext(notifySmsReceptionRequest request)
        {
            var msg = request.notifySmsReception.message;
            return new ReceptionContext
            {
                Message = msg.message.Trim().ToUpper(),
                KratakBroj = msg.smsServiceActivationNumber.Trim().Substring(4),
                MsisdnSa = long.Parse(msg.senderAddress.Trim().Substring(4))
            };
        }
    }
}
