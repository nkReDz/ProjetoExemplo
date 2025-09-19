using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace ProjetoExemplo.Util.Connections
{
    public class MainConnection : AbstractConnection
    {
        public string GetMainConnectionString(IConfiguration config, IHttpContextAccessor accessor)
        {
            return GetConnectionDescription(config, accessor);
        }
    }
}