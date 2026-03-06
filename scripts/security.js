// security.js

(function () {

    console.log("Clipboard protection active");

    function isProtected(element) {

        if (!element) return false;

        return element.tagName === "INPUT" ||
            element.tagName === "TEXTAREA";
    }

    document.addEventListener("keydown", function (e) {

        if (!isProtected(e.target)) return;

        // Ctrl+V
        if (e.ctrlKey && e.key.toLowerCase() === "v") {
            e.preventDefault();
            return false;
        }

        // Shift+Insert
        if (e.shiftKey && e.key === "Insert") {
            e.preventDefault();
            return false;
        }

        // Win+V
        if (e.key === "Meta") {
            e.preventDefault();
            return false;
        }

    }, true);

    document.addEventListener("paste", function (e) {

        if (isProtected(e.target)) {
            e.preventDefault();
        }

    }, true);

    document.addEventListener("copy", function (e) {

        if (isProtected(e.target)) {
            e.preventDefault();
        }

    }, true);

    document.addEventListener("cut", function (e) {

        if (isProtected(e.target)) {
            e.preventDefault();
        }

    }, true);

})();