<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true" ValidateRequest="false"
    CodeFile="change_password.aspx.cs" Inherits="control_change_password" Title="Change Password :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Change Password :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function(e) {
            $("#btn_submit").click(function(e) {

                var i = 0;
                $("#form1 input[type=text]").each(function() {

                    var p = $(this).val();
                    if (p.match(/([\<])([^\>]{1,})*([\>])/i) != null) {
                        i = i + 1;
                        $(this).val('');
                    }

                });
                if (i > 0) {
                    alert("Html Tags not Allowed");
                    e.preventDefault();
                }

            });
        }); 
    </script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="../js/according.js"></script>

    <script type="text/javascript" src="../js/datepicker.js"></script>

    <!-- according menu -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div>
        <div id="main-content">
<br><br><br><br>
            <div class="batterlogs">
             <div class="holdlogsin">
                    <ul>
                    <li>
                        <div class="valid_box" runat="server" id="success" visible="false" style="width: 80%;">
                                <asp:Label ID="lbl_success" runat="server"></asp:Label>
                        </div>
                        <div class="error_box" runat="server" id="error" visible="false" style="width: 80%;">
                            <asp:Label ID="lbl_error" runat="server"></asp:Label>
                        </div>
                    </li>
                    <li>
                        Password is Case Sensitive.<br />
                            Password must be between 8 to 20 characters.<br />
                            Password must not contain any special characters.<br />
                            Password must be combination of characters and numbers.<br />
                    </li>
                    <li>
                        <asp:Label ID="lbl_message" runat="server" Text="Change Password" ForeColor="#ffffff"></asp:Label>
                    </li>
                        <li>
                            <label> Old Password</label>
                            <i class="fa fa-key" aria-hidden="true"></i>
                            <asp:TextBox ID="txt_old_pass" runat="server" class="width150" TextMode="Password"
                                                                    MaxLength="20"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic"
                                                                    ErrorMessage="Please enter old password" ControlToValidate="txt_old_pass">*</asp:RequiredFieldValidator>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                    InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                                                                </cc1:FilteredTextBoxExtender>
                        </li>
                        <li>
                            <label> New Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i><asp:TextBox ID="txt_new_pass" runat="server" class="width150" TextMode="Password"
                                                                    MaxLength="20"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic"
                                                                    ErrorMessage="Please enter new password" ControlToValidate="txt_new_pass">*</asp:RequiredFieldValidator>
                                                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_pass"
                                                                    Display="Dynamic" ControlToValidate="txt_old_pass" ErrorMessage="Old Password and new password must be different."
                                                                    Operator="NotEqual">*</asp:CompareValidator>
                                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic"
                                                                    ControlToValidate="txt_new_pass" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric."
                                                                    ValidationExpression="(?!^[0-9]*$)(?!^[a-zA-Z]*$)^([a-zA-Z0-9]{8,20})$">*</asp:RegularExpressionValidator>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                    InvalidChars="<,>" TargetControlID="txt_new_pass" FilterMode="InvalidChars">
                                                                </cc1:FilteredTextBoxExtender>

                        </li>
                        <li>
                            <label> Confirm Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i><asp:TextBox ID="txt_con_pass" runat="server" class="width150" TextMode="Password"
                                                                    MaxLength="20"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic"
                                                                    ErrorMessage="Please enter confirm password" ControlToValidate="txt_con_pass">*</asp:RequiredFieldValidator>
                                                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_new_pass"
                                                                    Display="Dynamic" ControlToValidate="txt_con_pass" ErrorMessage="New Password and Confirm Password must be same">*</asp:CompareValidator>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                    InvalidChars="<,>" TargetControlID="txt_con_pass" FilterMode="InvalidChars">
                                                                </cc1:FilteredTextBoxExtender>

                        </li>
                       
                        <li class="submtbtn">
                            <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" align="right"
                                                                    OnClick="btn_submit_Click" />
                        </li>
                        <li>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                ShowSummary="False" />
                        </li>
                    </ul>
                </div>
                </div>
                <br><br><br><br>
        </div>
    </div>
</asp:Content>
