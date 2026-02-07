<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="EditCompanyInfo.aspx.cs" Inherits="BalanceConfirmation_Control_EditCompanyInfo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <div class="title-grid">
        Edit Company Information
    </div>
    <div class="content-grid" align="center">
        <asp:Textbox ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Textbox>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">Edit Company Information</h2>
        <div style="margin-left:31%">
            <br />
            <h4><a href="CompanyInfo.aspx">Click Here</a> To View Company Information</h4>
        </div>

        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>Company Name<span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Comapny_name" MaxLength="100"  onkeypress="validateKeypressEmail();" autocomplete="off" runat="server" Width="70%"></asp:Textbox>
                            <asp:RequiredFieldValidator ID="rfv_txt_Comapny_name" ControlToValidate="txt_Comapny_name" ValidationGroup="submit" runat="server" ErrorMessage="Enter Company Name"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Designation <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Designation" runat="server" MaxLength="30"  onkeypress="validateKeypressAllSymbol();" autocomplete="off" Width="70%"></asp:Textbox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Designation" ControlToValidate="txt_Designation" ValidationGroup="submit" runat="server" ErrorMessage="Enter Designation"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Email ID <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Email_ID" runat="server" MaxLength="64"  onkeypress="validateKeypressEmail();" autocomplete="off" Width="70%"></asp:Textbox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Email_ID" Display="Dynamic" ControlToValidate="txt_Email_ID" ValidationGroup="submit" runat="server" ErrorMessage="Enter Email ID"></asp:RequiredFieldValidator>
                         <asp:RegularExpressionValidator ID="rev_txt_Email_ID" runat="server" ControlToValidate="txt_Email_ID" ErrorMessage="Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 1 <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address1" runat="server"  MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:Textbox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Address1" ControlToValidate="txt_Address1" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address Line 1"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 2 <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address2" runat="server" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:Textbox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Address2" ControlToValidate="txt_Address2" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address Line 2"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 3 <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address3" runat="server" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:Textbox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Address3" ControlToValidate="txt_Address3" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address Line 3"></asp:RequiredFieldValidator>

                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 4</strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address4" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" runat="server" Width="70%"></asp:Textbox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 5</strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address5" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" runat="server" Width="70%"></asp:Textbox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 6</strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address6" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" runat="server" Width="70%"></asp:Textbox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 7</strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address7" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" runat="server" Width="70%"></asp:Textbox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 8</strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address8" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" runat="server" Width="70%"></asp:Textbox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 9</strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address9" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off"  runat="server" Width="70%"></asp:Textbox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address Line 10</strong>
                    </td>
                    <td width="70%">
                        <asp:Textbox ID="txt_Address10" MaxLength="64"  onkeypress="validateKeypressaddress();" autocomplete="off" runat="server" Width="70%"></asp:Textbox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%"></td>
                    <td width="70%">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="button" ValidationGroup="submit" Text="Update" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>

