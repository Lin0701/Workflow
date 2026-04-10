using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using WebConsole.Models;

public abstract class TiasFieldComponentBase : ComponentBase, IDisposable
{
    [CascadingParameter]
    public EditContext? CurrentEditContext { get; set; }

    [Parameter]
    public string Name { get; set; } = string.Empty;

    [Parameter]
    public FieldPermissionModel? FieldPermission { get; set; }

    protected FieldIdentifier _fieldIdentifier;
    protected ValidationMessageStore? _messageStore;

    private bool _enableValidation = false;
    private bool _editContextInitialized = false;

    // 不要在 OnInitialized 讀 EditContext，這時候很可能還是 null
    protected override void OnParametersSet()
    {
        // 只要 EditContext 有值，而且還沒初始化，就在這裡綁一次
        if (!_editContextInitialized && CurrentEditContext is not null)
        {
            _editContextInitialized = true;
            _enableValidation = true;

            _fieldIdentifier = new FieldIdentifier(this, Name ?? string.Empty);
            _messageStore = new ValidationMessageStore(CurrentEditContext);

            CurrentEditContext.OnValidationRequested += OnValidationRequested;
        }
    }

    private void OnValidationRequested(object? sender, ValidationRequestedEventArgs e)
        => RunValidation();

    /// <summary>子元件自己實作驗證邏輯</summary>
    protected abstract void OnValidate();

    /// <summary>給子元件呼叫（例如 value 改變時）</summary>
    protected void RunValidation()
    {
        if (!_enableValidation || CurrentEditContext is null || _messageStore is null)
            return;

        _messageStore.Clear(_fieldIdentifier);
        OnValidate();
        CurrentEditContext.NotifyValidationStateChanged();
    }

    protected void ValidateRequired(bool condition, bool isEmpty, string message)
    {
        if (!_enableValidation) return;

        if (condition && isEmpty)
        {
            _messageStore?.Add(_fieldIdentifier, message);
        }
    }

    public void Dispose()
    {
        if (_editContextInitialized && CurrentEditContext is not null)
        {
            CurrentEditContext.OnValidationRequested -= OnValidationRequested;
        }
    }
}
