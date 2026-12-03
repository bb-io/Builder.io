using Apps.BuilderIo.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;

namespace Apps.BuilderIo.Connections;

public class ConnectionDefinition : IConnectionDefinition
{
    public IEnumerable<ConnectionPropertyGroup> ConnectionPropertyGroups =>
    [
        new()
        {
            Name = "Space API keys",
            AuthenticationType = ConnectionAuthenticationType.Undefined,
            ConnectionProperties =
            [
                new(CredsNames.PublicKey) { DisplayName = "Public API key", Description = "The public API key of your Builder Content Space." },
                new(CredsNames.PrivateKey) { DisplayName = "Private API key", Sensitive = true, Description = "A private key for the same Space. Content writes and webhook setup require write and model permissions." }
            ]
        }
    ];

    public IEnumerable<AuthenticationCredentialsProvider> CreateAuthorizationCredentialsProviders(Dictionary<string, string> values)
        => values.Select(x => new AuthenticationCredentialsProvider(x.Key, x.Value.Trim()));
}
