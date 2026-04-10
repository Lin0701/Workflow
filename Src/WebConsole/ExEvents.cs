using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace WebConsole
{
    [EventHandler("onkeypressex", typeof(KeyboardEventExArgs), enableStopPropagation: false, enablePreventDefault: true)]
    [EventHandler("onfocusex", typeof(FocusEventExArgs), enableStopPropagation: true, enablePreventDefault: true)]
    [EventHandler("onblurex", typeof(FocusEventExArgs), enableStopPropagation: true, enablePreventDefault: true)]

    public static class EventHandlers
    {
    }

    public class KeyboardEventExArgs : EventArgs
    {
        public string SrcElementId { get; set; } = null!;
        public string SrcElementName { get; set; } = null!;

        public string Key { get; set; } = null!;
        public string Code { get; set; } = null!;
        public float Location { get; set; }
        public bool Repeat { get; set; }
        public bool CtrlKey { get; set; }
        public bool ShiftKey { get; set; }
        public bool AltKey { get; set; }
        public bool MetaKey { get; set; }
        public string Type { get; set; } = null!;
    }

    public class FocusEventExArgs : EventArgs
    {
        public string SrcElementId { get; set; } = null!;
        public string SrcElementName { get; set; } = null!;

        public string Type { get; set; } = null!;
    }
}
