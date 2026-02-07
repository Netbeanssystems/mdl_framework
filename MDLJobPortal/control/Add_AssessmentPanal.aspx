<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="Add_AssessmentPanal.aspx.cs" Inherits="MDLJobPortal_control_Add_AssessmentPanal" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<%--    <script src="../js/MultipleJquery.min.js" type="text/javascript"></script>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="../js/bootstrap.min.js" type="text/javascript"></script>
    <link href="../css/bootstrap-multiselect.css" rel="stylesheet" type="text/css" />
    <script src="../js/bootstrap-multiselect.js" type="text/javascript"></script>--%>
    <script type="text/javascript">
        $(function () {
            $('[id*=lst_Technical_Panal]').multiselect({
                includeSelectAllOption: true
            });
        });
    </script>

    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <div class="title-grid">
       पनल जोड़ें (आकलन पत्रक) / Add Panal (Assessment Sheet)
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />

    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">पनल जोड़ें (आकलन पत्रक) / Add Panal (Assessment Sheet)</h2>
        <div class="accordian-content" id="filter_details" runat="server">

            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>श्रेणी / Category: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:RadioButtonList ID="rbtnCatgory" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbtnCatgory_SelectedIndexChanged">
                            <asp:ListItem Value="Y">Executive</asp:ListItem>
                            <asp:ListItem Value="N">Non-Executive</asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnCatgory" ControlToValidate="rbtnCatgory" ValidationGroup="submit" runat="server" ErrorMessage="Select Executive or Non-Executive Categary">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>जॉब सूची / Job List : </strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlJobList" runat="server" ControlToValidate="ddlJobList" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Please Select Job" ForeColor="Red" InitialValue="0" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>तकनीकी पैनल / Technical panal <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:ListBox ID="lst_Technical_Panal" runat="server" SelectionMode="multiple"></asp:ListBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" InitialValue="" ControlToValidate="lst_Technical_Panal" ErrorMessage="Select Technical panal" ValidationGroup="submit"> *
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;</td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit"
                            OnClick="btn_submit_Click" ValidationGroup="submit" />
                    </td>
                </tr>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
            </table>
        </div>
    </div>
</asp:Content>


