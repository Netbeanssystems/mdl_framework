<%@ Page Title="Update Vendor Details" Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true" CodeFile="vendor-gst-info.aspx.cs" Inherits="Publish_MDL_E_Vendor_control_vendor_gst_info" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Dashboard :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->


    <!-- according menu -->

    <script type="text/javascript">
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>

    <script type="text/javascript">
        function validatefile() {
            var sFile = document.getElementById("<%=fileupGST.ClientID%>").value;

            if (sFile.indexOf('.', sFile.indexOf('.') + 1) != -1) {
                alert("Multiple dot not allowed in filename");
                document.getElementById("<%=fileupGST.ClientID%>").value = "";
            return false;
        }

        var aFile = sFile.split(".");
        if (aFile.length > 1) {
            sName = aFile[0];
            sExt = aFile[aFile.length - 1].toLowerCase();
            var filext = sExt.substring(sExt.lastIndexOf(".") + 1);
            if (filext == "pdf" || filext == "PDF") {
                var file_size = $('#<%=fileupGST.ClientID%>')[0].files[0].size;
                if (file_size > 2000000) {
                    alert("Maximum file size limit is 2 MB.");
                    document.getElementById("<%=fileupGST.ClientID%>").value = "";
                    return false;
                }
            }
            else {
                alert("Only .pdf' formats are allowed.");
                document.getElementById("<%=fileupGST.ClientID%>").value = "";
                return false;
            }
        }
    }
    </script>

     <style type="text/css">
        span.align-val {
    margin-left: 18%;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <table width="100%" border="0" cellspacing="0" cellpadding="5">
                    <tr id="tr_msg1" runat="server">
                        <td align="left" colspan="11">
                            <div class="error_box" runat="server" id="error" visible="false">
                                <asp:Label ID="lbl_error" runat="server"></asp:Label>
                            </div>
                            <div class="valid_box" runat="server" id="success" visible="false">
                                <asp:Label ID="lbl_success" runat="server"></asp:Label>
                            </div>
                        </td>
                    </tr>
                </table>
                <fieldset>
                    <legend>Update GST Vendor Details</legend>
                    <div class="fullview">
                        <asp:HiddenField ID="hfID" runat="server" />
                        <ul>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lbl_VenderCode" runat="server" Text="Vendor Code" CssClass="lblclass"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txt_VenderCode" Enabled="false" runat="server"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txt_VenderCode"  CssClass="align-val"
                                    runat="server" ErrorMessage="Please Enter Vendor Code" Display="Dynamic" ValidationGroup="SubmitGST"
                                    SetFocusOnError="true"> </asp:RequiredFieldValidator>
                                  <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator5" ControlToValidate="txt_VenderCode" CssClass="align-val"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic" ValidationGroup="SubmitGST" />
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblVenderName" runat="server" Text="Vendor Name" CssClass="lblclass"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txt_VenderName" runat="server"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txt_VenderName"
                                    runat="server" ErrorMessage="Please Enter Vendor Name" Display="Dynamic" ValidationGroup="SubmitGST" CssClass="align-val"
                                    SetFocusOnError="true"> </asp:RequiredFieldValidator>
                                      <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator4" ControlToValidate="txt_VenderName" CssClass="align-val"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic" ValidationGroup="SubmitGST" />
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblAddress" runat="server" Text="Address" CssClass="lblclass"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txt_Address" runat="server"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txt_Address" CssClass="align-val"
                                    runat="server" ErrorMessage="Please Enter Address" Display="Dynamic" ValidationGroup="SubmitGST"
                                    SetFocusOnError="true"> </asp:RequiredFieldValidator>
                                 <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator3" ControlToValidate="txt_Address" CssClass="align-val"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic" ValidationGroup="SubmitGST" />
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblPANNo" runat="server" Text="PAN Number" CssClass="lblclass"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txt_PANNo" runat="server"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txt_PANNo" CssClass="align-val"
                                    runat="server" ErrorMessage="Please Enter PAN Number" Display="Dynamic" ValidationGroup="SubmitGST"
                                    SetFocusOnError="true"> </asp:RequiredFieldValidator>

                                   <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" ControlToValidate="txt_PANNo" CssClass="align-val"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic" ValidationGroup="SubmitGST" />
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblEmailID" runat="server" Text="Email ID" CssClass="lblclass"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txt_EmailID" runat="server"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="txt_EmailID" CssClass="align-val"
                                    runat="server" ErrorMessage="Please Enter Email ID" Display="Dynamic" ValidationGroup="SubmitGST"
                                    SetFocusOnError="true"> </asp:RequiredFieldValidator>

                               <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" ControlToValidate="txt_EmailID" CssClass="align-val"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic" ValidationGroup="SubmitGST" />
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblGSTNo" runat="server" Text="GST No" CssClass="lblclass"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txtGSTNo" runat="server"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ControlToValidate="txtGSTNo" CssClass="align-val"
                                    runat="server" ErrorMessage="Please Enter GST No" Display="Dynamic"
                                    SetFocusOnError="true"> </asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator runat="server" ID="rexNumber" ControlToValidate="txtGSTNo" CssClass="align-val"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic" ValidationGroup="SubmitGST" />
                            </li>
                            <li id="liFileUpload" runat="server">
                                <label class="formLabel" for="normal">
                                    File Upload<span class="star">*</span>
                                </label>
                                <asp:FileUpload ID="fileupGST" onChange="return validatefile(this);" runat="server" />
                                <br />

                                <span style="margin-left: 200px" class="redastrik">Maximum upload size is 2 MB. .PDF File Allowed Only</span>
                                <i>
                                    <asp:HyperLink ID="hyperFileName" runat="server"></asp:HyperLink></i>

                            </li>
                            <li class="movemeapart">
                                <asp:Button ID="btnSubmitGST" runat="server" Text="Update" CssClass="button" OnClick="btnSubmitGST_Click" ValidationGroup="SubmitGST" />
                            </li>
                        </ul>
                    </div>
                </fieldset>
            </div>
        </div>
    </div>
    
   
</asp:Content>
