using RisVacationPlanning.Backend.Auth;

namespace RisVacationPlanning.Backend.Auth;

/// <summary>
/// Предоставляет AuthContext текущего HTTP-запроса через DI,
/// чтобы контроллерам не требовался прямой доступ к HttpContext и базе.
/// </summary>
public interface IAuthContextProvider
{
    Task<AuthContext> GetAsync();
}

public sealed class HttpAuthContextProvider : IAuthContextProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly Data.ApplicationDataContext _db;

    public HttpAuthContextProvider(
        IHttpContextAccessor httpContextAccessor,
        Data.ApplicationDataContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    public async Task<AuthContext> GetAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("Нет активного HTTP-запроса.");

        return await httpContext.ResolveAuthContextAsync(_db);
    }
}
