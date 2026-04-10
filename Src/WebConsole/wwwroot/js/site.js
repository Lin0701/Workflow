$('body').on('keydown', 'input,select,span.k-dropdownlist', function (e) {
    if (e.key === "Enter") {
        var self = $(this), form = self.parents('form:eq(0)'), focusable, next;

        focusable = form.find('input,a,select,button,textarea,span.k-dropdownlist').filter(':visible[tabindex!="-1"]:not([readonly])');
        next = focusable.eq(focusable.index(this) + 1);

        if (next.length) {
            next.focus();
            //if (typeof next.select === 'function') {
            //    next.select();
            //}
        } else {
            form.submit();
        }
        return false;
    }
});


$('body').on('focus', 'input,select,span.k-dropdownlist', function (e) {
    var self = $(this);
    if (typeof self.select === 'function') {
        self.select();
    }
});

window.fieldTemplateHelpers = {
    initializeDragAndDrop: function () {
        // 簡化的拖拉視覺反饋
        const style = document.createElement('style');
        style.textContent = `
                .drop-zone.drag-active {
                    border-color: #28a745 !important;
                    background-color: rgba(40, 167, 69, 0.1) !important;
                }
                .draggable-item.dragging {
                    opacity: 0.5;
                }
            `;
        document.head.appendChild(style);
    },

    setupFieldDragging: function () {
        // 基本的拖拉樣式設置
        console.log('Field dragging setup completed');
    }
};

window.swalHelper = {
    alert: function (options) {
        Swal.fire({
            title: options.title || "",
            text: options.text || "",
            icon: options.icon || "question",
            // 可選：極高 zIndex
            zIndex: options.zIndex || 2147483647,
            customClass: {
                container: options.containerClass || 'swal-on-top'
            }
        });
    },
    confirm: function (options) {
        return Swal.fire({
            title: options.title || "",
            text: options.text || "",
            icon: options.icon || "question",
            showCancelButton: true,
            confirmButtonText: options.confirmButtonText || "確定",
            cancelButtonText: options.cancelButtonText || "取消",
            reverseButtons: true,
            // 超高 zIndex + 自訂 container class
            zIndex: options.zIndex || 2147483647,
            customClass: {
                container: 'swal-on-top'
            }
            // 刻意不設 target，預設就會掛到 document.body
        }).then(r => r.isConfirmed === true);
    }
};

function setFocus(elementid) {
    document.getElementById(elementid).focus();
}

function setImageSrc(imageElementId, src) {
    document.getElementById(imageElementId).src = src;
}

function scrollToSelectedRow(gridSelector) {
    var gridWrapper = document.querySelector(gridSelector);
    if (gridWrapper) {
        var selectedRow = gridWrapper.querySelector("tr.k-state-selected");
        if (selectedRow) {
            selectedRow.scrollIntoView();
        }
    }
}

function highlightGridHeader() {
    $('body').on('mousemove', '.k-grid th.k-header', function (e) {
        var th = $(this);
        var headerIndex = th.attr("data-col-index");
        var gird = th.closest(".k-grid");
        
        gird.find('td[role="gridcell"]').each(function () {
            var cellIndex = $(this).attr("data-col-index");

            if (cellIndex == headerIndex) {
                $(this).addClass("k-grid-header-highlight");
            }
            else {
                $(this).removeClass("k-grid-header-highlight");
            }
        });
    });

    $('body').on('mouseout', '.k-grid th.k-header', function (e) {
        var th = $(this);
        var gird = th.closest(".k-grid");

        gird.find('td[role="gridcell"]').each(function () {
                $(this).removeClass("k-grid-header-highlight");
        });
    });
}

function initializeInactivityTimer(miliseconds) {
    var timer;

    resetTimer();

    document.onmousedown = resetTimer;
    document.ontouchstart = resetTimer;
    document.onclick = resetTimer;
    document.onkeydown = resetTimer;

    function resetTimer() {
        clearTimeout(timer);
        timer = setTimeout(logout, miliseconds); 
    }

    function logout() {
        window.location = "logout";
    }
}  

window.triggerFileDownload = (fileName, url) => {
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
}

window.downloadFileFromStream = async (fileName, contentStreamReference) => {
    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer]);
    const url = URL.createObjectURL(blob);
    triggerFileDownload(fileName, url);
    URL.revokeObjectURL(url);
}

window.setImage = async (imageElementId, imageStream) => {
    const arrayBuffer = await imageStream.arrayBuffer();
    const blob = new Blob([arrayBuffer]);
    const url = URL.createObjectURL(blob);
    const image = document.getElementById(imageElementId);
    image.onload = () => {
        URL.revokeObjectURL(url);
    }
    image.src = url;
}

window.printDocument = (content) => {
    var form = document.createElement("form");
    form.target = "_blank";
    form.method = "post";
    form.action = ".\\print";
    form.style.display = "none";

    var input = document.createElement("input");
    input.type = "hidden";
    input.name = "content";
    input.value = content;
    form.appendChild(input);

    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}
