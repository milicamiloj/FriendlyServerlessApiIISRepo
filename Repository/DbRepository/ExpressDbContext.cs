using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FriendlyServerlessApi.Repository.DbRepository
{
    public class ExpressDbContext : DbContext
    {
        public ExpressDbContext(DbContextOptions<ExpressDbContext> options) : base(options)
        {
        }

        public DbSet<ZahtevLogP2P> ZahtevLogP2P { get; set; }
        public DbSet<ZahtevP2P> ZahtevP2P { get; set; }
        public DbSet<KratakBroj> KratakBroj { get; set; }
        public DbSet<Poruka> Poruka { get; set; }
        public DbSet<PCoo> PCoo { get; set; }
        public DbSet<Dopuna> Dopuna { get; set; }
        public DbSet<BlackListaFDO> BlackListaFDO { get; set; }
        public DbSet<BlackListaKT> BlackListaKT { get; set; }
        public DbSet<TransactionID> TransactionID { get; set; }
        public DbSet<ErrorLog> ErrorLog { get; set; }
        public DbSet<PcooLogP2P> PcooLogP2P { get; set; }

    }

    public class ZahtevLogP2P
    {
        [Key]
        public long ZahtevLogP2PID { get; set; } // Pretpostavka: identitet kolona
        public string? KratakBroj { get; set; } = string.Empty;
        public long? MSISDN { get; set; }
        public string? DolaznaPoruka { get; set; } = string.Empty;
        public DateTime Datum { get; set; } = DateTime.Now;
    }

    public class KratakBroj
    {
        [Key]
        [Column("KratakBroj")]
        public string KratakBrojValue { get; set; } = null!;
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Sintaksa { get; set; }
        public bool? Aktivan { get; set; }
        public string? SourceAddress { get; set; }
    }

    public class Poruka
    {
        [Key]
        public int PorukaID { get; set; }
        public string? Tekst { get; set; }
    }
    public class ZahtevP2P
    {
        [Key]
        public long ZahtevP2PID { get; set; }
        public long? ZahtevLogP2PID { get; set; }
        public string? KratakBroj { get; set; }
        public int? PorukaIDSa { get; set; }
        public int? PorukaIDNa { get; set; }
        public int? BlackListaID { get; set; }
        public int? TipKorisnikaIDSa { get; set; }
        public int? TipKorisnikaIDNa { get; set; }
        public long? MSISDNsa { get; set; }
        public long? MSISDNna { get; set; } 
        public int? StatusAuthorize { get; set; }
        public int? StatusRecharge { get; set; }
        public int? StatusCapture { get; set; }
        public long? TransactionIDAuthorize { get; set; }
        public long? TransactionIDRecharge { get; set; }
        public decimal? IznosDopune { get; set; }
        public bool? TransakcioniDnevniLimitP2P { get; set; }
        public bool? TransakcioniMesecniLimitP2P { get; set; }
        public bool? MesecniLimitP2P { get; set; }
        public bool? DnevniLimitP2P { get; set; }
        public bool? NedovoljnoKredita { get; set; }
        public bool? UspesnoDopunjen { get; set; } 
        public DateTime Datum { get; set; } = DateTime.Now;
    }
    public class PCoo
    {
        [Key]
        public int PCooID { get; set; }
        public string? KratakBroj { get; set; }
        public string? AccessFrontendID { get; set; }
        public string?  MerchantID { get; set; }
        public string? PinID { get; set; }
        public string? ProductID { get; set; }
        public string? Purpose { get; set; }
        public decimal? IznosDopune { get; set; }
        public decimal? IznosNadoknade { get; set; }
        public decimal? GranicnaVrednost { get; set; }
        public decimal? IznosDopuneOdP2P { get; set; }
        public decimal? IznosDopuneDoP2P { get; set; }
        public int? TransakcioniMesecniLimitP2P { get; set; }
        public int? TransakcioniDnevniLimitP2P { get; set; }
        public decimal? MesecniLimitP2P { get; set; }
        public decimal? DnevniLimitP2P { get; set; }
        public decimal? IznosNadoknadeP2P { get; set; }
        public long? DugovanjeId { get; set; }
    }

    public class Dopuna
    {
        [Key]
        public long DopunaID { get; set; } // Pretpostavka: identitet kolona
        public long? MSISDN { get; set; }
        public long? ZahtevP2PID { get; set; }
        public decimal? Iznos { get; set; }
        public DateTime Datum { get; set; } = DateTime.Now;
    }

    public class BlackListaFDO
    {
        [Key]
        public long BlackListaFDOId { get; set; }
        public long? MSISDN { get; set; }
        public DateTime? DatumUnosa { get; set; }
    }

    public class BlackListaKT
    {
        [Key]
        public long BlackListaKTId { get; set; }
        public long? MSISDN { get; set; }
        public DateTime? DatumUnosa { get; set; }
    }
    public class TransactionID
    {
        public int Id { get; set; } // novi primarni ključ

        [Column("TransactionID")]
        public long TransactionIDValue { get; set; }
    }
    public class ErrorLog
    {
        public long ErrorLogID { get; set; }
        public long? ZahtevID { get; set; }
        public long? MSISDN { get; set; }
        public string? Metod { get; set; }
        public string? Greska { get; set; }
        public string? GreskaOpis { get; set; }
        public string? GreskaSistem { get; set; }
        public DateTime Datum { get; set; } = DateTime.Now;
    }

    public class PcooLogP2P
    {
        [Key]
        [Column("PcooLogP2P")]
        public long PcooLogP2PValue { get; set; }
        public int? PcooMetodaID { get; set; }
        public long? ZahtevLogP2PID { get; set; }
        public long? TransactionID { get; set; }
        public long? Status { get; set; } // 0 - uspeh, 1 - neuspeh
        public long? MSISDN { get; set; }
        public decimal? Iznos { get; set; }
        public DateTime Datum { get; set; } = DateTime.Now;
    }
}

