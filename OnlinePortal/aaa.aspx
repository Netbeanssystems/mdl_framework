<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="aaa.aspx.cs" Inherits="OnlinePortal_aaa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <script type="text/javascript">
        function pageLoad() {
            var dob = $('#<%=txt_date_of_birth.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1940:2050'
            });
        }
    </script>

      <li>
                            <label>जन्मतिथि / Date of Birth </label>
                            <asp:TextBox ID="txt_date_of_birth" runat="server" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="<br/>Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_date_of_birth"
                                ErrorMessage="<br/>Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>
</asp:Content>

