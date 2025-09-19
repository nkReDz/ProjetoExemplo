using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ProjetoExemplo.Util.Cryptography;

namespace ProjetoExemplo.Util.Connections
{
    public abstract class AbstractConnection
    {
        private const string _user = "tenant";
        private const string _sid = "id";
        private const string _initVector = "InitVector";

        protected string GetConnectionDescription(IConfiguration config, IHttpContextAccessor accessor)
        {
            var user = accessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == _user).Value;
            var sid = accessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == _sid).Value;
            return CryptographyCBC.Decrypt(sid, user, config[_initVector]);
        }
    }
}