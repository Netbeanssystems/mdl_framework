<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Event_Add.aspx.cs" Inherits="OnlinePortal_Control_Event_Add" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="title-grid">
        <asp:Label ID="lbl_pagename" runat="server">Add Event</asp:Label>
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">
            <asp:Label ID="lbl_pagename1" runat="server">Add Event</asp:Label>
        </h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>Employee ID: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Employee_Id" runat="server" Width="70%" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Employee_Id" ControlToValidate="txt_Employee_Id" ValidationGroup="submit" runat="server" ErrorMessage="Enter Employee ID"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Event Name: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Event_Name" runat="server" Width="70%" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Event_Name" ControlToValidate="txt_Event_Name" ValidationGroup="submit" runat="server" ErrorMessage="Enter Event Name"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator runat="server" Display="dynamic" ControlToValidate="txt_Event_Name" ValidationGroup="submit" ValidationExpression="^([\S\s]{0,500})$" ErrorMessage="<p>only 500 character allowed.</p>">
                        </asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Event Date: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Event_Date" runat="server" CssClass="date" Width="70%" onkeyup="validCal(this)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Event_Date" ControlToValidate="txt_Event_Date" ValidationGroup="submit" runat="server" ErrorMessage="Enter Event Date"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Event Time: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Event_Time" runat="server" Width="70%" MaxLength="10"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Event_Time" ControlToValidate="txt_Event_Time" ValidationGroup="submit" runat="server" ErrorMessage="Enter Event Time"></asp:RequiredFieldValidator>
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

