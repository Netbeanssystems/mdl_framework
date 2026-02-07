<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="Add_Instruction.aspx.cs" Inherits="MDLJobPortal_control_Add_Instruction" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function validatefile() {
            var sFile = document.getElementById("<%=fu_UploadFile.ClientID%>").value;
            if (sFile.indexOf('.', sFile.indexOf('.') + 1) != -1) {
                alert("Multiple dot not allowed in filename");
                document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                return false;
            }
        }
    </script>
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div class="title-grid">
        Add Instruction File
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">Add Instruction File</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <asp:UpdatePanel ID="update_panel_filter" runat="server">
                    <ContentTemplate>

                        <tr>
                            <td><strong> Instruction Type <span class="star">*</span></strong></td>
                            <td>
                                <asp:DropDownList ID="ddl_InstructionType" runat="server" Width="50%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="W" Text="WT Instruction"></asp:ListItem>
                                    <asp:ListItem Value="P" Text="PI Instruction"></asp:ListItem>
                                    <asp:ListItem Value="I" Text="Inducation Mannual"></asp:ListItem>
                                    <asp:ListItem Value="C" Text="CDA Rules"></asp:ListItem>
                                </asp:DropDownList>
                                  <asp:RequiredFieldValidator ID="rfv_ddl_InstructionType" ControlToValidate="ddl_InstructionType" ValidationGroup="submit"
                                    InitialValue="0" runat="server" ErrorMessage="<br/>Please select Instruction Type" Display="Dynamic"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <strong>श्रेणी / Category <span class="star">*</span></strong>
                            </td>
                            <td width="70%">
                                <asp:DropDownList ID="ddlCategory" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                                    <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvddlCategory" ControlToValidate="ddlCategory" ValidationGroup="submit"
                                    InitialValue="0" runat="server" ErrorMessage="<br/> Please select Categary" Display="Dynamic"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>जॉब सूची / Job List <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;">
                                </asp:DropDownList>

                                <asp:RequiredFieldValidator ID="rfvddlJobList" ControlToValidate="ddlJobList" ValidationGroup="submit"
                                    InitialValue="0" runat="server" ErrorMessage="<br/>Select Job List" Display="Dynamic"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>Upload Instruction File <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:FileUpload ID="fu_UploadFile" onChange="return validatefile(this);" runat="server" class="file" Width="50%" Style="height: auto; padding: 4px;"/>
                                <asp:RequiredFieldValidator ID="rfv_fu_UploadFile" runat="server" ControlToValidate="fu_UploadFile"
                                    ErrorMessage='Upload Instruction File.' Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_fu_UploadFile" runat="server" ValidationExpression="^.*\.(doc|DOC|docx|DOCX|pdf|PDF)$"
                                    ControlToValidate="fu_UploadFile" ForeColor="Red" ErrorMessage="Select only doc, docx, pdf file."
                                    ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <asp:Button ID="btn_submit" runat="server" class="button" Text="जमा करे / Submit" OnClick="btn_submit_Click"
                                    ValidationGroup="submit" />
                            </td>
                        </tr>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </table>
        </div>
    </div>
</asp:Content>

