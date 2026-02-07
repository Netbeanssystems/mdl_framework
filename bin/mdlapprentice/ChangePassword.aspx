<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" MasterPageFile="~/MDLApprentice/User.master" Inherits="MDLJobPortal2016_ChangePassword" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
    <script src="js/jquery.fancybox.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>

    <div id="main-content-inner">
        <div class="title-grid">
            Change Password
        </div>
        <div class="batterlogs">
            <div class="holdlogsin">
                <ul>
                    <li>
                        <div id="msgError" runat="server">
                            <asp:Label ID="lbl_message" runat="server"></asp:Label>
                        </div>
                    </li>
                    <li>
                        <label>पुराना पासवर्ड / Old Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_old_Password" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_old_Password" ErrorMessage="Enter Old Password"></asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label>नया पासवर्ड / New Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_new_Password" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_new_Password" Display="Dynamic" ErrorMessage="Enter New Password"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_new_Password" ID="RegularExpressionValidator3" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>
                    </li>
                    <li>
                        <label>पासवर्ड की पृष्टि करे  / Confirm Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_confirm_Password" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txt_confirm_Password" ErrorMessage="Enter Confirm Paasword"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_Password" ControlToValidate="txt_confirm_Password" ErrorMessage="Confirm Password must be same" Display="Dynamic"></asp:CompareValidator>
                        <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_confirm_Password" ID="RegularExpressionValidator1" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>
                    </li>
                    <li class="submtbtn" style="text-align: center;">
                        <br />
                        <asp:Button ID="btn_ChangePassword" OnClick="btn_ChangePassword_Click" runat="server" Text="Submit" />
                    </li>
                </ul>
            </div>
        </div>
        <br />
        <br />
        <br />
        <br />
        <br />
    </div>
</asp:Content>

