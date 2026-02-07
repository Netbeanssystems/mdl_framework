<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="OnlinePortal_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
	<meta name="viewport" content="width=device-width">
	<title>Login :: MDL Retired Executive :: Mazagon Dock Shipbuilders Limited</title>
	<%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
	<link rel="stylesheet" href="../assets/css/custom.css">

	<%--   End--%>



	<script type="text/javascript" src="../js/aes.js"></script>
	<link href="css/mdl.css" rel="stylesheet" type="text/css" />
	<link href="css/media.css" rel="stylesheet" type="text/css" />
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
	<script type="text/javascript">
		function SubmitsEncry() {
			var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
			var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
			var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

			if (txtUserName == "") {
				alert('Please enter UserName');
				return false;
			}
			else if (txtpassword == "") {
				alert('Please enter Password');
				return false;
			}
			else if (txt_login_verify == "") {
				alert('Please enter Catpcha');
				return false;
			}
			else {
				$.ajax({
					async: false,
					type: "POST",
					url: "Login.aspx/GetKey_data",
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function (response) {
						var key = CryptoJS.enc.Utf8.parse(response.d);
						var iv = CryptoJS.enc.Utf8.parse(response.d);

						var encryptedlogin = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtUserName), key,
							{
								keySize: 128 / 8,
								iv: iv,
								mode: CryptoJS.mode.CBC,
								padding: CryptoJS.pad.Pkcs7
							});

						document.getElementById("<%=HDusername.ClientID %>").value = encryptedlogin;
						document.getElementById("<%=txtUserName.ClientID %>").value = encryptedlogin;

						var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtpassword), key,
							{
								keySize: 128 / 8,
								iv: iv,
								mode: CryptoJS.mode.CBC,
								padding: CryptoJS.pad.Pkcs7
							});

						document.getElementById("<%=HDPassword.ClientID %>").value = encryptedpassword;
						document.getElementById("<%=txtPassword.ClientID %>").value = encryptedpassword;
					}
				});
			}
		}
	</script>
	<script type="text/javascript">
		$(document).ready(function () {
			$("input").attr("autocomplete", "off");
		});
	</script>

	<script type="text/javascript" src="js/jquery.tools.min.js"></script>
	<script type="text/javascript" src="js/functions.js"></script>
	<script src="js/jquery-1.5.1.min.js" type="text/javascript"></script>
	<script type="text/javascript">
		function Wire_data() {
			alert("");
			var a = document.getElementById("txtUserName").text;
			if (a != "") {
				alert(a);
				document.getElementById("txtUserName").value = Secure_text(a);
			}
			var ab = document.getElementById("txtPassword").value;
			if (ab != "") {
				document.getElementById("txtPassword").value = Secure_text(a);
			}
		}
	</script>
	<script type="text/javascript">
		$(document).ready(function (e) {

			$("#btn_login").click(function (e) {
				var En = $('#txtUserName').val();
				if (En != '') {
					$('#txtUserName').val("********").css('color', 'white');
					$('#hf_1').val(Write_data(En));
				}
				var En_1 = $('#txtPassword').val();
				if (En_1 != '') {
					$('#txtPassword').val(Write_data(En_1));

				}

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

		});
		$(function () {
			var getErrorMsgs = $('#lbl_message').html();
			var getErrorMsgs1 = $('#lbl_attempt').html();
			if (getErrorMsgs == '' || getErrorMsgs1 == '') {
				$('.errors').hide();
			}
			$('#dlNewsAdmin > span:odd').addClass('odd');
			//
			document.getElementById('imgCaptcha').ondragstart = function () { return false; };
			//
		});
	</script>

</head>

<body onload="noBack();" onpageshow="if (event.persisted) noBack();" style="background-color: #ececec;" onunload="">
	<!--#include file="inc/header.asp" -->


	<form id="form1" runat="server">

<%--		<div id="main-content">
			<div id="main-content-inner" style="padding: 40px 0 25px;">
				<asp:Label runat="server" Font-Size="X-Large" Font-Bold="true" CssClass="lbl_align_center"></asp:Label>--%>
				<div class="mid-content" style="padding: 21px 10px 10px 10px;">
					<div class="container">
						<h2 style="text-align: center; margin-top: 10px; padding: 10px; color: #e2b014"><b>Online Portal For Retired Employes</b></h2>
						<div class="row">
							<div class="col-md-6 test46 " style="box-shadow: 0px 0px 8px 3px #00000014; border-radius: 6px; height: 500px;padding: 19px 50px 49px 50px;">
								<div class="col-md-12 text45" style="">
									<h1><b>Login</b></h1>
									<div class="holdlogsin">
										<ul>
											<li>
												<asp:Label ID="lbl_message" runat="server" Style="color: Red; margin-left: 100px"></asp:Label>
												<asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
											</li>
											<%--  <li>
                                                <label>P.No.:</label>
                                                <i class="fa fa-user" aria-hidden="true"></i>
                                                <asp:TextBox ID="txtUserName" runat="server" MaxLength="50" class="input_field" placeholder="P.No." TabIndex="1" autocomplete="off" ValidationGroup="login"></asp:TextBox>
                                                <asp:HiddenField ID="HDusername" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="P.No." ValidationGroup="login"
                                                    ControlToValidate="txtUserName">*</asp:RequiredFieldValidator>
                                            </li>--%>
											<div class="form-group">
												<label for="exampleInputName"><b>P.No</b></label>
												<div style="display: flex; align-items: center; gap: 5px;">
													<img src="./assets/images/prsn.png" alt="" class="image2">
													<%--<input type="text" id="" name="fullname" class="form-control" id="P.No." placeholder="P.No." required="required">--%>
													<asp:TextBox ID="txtUserName" runat="server" MaxLength="50" class="form-control" placeholder="P.No." TabIndex="1" autocomplete="off" ValidationGroup="login"></asp:TextBox>
													<asp:HiddenField ID="HDusername" runat="server" />
													<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="P.No." ValidationGroup="login"
														ControlToValidate="txtUserName">*</asp:RequiredFieldValidator>
												</div>
											</div>
											<%-- <li>
                                                <label>पासवर्ड / Password</label>
                                                <i class="fa fa-key" aria-hidden="true"></i>
                                                <asp:TextBox ID="txtPassword" runat="server" class="input_field" TextMode="Password" TabIndex="2" ValidationGroup="login"
                                                    autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
                                                <asp:HiddenField ID="HDPassword" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password" ValidationGroup="login"
                                                    ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
                                            </li>--%>
											<div class="form-group">
												<label for="exampleInputName"><b>पासवर्ड / Password</b></label>
												<div style="display: flex; align-items: center; gap: 5px;">
													<img src="./assets/images/prsn.png" alt="" class="image2">
													<%--<input type="text" id="" name="fullname" class="form-control" id="P.No." placeholder="P.No." required="required">--%>
													<asp:TextBox ID="txtPassword" runat="server" class="form-control" TextMode="Password" TabIndex="2" ValidationGroup="login"
														autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
													<asp:HiddenField ID="HDPassword" runat="server" />
													<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password" ValidationGroup="login"
														ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
												</div>
											</div>

											<li>
												<label class="formLabel" for="normal">
													Verification Code (Case Sensitive) <span class="star">*</span></label>
											</li>
											<li>
												<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
												<asp:UpdatePanel ID="UP1" runat="server">
													<ContentTemplate>
														<table>
															<tr>
																<td style="height: 50px; width: 100px;">
																	<asp:Image ID="imgCaptcha" runat="server" />
																</td>
																<td valign="middle">
																	<asp:ImageButton ID="ImgbtnRefresh" Height="30px" Width="30px" runat="server" ValidationGroup="captcha" ImageUrl="../images/refresh.png" OnClick="ImgbtnRefresh_Click" />
																</td>
															</tr>
														</table>
													</ContentTemplate>
												</asp:UpdatePanel>
											</li>
											<%-- <li>
                                                <asp:TextBox ID="txt_login_verify" runat="server" autocomplete="off" placeholder="Catpcha" ValidationGroup="login" class="inputtext" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="3"
                                                    MaxLength="6" Width="90px" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                                <div class="clear">
                                                </div>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                            </li>--%>
											<div class="form-group">

												<div style="display: flex; align-items: center; gap: 5px;">
													<img src="./assets/images/prsn.png" alt="" class="image2">
													<%--<input type="text" id="" name="fullname" class="form-control" id="P.No." placeholder="Catpcha" required="required">--%>
													<asp:TextBox ID="txt_login_verify" runat="server" class="form-control" TextMode="Password" TabIndex="2" ValidationGroup="login"
														autocomplete="off" placeholder="Catpcha"></asp:TextBox>
													<asp:HiddenField ID="HiddenField1" runat="server" />
													<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Verification Code" ValidationGroup="login"
														ControlToValidate="txt_login_verify">*</asp:RequiredFieldValidator>
												</div>
											</div>
											<div class="form-group mt-3">
				<%--			<label class="mr-2" style="float:right;">Forget Password</label>--%>
												<span class="star"></span>
												<asp:HiddenField ID="hf_1" runat="server" />
												<a class="mr-2" style="float:right;" href="ForgotPassword.aspx" tabindex="5">पासवर्ड भूल गए ? / Forgot Password?</a>
										
											
												<asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login"
													ShowSummary="False" />
												</div>
									
												<asp:Button ID="btn_login" runat="server" Text="लॉगिन / Login" class="btn btn-primary" style="width: 100%;border-radius: 20px;background-color: #192c64;margin-top: 20px;" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4" OnClientClick="return SubmitsEncry();" />
												
								
										</ul>
									</div>
								</div>
								</div>
								<div class="col-sm-1 ">
							<p style="background: #cacaca; width: 5px; height: 500px;"></p>
						</div>

						<div class="col-md-5">
							<div class="col-md-12">
								<div class="tab-content" style="box-shadow: 0 0 10px 0 rgb(0 0 0 / 22%); border-radius: 15px; padding: 10px 29px 10px 29px; margin: 0 10px; margin-top: 25px; height: 250px;overflow: hidden;">
									<div id="menu4" class="tab-pane active">
										<div class="tickerN">
											<nav style="border-bottom: 0px;">
												<a class="nav-item nav-link active text-dark" data-toggle="tab" href="#menu4" style="color: black;">
													<h2 style="color: #41517e; text-align: center;" onclick="fnlink3()">News</h2>
												</a>
											</nav>
											<div class="ticker-2">
												<marquee direction="up" scrollamount="1"  width="100%" height="200" onmouseover="this.stop();" scrollamount="3" onmouseout="this.start();">
													
													<asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" height="200" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
														<ItemTemplate>
															
															<asp:Label ID="lbl_Notice_Id" style="color:#41517e" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
														
															<asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>' />
														
															<asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/OnlinePortal/images/WhatsNew.gif" Class="whatsnew" ondrag="return false" ondrop="return false" />
															<a id="hrefNoticeFile" runat="server" target="_blank">
																<asp:Label ID="lbl_Title" CssClass="news-title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
															<asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
																Visible="false"></asp:Label>
															 <hr style="border-top: 1px solid blue;"> 
														</ItemTemplate>
													</asp:DataList>
												</marquee>
											</div>
										</div>
									</div>

									<div align="center" id="div_nonews" runat="server" visible="false">
										<label style="margin-bottom: 20px;">No News Available </label>
									</div>
									<a id="hrefViewAllNews" runat="server" href="View_Notice.aspx" class="views-all">View All News</a>
									<div id="menu" class="tab-pane fade">
										<div class="tickerN">
											<div class="" style="position: relative; height: 254px; width: 100%; overflow: hidden;">
												<ul style="margin: 0px; position: absolute; top: 0px; width: 100%;">
													<li>
														<p>
															<iframe src="https://docs.pspcl.in/a1.aspx" height="400" width="100%" frameborder="0" scrolling="no" data-mce-fragment="1"></iframe>
														</p>
													</li>
												</ul>
											</div>
										</div>
									</div>
								</div>
							</div>
					

						<div class="col-md-12" style="height: 250px;">
							<div class="tab-content1">
								<div id="menu4" class="tab-pane active">
									<div class="tickerN"style="box-shadow: 0 0 10px 0 rgb(0 0 0 / 22%); border-radius: 15px; padding: 10px 29px 10px 29px;margin: 0 10px;margin-top: 25px;height: 250px;overflow: hidden;">
										<nav style="border-bottom: 0px;">
											<a class="nav-item nav-link active text-dark" data-toggle="tab" href="#menu4" style="color: black;">
												<h2 style="color: #41517e; text-align: center;" onclick="fnlink3()">HelpDesk</h2>
											</a>


										</nav>
										<div class="ticker-2">
											<marquee direction="up" scrollamount="1" onmouseover="this.stop();" onmouseout="this.start();" style="height:170px;">
												<ul>
												<div class="">
													<a class="font-label" href="writereaddata/Manual/Manual-for-Online-Portal-for-Retired-Employees.pdf" target="_blank">Manual for Online Portal for Retired Employees</a>
													<label class="font-label">सहायता हेतु कृपया HR-Superannuation Benefit Cell में संपर्क करें| </label>
													<hr style="border-top: 1px solid blue;"> 
													<label class="font-label">For Help Please Contact at HR-Superannuation Benefit Cell. </label>
												<hr style="border-top: 1px solid blue;"> 
													<label class="font-label">दूरभाष सं. / Ph.No.: 022-23764166 / 23764128 / 23764131</label><br />
													<hr style="border-top: 1px solid blue;"> 
													<label class="font-label">ईमेल / Email ID: hrsbc[at]mazdock[dot]com </label>
													<hr style="border-top: 1px solid blue;"> 
												</div>
											</marquee>
										</div>
									</div>
								</div>
							</div>

						</div>
					</div>
				</div>
				</div>
				</div>
		
		


		<!--#include file="inc/footer.asp" -->
	</form>
</body>
<style>
	.font-label {
		font-family: Arial;
		font-size: 16px;
		margin: 0px 8px 20px 8px;
		font-weight: 100;
	}
</style>

</html>
