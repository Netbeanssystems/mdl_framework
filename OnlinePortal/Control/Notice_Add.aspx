<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Notice_Add.aspx.cs" Inherits="OnlinePortal_Control_Notice_Add" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(function () {
            $("#<%=txtFromDate.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                onSelect: function (selected) {
                    $("#<%=txtFromDate.ClientID %>").datepicker("option", "minDate", selected)
                }
            });
        });

        $(function () {
            $("#<%=txtToDate.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                    changeYear: true,
                    yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                    onSelect: function (selected) {
                        $("#<%=txtToDate.ClientID %>").datepicker("option", "maxDate", selected)
                    }
                });
            });
    </script>
    <style type="text/css">
        .button {
            background-color: #35528e;
            display: inline-block;
            padding: 7px 20px;
            color: #fff;
            text-decoration: none;
            cursor: pointer;
            border: none;
        }
    </style>

    <div class="title-grid">
        सूचना अपलोड करे / Upload Notice
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">सूचना अपलोड करे /  Upload Notice</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr style="display: none;">
                    <td valign="top" width="30%">
                        <strong>__के लिए सूचना / Notice for: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:DropDownList ID="ddlNoticefor" runat="server">
                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="1" Text="News (Home)"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Notices (Logged In)" Selected="True"></asp:ListItem>

                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rf_ddlNoticefor" runat="server" ValidationGroup="submit"
                            ErrorMessage="Please select Notice for" ControlToValidate="ddlNoticefor" Display="Dynamic"
                            SetFocusOnError="true" InitialValue="0">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>सूचना सामग्री / Notice Content: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtNoticeContent" MaxLength="1000" TextMode="MultiLine" runat="server" Width="50%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txtNoticeContent" runat="server" ValidationGroup="submit"
                            ErrorMessage="Enter Name" ControlToValidate="txtNoticeContent" Display="Dynamic">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>दस्तावेज अपलोड करें / Upload File: </strong>

                    </td>
                    <td>
                        <asp:FileUpload ID="fu_UploadFile" onChange="return validatefile(this)" runat="server" class="file" />
                        <br />

                        <asp:Label ID="lblFileName" Visible="false" runat="server"></asp:Label>
                        <a id="hrefFile" runat="server" target="_blank" visible="false"></a>
                    </td>
                </tr>
                <tr>
                    <td valign="top">

                        <strong>नई के रूप में सेट करें / Set as New: </strong>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkNew" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>तिथि से / From Date: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFromDate" runat="server"  Width="50%" onkeyup="validCal(this)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtFromDate" runat="server" ControlToValidate="txtFromDate"
                            ValidationGroup="submit" ErrorMessage="Enter From date">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revtxtFromDate" ValidationGroup="submit" runat="server"
                            ControlToValidate="txtFromDate" ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic">*</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>तिथि तक / To Date: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtToDate" runat="server"  Width="50%" onkeyup="validCal(this)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtToDate" runat="server" ControlToValidate="txtToDate"
                            ValidationGroup="submit" ErrorMessage="Last date to apply">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revtxtToDate" runat="server" ControlToValidate="txtToDate"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic" ValidationGroup="submit">*</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <br />
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click"
                            ValidationGroup="submit" />
                    </td>
                </tr>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
            </table>
            <asp:HiddenField ID="hfTechPanalId" runat="server" />
        </div>
    </div>

    <script>
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>

    <script type="text/javascript">
        function validatefile() {
            var sFile = document.getElementById("<%=fu_UploadFile.ClientID%>").value;

            if (sFile.indexOf('.', sFile.indexOf('.') + 1) != -1) {
                alert("Multiple dot not allowed in filename");
                document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                return false;
            }

            var aFile = sFile.split(".");
            if (aFile.length > 1) {
                sName = aFile[0];
                sExt = aFile[aFile.length - 1].toLowerCase();
                var filext = sExt.substring(sExt.lastIndexOf(".") + 1);
                if (filext == "pdf" || filext == "PDF") {
                    var file_size = $('#<%=fu_UploadFile.ClientID%>')[0].files[0].size;
                if (file_size > 5000000) {
                    alert("Maximum file size limit is 5 MB.");
                    document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                    return false;
                }
            }
            else {
                alert("Only '.pdf' formats are allowed.");
                document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                    return false;
                }
            }
        }

        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
</asp:Content>