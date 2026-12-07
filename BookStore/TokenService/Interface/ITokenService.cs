namespace BookStore.TokenService.Interface
{
    public interface ITokenService
    {
        string GenerateToken(string username);
    }
}
