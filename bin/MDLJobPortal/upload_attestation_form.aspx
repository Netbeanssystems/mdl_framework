<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="upload_attestation_form.aspx.cs" Inherits="MDLJobPortal2016_upload_attestation_form" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>

    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <style>
        .content-grid {
            padding: 5px 50px;
        }

        #footer-inner {
            margin: 120px auto;
        }
    </style>

    <cc1:toolkitscriptmanager id="ScriptManager1" runat="server">
    </cc1:toolkitscriptmanager>
    <div class="title-grid">
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lbl_ErrorMsg" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">Upload Attestation Form</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%">
                <tr>
                    <td valign="top">
                        <strong>Job Name: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <strong>
                            <asp:Label ID="lblJobTitle" runat="server"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Uplaod Attestation form: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:FileUpload ID="fuAttestationform" runat="server" class="file" />
                        <br />
                        <span style="color: #7a0a0a">jpg, jpeg, png, BMP, doc, docx, pdf with max. 700 kb allowed. </span>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="fuAttestationform"
                            ErrorMessage='Upload Attestation Form.' Display="Dynamic" SetFocusOnError="true" ValidationGroup="submit">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationExpression="^.*\.(doc|DOC|docx|DOCX|jpg|JPG|jpeg|JPEG|BMP|bmp|PNG|png|pdf|PDF)$"
                            ControlToValidate="fuAttestationform" ForeColor="Red" ErrorMessage="Select only jpg, jpeg, png, BMP, doc, docx, pdf file."
                            ValidationGroup="submit" Display="Dynamic" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                        <asp:HiddenField ID="hfPEME" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click"
                            ValidationGroup="submit" />
                    </td>
                </tr>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
            </table>
        </div>
    </div>
</asp:Content>

