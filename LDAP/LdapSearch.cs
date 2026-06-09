using Microsoft.Extensions.Options;
using Novell.Directory.Ldap;

namespace FriendlyServerlessApi.LDAP
{
    public class Korisnik
    {
        public int? fl1 = null;
        public int fl2 = 0;
        public int fl3 = 0;
        public int fl4 = 0;
        public int mpar = 0;
        public int sdprofile = 0;
        public string aaareply = string.Empty;
        public int adult = 0;
        public int AccountSystemAddressInfo = 0;
        public string MSISDN = string.Empty;
        public string ServiceClass = string.Empty;
        public string uid = string.Empty;
        public int vasbl = 0;
        public int wlan = 0;
        public string Greska = string.Empty;
    }

    public class SoapLDAPCredentialsOptions
    {
        public string server { get; set; } = string.Empty;
        public int port { get; set; }
        public string username { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string baseDn { get; set; } = string.Empty;

    }

    public class Konekcija
    {
        private readonly SoapLDAPCredentialsOptions _credentials;
        public Konekcija(IOptions<SoapLDAPCredentialsOptions> options)
        {
            _credentials = options.Value;
        }

        //private readonly string _ldapServer = "10.115.2.5";
        //private readonly int _ldapPort = 389; // Koristite 636 za LDAPS
        //private readonly string _username = "uid=vpnapc,ou=subscribers,o=srm,c=scg";
        //private readonly string _password = "menjaj317";
        //private readonly string _baseDn = "ou=subscribers,o=srm,c=scg";

        public Korisnik korisnik = new Korisnik();

        //  public async void LDAPComLink(string msisdn)
        private async Task LDAPComLinkAsync(string msisdn)
        {
            try
            {
                using var connection = new LdapConnection();
                await connection.ConnectAsync(_credentials.server, _credentials.port); //(_ldapServer, _ldapPort); // Povezivanje na server
                await connection.BindAsync(_credentials.username, _credentials.password); //(_username, _password); // Autentifikacija

                var searchFilter = $"(&(objectClass=*)(MSISDN={msisdn}))";
                var searchResults = await connection.SearchAsync(
                    _credentials.baseDn, //_baseDn, // Base DN
                    LdapConnection.ScopeSub, // Pretraga u podstablu
                    searchFilter,
                    new[] { "fl1", "fl2", "fl3", "fl4", "mpar", "sdprofile", "aaareply", "adult", "accountsystemaddressinfo", "msisdn", "serviceclass", "uid", "vasbl", "wlan" }, // Atributi koje želite da dohvatite
                    false
                );

                await foreach (var entry in searchResults) // Zamena while petlje sa await foreach
                {
                    var attributes = entry.GetAttributeSet();

                    foreach (var attribute in attributes)
                    {
                        var attrName = attribute.Name; // Use 'Name' instead of 'Key'
                        var attrValue = attribute.StringValue; // Use 'StringValue' to get the attribute value

                        switch (attrName)
                        {
                            case "fl1":
                                korisnik.fl1 = int.TryParse(attrValue, out var fl1) ? fl1 : null;
                                break;
                            case "fl2":
                                korisnik.fl2 = int.Parse(attrValue);
                                break;
                            case "fl3":
                                korisnik.fl3 = int.Parse(attrValue);
                                break;
                            case "fl4":
                                korisnik.fl4 = int.Parse(attrValue);
                                break;
                            case "mpar":
                                korisnik.mpar = int.Parse(attrValue);
                                break;
                            case "sdprofile":
                                korisnik.sdprofile = int.Parse(attrValue);
                                break;
                            case "aaareply":
                                korisnik.aaareply = attrValue;
                                break;
                            case "adult":
                                korisnik.adult = int.Parse(attrValue);
                                break;
                            case "accountsystemaddressinfo":
                                korisnik.AccountSystemAddressInfo = int.Parse(attrValue);
                                break;
                            case "msisdn":
                                korisnik.MSISDN = attrValue;
                                break;
                            case "serviceclass":
                                korisnik.ServiceClass = attrValue;
                                break;
                            case "uid":
                                korisnik.uid = attrValue;
                                break;
                            case "vasbl":
                                korisnik.vasbl = int.Parse(attrValue);
                                break;
                            case "wlan":
                                korisnik.wlan = int.Parse(attrValue);
                                break;
                            default:
                                korisnik.Greska += $"---{attrName}";
                                break;
                        }
                    }
                }
            }
            catch (LdapException ex)
            {
                Console.WriteLine($"LDAP greška: {ex.Message}");
                korisnik.Greska = ex.Message;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Neočekivana greška: {ex.Message}");
                korisnik.Greska = ex.Message;
            }
        }

        public async Task<int> GetFl1Async(string msisdn)
        {
            korisnik = new Korisnik();
            // Poziv postojeće metode LDAPComLinkAsync da popuni podatke o korisniku
            await LDAPComLinkAsync(msisdn);

            // Podrazumevana vrednost msisdnType
            int msisdnType = 4; // 1 - prepaid, 2 - postpaid, 3 - apc

            // Provera vrednosti fl1
            string fl = korisnik.fl1?.ToString() ?? string.Empty;

            if (fl == "4")
            {
                msisdnType = 2;
            }
            else if (fl == "888" || fl == "889")
            {
                msisdnType = 3;
            }
            else if (fl == "0" || fl == "1" || fl == "2" || fl == "3" || fl == "5" || fl == "6" || fl == "7")
            {
                msisdnType = 1;
            }

            // Vraćanje msisdnType
            return msisdnType;
        }

    }

}
