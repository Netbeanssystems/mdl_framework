<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="Template.aspx.cs" Inherits="BalanceConfirmation_Control_Template" %>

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
                    <label>Template Type</label>
                </td>
                <td width="66%">
                    <asp:DropDownList ID="ddlTemplateType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTemplateType_SelectedIndexChanged" Width="50%">
                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                        <asp:ListItem Value="E" Text="English"></asp:ListItem>
                        <asp:ListItem Value="H" Text="Hindi"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_ddlTemplateType" ControlToValidate="ddlTemplateType" ValidationGroup="submit" InitialValue="0" runat="server" ErrorMessage="Select Template Type" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
        <br />
        <table width="75%" border="1">
            <tr>
                <td><strong>Run Date :</strong><strong> @RUNDATE@</strong> </td>
                <td><strong>As On Date :</strong> <strong>@ASONDATE@</strong></td>
                <td><strong>Company Name :</strong> <strong>@COMPANYNAME@</strong></td>
            </tr>
            <tr>
                <td><strong>Balance Amount :</strong><strong> @BALANCEAMOUNT@</strong> </td>
                <td colspan="2"></td>
                 <%--<td colspan="2"><strong>Vendor Code :</strong> <strong>@VENDORCODE@</strong></td>--%>
            </tr>
        </table>
        <br />
        <div class="ritchtxtbx">
            <FCKeditorV2:FCKeditor ID="txt_TemplateBody" BasePath="~/control/fckeditor/" runat="server" Height="600px" Width="75%"></FCKeditorV2:FCKeditor>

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

