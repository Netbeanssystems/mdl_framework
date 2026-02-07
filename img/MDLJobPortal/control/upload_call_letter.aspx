<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="upload_call_letter.aspx.cs" Inherits="upload_call_letter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Job Response :: Job Portal :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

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
    function RefreshParent() {    

//        window.opener.location.href = window.opener.location.href        

        self.close()

    }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table width="90%" border="0" cellpadding="0" cellspacing="0" class="jobtitle" style="margin-left: 40px;">
            <tr>
                <td><div class="content-grid" align="center">
                       <strong><asp:Label ID="lbl_message" runat="server" Visible="false"></asp:Label></strong> 
                    </div>
                <asp:Panel ID = "Panel1" runat="server">
                          <fieldset id="Fieldset2" runat="server">
                            <legend>Upload Call letter</legend>
                         <table width="100%">                         
                        <tr>
                            <td> Upload Excel sheet for Call letter of Written Test/ Personal Interview List:
                            </td>
                        </tr>
                        <tr>
                            <td>
                            <span class="star">*</span>
                             <asp:FileUpload ID="FileUpload1" runat="server" />
                             &nbsp;&nbsp;&nbsp;<span style="color: Maroon">(Only .xls file is allowed.)</span>
                             </td>
                        </tr>
                         <tr>
                             <td style="padding: 10px 0 0 18px;">
                              <asp:Button ID="btn_submit" class="button" runat="server" Text="Submit" onclick="btn_submit_Click" />
                                &nbsp;&nbsp;&nbsp; <asp:Button ID = "btn_cancel" class="button" Text="Close" runat="server" OnClientClick = "javascript:window.close()" />
                                 <asp:GridView ID="GridView1" runat="server">
                                 </asp:GridView>
                               </td>
                           </tr>
                    </table>
                            </fieldset>
                </asp:Panel>
                </td>
            </tr>
            <tr>
            <td>&nbsp;</td>
            </tr>
            </table>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
            ShowSummary="False" />
    </div>
    </form>
</body>
</html>
