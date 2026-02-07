<%@ Page Language="C#" AutoEventWireup="true" CodeFile="contact_us.aspx.cs" Inherits="contact_us"
    ValidateRequest="false" Title="Contact Us :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Contact Us :: Vendor Registration :: Mazagon Dock Limited</title>
      <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">

<link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>
     <script type="text/javascript" src="../js/Validation/Validation.js"></script>
    <!-- according menu -->
    <script type="text/javascript" src="js/according.js"></script>
    <script type="text/javascript" src="js/datepicker.js"></script>
    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>
    <!-- according menu -->
    <style type="text/css">
        <! -- .style1 {
            font-weight: bold;
        }

        -- >
    </style>


    <!-- Session Code -->

    <script type="text/javascript">
        function SessionExpireAlert(timeout) {
            var seconds = timeout / 1000;

            document.getElementsByName("seconds").innerHTML = seconds;
            setInterval(function () {
                seconds--;
                document.getElementById("seconds").innerHTML = seconds;

            }, 1000);
            setTimeout(function () {
                //Show Popup before 20 seconds of timeout.
                $find("mpeTimeout").show();
            }, timeout - 20 * 1000);
            setTimeout(function () {
                window.location = "Index.aspx?s=0";
            }, timeout);
        };
    </script>

    <!--Session Code Ends here -->
</head>
<body>
    <MDL:Header ID="header" runat="server" />
    <div id="menu" runat="server">
        <!--#include file="inc/menu.asp" -->
    </div>
    <div id="Renew_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_Renew_menu.asp" -->
    </div>
    <div id="dashboard_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_menu.asp" -->
    </div>
    <form id="form1" runat="server">
        <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </cc1:ToolkitScriptManager>
        <div id="main-content">
            <br />
            <div style="float: right; color: black;">
                Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
            </div>
            <br />
            <div id="main-content-inner">
                <div class="content-grid">

                    <fieldset>
                        <legend>Contact Us </legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td width="50%">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                        <tr>
                                            <td height="21" colspan="2" align="left">
                                                <div class="valid_box" id="divsuccess" runat="server" visible="false">
                                                    <asp:Label ID="lbl_message" runat="server" ForeColor="Green" Font-Bold="true" Font-Size="Larger"></asp:Label>
                                                </div>
                                                <div class="error_box" id="diverror" runat="server" visible="false">
                                                    <asp:Label ID="lbl_error" runat="server" ForeColor="Red" Font-Bold="true" Font-Size="Larger"></asp:Label>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td  colspan="2" align="left" class="notes">For any Question / Query / Comment / Feedback feel free to consult us.
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="31%" height="21" align="right" valign="middle">Company Name
                                            </td>
                                            <td width="69%" align="left" valign="middle">
                                                <strong>
                                                    <asp:Label ID="lbl_name" runat="server"></asp:Label>
                                                </strong>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="21" align="right" valign="middle">Email
                                            </td>
                                            <td align="left" valign="middle">
                                                <span class="style1">
                                                    <asp:Label ID="lbl_emailid" runat="server"></asp:Label>
                                                </span>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="21" align="right" valign="top"><label for="txt_query">Question / Query / Comment / Feedback</label> 
                                            </td>
                                            <td align="left" valign="top">
                                                <asp:TextBox ID="txt_query" runat="server" cols="50" Rows="2" onkeypress="validateKeypressAllSymbol();" autocomplete="off" class="width300" Height="50px"
                                                    onKeyUp="TextBoxMaxLength1(this, '', 250)" TextMode="MultiLine" aria-describedby="RequiredFieldValidator25"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txt_query" ID="RequiredFieldValidator25"
                                                    runat="server" ErrorMessage="<br/>Enter Feedback"> </asp:RequiredFieldValidator>
                                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_query" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_query" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <asp:UpdatePanel ID="UP1" runat="server">
                                                    <ContentTemplate>
                                                        <table>
                                                            <tr>
                                                                <td style="height: 50px; width: 100px;">
                                                                    <asp:Image ID="imgCaptcha" runat="server" />
                                                                </td>
                                                                <td valign="middle">
                                                                    <asp:ImageButton ID="ImgbtnRefresh" Height="30px" Width="30px" runat="server" ValidationGroup="captcha" alt="Refresh verification code" ImageUrl="../refresh_new.png" OnClick="ImgbtnRefresh_Click" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>  <label for="txt_login_verify" class="visually1" >Verification Code </label></td>
                                            <td>
                                                <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext" TabIndex="3" onpaste="return false" aria-describedby="RequiredFieldValidator136" ondrag="return false" ondrop="return false"
                                                    MaxLength="6" placeholder="Verification Code" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="<br/>Enter Verification Code" Display="Dynamic" CssClass="ErrorMsg" ControlToValidate="txt_login_verify"> </asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="21" align="left">&nbsp;
                                            </td>
                                            <td align="left">
                                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="false"
                                                    HeaderText="Below fields are mandatory to process your application" ShowSummary="False" />
                                                <asp:Button ID="btn_submit" runat="server" CssClass="button width88" Text="Submit"
                                                    OnClick="btn_submit_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td align="center" valign="middle">
                                    <strong>Deputy General Manager,<br />
                                        Supplier relation &amp; registration section,<br />
                                        Mazagon Dock Shipbuilders Ltd.<br />
                                        Mumbai-400 010.<br />
                                        Ph: 022-23763057/23763253/23740665.<br />
                                        E-mail : <a href="mailto:srr@mazagondock.gov.in" class="link">srr@mazagondock.gov.in</a></strong>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </div>
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
