<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="feedback.aspx.cs" Inherits="OnlinePortal_feedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script>
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>

<div class="row">
    <div class="container_16">
        <div class="col-md-12 col-sm-12 col-xs-12">

            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">Feedback</div>
                    <div class="content-grid accordian-wrapper master-pages">
                        <div class="success" runat="server" visible="true" id="div_Success">
                            <asp:Label ID="lblSuccess" runat="server" Font-Bold="true" Font-Size="Large" ForeColor="Red"></asp:Label>
                        </div>
                        <div class="keepmeleft" id="RegForm" runat="server">

                            <div>
                        <strong>Note:  </strong>
                        <label style="font-weight: 100">Clear the browser history, in case you are not able to enter the text.</label>
                        <br />
                          <br />
                    </div>

                            <div align="center">
                                कृपया रेटिंग का चयन 1 से 5 में आँकें। 1 निम्न और 5 उच्च संतोष आँकने के लिए करें।
                                <br />
                                Please Select your rating on the scale of 1 to 5, 1 for lowest &amp; 5 for highest
                                                            satisfaction
                                                        
                            </div>
                            <br />
                            <div class="overflow-table">
                                <table width="100%" height="100%" border="1" cellpadding="4" cellspacing="4" class="guestbook-table">
                                    <tr>
                                        <td width="8%" align="center">
                                            <strong>क्रं सं /
                                                                        <br />
                                                Sr.No.</strong>
                                        </td>
                                        <td width="36%" style="text-align: center;">
                                            <strong>पैरामीटर्स /<br />
                                                Parameter</strong>
                                        </td>
                                        <td width="30%" style="padding-top: 0; padding-bottom: 0;">
                                            <table width="100%" cellpadding="0" cellspacing="0" border="0" style="margin-bottom: 0;"
                                                class="bordernone radiobtn1">
                                                <tr>
                                                    <td>
                                                        <strong>5</strong>
                                                    </td>
                                                    <td>
                                                        <strong>4</strong>
                                                    </td>
                                                    <td>
                                                        <strong>3</strong>
                                                    </td>
                                                    <td>
                                                        <strong>2</strong>
                                                    </td>
                                                    <td>
                                                        <strong>1</strong>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td width="14%" align="center" style="text-align: center;">
                                            <strong>औसत यूज़र रेटिंग /
                                                                        <br />
                                                Average User Rating</strong>
                                        </td>
                                        <td width="12%" align="center" style="text-align: center;">
                                            <strong>कुल प्रतिक्रिया /
                                                                        <br />
                                                Total Responses</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">01
                                        </td>
                                        <td>Online Portal for Retired Employees <span class="star">*</span>
                                        </td>
                                        <td>
                                            <asp:RadioButtonList ID="rbtnRating" runat="server" RepeatDirection="Horizontal" TabIndex="1"
                                                CssClass="bordernone radiobtn">
                                                <asp:ListItem Text="" Value="5"></asp:ListItem>
                                                <asp:ListItem Text="" Value="4"></asp:ListItem>
                                                <asp:ListItem Text="" Value="3"></asp:ListItem>
                                                <asp:ListItem Text="" Value="2"></asp:ListItem>
                                                <asp:ListItem Text="" Value="1"></asp:ListItem>
                                            </asp:RadioButtonList>

                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="FeedbackDetails" Font-Bold="true" ForeColor="Red"
                                                ControlToValidate="rbtnRating" ErrorMessage="Rating is required.">
                                            </asp:RequiredFieldValidator>
                                        </td>
                                        <td style="text-align: center;">
                                            <asp:Label ID="lblFeedbackAVG" runat="server"></asp:Label>
                                        </td>
                                        <td style="text-align: center;">
                                            <asp:Label ID="lblFeedbackResponse" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <br />
                            <div>
                                <table width="100%" height="100%" border="1" cellpadding="4" cellspacing="4" class="guestbook-table">
                                    <tr>
                                        <td>
                                            <strong>जहां आप बेहद संतुष्ट थे
                                                                        <br />
                                                Where you were Highly Satisfied</strong><br />
                                            <br />
                                            <asp:TextBox ID="txt_HighlySatisfied" runat="server" Height="60px" TextMode="MultiLine" TabIndex="2"
                                                Width="100%"></asp:TextBox>
                                        </td>
                                        <td>
                                            <strong>जहां आप असंतुष्ट थे
                                                                        <br />
                                                Where you were Dissatisfied</strong><br />
                                            <br />
                                            <asp:TextBox ID="txt_Dissatisfied" runat="server" Height="60px" TextMode="MultiLine" TabIndex="3"
                                                Width="100%"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <br />
                            <div>
                                कृपया सभी विवरण भरें / (Kindly fill all details)
                                <br />
                                <br />
                            </div>
                            <div class="labelinfo">
                                <ul>
                                    <li>
                                        <label>नाम / Name</label>
                                        <span><asp:Label ID="lblName" runat="server" placeholder="Name"></asp:Label></span>
                                    </li>
                                    <li>
                                        <label>ई-मेल / E-Mail Address</label>
                                        <span><asp:Label ID="lblEmailID" runat="server" placeholder="E-Mail Address"></asp:Label></span>
                                    </li>
                                    <li>
                                        <label>टिप्पणियाँ/Comments<span class="star">*</span> </label>
                                            <span><asp:TextBox ID="txtComments" runat="server" placeholder="Comments" TextMode="MultiLine" TabIndex="4"></asp:TextBox></span>
                                            <div class="errormess">
                                               <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtComments"
                                                Display="Dynamic" ForeColor="Red" Font-Bold="true" ErrorMessage="Enter Comments" ValidationGroup="FeedbackDetails" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                            </div>
                                    </li>
                                    <li>
                                        <label class="verification-code">Verification Code</label>
                                        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                        <span>
                                            <asp:UpdatePanel ID="UP1" runat="server">
                                            <ContentTemplate>
                                                    <asp:Image ID="imgCaptcha" runat="server" />
                                                    <asp:ImageButton ID="ImgbtnRefresh" Height="40px" Width="50px" runat="server" ValidationGroup="captcha" ImageUrl="../images/refresh.png" OnClick="ImgbtnRefresh_Click" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <div class="Clear"></div>
                                    </span>
                                         </li>
                                        <li>
                                            <label class="verification-code">&nbsp;</label>
                                        <asp:TextBox ID="txtcapcode" runat="server" placeholder="Verification Code" TabIndex="8" MaxLength="4"
                                            Width="150px" Style="margin-top: 10px;"></asp:TextBox>
                                        <asp:Label ID="lbl_msg" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtcapcode"
                                            Display="Dynamic" ForeColor="Red" Font-Bold="true" ErrorMessage="Enter Verification Code" ValidationGroup="FeedbackDetails" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                    </li>
                                    <li>
                                        <label class="verification-code">&nbsp;</label>
                                      <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" class="button" ValidationGroup="FeedbackDetails" style="margin-top:20px;"/>
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" class="button" Visible="false"/>
                                    </li>

                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>


  
</asp:Content>

