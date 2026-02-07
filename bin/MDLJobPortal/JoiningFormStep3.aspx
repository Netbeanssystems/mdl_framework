<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="JoiningFormStep3.aspx.cs" Inherits="MDLJobPortal_JoiningFormStep3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
        function pageLoad() {
            $('.gvdate').datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1960:2050'
            });
        }
    </script>
    <div id="main-content-inner">
           <div class="title-grid">Joining Form</div>
        <div id="filter_details" runat="server">
            <br />
            <table border="0" cellspacing="0" cellpadding="10" width="80%">
                <tbody>
                    <tr>
                        <td valign="top" align="left" colspan="3">
                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                <tbody>
                                    <tr>
                                        <td width="4%" rowspan="4" align="center" style="border: 1px solid #000;"><strong>14</strong></td>
                                        <td width="18%" rowspan="4" style="border: 1px solid #000; border-left: none;"><strong>Name Relationship and address of person to be contacted in case of Emergency </strong> <span class="star">*</span></td>
                                        <td width="33%" colspan="2" style="border: 1px solid #000; border-left: none;">
                                            <asp:TextBox ID="txtEPersonName" runat="server" Width="200px"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtEPersonName" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtEPersonName" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="17%" colspan="3" align="center" style="border: 1px solid #000; border-left: none;"><strong>Relationship</strong></td>
                                        <td width="26%" colspan="5" style="border: 1px solid #000; border-left: none;">
                                            <asp:TextBox ID="txtERelationship" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtERelationship" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtERelationship" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="77%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtEAddressLine1" runat="server" Style="width: 700px; margin-bottom: 10px" MaxLength="200"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtEAddressLine1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtEAddressLine1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                            <br />
                                            <asp:TextBox ID="txtEAddressLine2" runat="server" Width="700px" MaxLength="100"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtEAddressLine2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtEAddressLine2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="6%" style="border: 1px solid #000; border-left: none; border-top: none;">City</td>
                                        <td width="22%" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtECity" runat="server" Width="150px" MaxLength="50"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtECity" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtECity" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="16%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">Pin Code</td>
                                        <td width="6%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtEPinCode" runat="server" Width="150px" MaxLength="10"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtEPinCode" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtEPinCode" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="14%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">Telephone / Landline </td>
                                        <td width="28%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtELandline" runat="server" MaxLength="20"></asp:TextBox>
                                        </td>
                                        <td width="14%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">Mobile </td>
                                        <td width="14%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtEMobile" runat="server" MaxLength="15"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtEMobile" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtEMobile" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" colspan="3">
                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                <tbody>
                                    <tr>
                                        <td width="5%" align="center" style="border: 1px solid #000;"><strong>15</strong></td>
                                        <td width="94%" colspan="24" style="border: 1px solid #000; border-left: none;"><strong>Details of Immediate Family Members</strong> <span class="star"></span></td>
                                    </tr>
                                    <tr>
                                        <td width="39%" colspan="16" align="center" style="border: 1px solid #000; border-top: none;">Full Name</td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Occupation</td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Net Income    in ` p.m. </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Staying with you?</td>
                                        <td width="27%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Date of    Birth</td>
                                    </tr>
                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Father <span class="star">*</span></td>
                                        <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtFName" runat="server" MaxLength="100"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtFName" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFName" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtFOccupation" runat="server" MaxLength="100"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtFOccupation" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFOccupation" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtFNetIncome" runat="server" MaxLength="50"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtFNetIncome" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFNetIncome" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnFStaying" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                             <asp:RequiredFieldValidator ID="rfvrbtnFStaying" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnFStaying" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtFBirthDate" runat="server" CssClass="gvdate" MaxLength="20"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtFBirthDate" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFBirthDate" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                                   <asp:RegularExpressionValidator ID="revtxtFBirthDate" runat="server" ControlToValidate="txtFBirthDate"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Mother <span class="star">*</span></td>
                                        <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtMName" runat="server" MaxLength="100"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtMName" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMName" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtMOccupation" runat="server" MaxLength="100"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtMOccupation" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMOccupation" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtMNetIncome" runat="server"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtMNetIncome" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMNetIncome" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnMStaying" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                             <asp:RequiredFieldValidator ID="rfvrbtnMStaying" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnMStaying" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtMBirthDate" runat="server" CssClass="gvdate"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rfvtxtMBirthDate" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMBirthDate" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                              <asp:RegularExpressionValidator ID="revtxtMBirthDate" runat="server" ControlToValidate="txtMBirthDate"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Spouse</td>
                                        <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSPName" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSPOccupation" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSPNetIncome" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnSPStaying" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSPBirthDate" runat="server" CssClass="gvdate"></asp:TextBox>
                                              <asp:RegularExpressionValidator ID="revtxtSPBirthDate" runat="server" ControlToValidate="txtSPBirthDate"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Sibling (1)</td>
                                        <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSIName1" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSPOccupation1" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSPNetIncome1" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnSPStaying1" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSPBirthDate1" runat="server" CssClass="gvdate"></asp:TextBox>
                                                 <asp:RegularExpressionValidator ID="revtxtSPBirthDate1" runat="server" ControlToValidate="txtSPBirthDate1"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Sibling (2)</td>
                                        <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSIName2" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSIOccupation2" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSINetIncome2" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnSIStaying2" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSIBirthDate2" runat="server" CssClass="gvdate"></asp:TextBox>
                                               <asp:RegularExpressionValidator ID="revtxtSIBirthDate2" runat="server" ControlToValidate="txtSIBirthDate2"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Sibling (3)</td>
                                        <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSIName3" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSIOccupation3" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSINetIncome3" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnSIStaying3" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtSIBirthDate3" runat="server" CssClass="gvdate"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="revtxtSIBirthDate3" runat="server" ControlToValidate="txtSIBirthDate3"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Child 1</td>
                                        <td width="26%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtCName1" runat="server"></asp:TextBox>
                                            <br />
                                            <asp:RadioButtonList ID="rbtnCGender1" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="M" Text="Male"></asp:ListItem>
                                                <asp:ListItem Value="F" Text="Female"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtCOccupation1" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtCNetIncome1" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnCStaying1" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtCBirthDate1" runat="server" CssClass="gvdate"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="revtxtCBirthDate1" runat="server" ControlToValidate="txtCBirthDate1"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Child 2</td>
                                        <td width="13%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtCName2" runat="server"></asp:TextBox>
                                            <br />
                                            <asp:RadioButtonList ID="rbtnCGender2" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="M" Text="Male"></asp:ListItem>
                                                <asp:ListItem Value="F" Text="Female"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="13%" style="border: 1px solid #000; border-left: none; border-top: none;" align="center">
                                            <asp:TextBox ID="txtCOccupation2" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" style="border: 1px solid #000; border-left: none; border-top: none;" align="center">
                                            <asp:TextBox ID="txtCNetIncome2" runat="server"></asp:TextBox>
                                        </td>
                                        <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:RadioButtonList ID="rbtnCStaying2" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                            <asp:TextBox ID="txtCBirthDate2" runat="server" CssClass="gvdate"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="revtxtCBirthDate2" runat="server" ControlToValidate="txtCBirthDate2"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" colspan="3">(Note: Mention the Company Name &amp; Designation if family member is Salaried) </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" colspan="3">
                             <asp:Button ID="btnPrevious" runat="server" OnClick="btnPrevious_Click" Text="Previous" CssClass="button1" ValidationGroup="PREV" />
                        <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Next" CssClass="button1" ValidationGroup="NEXT" />
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
    <style>
        td {
            padding: 7px;
        }
    </style>
</asp:Content>


