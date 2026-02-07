<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="CompanyInfo.aspx.cs" Inherits="BalanceConfirmation_Control_CompanyInfo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="title-grid">
        Company Information
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">Company Information</h2>
        <div style="margin-left: 31%">
            <br />
            <h4><a href="EditCompanyInfo.aspx">Click Here</a> To Edit Company Information</h4>
        </div>

        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>Company Name:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Comapny_name" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Designation: </strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Designation" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Email ID:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Email_ID" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 1:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address1" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 2:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address2" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 3:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address3" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 4:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address4" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 5:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address5" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 6:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address6" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 7:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address7" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 8:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address8" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 9:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address9" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 10:</strong>
                    </td>
                    <td width="70%">
                        <asp:Label ID="lbl_Address10" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </div>

</asp:Content>

