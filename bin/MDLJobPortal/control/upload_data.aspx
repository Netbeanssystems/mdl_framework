<%@ Page Language="C#" AutoEventWireup="true" CodeFile="upload_data.aspx.cs" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    Inherits="MDLJobPortal2016_control_upload_data" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div class="title-grid">
        डाटा अपलोड करे / Upload Data
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">डाटा अपलोड करे / Upload Data</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>श्रेणी / Category: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:DropDownList ID="ddlCategory" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                            <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlCategory" ControlToValidate="ddlCategory" ValidationGroup="submit"
                            InitialValue="0" runat="server" ErrorMessage="Please select Categary" Display="Dynamic">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>जॉब सूची / Job List : <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlJobList" ControlToValidate="ddlJobList" ValidationGroup="submit"
                            InitialValue="0" runat="server" ErrorMessage="Select Job List" Display="Dynamic">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>अपलोड प्रकार / Uplaod type: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlUplaodType" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlUplaodType_SelectedIndexChanged">

                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="7" Text="Update Accept Reject Candidate (Scrutiny Comments)"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Written test User Name and password"></asp:ListItem>
                            <asp:ListItem Value="8" Text="Written test User Name, Password,Date,Time (Non Executive) "></asp:ListItem>
                            <asp:ListItem Value="2" Text="Written test Marks"></asp:ListItem>
                            <asp:ListItem Value="4" Text="Personal Interview Venue"></asp:ListItem>
                            <asp:ListItem Value="3" Text="Personal Interview Marks"></asp:ListItem>
                            <asp:ListItem Value="5" Text="Upload PEME Exam Attendance"></asp:ListItem>
                            <asp:ListItem Value="6" Text="Directly Allow for PI (Skip WT)"></asp:ListItem>
                            <asp:ListItem Value="9" Text="Written test Trade test and  Experience Marks"></asp:ListItem>

                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlCategory0" ControlToValidate="ddlUplaodType"
                            ValidationGroup="submit" InitialValue="0" runat="server" ErrorMessage="Select Upload Type"
                            Display="Dynamic">*</asp:RequiredFieldValidator>
                        <br>
                        <span class="keepsafedistance">
                            <asp:LinkButton ID="lbtnWtUserNamePasword" runat="server" Visible="false" OnClick="lbtnWtUserNamePasword_Click">Download Excel Written test User Name and password</asp:LinkButton>
                            <asp:LinkButton ID="lbtnWtMarks" runat="server" Visible="false" OnClick="lbtnWtMarks_Click">Download Excel Written test Marks </asp:LinkButton>
                            <asp:LinkButton ID="lbtnPIMarks" runat="server" Visible="false" OnClick="lbtnPIMarks_Click">Download Excel Personal Interview Marks</asp:LinkButton>
                            <asp:LinkButton ID="lblPIVenue" runat="server" Visible="false" OnClick="lblPIVenue_Click">Download Excel Personal Interview Venue</asp:LinkButton>
                            <asp:LinkButton ID="lbtnPEMEExamAttendance" runat="server" Visible="false" OnClick="lbtnPEMEExamAttendance_Click">Download Excel For PEME Exam Attendance</asp:LinkButton>
                            <asp:LinkButton ID="lbtnAllowPI" runat="server" Visible="false" OnClick="lbtnAllowPI_Click">Download Excel For Directly Allow for PI (Skip WT)</asp:LinkButton>
                            <asp:LinkButton ID="lbtnRejectAcceptCandidate" runat="server" Visible="false" OnClick="lbtnRejectAcceptCandidate_Click">Download Excel For Accept Reject Candidate</asp:LinkButton>
                             <asp:LinkButton ID="lbtnWtUserNamePaswordNE" runat="server" Visible="false" OnClick="lbtnWtUserNamePaswordNE_Click">Download Excel Written test User Name, Password,Date,Time (Non Executive)</asp:LinkButton>
                        </span>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>डाटा अपलोड करे / Uplaod Data: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:FileUpload ID="fu_UploadFile" onChange="return validatefile(this);" runat="server"
                            class="file" />
                        <br />
                        <span style="color: #7a0a0a">Only XLS or XLSX File allowed.</span>
                        <asp:RequiredFieldValidator ID="rfvfu_UploadFile" runat="server" ControlToValidate="fu_UploadFile"
                            ErrorMessage='Upload File.' Display="Dynamic" SetFocusOnError="true" ValidationGroup="submit">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="Invalid File!"
                            ValidationGroup="submit" ValidationExpression="^[^.]+([.]xls|[.]XLS|[.]xlsx|[.]XLSX)$"
                            ControlToValidate="fu_UploadFile"></asp:RegularExpressionValidator>
                        <asp:HiddenField ID="hfflagXls" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="जमा करें / Submit"
                            OnClick="btn_submit_Click" ValidationGroup="submit" />
                    </td>
                </tr>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
            </table>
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
                if (filext == "xls" || filext == "XLS" || filext == "xlsx" || filext == "XLSX") {
                    var file_size = $('#<%=fu_UploadFile.ClientID%>')[0].files[0].size;
                    if (file_size > 10000000) {
                        alert("Maximum file size limit is 10 MB.");
                        document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                        return false;
                    }
                }
                else {
                    alert("Only '.xlsx' formats are allowed.");
                    document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                    return false;
                }
            }
        }
    </script>
</asp:Content>
