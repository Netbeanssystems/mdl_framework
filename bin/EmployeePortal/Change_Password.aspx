<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true" CodeFile="Change_Password.aspx.cs" Inherits="EmployeePortal_Change_Password" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <div id="main-content-inner" style="padding: 50px 0">
        
        <div class="batterlogs">
            <h3>
                <asp:Label ID="lbl_password" runat="server" Text="Change Password"></asp:Label></h3>
            <div align="center">
            <asp:Label ID="lbl_message" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            <br />
            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
        </div>
            <div>
		<label style="padding-bottom:30px; font-size:12px;font-style:italic; text-align:justify"><strong>Note:</strong> Password should be Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required.</label>
                <ul>
                    <li>
                        <label>Old Password <span>*</span></label>
                        <%--<i class="fa fa-key" aria-hidden="true"></i>--%>
                        <asp:TextBox ID="txt_old_pass" runat="server" placeholder="Old Password" TextMode="Password" autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter old password"
                            ControlToValidate="txt_old_pass" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                            InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                        </cc1:FilteredTextBoxExtender>
                    </li>
                    <li>
                        <label>New Password <span>*</span></label>
                        <%--<i class="fa fa-key" aria-hidden="true"></i>--%>
                        <asp:TextBox ID="txt_new_pass" runat="server" placeholder="New Password" TextMode="Password" AutoCompleteType="Disabled"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please enter new password"
                            ControlToValidate="txt_new_pass" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txt_old_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="please enter new password is different than old password" Operator="NotEqual"
                            Display="Dynamic" SetFocusOnError="true">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txt_new_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"
                            ErrorMessage="Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true">
                        </asp:RegularExpressionValidator>
                    </li>
                    <li>
                        <label>Confirm Password <span>*</span></label>
                        <%--<i class="fa fa-key" aria-hidden="true"></i>--%>
                        <asp:TextBox ID="txt_con_pass" runat="server" placeholder="Confirm Password" TextMode="Password" AutoCompleteType="Disabled"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter confirm password"
                            ControlToValidate="txt_con_pass" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txt_con_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="New Password and Confirm Password must be same" Display="Dynamic" SetFocusOnError="true">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_con_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"
                            ErrorMessage="Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true"></asp:RegularExpressionValidator>
                    </li>
                    <li class="submtbtn">
                        <asp:Button ID="btn_change" runat="server" Text="Submit" align="right" OnClick="btn_change_Click" />
                        <br />
                       <%-- <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" />--%>
                    </li>
                </ul>
            </div>
        </div>
    </div>

</asp:Content>

