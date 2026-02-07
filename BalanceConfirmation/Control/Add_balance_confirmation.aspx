<%@ Page Title="" validateRequest="false" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="Add_balance_confirmation.aspx.cs" Inherits="BalanceConfirmation_Control_Add_balance_confirmation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
       <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
    <div class="title-grid">
        <asp:Label ID="lbl_pagename" runat="server">Add Balance Confirmation</asp:Label> 
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading"> <asp:Label ID="lbl_pagename1" runat="server">Add Balance Confirmation</asp:Label> </h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>Vendor Code: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Vendor_Code" runat="server" onkeypress="validateKeypressAllNumber();" MaxLength="20" autocomplete="off" Width="70%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Vendor_Code" ControlToValidate="txt_Vendor_Code" ValidationGroup="submit" runat="server" ErrorMessage="Enter Vendor Code"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>As on date: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_As_On_Date" runat="server" class="date" Width="70%" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_As_On_Date" ControlToValidate="txt_As_On_Date" ValidationGroup="submit" runat="server" ErrorMessage="Enter As on date"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Balance Amount in Rs: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Balance_Amount" runat="server"  autocomplete="off" Width="70%" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Balance_Amount" ControlToValidate="txt_Balance_Amount" ValidationGroup="submit" runat="server" ErrorMessage="Enter Balance Amount"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers,Custom" ValidChars="." TargetControlID="txt_Balance_Amount" />
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Credit Debit: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Credit_Debit" runat="server" MaxLength="20"  onkeypress="validateKeypressAllSymbol();" autocomplete="off" Width="70%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Credit_Debit" ControlToValidate="txt_Credit_Debit" ValidationGroup="submit" runat="server" ErrorMessage="Enter Credit Debit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Run Date: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Run_Date" runat="server" autocomplete="off" CssClass="date" Width="70%" onkeyup="validCal(this)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Run_Date" ControlToValidate="txt_Run_Date" ValidationGroup="submit" runat="server" ErrorMessage="Enter Run Date"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 01: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address01" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Address01" ControlToValidate="txt_Address01" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 01"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 02: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address02" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Address02" ControlToValidate="txt_Address02" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 02"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 03: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address03" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Address03" ControlToValidate="txt_Address03" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 03"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 04: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address04" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Address04" ControlToValidate="txt_Address04" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 04"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 05:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address05" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfv_txt_Address05" ControlToValidate="txt_Address05" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 05"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 06:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address06" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                   <%--     <asp:RequiredFieldValidator ID="rfv_txt_Address06" ControlToValidate="txt_Address06" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 06"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 07:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address07" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfv_txt_Address07" ControlToValidate="txt_Address07" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 07"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 08:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address08" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfv_txt_Address08" ControlToValidate="txt_Address08" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 08"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 09:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address09" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                       <%-- <asp:RequiredFieldValidator ID="rfv_txt_Address09" ControlToValidate="txt_Address09" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 09"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Address 10:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Address10" runat="server" MaxLength="200" onkeypress="validateKeypressaddress();" autocomplete="off" Width="70%"></asp:TextBox>
                       <%-- <asp:RequiredFieldValidator ID="rfv_txt_Address10" ControlToValidate="txt_Address10" ValidationGroup="submit" runat="server" ErrorMessage="Enter Address 10"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%"></td>
                    <td width="70%">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="button" ValidationGroup="submit" Text="Submit" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>

    <script>
        $(document).ready(function () {
            $('.date').datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
            });
        });
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    
</asp:Content>


