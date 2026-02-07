<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="upload_peme_form.aspx.cs" Inherits="MDLJobPortal2016_upload_peme_form" %>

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
    <script type="text/javascript">
        function pageLoad() {
            //  var dob = document.getElementById("txt_date_of_birth");
            var dob = $('#<%= txtPEMEExamDate.ClientID %>');
            $(dob).datepicker({
                changeYear: true,
                minDate: $("#" + '<%= hfPEMEShortlistDate.ClientID %>').val(),
                maxDate: $("#" + '<%= hfPEMEShortlist_LastDate.ClientID %>').val(),
            });
        }
    </script>
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div class="title-grid">
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lbl_ErrorMsg" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">Upload PEME Form</h2>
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
                        <strong>PEME Exam Date: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtPEMEExamDate" runat="server" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvtxtPEMEExamDate" runat="server" ErrorMessage="Enter PEME Exam Date" ValidationGroup="submit" ControlToValidate="txtPEMEExamDate" Display="Dynamic">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revtxtPEMEExamDate" runat="server" ControlToValidate="txtPEMEExamDate" ValidationGroup="submit"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic">*</asp:RegularExpressionValidator>
                    </td>
                </tr>

                <tr>
                    <td valign="top">
                        <strong>Uplaod PEME Form: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:FileUpload ID="fuPEME" runat="server" class="file" />
                        <br />
                        <span style="color: #7a0a0a">jpg, jpeg, png, BMP, doc, docx, pdf with max. 700 kb allowed. </span>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="fuPEME"
                            ErrorMessage='Upload PEME Form.' Display="Dynamic" SetFocusOnError="true" ValidationGroup="submit">*</asp:RequiredFieldValidator>
                       <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ValidationExpression="^.*\.(doc|DOC|docx|DOCX|jpg|JPG|jpeg|JPEG|BMP|bmp|PNG|png|pdf|PDF)$"
                            ControlToValidate="fuPEME" ForeColor="Red" ErrorMessage="Select only jpg, jpeg, png, BMP, doc, docx, pdf file."
                            ValidationGroup="submit" Display="Dynamic" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                        <asp:HiddenField ID="hfPEME" runat="server" />
                    </td>
                </tr>

                <tr>
                    <td valign="top">
                        <strong>Uplaod Police Verification Form: <span class="star"></span></strong>
                    </td>
                    <td>
                        <asp:FileUpload ID="fu_PoliceVerification" runat="server" class="file" />
                        <br />
                        <span style="color: #7a0a0a">jpg, jpeg, png, BMP, doc, docx, pdf with max. 700 kb allowed. </span>
                        <br />
                        <%--      <asp:RequiredFieldValidator ID="rfvfu_PoliceVerification" runat="server" ControlToValidate="fu_PoliceVerification"
                            ErrorMessage='Upload Police Verification Form.' Display="Dynamic" SetFocusOnError="true" ValidationGroup="submit">*</asp:RequiredFieldValidator>--%>
                       <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationExpression="^.*\.(doc|DOC|docx|DOCX|jpg|JPG|jpeg|JPEG|BMP|bmp|PNG|png|pdf|PDF)$"
                            ControlToValidate="fu_PoliceVerification" ForeColor="Red" ErrorMessage="Select only jpg, jpeg, png, BMP, doc, docx, pdf file."
                            ValidationGroup="submit" Display="Dynamic" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                        <asp:HiddenField ID="hfPoliceVerification" runat="server" />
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
            <asp:HiddenField ID="hfPEMEShortlistDate" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hfPEMEShortlist_LastDate" runat="server"></asp:HiddenField>
        </div>
    </div>

</asp:Content>

