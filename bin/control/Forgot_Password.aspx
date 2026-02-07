<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Forgot_Password.aspx.cs"
    Inherits="control_Forgot_Password" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="css/reset.css" rel="stylesheet" />
    <link href="css/fluid_grid-16.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
    <link href="css/media.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
    <header>
            <div class="container_16">
                <div class="grid_16">
                    <div class="logo">
                        <a href="login.aspx" title="Mazagon Dock Shipbuilders Limited">
                            <img src="images/logo.jpg" alt="Mazagon Dock Shipbuilders Limited" /></a>
                    </div>
                </div>
            </div>
    </header>
    <div class="clear">
    </div>
    <div class="aboutSection">
        <div class="container_16">
            <div class="titlePage">
                <h2>
                    Forgot Password
                </h2>
                <div class="clear">
                </div>
            </div>
            <div class="valid_box" runat="server" id="success" visible="false">
                <asp:Label ID="lbl_success" runat="server"></asp:Label>
            </div>
            <div class="error_box" runat="server" id="error" visible="false">
                <asp:Label ID="lbl_error" runat="server"></asp:Label>
            </div>
            <div class="container">
                <div class="fullview loginbox">
                    <ul>
                        <li>
                            <label class="formLabel" for="normal">
                                <asp:Label ID="lblUserName" runat="server" Text="User Name"></asp:Label>
                                <span class="star">*</span>
                            </label>
                            <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfd1" ControlToValidate="txtUserName" runat="server"
                                ErrorMessage="Please Enter User Name" Display="Dynamic" SetFocusOnError="true"
                                ValidationGroup="submit"></asp:RequiredFieldValidator>
                        </li>
                        <li class="submit">
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click"
                                ValidationGroup="submit" />
                        </li>
                    </ul>
                    <asp:LinkButton ID="lnkLogin" runat="server" Text="Back to Login Page" PostBackUrl="~/control/Login.aspx"></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
    <div class="clear">
    </div>
    <footer>
            <div class="container_16">
                <div class="grid_16">
                    <div class="footerWrap">
                        <span class="copyRight">Copyright &copy;
                        <script type="text/javascript">                            var d = new Date(); document.write(d.getFullYear()); </script>
                            MDL. All Rights Reserved.</span> <span class="designBy">Crafted & Cared by <a href="http://ikf.co.in/" target="_blank">
                                <img src="images/ikf-logo.png" alt="Web Design, SEO, Digital Marketing Company in Pune, India - IKF" title="Web Design, SEO, Digital Marketing Company in Pune, India - IKF"></a></span>
                    </div>
                </div>
            </div>
        </footer>
    </form>
</body>
</html>
