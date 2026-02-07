<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    CodeFile="technical_panal.aspx.cs" Inherits="MDLJobPortal2016_control_technical_panal" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script>

    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var pswd = sha512(document.forms[0].ContentPlaceHolder1_txt_Password.value);
            var cpswd = sha512(document.forms[0].ContentPlaceHolder1_txt_ConfirmPassword.value);
            var hash = sha512(pswd);
            var chash = sha512(pswd);

            document.forms[0].ContentPlaceHolder1_txt_Password.value = '';
            document.forms[0].ContentPlaceHolder1_txt_Password.value = hash;

            document.forms[0].ContentPlaceHolder1_txt_ConfirmPassword.value = '';
            document.forms[0].ContentPlaceHolder1_txt_ConfirmPassword.value = chash;
            return true;
        }
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txtUserName = document.getElementById("<%=txt_userName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txt_Password.ClientID %>").value.trim();
            var txtconpassword = document.getElementById("<%=txt_ConfirmPassword.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txtconpassword == "") {
                alert('Please enter Confirm Password');
                return false;
            }
            else if (txt_login_verify == "") {
                alert('Please enter Catpcha');
                return false;
            }
            else if (txtNewPassword != txtConfirmPassword) {
                alert('New Password and Confirm Password must be same');
                return false;
            }
            else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {
                alert('Enter a valid New Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');
                return false;
            }
            else if (!txtConfirmPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {
                alert('Enter a valid Confirm Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');
                return false;
            }
            else {
               // $('#HDusername').val(USER1);
                sha512auth();
                return true;
            }
        }
    </script>

    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div class="title-grid">
        तकनीकी पैनल / Technical Panal
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <asp:UpdatePanel ID="Updatepanell1" runat="server">
        <ContentTemplate>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <h2 data-id="basic-info" class="accordian-heading">तकनीकी पैनल / Technical Panal</h2>
                <div class="accordian-content" id="filter_details" runat="server">
                    <table width="100%" class="whitetable">
                        <tr>
                            <td valign="top" width="30%">
                                <strong>Name (English): <span class="star">*</span></strong>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_name" onkeypress="validateKeypressAlpha();" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_name" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Name (English)" ControlToValidate="txt_name" SetFocusOnError="true"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <strong>नाम (हिन्दी): <span class="star">*</span></strong>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_name_hindi" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Name (Hindi)" ControlToValidate="txt_name_hindi" SetFocusOnError="true"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <strong>Designation (English): <span class="star">*</span></strong>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_Designation" onkeypress="validateKeypressAlpha();" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Designation (English)" ControlToValidate="txt_Designation" SetFocusOnError="true"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <strong>पद (हिन्दी): <span class="star">*</span></strong>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_Designation_hindi" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Designation (Hindi)" ControlToValidate="txt_Designation_hindi" SetFocusOnError="true"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <strong>Details (English): <span class="star">*</span></strong>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_Details" onkeypress="validateKeypressAlpha();" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Details (English)" ControlToValidate="txt_Details" SetFocusOnError="true"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" width="30%">
                                <strong>ब्यौरा (हिन्दी): <span class="star">*</span></strong>
                            </td>
                            <td width="70%">
                                <asp:TextBox ID="txt_Details_hindi" runat="server" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Details (Hindi)" ControlToValidate="txt_Details_hindi" SetFocusOnError="true"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>



                        <tr>
                            <td valign="top">
                                <strong>श्रेणी / Categary: <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlLoginCategary" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_ddlLoginCategary" runat="server" ControlToValidate="ddlLoginCategary"
                                    ErrorMessage="Please Select Login Categary" Display="Dynamic" SetFocusOnError="true"
                                    ValidationGroup="submit" InitialValue="0">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">

                                <strong>कार्यकारी है ? /Is Executive?: <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:RadioButtonList ID="rbtnExecutive" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="Y" Selected="True">Yes</asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">

                                <strong>कर्मचारी आयडी / Employee Id: <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_employeeId" AutoPostBack="true" runat="server" Width="50%" OnTextChanged="txt_employeeId_TextChanged" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_employeeId" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Employee Id" ControlToValidate="txt_employeeId" Display="Dynamic"
                                    SetFocusOnError="true">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>ईमेल आईडी / Email Id: <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_emailId" runat="server" Width="50%" AutoPostBack="true" OnTextChanged="txt_emailId_TextChanged" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_emailId" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Email Id" ControlToValidate="txt_emailId" Display="Dynamic"
                                    SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_txt_emailId" runat="server" ValidationGroup="submit"
                                    ControlToValidate="txt_emailId" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                    Display="Dynamic" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>यूजर का नाम / User Name: <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_userName" name="city" runat="server" Width="50%" AutoPostBack="true" OnTextChanged="txt_userName_TextChanged" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_userName" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter User Name" ControlToValidate="txt_userName" Display="Dynamic"
                                   >*</asp:RequiredFieldValidator>

                                <%-- <asp:RegularExpressionValidator ID="rev_txt_userName" runat="server" ValidationGroup="submit"
                                    ControlToValidate="txt_userName" ErrorMessage="Special character not allowed" ValidationExpression="^[a-zA-Z0-9\s]+$"
                                    Display="Dynamic" SetFocusOnError="true"></asp:RegularExpressionValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>पासवर्ड / Password: <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_Password" runat="server" TextMode="Password" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_Password" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter Password" ControlToValidate="txt_Password" Display="Dynamic"
                                    >*</asp:RequiredFieldValidator>

                                <asp:RegularExpressionValidator EnableClientScript="true" ID="RegularExpressionValidator2" runat="server" Display="Dynamic"
                            ControlToValidate="txt_Password" ValidationGroup="submit" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character."
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>पासवर्ड पृष्ठि करे / Confirm Password: <span class="star">*</span></strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_ConfirmPassword" runat="server" TextMode="Password" Width="50%" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_ConfirmPassword" runat="server" ValidationGroup="submit"
                                    ErrorMessage="Please Enter confirm Password" ControlToValidate="txt_ConfirmPassword"
                                    Display="Dynamic">*</asp:RequiredFieldValidator>


                                <asp:RegularExpressionValidator EnableClientScript="true" ID="RegularExpressionValidator1" runat="server" Display="Dynamic"
                            ControlToValidate="txt_ConfirmPassword" ValidationGroup="submit" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character."
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"></asp:RegularExpressionValidator>

                                <asp:CompareValidator ID="CompareValidator1" runat="server" ValidationGroup="submit"
                                    ControlToCompare="txt_Password" ControlToValidate="txt_ConfirmPassword" Display="Dynamic"
                                    SetFocusOnError="true" ErrorMessage="Confirm Password must be same">*</asp:CompareValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label class="formLabel" for="normal">
                                    Verification Code (Case Sensitive)<span class="star">*</span></label>
                                <asp:Image ID="Image1" runat="server" />
                                <%--   <asp:TextBox ID="txt_login_verify_code" border="none" Height="40px" Width="86px" oncopy="return false" oncut="return false" ondrag="return false" ondrop="return false"
                                    Font-Size="20px" Font-Bold="true" ForeColor="Black" Enabled="False" class="inputtext"
                                    runat="server" ValidationGroup="Submit" BackColor="#FFFF99" BorderColor="White" Style="cursor: none; display: inline-block;"></asp:TextBox>--%>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                    MaxLength="6" Width="90px" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                <div class="clear">
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic"
                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                <%--<asp:CompareValidator ID="CompareValidator3" runat="server" ControlToCompare="txt_login_verify_code"
                                    ControlToValidate="txt_login_verify" ErrorMessage="Please Enter Valid Code." Display="Dynamic"
                                    CssClass="ErrorMsg">Please Enter Valid Code.</asp:CompareValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td><strong>Do you want to send mail:</strong></td>
                            <td>
                                <asp:CheckBox ID="chk_sendMail" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Button ID="btn_submit" runat="server" class="button" OnClientClick="return SubmitsEncry();" Text="जमा करे / Submit" OnClick="btn_submit_Click"
                                    ValidationGroup="submit" />
                            </td>
                        </tr>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
                    </table>
                    <asp:HiddenField ID="hfTechPanalId" runat="server" />
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_submit" />
            <asp:AsyncPostBackTrigger ControlID="txt_employeeId" />
            <asp:AsyncPostBackTrigger ControlID="txt_emailId" />
            <asp:AsyncPostBackTrigger ControlID="txt_userName" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
