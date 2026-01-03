using Google.Apis.Auth;
using IFJournal.API.Models;

namespace IFJournal.API.Infrastructure.Security;

public interface IGoogleAuthService
{
    Task<GoogleJsonWebSignature.Payload> ValidateGoogleToken(string idToken);
}

public class GoogleAuthService(IConfiguration configuration, IWebHostEnvironment environment) : IGoogleAuthService
{
    public async Task<GoogleJsonWebSignature.Payload> ValidateGoogleToken(string idToken)
    {
        // Development Bypass
        if (environment.IsDevelopment() && (idToken.StartsWith("mock_token_") || idToken.StartsWith("TEST_TOKEN_")))
        {
            return MockPayload(idToken);
        }

        var settings = new GoogleJsonWebSignature.ValidationSettings
        {
            Audience = new List<string> { configuration["Google:ClientId"]! }
        };

        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

        // Validação de Domínio Estrita
        if (payload.HostedDomain != "aluno.ifsc.edu.br")
        {
            // For testing purposes, we might want to bypass this or make it configurable?
            // User requirement said "EXCLUSIVELY via Oauth do Google with domain @aluno.ifsc.edu.br"
            // So we strictly enforce it.
            throw new UnauthorizedAccessException("Acesso restrito a contas institucionais (@aluno.ifsc.edu.br).");
        }

        return payload;
    }

    private static GoogleJsonWebSignature.Payload MockPayload(string token)
    {
        if (token == "mock_token_admin")
        {
            return new GoogleJsonWebSignature.Payload
            {
                Email = "admin@ifsc.edu.br",
                Name = "Admin User",
                Subject = "google_sub_admin",
                HostedDomain = "ifsc.edu.br", // Admin might be staff
                EmailVerified = true
            };
        }
        else if (token == "mock_token_student")
        {
            return new GoogleJsonWebSignature.Payload
            {
                Email = "joao.silva@aluno.ifsc.edu.br",
                Name = "João Silva",
                Subject = "google_sub_joao",
                HostedDomain = "aluno.ifsc.edu.br",
                EmailVerified = true
            };
        }

        // Default fallback mock
        return new GoogleJsonWebSignature.Payload
        {
            Email = "mockuser@aluno.ifsc.edu.br",
            Name = "Mock User",
            Subject = "mock_google_sub",
            HostedDomain = "aluno.ifsc.edu.br",
            EmailVerified = true
        };
    }
}
