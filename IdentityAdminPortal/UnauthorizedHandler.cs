using System.Net;
using Microsoft.AspNetCore.Components;

namespace IdentityAdminPortal;

public class UnauthorizedHandler : DelegatingHandler
{
    private readonly NavigationManager _navigationManager;

    public UnauthorizedHandler(NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            _navigationManager.NavigateTo("/login");
        }

        return response;
    }
}
