<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="OnlinePortal_ChangePassword" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div id="main-content-inner" style="padding: 0px 0">
<div class="title-grid">
    Change Password
</div>
    <div>
               
                <label style="font-weight:bold;font-size:medium;">Note: Clear the browser history, in case you are not able to enter the text.</label>
                <br />
                  <br />
            </div>
<div class="batterlogs">
    <div class="holdlogsin">
                    <ul>
                    <li>
                        <div id="msgError" runat="server"><asp:Label ID="lbl_message" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label></div>
                    </li>
                        <li>
                            <label>पुराना पासवर्ड / Old Password</label>
                            <i class="fa fa-key" aria-hidden="true"></i>
                            <asp:TextBox ID="txt_old_Password" TextMode="Password" MaxLength="10" runat="server" autocomplete="off"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_old_Password" ErrorMessage="Enter Old Password" ValidationGroup="submit"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>नया पासवर्ड / New Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i><asp:TextBox ID="txt_new_Password" TextMode="Password" MaxLength="10" runat="server" autocomplete="off"></asp:TextBox>

                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_new_Password" Display="Dynamic" ErrorMessage="Enter New Password" ValidationGroup="submit"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_new_Password" ID="RegularExpressionValidator3" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required." ValidationGroup="submit"></asp:RegularExpressionValidator>

                        </li>
                        <li>
                            <label>पासवर्ड की पृष्टि करे  / Confirm Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i><asp:TextBox ID="txt_confirm_Password" TextMode="Password" MaxLength="10" runat="server" autocomplete="off"></asp:TextBox>

                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txt_confirm_Password" ErrorMessage="Enter Confirm Paasword" ValidationGroup="submit"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_Password" ControlToValidate="txt_confirm_Password" ErrorMessage="Confirm Password must be same" Display="Dynamic"></asp:CompareValidator>
                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_confirm_Password" ID="RegularExpressionValidator1" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required." ValidationGroup="submit"></asp:RegularExpressionValidator>

                        </li>
                       
                        <li class="submtbtn">
                            <asp:Button ID="btn_ChangePassword" OnClick="btn_ChangePassword_Click" runat="server" Text="Submit" ValidationGroup="submit" />
                        </li>
                        <li>
                            <label>Note :Password should have minimum 6 and maximum 10 characters and Atleast 1 Alphabet,1 special character and 1 Number required.</label>
                                 
                        </li>
                        
                    </ul>
                </div>
                </div>
                <br><br><br><br><br>
</asp:Content>



