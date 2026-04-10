using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using WebConsole.Authorization;
using WebConsole.Infrastructure.Codes;
using WebConsole.Infrastructure.Services.Workflow;

namespace WebConsole
{
    public class SiteComponentBase : ComponentBase
    {
        [Inject]
        protected ILogger<SiteComponentBase> logger { get; private set; } = null!;

        [Inject]
        protected IProcessBlock processBlock { get; private set; } = null!;

        [Inject]
        protected INotificationService notificationService { get; private set; } = null!;

        [Inject]
        protected IJSRuntime js { get; private set; } = null!;

        [Inject]
        protected AuthenticationStateProvider authenticationStateProvider { get; private set; } = null!;

        [Inject]
        protected IAuthorizationService authorizationService { get; private set; } = null!;

        protected async Task<bool> TodoAsync(Func<Task> todo, bool showSucess = true, string successMessage = "成功", string errorMessage = "應用程式發生錯誤", Action<IDictionary<string, ICollection<string>>>? onError = null)
        {
            Exception? error = null;
            try
            {
                processBlock.Start();

                await todo();

                if (showSucess)
                {
                    notificationService.Success(successMessage);
                }

                return true;
            }
            catch (Exception e)
            {
                error = e;
            }
            finally
            {
                processBlock.End();
            }

            if (error != null)
            {
                switch (error)
                {
                    case WorkflowApiException<ValidationProblemDetails> e:
                        await js.InvokeVoidAsync("alert", string.Join("\n", e.Result.Errors.SelectMany(x => x.Value)));
                        if (onError != null)
                        {
                            onError(e.Result.Errors);
                        }
                        break;
                    default:
                        logger.LogError(new EventId(error.HResult), error, error.Message);
                        await js.InvokeVoidAsync("alert", errorMessage);
                        break;
                }
            }

            return false;
        }


        protected async Task<ClaimsPrincipal> GetUserAsync()
        {
            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            return authState.User;
        }
        protected async Task<bool> CheckPermissionAsync(string permission, params string[] permissions)
        {
            var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
            var result = await authorizationService.AuthorizeAsync(authState.User, permission, permissions);
            return result.Succeeded;
        }
    }
}
