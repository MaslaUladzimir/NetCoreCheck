namespace WebApi.Services
{
    public interface ITokenService
    {
        string CreateToken(string userName, string role);
    }
}
