using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.WebUtilities;
using QCMS.Models;
using System.Security.Cryptography;
using System.Text;
namespace CSWMS.CommonMethod
{
    public class SessionHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public SessionHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public UserSessionModel GetUser()
        {
            var session = _httpContextAccessor.HttpContext.Session;

            return new UserSessionModel
            {
                USERID = session.GetString("USERID"),
                USERNAME = session.GetString("USERNAME"),
                CompanyID = session.GetInt32("CompanyID") ?? 0,
                ZoneID = session.GetInt32("ZoneID") ?? 0,
                USERTYPEID = session.GetString("USERTYPEID"),
                USER_TEXT = session.GetString("USER_TEXT"),
                USER_NAME = session.GetString("USER_NAME"),
                USER_TYPE = session.GetString("USER_TYPE")
            };
        }
    }
}
public interface ICommonMethod
{
    string Encrypt(string value);
    string Decrypt(string value);
}
public class CryptoService: ICommonMethod
{
    private readonly IDataProtector _protector;

    public CryptoService(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("MyApp");
    }

    // 5  ->  secret text
    public string Encrypt(string value)
    {
        return _protector.Protect(value);
    }

    // secret text  ->  5
    public string Decrypt(string secretText)
    {
        try
        {
            return _protector.Unprotect(secretText);
        }
        catch
        {
            return "";
        }
    }
}
