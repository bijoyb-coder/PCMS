using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PCMS.Infrastructure.Repositories;

public class ConnectionResolver : IConnectionResolver
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;

    public ConnectionResolver(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
    }

    public string GetConnectionString(string collegeId)
    {
        return collegeId switch
        {
            "2" or "5" or "1" or "401" => _configuration.GetConnectionString("DefaultConnectionTech"),
            "3" => _configuration.GetConnectionString("DefaultConnectionPharma"),
            "9" => _configuration.GetConnectionString("DefaultConnectionUniversity"),//DefaultConnectionTechLocal
            "10" => _configuration.GetConnectionString("DefaultConnectionMedical"),
            _ => _configuration.GetConnectionString("DefaultConnectionTechLocal")
        };
       }
}
