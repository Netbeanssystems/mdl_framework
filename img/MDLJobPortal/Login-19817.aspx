<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="MDLJobPortal2016_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login :: Job Portal :: Mazagon Dock Limited</title>
    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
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
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script type="text/javascript">

        window.history.forward();
        function noBack() { window.history.forward(); }

    </script>
    <script type="text/javascript">

        function SubmitsEncry() {

            debugger;
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
                return false;
            }
            else {
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');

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
                //alert('encrypted Username :' + encryptedlogin);
                //alert('encrypted password :' + encryptedpassword);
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
        });
    </script>
    <style type="text/css">
        #header {
            border-bottom: 5px solid #35528e;
        }
    </style>
</head>
<body onload="noBack();" onpageshow="if (event.persisted) noBack();" onunload="">
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
        <div id="main-content">
            <div id="main-content-inner" style="padding: 80px 0 25px;">

                <div class="floatinleft">
                    <h3>Important Links</h3>
                    <ul>
                        <li><a href="Registration.aspx">नया खाता बनाएँ / Create New Account</a></li>
                        <li><a href="Welcome.aspx">वापस नौकरी की सूची में /Back to Job List</a></li>
                        <li><a href="ReVerifyRegLink.aspx">सत्यापित लिंक फिर से भेजें / ReSend Verify Link</a></li>
                    </ul>
                </div>


                <div class="login-box">
                    <%--<div class="errors" align="center">
                        <div class="errors_inner">
                            <div class="valid_box" runat="server" id="success" visible="false">
                                <asp:Label ID="lbl_success" runat="server"></asp:Label>
                            </div>
                            <div class="error_box" runat="server" id="error" visible="false">
                                <asp:Label ID="lbl_error" runat="server"></asp:Label>
                            </div>
                            <asp:Label ID="lbl_message" runat="server"></asp:Label>
                            <asp:Label ID="lbl_attempt" runat="server"></asp:Label>
                        </div>
                    </div>--%>
                   
                        <asp:Label ID="lbl_success" runat="server" ></asp:Label>
                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                        <asp:Label ID="lbl_message" runat="server" style="color:Red;margin-left:100px"></asp:Label>
                        <asp:Label ID="lbl_attempt" runat="server" style="color:Red;margin-left:100px"></asp:Label>
                 

                    <div class="batterlogs">
                        <h3>लॉगिन / Login</h3>
                        <div class="holdlogsin">
                            <ul>
                                <li>
                                    <label>यूजर का नाम / Username</label>
                                    <i class="fa fa-user" aria-hidden="true"></i>
                                    <asp:TextBox ID="txtUserName" runat="server" MaxLength="50" class="input_field" placeholder="यूजर का नाम / Username" TabIndex="1"></asp:TextBox>
                                    <asp:HiddenField ID="HDusername" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter username" ValidationGroup="login"
                                        ControlToValidate="txtUserName">*</asp:RequiredFieldValidator>
                                </li>
                                <li>
                                    <label>पासवर्ड / Password</label>
                                    <i class="fa fa-key" aria-hidden="true"></i>
                                    <asp:TextBox ID="txtPassword" runat="server" class="input_field" TextMode="Password" TabIndex="2"
                                        autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
                                    <asp:HiddenField ID="HDPassword" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password" ValidationGroup="login"
                                        ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
                                </li>

                                <li>
                                    <label class="formLabel" for="normal">
                                        Verification Code (Case Sensitive)<span class="star">*</span></label>
                                    <asp:TextBox ID="txt_login_verify_code" border="none" Height="40px" Width="86px" oncopy="return false" oncut="return false" ondrag="return false" ondrop="return false"
                                        Font-Size="20px" Font-Bold="true" ForeColor="Black" Enabled="False" class="inputtext"
                                        runat="server" ValidationGroup="Submit" BackColor="#FFFF99" BorderColor="White" Style="cursor: none; display: inline-block;"></asp:TextBox>
                                    <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="3"
                                        MaxLength="6" Width="90px" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                    <div class="clear">
                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic"
                                        CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToCompare="txt_login_verify_code"
                                        ControlToValidate="txt_login_verify" ErrorMessage="Please Enter Valid Code." Display="Dynamic"
                                        CssClass="ErrorMsg">Please Enter Valid Code.</asp:CompareValidator>
                                </li>

                                <li class="submtbtn">
                                    <asp:Button ID="btn_login" runat="server" class="button" Text="लॉगिन / Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4"
                                        OnClientClick="return SubmitsEncry();" />
                                    <span class="star"></span>
                                    <asp:HiddenField ID="hf_1" runat="server" />
                                    <a href="ForgotPassword.aspx" tabindex="5">पासवर्ड भूल गए ? / Forgot Password?</a>
                                </li>
                                <li>
                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login"
                                        ShowSummary="False" />
                                </li>



                            </ul>
                        </div>
                    </div>
                </div>
                <div class="news-wrapper">
                    <h3>News</h3>
                    <marquee direction="up" scrollamount="2" onmouseover="this.stop();" onmouseout="this.start();">
                    <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                            <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>'/>
                            <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/MDLJobPortal2016/images/WhatsNew.gif" Class="whatsnew" />
                            <a id="hrefNoticeFile" runat="server" target="_blank">
                                <asp:Label ID="lbl_Title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
                            <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                                Visible="false"></asp:Label>
                        </ItemTemplate>
                    </asp:DataList> 
                 </marquee>
                    <a id="hrefViewAllExecutiveNews" runat="server" target="_blank" href="view_notices.aspx?msg=e" visible="false" class="views-all">View All News</a>
                    <a id="hrefViewAllNews" runat="server" target="_blank" href="view_notices.aspx" visible="false" class="views-all">View All News</a>
                    <a id="hrefViewAllNonExecutiveNews" runat="server" target="_blank" href="view_notices.aspx?msg=n" visible="false" class="views-all">View All News</a>
                </div>
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
