using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using api.Identity;
using dotenv.net;
using Microsoft.IdentityModel.Tokens;

namespace api.Utils;

internal static class JwtHandler
{
	private const string TokenTypeStr = "tokenType";
	private const string TokenVersionStr = "tokenVersion";
	private const string AccessStr = "access";
	private const string RefreshStr = "refresh";
	private static readonly IDictionary<string, string> Env = DotEnv.Read();

	public static Result<string> GetIdFromToken(string? jwtToken)
	{
		if (string.IsNullOrWhiteSpace(jwtToken))
			return Result.Fail<string>("JWT string can't be null or empty.");

		var tokenHandler = new JwtSecurityTokenHandler();
		string? userId;
		jwtToken = RemoveBearerStr(jwtToken);
		var accessTokenValidationParameters = GetValidationParameters(GetPrivateKey());

		try
		{
			if (string.IsNullOrWhiteSpace(jwtToken))
				return Result.Fail<string>($"{RefreshStr} token was null or empty.");
			var claims = tokenHandler.ValidateToken(jwtToken, accessTokenValidationParameters, out _);

			userId = claims.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
			if (string.IsNullOrWhiteSpace(userId))
				return Result.Fail<string>("User ID claim was null or empty.");
		}
		catch (SecurityTokenException ex)
		{
			return Result.Fail<string>($"{RefreshStr} token not valid. \n{ex.Message}");
		}

		return Result.Ok(userId);
	}

	public static Result<(Guid UserId, int TokenVersion)> ValidateRefreshTokenAndGetSession(string refreshToken)
	{
		var tokenHandler = new JwtSecurityTokenHandler();
		string? userId;
		string? tokenVersion;
		var accessTokenValidationParameters = GetValidationParameters(GetPrivateKey());
		try
		{
			if (string.IsNullOrWhiteSpace(refreshToken))
				return Result.Fail<(Guid UserId, int TokenVersion)>($"{RefreshStr} token, was null or empty.");
			var claims = tokenHandler.ValidateToken(refreshToken, accessTokenValidationParameters, out _);

			if (claims.Claims.FirstOrDefault(c => c.Type == TokenTypeStr)?.Value != RefreshStr)
				return Result.Fail<(Guid UserId, int TokenVersion)>($"{RefreshStr} token type is not \'{RefreshStr}\'.");

			userId = claims.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
			if (string.IsNullOrWhiteSpace(userId))
				return Result.Fail<(Guid UserId, int TokenVersion)>($"{RefreshStr} token \'id\' claim was empty.");
			tokenVersion = claims.Claims.FirstOrDefault(c => c.Type == TokenVersionStr)?.Value;
			if (string.IsNullOrWhiteSpace(tokenVersion))
				return Result.Fail<(Guid UserId, int TokenVersion)>($"{RefreshStr} token \'{TokenVersionStr}\' claim was empty.");
		}
		catch (SecurityTokenException ex)
		{
			return Result.Fail<(Guid UserId, int TokenVersion)>($"{RefreshStr} token not valid. \n{ex.Message}");
		}

		if (!Guid.TryParse(userId, out var userGuid))
			return Result.Fail<(Guid UserId, int TokenVersion)>($"{nameof(userId)}  does NOT correspond guid v7 format");
		if (!int.TryParse(tokenVersion, out var version))
			return Result.Fail<(Guid UserId, int TokenVersion)>($"{TokenVersionStr} is not a valid integer.");
		return Result.Ok((userGuid, version));
	}

	public static Result<Guid> ValidateRefreshTokenAndGetId(string refreshToken)
	{
		var session = ValidateRefreshTokenAndGetSession(refreshToken);
		return session.IsFailure
			? Result.Fail<Guid>(session.Error)
			: Result.Ok(session.Value.UserId);
	}

	public static Result<bool> IsRoleHigherThan(UserRole requiredRole, string? jwtToken)
	{
		if (string.IsNullOrEmpty(jwtToken))
			return Result.Fail<bool>($"{AccessStr} token, was null or empty.");

		jwtToken = RemoveBearerStr(jwtToken);

		var tokenHandler = new JwtSecurityTokenHandler();
		UserRole userRole;
		var accessTokenValidationParameters = GetValidationParameters(GetPrivateKey());
		try
		{
			var claims = tokenHandler.ValidateToken(jwtToken, accessTokenValidationParameters, out _);

			if (claims.Claims.FirstOrDefault(c => c.Type == TokenTypeStr)?.Value != AccessStr)
				return Result.Fail<bool>($"{AccessStr} token type is not \'{AccessStr}\'.");

			var temp = claims.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
			if (string.IsNullOrWhiteSpace(temp))
				return Result.Fail<bool>($"{RefreshStr} token \'userRole\' claim was empty.");
			userRole = Enum.Parse<UserRole>(temp);
		}
		catch (SecurityTokenException ex)
		{
			return Result.Fail<bool>($"{AccessStr} token not valid.\n{ex.Message}");
		}

		if (!IdentityData.AccessLevelDict.ContainsKey(requiredRole)
		    || !IdentityData.AccessLevelDict.ContainsKey(userRole))
			return Result.Fail<bool>("access level (required or passed) not presented in dictionary.");

		var requiredAccess = IdentityData.AccessLevelDict[requiredRole];
		var grantedAccess = IdentityData.AccessLevelDict[userRole];

		//if student level required AND student (same or lower) level passed -> false
		//if student level required BUT tutor (higher) level passed -> true
		if (grantedAccess <= requiredAccess) return Result.Ok(false);
		return Result.Ok(true);
	}

	public static Result<UserRole> GetUserRole(string? jwtToken)
	{
		if (string.IsNullOrEmpty(jwtToken))
			return Result.Fail<UserRole>($"{AccessStr} token, was null or empty/");

		jwtToken = RemoveBearerStr(jwtToken);

		var tokenHandler = new JwtSecurityTokenHandler();
		var accessTokenValidationParameters = GetValidationParameters(GetPrivateKey());
		try
		{
			var claims = tokenHandler.ValidateToken(jwtToken, accessTokenValidationParameters, out _);

			if (claims.Claims.FirstOrDefault(c => c.Type == TokenTypeStr)?.Value != AccessStr)
				return Result.Fail<UserRole>($"{AccessStr} token type is not \'{AccessStr}\'.");

			var temp = claims.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
			if (string.IsNullOrWhiteSpace(temp))
				return Result.Fail<UserRole>($"{RefreshStr} token \'userRole\' claim was empty.");
			var userRole = Enum.Parse<UserRole>(temp);
			return Result.Ok(userRole);
		}
		catch (SecurityTokenException ex)
		{
			return Result.Fail<UserRole>($"{AccessStr} token not valid.\n{ex.Message}");
		}
	}

	private static string RemoveBearerStr(string jwtToken)
	{
		const string upperBearerStr = "Bearer ";
		const string lowerBearerStr = "bearer ";

		if (jwtToken.Contains(lowerBearerStr) || jwtToken.Contains(upperBearerStr))
			jwtToken = jwtToken.Remove(0, lowerBearerStr.Length);
		return jwtToken;
	}

	internal static string GenerateAccessToken(User user)
	{
		var privateKey = GetPrivateKey();
		var claims = new List<Claim>
		{
			new(TokenTypeStr, AccessStr),
			new("id", user.Id.ToString()),
			new(ClaimTypes.Role, user.Role.ToString()),
			new(ClaimTypes.Name, user.Username),
			new(ClaimTypes.Email, user.Email),
			new(TokenVersionStr, user.TokenVersion.ToString()),
		};

		var credentials = new SigningCredentials(privateKey, SecurityAlgorithms.HmacSha256);

		var jwtObj = new JwtSecurityToken(
			GetIssuer(),
			GetAudience(),
			notBefore: DateTime.UtcNow.AddMinutes(-1),
			expires: DateTime.UtcNow.AddMinutes(15),
			claims: claims,
			signingCredentials: credentials
		);

		var handle = new JwtSecurityTokenHandler();
		return handle.WriteToken(jwtObj);
	}

	internal static string GenerateRefreshToken(User user)
	{
		var privateKey = GetPrivateKey();
		var claims = new List<Claim>
		{
			new(TokenTypeStr, RefreshStr),
			new("id", user.Id.ToString()),
			new(ClaimTypes.Role, user.Role.ToString()),
			new(ClaimTypes.Name, user.Username),
			new(ClaimTypes.Email, user.Email),
			new(TokenVersionStr, user.TokenVersion.ToString()),
		};

		var credentials = new SigningCredentials(privateKey, SecurityAlgorithms.HmacSha256);

		var jwtObj = new JwtSecurityToken(
			GetIssuer(),
			GetAudience(),
			notBefore: DateTime.UtcNow.AddMinutes(-1),
			expires: DateTime.UtcNow.AddDays(14),
			claims: claims,
			signingCredentials: credentials
		);

		return new JwtSecurityTokenHandler().WriteToken(jwtObj);
	}

	private static TokenValidationParameters GetValidationParameters(SymmetricSecurityKey key) =>
		new()
		{
			IssuerSigningKey = key,
			ValidIssuer = GetIssuer(),
			ValidAudience = GetAudience(),
			ClockSkew = TimeSpan.Zero,
			ValidateIssuerSigningKey = true,
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true
		};

	internal static SymmetricSecurityKey GetPrivateKey() =>
		new(Encoding.UTF8.GetBytes(Required("JWT_PRIVATE_KEY")));

	internal static string GetAudience() => Required("JWT_AUDIENCE");

	internal static string GetIssuer() => Required("JWT_ISSUER");

	/// <summary>
	/// Reads a required JWT setting, preferring a real environment variable over the
	/// .env file — compose injects these via env_file, where no .env file exists.
	/// Throws with an actionable message rather than a bare KeyNotFoundException.
	/// </summary>
	private static string Required(string key) =>
		SelfHostSecurityOptions.Get(key)
		?? throw new InvalidOperationException(
			$"Required setting '{key}' is not configured. Set it as an environment variable " +
			$"or in the .env file (see .env.example).");
}
