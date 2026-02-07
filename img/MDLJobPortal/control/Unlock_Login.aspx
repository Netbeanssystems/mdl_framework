<%@ Page Title="Unlock Candidate Login :: Job Portal :: Mazagon Dock Shipbuilders Limited" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="Unlock_Login.aspx.cs" Inherits="MDLJobPortal_control_Unlock_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">Unlock Candidate Login</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div id="ShowMsg" runat="server" style="color: red; font-size: large; font-weight: bold;">
                    <asp:Label ID="lblMsg" runat="server"></asp:Label>
                </div>
                <br />

                <div class="formholder keepmeleft" id="RegForm" runat="server">
                    <br />
                    <table>
                        <tr>
                            <td>
                                <label>Candidate Username <span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_Username" runat="server" placeholder="Candidate Username"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Candidate Username" ControlToValidate="txt_Username" Display="Dynamic" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Button ID="btn_submit" runat="server" OnClick="btn_submit_Click" Text="Submit" ValidationGroup="Submit" CssClass="button1" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>
    <style>
        td {
            padding: 0px 56px 12px;
        }
    </style>
</asp:Content>

