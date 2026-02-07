<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="change_password.aspx.cs"
    Inherits="control_change_password" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
	    <title>Edit Profile::Job Application Status:: Job Portal :: Mazagon Dock Limited</title>
    <div id="main-content-inner" style="padding: 50px 0">
        <div class="errors" align="center">
            <div class="errors_inner" style="background-position: 10px center;">
                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td style="color: #f00;" align="left">Password is Case Sensitive.<br />
                            Password must be between 8 to 10 characters.<br />
                            Password must be a combination of alphabets and numbers.<br />
                            Password must not contain any special characters.<br />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div>
            <table width="450" border="0" align="center" cellpadding="5" cellspacing="0" style="border: 1px solid #ccc;">
                <tr>
                    <th height="30" align="center" valign="middle" bgcolor="#5C85D6" class="txt-white">
                        <h3 style="font-size: 18px; margin: 0;">
                            <asp:Label ID="lbl_message" runat="server" Text="Change Password" ForeColor="#ffffff"></asp:Label></h3>
                    </th>
                </tr>
                <tr>
                    <td align="left" valign="top" bgcolor="#f4f3f3">
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="left" valign="top">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                        <tr>
                                            <td align="left" valign="top">
                                                <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                                    <tr>
                                                        <td align="center" valign="top" height="10" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="middle" class="label_td" width="35%">Old Password</td>
                                                        <td class="input_td" width="65%">
                                                            <asp:TextBox ID="txt_old_pass" runat="server" class="input_field" placeholder="Old Password" TextMode="Password"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ErrorMessage="Please enter old password"
                                                                ControlToValidate="txt_old_pass">*</asp:RequiredFieldValidator>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                                                            </cc1:FilteredTextBoxExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center" valign="top" height="10" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="middle" class="label_td" width="35%">New Password</td>
                                                        <td align="left" valign="top" class="input_td" width="65%">
                                                            <asp:TextBox ID="txt_new_pass" runat="server" class="input_field" placeholder="New Password" TextMode="Password"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ErrorMessage="Please enter new password"
                                                                ControlToValidate="txt_new_pass">*</asp:RequiredFieldValidator>
                                                            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_pass" Display="Dynamic"
                                                                ControlToValidate="txt_old_pass"
                                                                ErrorMessage="please enter new password is different than old password"
                                                                Operator="NotEqual">*</asp:CompareValidator>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic" ControlToValidate="txt_new_pass"
                                                                ErrorMessage="New Password Length must be 8-10 characters and must be alphanumeric."
                                                                ValidationExpression="(?!^[0-9]*$)(?!^[a-zA-Z]*$)^([a-zA-Z0-9]{8,10})$">*</asp:RegularExpressionValidator>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                InvalidChars="<,>" TargetControlID="txt_new_pass" FilterMode="InvalidChars">
                                                            </cc1:FilteredTextBoxExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center" valign="top" height="10" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="middle" class="label_td" width="35%">Confirm Password</td>
                                                        <td class="input_td" width="65%">
                                                            <asp:TextBox ID="txt_con_pass" runat="server" class="input_field" placeholder="Confirm Password" TextMode="Password"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ErrorMessage="Please enter confirm password"
                                                                ControlToValidate="txt_con_pass">*</asp:RequiredFieldValidator>
                                                            <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_new_pass" Display="Dynamic"
                                                                ControlToValidate="txt_con_pass" ErrorMessage="New Password and Confirm Password must be same">*</asp:CompareValidator>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                InvalidChars="<,>" TargetControlID="txt_con_pass" FilterMode="InvalidChars">
                                                            </cc1:FilteredTextBoxExtender>
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td align="left" valign="top" height="10" colspan="2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center" valign="top" colspan="2">
                                                            <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click" align="right" />
                                                            <br />
                                                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="left" valign="top" height="10" colspan="2"></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>

