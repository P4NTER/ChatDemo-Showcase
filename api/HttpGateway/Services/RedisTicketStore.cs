using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text.Json;

namespace HttpGateway.Services;

public class TicketData
{
    public required PrincipalData Principal { get; set; }
    public required TicketPropertiesData Properties { get; set; }
    public required string AuthenticationScheme { get; set; }
}

public class TicketPropertiesData
{
    public DateTimeOffset? ExpiresUtc { get; set; }
    public DateTimeOffset? IssuedUtc { get; set; }
    public bool IsPersistent { get; set; }
    public Dictionary<string, string> Items { get; set; } = new();
}

public class PrincipalData
{
    public required List<IdentityData> Identities { get; set; }
}

public class IdentityData
{
    public string? AuthenticationType { get; set; }
    public required List<ClaimData> Claims { get; set; }
}

public class ClaimData
{
    public required string Type { get; set; }
    public required string Value { get; set; }
}

public class RedisTicketStore : ITicketStore
{
    private readonly IConnectionMultiplexer _redis;
    private const string KeyPrefix = "auth:ticket:";

    public RedisTicketStore(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        var key = GenerateKey();
        await RenewAsync(key, ticket);
        return key;
    }

    public async Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        var db = _redis.GetDatabase();
        var serialized = SerializeTicket(ticket);

        TimeSpan expiry = TimeSpan.FromHours(1);
        if (ticket.Properties.ExpiresUtc.HasValue)
        {
            var now = DateTimeOffset.UtcNow;
            var calculatedExpiry = ticket.Properties.ExpiresUtc.Value - now;
            if (calculatedExpiry.TotalSeconds > 0)
            {
                expiry = calculatedExpiry;
            }
            else
            {
                expiry = TimeSpan.FromSeconds(1);
            }
        }

        await db.StringSetAsync(
            $"{KeyPrefix}{key}",
            serialized,
            expiry: expiry
        );
    }

    public async Task<AuthenticationTicket?> RetrieveAsync(string key)
    {
        var db = _redis.GetDatabase();
        var value = await db.StringGetAsync($"{KeyPrefix}{key}");

        if (!value.HasValue)
            return null;

        try
        {
            return DeserializeTicket(value.ToString());
        }
        catch
        {
            await RemoveAsync(key);
            return null;
        }
    }

    public async Task RemoveAsync(string key)
    {
        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync($"{KeyPrefix}{key}");
    }

    private static string GenerateKey()
    {
        return Guid.NewGuid().ToString();
    }

    private static string SerializeTicket(AuthenticationTicket ticket)
    {
        var items = new Dictionary<string, string>();
        foreach (var item in ticket.Properties.Items)
        {
            items[item.Key] = item.Value ?? "";
        }

        var identities = ticket.Principal.Identities.Select(identity =>
            new IdentityData
            {
                AuthenticationType = identity.AuthenticationType,
                Claims = identity.Claims.Select(claim =>
                    new ClaimData { Type = claim.Type, Value = claim.Value }
                ).ToList()
            }
        ).ToList();

        var ticketData = new TicketData
        {
            Principal = new PrincipalData { Identities = identities },
            Properties = new TicketPropertiesData
            {
                ExpiresUtc = ticket.Properties.ExpiresUtc,
                IssuedUtc = ticket.Properties.IssuedUtc,
                IsPersistent = ticket.Properties.IsPersistent,
                Items = items
            },
            AuthenticationScheme = ticket.AuthenticationScheme
        };

        return JsonSerializer.Serialize(ticketData);
    }

    private static AuthenticationTicket DeserializeTicket(string json)
    {
        var ticketData = JsonSerializer.Deserialize<TicketData>(json)
            ?? throw new InvalidOperationException("Failed to deserialize ticket data");

        var identities = ticketData.Principal.Identities.Select(identityData =>
        {
            var identity = new ClaimsIdentity(identityData.AuthenticationType);
            foreach (var claimData in identityData.Claims)
            {
                identity.AddClaim(new Claim(claimData.Type, claimData.Value));
            }
            return identity;
        }).ToList();
        var principal = new ClaimsPrincipal(identities);

        var properties = new AuthenticationProperties
        {
            ExpiresUtc = ticketData.Properties.ExpiresUtc,
            IssuedUtc = ticketData.Properties.IssuedUtc,
            IsPersistent = ticketData.Properties.IsPersistent
        };
        foreach (var item in ticketData.Properties.Items)
        {
            properties.Items[item.Key] = item.Value;
        }

        var authenticationScheme = ticketData.AuthenticationScheme;

        return new AuthenticationTicket(principal, properties, authenticationScheme);
    }
}
