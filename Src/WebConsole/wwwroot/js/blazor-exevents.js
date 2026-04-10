Blazor.registerCustomEventType('keypressex', {
    browserEventName: 'keypress',
    createEventArgs: event => {
        return {
            srcElementId: event.srcElement.id,
            srcElementName: event.srcElement.name,

            key: event.key,
            code: event.code,
            location: event.location,
            repeat: event.repeat,
            ctrlKey: event.ctrlKey,
            shiftKey: event.shiftKey,
            altKey: event.altKey,
            metaKey: event.metaKey,
            type: event.type
        };
    }
});

Blazor.registerCustomEventType('focusex', {
    browserEventName: 'focuse',
    createEventArgs: event => {
        return {
            srcElementId: event.srcElement.id,
            srcElementName: event.srcElement.name,
            type: event.type
        };
    }
});

Blazor.registerCustomEventType('blurex', {
    browserEventName: 'blur',
    createEventArgs: event => {
        return {
            srcElementId: event.srcElement.id,
            srcElementName: event.srcElement.name,
            type: event.type
        };
    }
});