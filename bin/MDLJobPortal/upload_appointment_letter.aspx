<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/User.master" CodeFile="upload_appointment_letter.aspx.cs" Inherits="MDLJobPortal2016_upload_appointment_letter" %>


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
            //var ssc = document.getElementById("txtSSCYOP");
            var ssc = $('#<%= txt_Tentative_Joining_Date.ClientID %>');
          $(ssc).datepicker({
              changeMonth: true,
              changeYear: true,
              minDate: '0',
          });
      }
    </script>

        <style>
        .content-grid {
            padding: 5px 50px;
        }
        #footer-inner {
            margin: 120px auto;
        }
    </style>s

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
        <h2 data-id="basic-info" class="accordian-heading">Upload Signed Appointment Letter</h2>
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
                        <strong>Tentative Joining Date: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txt_Tentative_Joining_Date" runat="server" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxt_Tentative_Joining_Date" runat="server" ErrorMessage="Enter Tentative Joining Date" ValidationGroup="submit" ControlToValidate="txt_Tentative_Joining_Date" Display="Dynamic">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revtxt_Tentative_Joining_Date" runat="server" ControlToValidate="txt_Tentative_Joining_Date" ValidationGroup="submit"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic">*</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Uplaod Your Signed Appointment Letter: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:FileUpload ID="fuSignedAppointmentLetter" runat="server" class="file" />
                        <br />
                        <span style="color: #7a0a0a">jpg, jpeg, png, BMP, doc, docx, pdf with max. 700 kb allowed. </span>
                        <br />

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="fuSignedAppointmentLetter"
                            ErrorMessage='Upload Signed Appointment Letter.' Display="Dynamic" SetFocusOnError="true" ValidationGroup="submit">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationExpression="^.*\.(doc|DOC|docx|DOCX|jpg|JPG|jpeg|JPEG|BMP|bmp|PNG|png|pdf|PDF)$"
                            ControlToValidate="fuSignedAppointmentLetter" ForeColor="Red" ErrorMessage="Select only jpg, jpeg, png, BMP, doc, docx, pdf file."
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
