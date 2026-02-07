<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="Grievance.aspx.cs" Inherits="OnlinePortal_Grievance" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<style type="text/css">
    input#ctl00_ContentPlaceHolder1_Button3 {
            -webkit-appearance: button;
            cursor: pointer;
            top: 0;
            font-size: 0;
            right: 0;
            height: 30px;
            width:30px;
            z-index: 10;
            position: absolute;
            background: url(images/close.svg);
            }
    li span.error-msg{padding: 0px 0px 0px 3%;font-weight:bold;}
</style>
    <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
    <div id="div_All" runat="server" visible="true">

        <div class="content-grid accordian-wrapper master-pages">
            <h2 data-id="basic-info" class="accordian-heading">Add Grievance</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div id="div_Grievance" runat="server">                   
                    <div id="ShowMsg" runat="server" >
                        <asp:Label ID="lbl_success" runat="server" style="color: green;font-size: 20px;font-weight: bold;margin-bottom:10px; border:thin;"></asp:Label>
                        <br />
                        <p><span class="star">*</span> Denotes Mandatory Fields</p>
                        <asp:Label ID="lbl_message" runat="server" Style="padding: 5px 15px;font-weight: bold; border-radius: 5px; margin-bottom: 10px; display: inline-block;" ForeColor="Red"
                            Text="Note* - Mobile Number and Email ID will be used for the reply.  Kindly check and confirm."></asp:Label>
                    </div>
                    
                    <div class="formholder keepmeleft" id="RegForm" runat="server">
                        <ul>
                            <li>
                                <label for="ContentPlaceHolder1_ddl_subject">विषय / Subject <span class="star">*</span></label>
                                <asp:DropDownList ID="ddl_subject" runat="server" aria-describedby="ContentPlaceHolder1_rfv_ddl_subject">
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ID="rfv_ddl_subject" CssClass="error-msg" ControlToValidate="ddl_subject" InitialValue="0" runat="server" ErrorMessage="Please select Subject" Display="Dynamic" ValidationGroup="submit"></asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label for="ContentPlaceHolder1_txt_mobileNo">मोबाइल नंबर / Mobile No. <span class="star"></span></label>
                                <asp:TextBox ID="txt_mobileNo" onkeypress="validateKeypressAllNumber();" MaxLength="10" runat="server"></asp:TextBox><br />
                            </li>
                            <li>
                                <label for="ContentPlaceHolder1_txt_emailId">ईमेल आईडी / Email ID <span class="star"></span></label>
                                <asp:TextBox ID="txt_emailId" MaxLength="64" runat="server" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator6"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" CssClass="error-msg" runat="server" ControlToValidate="txt_emailId" ErrorMessage="Please Enter Valid Email Id"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" ValidationGroup="submit"></asp:RegularExpressionValidator>
                            </li>
                            <li>
                                <label for="ContentPlaceHolder1_txt_Details">विवरण / Details <span class="star">*</span></label>
                                <asp:TextBox ID="txt_Details" onkeypress="validateKeypressCustom();" runat="server" class="width460" cols="45" aria-describedby="ContentPlaceHolder1_valInput  ContentPlaceHolder1_RequiredFieldValidator1"
                                    Rows="5" TextMode="MultiLine" MaxLength="3000"></asp:TextBox>
                                <asp:RegularExpressionValidator runat="server" CssClass="error-msg" ID="valInput" ControlToValidate="txt_Details" ValidationExpression="^[\s\S]{0,3000}$"
                                    ErrorMessage="Please enter maximum of 3000 characters" Display="Dynamic" ValidationGroup="submit">
                                </asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="error-msg" runat="server" ControlToValidate="txt_Details"
                                    ErrorMessage="Add details about Grievance" ValidationGroup="submit"></asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label for="ContentPlaceHolder1_FileUpload1">Attachment <span class="star"></span></label>
                                <asp:FileUpload ID="FileUpload1" runat="server" aria-describedby="ins1 ContentPlaceHolder1_RegularExpressionValidator2" />
                                <span id="ins1" style="color: #cc1919; margin-left: 28%;">Only pdf, jpg,png files are allowed.</span>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" CssClass="error-msg" runat="server" ErrorMessage="Invalid file format." 
                                    ValidationGroup="submit" ValidationExpression="^[^.]+([.]PDF|[.]pdf|[.]png|[.]jpg|[.]gif|[.]jpeg|[.]PNG|[.]JPG|[.]GIF|[.]JPEG)$" ControlToValidate="FileUpload1"></asp:RegularExpressionValidator>
                                <asp:Label ID="lbl_msg" runat="server" Text="" Visible="false"></asp:Label><br>
                            </li>
                            <li>
                                 <label for="ContentPlaceHolder1_btn_submit" class="sr-only">  submit button  </label>
                                <asp:Button ID="btn_submit" runat="server" Text="SUBMIT" CssClass="button1" OnClick="btn_submit_Click" Width="35%" ValidationGroup="submit"/>
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

