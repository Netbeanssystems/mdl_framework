<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Welcome.aspx.cs" Inherits="MDLJobPortal2016_Welcome" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<meta charset="utf-8"/>
	<meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=0, shrink-to-fit=no"/>
	<link rel="shortcut icon" href="assets/images/favicon.png"/>
	<title>MDL : Procurement - Work Service Contracts</title>
<%--	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous"/>--%>
	 <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />

	<link rel="stylesheet" href="../assets/css/owl.carousel.min.css"/>
	<link rel="stylesheet" href="../assets/css/font-awesome.min.css"/>
	<link rel="stylesheet" href="../assets/css/lightgallery.min.css"/>
	<link rel="stylesheet" href="../assets/css/aos.css"/>
	<link rel="stylesheet" href="../assets/css/jquery.mCustomScrollbar.min.css"/>
	<link rel="stylesheet" href="../assets/css/icomoon.css"/>
	<link rel="stylesheet" href="../assets/css/magnific-popup.css"/>
	<link rel="stylesheet" href="../assets/css/custom.css"/>
	<script type="text/javascript" language="javascript">
		//Disable right click script III- By Renigade (renigade@mediaone.net)
		//For full source code, visit http://www.dynamicdrive.com

		var message = "";
		///////////////////////////////////
		function clickIE() { if (document.all) { (message); return false; } }
		function clickNS(e) {
			if
				(document.layers || (document.getElementById && !document.all)) {
				if (e.which == 2 || e.which == 3) { (message); return false; }
			}
		}
		if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
		else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
		document.oncontextmenu = new Function("return false")
	</script>
	<script src="fancyeffect/js/jquery.fancybox.js"></script>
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
		color : white;
		}
	</style>
</head>
<body style="background-color: #ececec;">
	<header class="site-header header-rti">
		<div class="header-top">
			<div class="logo"><a href="/">
				<img src="../assets/images/logo.png" alt=""/></a></div>
			<p class="text-white">Online Recruitment for Executives/Non-Executives/Apprentices</p>
		</div>
	</header>
	<form id="form1" runat="server">
		<div class="mid-content contracts">
			<div class="container" style="height:300px; margin-bottom:25px">
				<div class="row">
					<div class="title-grid"><b>
                    ऑनलाइन भरती / Online Recruitment</b>
                </div>
					<div class="line"></div>
					<div class="col-lg-6 col-md-6 col-xl-4">
				<div class="box">
					<a href="Login.aspx?msg=e">
				     	<h5><b>Executive</b></h5>
					</a>
				</div>
				<h6 class="online"><b><img src="../img/call.png"/>022 - 2376 4108/4174</b></h6>
			</div>
			<div class="col-lg-6 col-md-6 col-xl-4">
				<div class="box ">
					<a href="Login.aspx?msg=n">
		            	<h5 class="text-center"><b>Non - Executive</b></h5>
					</a>
		
				</div>
				<h6 class="online"><b><img src="../img/call.png"/>022 - 2376 4125/4123</b></h6>
			</div>
			<div class="col-lg-6 col-md-6 col-xl-4">
				<div class="box">
					<a href="http://mazagondock.in/mdlapprentice/Login.aspx?msg=e">
						<h5><b>Aprentice</b></h5>
					</a>
					
				</div>
				<h6 class="online"><b><img src="../img/call.png"/>022 - 2376 4149/4151</b></h6>
			</div>
				</div>
			</div>
		</div>
	</form>
</body>


</html>
