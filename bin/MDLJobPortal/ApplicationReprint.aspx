<%@ Page Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" ValidateRequest="true" CodeFile="ApplicationReprint.aspx.cs"
    Inherits="ApplicationReprint" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <%--  <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>--%>

         <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
 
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
    <script src="../js/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function (e) {

            $("#btn_submit").click(function (e) {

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

    </script>


      <script type="text/javascript">
        function pageLoad() {
            //var ssc = document.getElementById("txtSSCYOP");
            var dob = $('#<%= txtdob.ClientID %>');
            $(dob).datepicker({
                  changeMonth: true,
                  changeYear: true,
                  maxDate: '0',
                  yearRange: '1960:2050'
              });
          }
    </script>

    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>

                <div id="main-content">
                    <div id="main-content-inner" style="padding: 80px 0">
                        <table width="50%" border="0" cellpadding="0" cellspacing="0" class="jobtitle">
                            <tr>
                                <td align="left" valign="middle" height="36px">
                                    <asp:Label ID="Label1" runat="server" Text="Job Registration Number  :"></asp:Label>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_ref_no" runat="server" Width="181px" CssClass="style1"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxt_ref_no" runat="server" ErrorMessage="Please enter reference no."
                                        ControlToValidate="txt_ref_no">*</asp:RequiredFieldValidator>
                                </td>
                                <td rowspan="2" valign="middle" align="center">
                                    <asp:Button ID="btn_submit" runat="server" Text="Confirm" CssClass="button" OnClick="btn_submit_Click"
                                        Width="83px"></asp:Button>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="middle" height="36px">Date of Birth :
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txtdob" runat="server" Width="181px" CssClass="style1"></asp:TextBox><asp:RequiredFieldValidator
                                        ID="rfvtxtdob" runat="server" ErrorMessage="Date of birth" ControlToValidate="txtdob">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" align="center">
                                    <asp:Label ID="lblMessage" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" align="left">
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <br />
                                    <strong><font color='Maroon' size='2' face='Verdana, Arial, Helvetica, sans-serif'>Note:
                                        Job application reprint can be taken only on or before Last date of Applied Job
                                        and Only if email is validated.</font></strong>
                                    <br />
                                    <br />
                                    <strong><font color='Maroon' size='2' face='Verdana, Arial, Helvetica, sans-serif'>Note:
                                        Allow the Pop-up of the browser by setting Turn Off Pop-up Blocker to open the Application
                                        print pdf in new window.</font></strong>
                                </td>
                            </tr>
                        </table>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ShowSummary="False" />
                    </div>
                </div>
            </div>
            <div style="margin-top: 250px;">
                <!--#include file="inc/footer.asp" -->
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
