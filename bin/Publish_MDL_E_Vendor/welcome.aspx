<%@ Page Language="C#" AutoEventWireup="true" CodeFile="welcome.aspx.cs" Inherits="Publish_MDL_E_Vendor_welcome" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Welcome ::Online Vendor Registration :: Mazagon Dock Shipbuilders Limited</title>
     <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous"/>
<link rel="stylesheet" href="../assets/css/custom.css"/>
    <%--   End--%>

    <script type="text/javascript" language="javascript">
        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if 
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script src="../MDLJobPortal/fancyeffect/js/jquery.fancybox.js"></script>
    <script type="text/javascript">        $(document).ready(function (e) {

            $("#btn_Submit").click(function (e) {

                var i = 0;
                $("#form1 input[type=text]").each(function () {

                    var p = $(this).val();
                    if (p.match(/([\<])([^\>]{1,})*([\>])/i) != null) {
                        i = i + 1;
                        $(this).val('');
                    }

                });
                if (i > 0) {
                    alert("Html Tags not Allowed");
                    e.preventDefault();
                }

            });

            $(".fancybox").fancybox({});
        });
    </script>
    <style>
		.mid-content .container .row .box {
    background-color: #182c63;
    box-shadow: 0px 8px #e3a700;
    border-radius: 5px;
    display: flex;
    justify-content: center;
    align-items: center;
    color: #fff;
    padding: 25px;
    height: 100%;
	width:100%;
}
		.online{
			margin: 20px 80px;
		}
        .box a{
            color:white;
        }
	</style>

</head>
<body style="background-color:#ececec;">
    <form id="form1" runat="server" >
		<div class="mid-content contracts">
			<div class="container" style="height:300px; margin-bottom:20px" >
				<div class="row">
                  <div class="title-grid"><b>
                    ऑनलाइन वेंडर पंजीकरण / Online Vendor Registration</b>
                </div>
					<div class="line"></div>

                    <div class="col-lg-6 col-md-6 col-xl-4">
				<div class="box">
                    <a href="index.aspx?msg=N">
                      <h5><b>New Vendor</b></h5>
                    </a>
				</div>
				<h6 class="online"><b><img src="../img/call.png"/>022 - 2376 4108/4174</b></h6>
			</div>
			<div class="col-lg-6 col-md-6 col-xl-4">
				<div class="box ">
                    <a href="index.aspx?msg=R">
                   		<h5 class="text-center"><b>Renew Vendor</b></h5>
                    </a>
				</div>
				<h6 class="online"><b><img src="../img/call.png"/>022 - 2376 4125/4123</b></h6>
			</div>
			<div class="col-lg-6 col-md-6 col-xl-4">
				<div class="box">
                    <a href="index.aspx?msg=E"><h5><b>Existing Vendor</b></h5></a>
				</div>
				<h6 class="online"><b><img src="../img/call.png"/>022 - 2376 4149/4151</b></h6>
			</div>
                            </div>
                </div>
            </div>
    </form>
</body>
</html>
