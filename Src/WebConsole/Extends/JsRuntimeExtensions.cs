using Microsoft.JSInterop;

namespace Microsoft.JSInterop
{
    public static class JsRuntimeExtensions
    {
        public static async Task AlertAsync(this IJSRuntime jsRuntime, string message)
        {
            await jsRuntime.InvokeVoidAsync("alert", message);
        }

        public static async Task SweetAlertAsync(this IJSRuntime jsRuntime, string message, string icon = "info", string title = "")
        {
            await jsRuntime.InvokeVoidAsync("swalHelper.alert", new
            {
                title,
                text = message,
                icon
            });
        }

        public static async Task<bool> SweetAlertConfirmAsync(this IJSRuntime jsRuntime, string message, string title = "", string icon = "question", string confirmText = "確定", string cancelText = "取消")
        {
            return await jsRuntime.InvokeAsync<bool>("swalHelper.confirm", new
            {
                title,
                text = message,
                icon,
                confirmButtonText = confirmText,
                cancelButtonText = cancelText
            });
        }

        public static async Task SetFocusAsync(this IJSRuntime jsRuntime, string elementId)
        {
            await jsRuntime.InvokeVoidAsync("setFocus", elementId);
        }

        public static async Task DownloadFileFromStreamAsync(this IJSRuntime jsRuntime, Stream fileStream, string fileName)
        {
            using var streamRef = new DotNetStreamReference(stream: fileStream);
            await jsRuntime.InvokeVoidAsync("downloadFileFromStream", fileName, streamRef);
        }

        public static async Task SetImageAsync(this IJSRuntime jsRuntime, string imageElementId, Stream imageStream)
        {
            using var streamRef = new DotNetStreamReference(stream: imageStream);
            await jsRuntime.InvokeVoidAsync("setImage", imageElementId, streamRef);
        }

        public static async Task SetImageAsync(this IJSRuntime jsRuntime, string imageElementId, string src)
        {
            await jsRuntime.InvokeVoidAsync("setImageSrc", imageElementId, src);
        }

        public static async Task initializeInactivityTimerAsync(this IJSRuntime jsRuntime, int miliseconds)
        {
            await jsRuntime.InvokeVoidAsync("initializeInactivityTimer", miliseconds);
        }
    }
}
