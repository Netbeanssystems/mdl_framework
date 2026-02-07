<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="written-test-count.aspx.cs" Inherits="MDLJobPortal_control_written_test_count" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="background-color:white;">
    <div style="margin-top: 50px">
        <table border="0">
            <tr>
                <td>
                    <strong>श्रेणी / Category <span class="star">*</span></strong>
                </td>
                <td>
                    <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                        <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                        <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvddlCategory" ControlToValidate="ddlCategory" ValidationGroup="submit"
                        InitialValue="0" runat="server" ErrorMessage="<br/> Please select Categary" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>
                    <strong>जॉब सूची / Job List <span class="star">*</span></strong>
                </td>
                <td>
                    <asp:DropDownList ID="ddlJobList" runat="server">
                    </asp:DropDownList>

                    <asp:RequiredFieldValidator ID="rfvddlJobList" ControlToValidate="ddlJobList" ValidationGroup="submit"
                        InitialValue="0" runat="server" ErrorMessage="<br/>Select Job List" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CssClass="button1" ValidationGroup="submit" />
                </td>
            </tr>
        </table>
    </div>
    <div id="divmsg" runat="server">
        <asp:Label ID="lblmsg" runat="server" Font-Size="Large" Font-Bold="true"></asp:Label>
        <br />
          <br />
    </div>
    <div id="divWtInfo" runat="server" visible="false">
        <table border="1">
            <tr>
                <td>Job Title</td>
                <td>
                    <asp:Label ID="lblJobTitle" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td>Written Test Upload Count</td>
                <td>
                    <asp:Label ID="lblCount" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>

        </div>
    <style>
        td {
            padding: 5px 10px;
        }
    </style>
</asp:Content>

