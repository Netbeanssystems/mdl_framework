<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Email_Template.aspx.cs" Inherits="OnlinePortal_Control_Email_Template" %>
<%@ Register Assembly="FredCK.FCKeditorV2" Namespace="FredCK.FCKeditorV2" TagPrefix="FCKeditorV2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <br />
    <br />
    <div align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
        <table width="100%">
            <tr width="100%">
                <td width="14%"></td>
                <td width="20%">
                    <label>Template</label>
                </td>
                <td width="66%">
                    <asp:DropDownList ID="ddlTemplateType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTemplateType_SelectedIndexChanged" Width="50%">
                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Template 1"></asp:ListItem>
                        <asp:ListItem Value="2" Text="Template 2"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_ddlTemplateType" ControlToValidate="ddlTemplateType" ValidationGroup="submit" InitialValue="0" runat="server" ErrorMessage="Select Template" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>

            <tr>
                <td width="14%"></td>
                <td width="20%">
                    <label>Email Subject </label>
                </td>
                <td width="66%">
                    <asp:TextBox ID="txt_Template_Subject" runat="server" MaxLength="100" placeholder="Email Subject" Width="50%"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_Template_Subject" runat="server" ValidationGroup="submit" ErrorMessage="Enter Email Subject " ControlToValidate="txt_Template_Subject" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
        <br />
        <table width="75%" border="1">
            <tr>
                <td><strong>Pension ID:</strong> <strong>@PENSIONID@</strong></td>
                <td><strong>Employee ID:</strong><strong> @EMPLOYEEID@</strong> </td>
                <td><strong>Employe Name:</strong> <strong>@EMPLOYENAME@</strong></td>
            </tr>
            <tr>
                <td><strong>Primary Email ID :</strong> <strong>@PRIMARYEMAILID@</strong></td>
                <td><strong>Mobile No :</strong> <strong>@MOBILENO@</strong></td>
                <td><strong>Gender :</strong> <strong>@GENDER@</strong></td>
            </tr>
            <tr>
                <td><strong>Date Of Retirement :</strong> <strong>@DATEOFRETIREMENT@</strong></td>
                <td><strong>Date of Birth :</strong> <strong>@DATEOFBIRTH@</strong></td>
                <td><strong>Corpus Amount :</strong> <strong>@CORPUSAMOUNT@</strong></td>
            </tr>
            <tr>
                <td><strong>Annuity Amount :</strong> <strong>@ANNUITYAMOUNT@</strong></td>
                <td colspan="2"><strong>Current Rate of Interest:</strong> <strong>@CURRENTRATEOFINTEREST@</strong></td>
            </tr>
        </table>
        <br />
        <div class="ritchtxtbx">
            <fckeditorv2:fckeditor id="txt_TemplateBody" runat="server" height="600px" width="75%" BasePath="~/control/fckeditor/"></fckeditorv2:fckeditor>

            <asp:CustomValidator ID="CustomValidator3" runat="server" ValidationGroup="submit"
                ErrorMessage="Please Enter Template Body" Display="Dynamic" ClientValidationFunction="ValidateFCKEditorTemplateBody"></asp:CustomValidator>
        </div>
        <div class="formRow formRowFull">
            <div align="center">
                <asp:Button ID="btn_Submit" runat="server" class="button" Text="Save Template" ValidationGroup="submit"
                    OnClick="btn_Submit_Click" />
            </div>
        </div>
    </div>

    <script>
        function ValidateFCKEditorTemplateBody(source, args) {
            var fckEditorClientID = document.getElementById('<%=txt_TemplateBody.ClientID%>');
            args.IsValid = FCKeditorAPI.GetInstance(fckEditorClientID.id).GetXHTML(true) != "";
        }
    </script>
</asp:Content>



