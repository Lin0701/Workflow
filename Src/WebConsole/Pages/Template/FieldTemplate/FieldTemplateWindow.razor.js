// 頁面載入後初始化
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', function () {
        if (window.fieldTemplateHelpers) {
            window.fieldTemplateHelpers.initializeDragAndDrop();
            window.fieldTemplateHelpers.setupFieldDragging();
        }
    });
} else {
    if (window.fieldTemplateHelpers) {
        window.fieldTemplateHelpers.initializeDragAndDrop();
        window.fieldTemplateHelpers.setupFieldDragging();
    }
}