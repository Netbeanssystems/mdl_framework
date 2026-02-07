<%@ Page Title="Add Last Month Salary : Online Portal for Retired Employees" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Last_Month_Salary_Add.aspx.cs" Inherits="OnlinePortal_Control_Last_Month_Salary_Add" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="title-grid">
        <asp:Label ID="lbl_pagename" runat="server">Last Month Salary</asp:Label>
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblmsg1" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">
            <asp:Label ID="lbl_pagename1" runat="server">Add</asp:Label>
        </h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>Upload Last Month Salary :
                             <span class="star">*</span><br />
                            <label>(PDF File only)</label>
                        </strong>
                    </td>
                    <td width="70%">
                         <asp:FileUpload ID="file_upload" class="multi" runat="server" AllowMultiple="true" Multiple="Multiple"/>
                             <asp:Label ID="Label1" runat="server" ForeColor="Green" />
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="file_upload" ValidationGroup="Upload" ErrorMessage="Please Select File"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%"></td>
                    <td width="70%">
                        <asp:Button ID="btn_upload" runat="server" CssClass="button" ValidationGroup="Upload" Text="Upload" OnClick="btn_upload_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>

