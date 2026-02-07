function NotificationPOST() {
    $.ajax({
        type: "POST",
        url: "../VisitorCount.ashx/GetVisitorCount",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "text",
        success: function (msg) {
            if (msg != '') {
                var a = msg;
                $('#CounterVisitor').html(a);
            }            
        }
    });
}
