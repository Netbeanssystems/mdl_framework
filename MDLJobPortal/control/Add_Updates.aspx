<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" CodeFile="Add_Updates.aspx.cs" Inherits="MDLJobPortal2016_control_Add_Updates" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div>
        <h2>Add important updates</h2>
        <li>
            <ul>
                <label>Important Updates</label><span><asp:TextBox ID="txtUpdates" runat="server"></asp:TextBox></span>
            </ul>
            <ul>
                <asp:Button ID="btnSubmit" CssClass="active" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            </ul>
        </li>
    </div>

    </asp:Content>
