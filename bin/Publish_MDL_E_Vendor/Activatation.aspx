<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Activatation.aspx.cs" Inherits="Activatation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Mazagon Dock Limited :: Activation</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script src="js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <!-- according menu -->
<script type="text/javascript">

    function preventBack() { window.history.forward(); }

    setTimeout("preventBack()", 0);

    window.onunload = function() { null };

    </script>
    <script type="text/javascript">
        $(document).ready(function(e) {

            $("#btn_activate").click(function(e) {

                var i = 0;
                $("#form1 input[type=text]").each(function() {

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
 
    </script>

</head>
<body style="background: none;">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ToolkitScriptManager12" runat="server">
    </asp:ScriptManager>
    <div class="content-grid" style="padding: 8px">
        <fieldset>
            <legend>Activation </legend>
            <form id="form2" name="form1" method="post" action="">
            <div style="height:10px;color:Green;">
                <asp:Label ID="lbl_message" runat="server" Visible="false"></asp:Label>
            </div>
            <table width="100%" cellspacing="0" cellpadding="5" border="0" id="tr_act" runat="server">
                <tbody>                   
                    <tr>
                        <td colspan="2" align="left" valign="top">
                            Enter your Activation Code.We will send you an email with your Username And Password.
                        </td>
                    </tr>
                    <tr>
                        <td align="left" width="16%" valign="top">
                            Activation Code : <span class="star">*</span>
                        </td>
                        <td align="left" valign="middle">
                            <asp:TextBox ID="txt_activate_code" runat="server" class="width200"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="Req_txt_activate_code" runat="server" ControlToValidate="txt_activate_code"
                                ErrorMessage="Enter Activation Code"></asp:RequiredFieldValidator>
                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_company_name" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                InvalidChars="<,>" TargetControlID="txt_activate_code" FilterMode="InvalidChars">
                            </cc1:FilteredTextBoxExtender>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td align="left" width="84%" valign="top">
                            <asp:Button ID="btn_activate" runat="server" Text="Activate" class="button width130"
                                OnClick="btn_activate_Click" />
                        </td>
                    </tr>
                </tbody>
            </table>
            </form>
        </fieldset>
    </div>
    </form>
</body>
</html>
