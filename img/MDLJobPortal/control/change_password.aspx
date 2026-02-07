<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="change_password.aspx.cs"
    Inherits="control_change_password" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div id="main-content-inner" style="padding: 50px 0">
        <div class="errors" align="center" id="diverror" runat="server" visible="false">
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


        <div class="batterlogs">
            <h3>
                <asp:Label ID="lbl_message" runat="server" Text="पासवर्ड परिवर्तन / Change Password"></asp:Label></h3>
            <div class="holdlogsin">
                <ul>
                    <li>
                        <label>पुराना पासवर्ड / Old Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_old_pass" runat="server" class="input_field" placeholder="पुराना पासवर्ड / Old Password" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ErrorMessage="Please enter old password"
                            ControlToValidate="txt_old_pass">*</asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                            InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                        </cc1:FilteredTextBoxExtender>
                    </li>
                    <li>
                        <label>नया पासवर्ड / New Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_new_pass" runat="server" class="input_field" placeholder="नया पासवर्ड / New Password" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ErrorMessage="Please enter new password"
                            ControlToValidate="txt_new_pass">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_pass" Display="Dynamic"
                            ControlToValidate="txt_old_pass"
                            ErrorMessage="please enter new password is different than old password"
                            Operator="NotEqual">*</asp:CompareValidator>

                        <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_new_pass" ID="RegularExpressionValidator3" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>


                    </li>
                    <li>
                        <label>पासवर्ड की पृष्टि करे  / Confirm Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_con_pass" runat="server" class="input_field" placeholder="पासवर्ड की पृष्टि करे / Confirm Password" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ErrorMessage="Please enter confirm password"
                            ControlToValidate="txt_con_pass">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_new_pass" Display="Dynamic"
                            ControlToValidate="txt_con_pass" ErrorMessage="New Password and Confirm Password must be same">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_con_pass" ID="RegularExpressionValidator1" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>

                    </li>

                    <li class="submtbtn">
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="जमा करे / Submit" OnClick="btn_submit_Click" align="right" />
                        <br />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" />
                    </li>

                </ul>
            </div>
        </div>
    </div>
</asp:Content>

