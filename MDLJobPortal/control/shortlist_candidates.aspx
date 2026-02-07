<%@ Page Language="C#" AutoEventWireup="true" CodeFile="shortlist_candidates.aspx.cs"
    MasterPageFile="~/MDLJobPortal/control/Admin.master" Inherits="MDLJobPortal2016_control_shortlist_candidates" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(function () {
            $("#<%=txttest_date.ClientID %>").datepicker({
            changeMonth: true,
            dateFormat: 'dd/mm/yy',
            changeYear: true,
            yearRange: '2010:<%= DateTime.Now.Year + 4 %>'
        });
    });
    </script>
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div class="title-grid">
        चयनित उम्मीदवार / Shortlist Candidate
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">चयनित उम्मीदवार / Shortlist Candidate</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <asp:UpdatePanel ID="update_panel_filter" runat="server">
                    <ContentTemplate>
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
                                <strong>परीक्षा का प्रकार / Test Type :<span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlTestType" AutoPostBack="true" OnSelectedIndexChanged="ddlTestType_SelectedIndexChanged"
                                    runat="server" Width="50%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="WT" Text="Written Test"></asp:ListItem>
                                    <asp:ListItem Value="PI" Text="Personal Interview"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvddlTestType" ControlToValidate="ddlTestType" ValidationGroup="submit"
                                    InitialValue="0" runat="server" ErrorMessage="Select Test Type" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>जॉब सूची / Job List : <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlJobList" AutoPostBack="true" OnSelectedIndexChanged="ddlJobList_SelectedIndexChanged"
                                    runat="server" Width="50%" Style="height: auto; padding: 4px;">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvddlJobList" ControlToValidate="ddlJobList" ValidationGroup="submit"
                                    InitialValue="0" runat="server" ErrorMessage="Select Job List" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>जॉब पंजीकरण संख्या / Job Registration Numbers:<span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtJobRegistrationNo" TextMode="MultiLine" runat="server" Width="50%" Enabled="false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtJobRegistrationNo" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Enter Job Registration Numbers" ControlToValidate="txtJobRegistrationNo"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>परीक्षा तिथि / Test date :<span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txttest_date" onkeypress="return false;" MaxLength="6" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <br />
                                <span class="smltxt">(DD/MM/YYYY)</span>
                                <asp:RequiredFieldValidator ID="rfvtxttest_date" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Enter Test date" ControlToValidate="txttest_date" Display="Dynamic">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txttest_date"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                    Display="Dynamic" ValidationGroup="submit" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>परीक्षा समय / Test Time :<span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtTesttime" onkeypress="validateKeypressAllTime()" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtTesttime" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Enter Test Time" ControlToValidate="txtTesttime" Display="Dynamic">*</asp:RequiredFieldValidator>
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
