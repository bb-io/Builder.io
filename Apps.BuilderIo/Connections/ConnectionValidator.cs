using Apps.BuilderIo.Api;
using Apps.BuilderIo.Models.Dtos;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.BuilderIo.Connections;

public class ConnectionValidator(InvocationContext context) : BaseInvocable(context), IConnectionValidator
{
    public async ValueTask<ConnectionValidationResponse> ValidateConnection(IEnumerable<AuthenticationCredentialsProvider> credentials, CancellationToken cancellationToken)
    {
        try
        {
            var client = new BuilderIoClient(credentials);
            var space = await client.Graph<SpaceDto>("query { id }");
            return new ConnectionValidationResponse
            {
                IsValid = space.Id == client.SpaceId,
                Message = space.Id == client.SpaceId ? "Connection verified. Write permissions are checked when actions run." : "The public and private API keys must belong to the same Builder Content Space."
            };
        }
        catch (Exception ex)
        {
            return new ConnectionValidationResponse { IsValid = false, Message = ex.Message };
        }
    }
}
