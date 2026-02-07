<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/control/Admin.master" CodeFile="GuestBookDetail.aspx.cs" Inherits="control_GuestBookDetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<style type="text/css">
.formholder ul li label{ margin-bottom:5px;}
.width100{ width:100%;}
.formholder table th, .formholder table td{ padding: 4px; line-height: 1.4; vertical-align: top;}
</style>
    <div class="aboutSection">
        <div class="container_16">
            <div class="grid_16 theadjwidth">
                <h1>Guest Book</h1>
                <div class="formholder">
                    <asp:ScriptManager ID="sc1" runat="server"></asp:ScriptManager>
        
                    <div class="onerow">
                        <div class="valid_box" runat="server" id="success" visible="false">
                            <asp:Label ID="lbl_success" runat="server"></asp:Label>
                        </div>
                        <div class="error_box" runat="server" id="error" visible="false">
                            <asp:Label ID="lbl_error" runat="server"></asp:Label>
                        </div>
                        <ul>
                            <li>
                                <label>
                                    Name :</label>
                                <asp:Label ID="lblName" runat="server" ></asp:Label>
        
                            </li>
                            <li>
                                <label>
                                    Designation :</label>
                                <asp:Label ID="lblDesignation" runat="server" ></asp:Label>
        
                            </li>
                            <li>
                                <label>
                                    Organization :</label>
                                <asp:Label ID="lblOrganization" runat="server" ></asp:Label>
        
                            </li>
                            <li>
                                <label>
                                    Address :</label>
                                <asp:Label ID="lblAddress" runat="server"></asp:Label>
        
                            </li>
                            <li>
                                <label>
                                    City :</label>
                                <asp:Label ID="lblCity" runat="server" ></asp:Label>
        
                            </li>
                            <li>
                                <label>
                                    E-Mail Address :</label>
                                <asp:Label ID="lblEmailID" runat="server"></asp:Label>
        
                            </li>
                            <li>
                                <label>
                                    Comments :</label>
                                <asp:Label ID="lblComments" runat="server" ></asp:Label>
        
                            </li>
        
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="left" valign="top">
                                        <div align="justify" class="div_content style1">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table width="100%" height="100%" border="0" cellpadding="4" cellspacing="4">
                                                        <caption>
                                                            <!--<br />
                                                            <br />
                                                            <div>
                                                                <center>
                                                                 Please Select your rating on the scale of 1 to 5, 1 for lowest &amp; 5 for highest
                                                                                                    satisfaction</center>
                                                            </div>-->
                                                            <tr>
                                                              <td width="10%"><strong>Sr.No.</strong></td>
                                                              <td width="40%"><strong>Parameter</strong></td>
                                                              <td width="50%"><table width="100%" cellpadding="0" cellspacing="0" border="0" style="margin-bottom:0;" class="bordernone">
                                                                  <tr>
                                                                    <td><strong>5</strong></td>
                                                                    <td><strong>4</strong></td>
                                                                    <td><strong>3</strong></td>
                                                                    <td><strong>2</strong></td>
                                                                    <td><strong>1</strong></td>
                                                                  </tr>
                                                                </table></td>
                                                            </tr>
                                                            <tr>
                                                                <td>01
                                                                </td>
                                                                <td>एमडीएल वेबसाइट / MDL website
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="rbtnWebsite" runat="server" Enabled="false" RepeatDirection="Horizontal" CssClass="width100"
                                                                        AutoPostBack="true">
                                                                        <asp:ListItem Text="" Value="5"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="4"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="3"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="1"></asp:ListItem>
                                                                    </asp:RadioButtonList>
        
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>02
                                                                </td>
                                                                <td>एमडीएल ऑनलाइन भरती  / MDL Online Recruitment
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="rbtnOnlineRecruit" Enabled="false" runat="server" RepeatDirection="Horizontal" CssClass="width100"
                                                                        AutoPostBack="true">
                                                                        <asp:ListItem Text="" Value="5"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="4"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="3"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="1"></asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>03
                                                                </td>
                                                                <td>एमडीएल ऑनलाइन विक्रेता पंजीकरण / MDL Online Vendor Registration
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="rbtnVenderReg" Enabled="false" runat="server" RepeatDirection="Horizontal" CssClass="width100"
                                                                        AutoPostBack="true">
        
                                                                        <asp:ListItem Text="" Value="5"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="4"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="3"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="1"></asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>04
                                                                </td>
                                                                <td>एमडीएल ई – प्रोक्यूरमेंट / MDL E-Procurement
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="rbtnEProcurement" Enabled="false" runat="server" RepeatDirection="Horizontal" CssClass="width100"
                                                                        AutoPostBack="true">
        
                                                                        <asp:ListItem Text="" Value="5"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="4"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="3"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="1"></asp:ListItem>
        
                                                                    </asp:RadioButtonList>
        
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>05
                                                                </td>
                                                                <td>एमडीएल ऑनलाइन बिल्स स्थिति / MDL Online  Bill Status
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="rbtnOnlineBillStatus" Enabled="false" runat="server" RepeatDirection="Horizontal" CssClass="width100"
                                                                        AutoPostBack="true">
        
                                                                        <asp:ListItem Text="" Value="5"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="4"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="3"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="1"></asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>06
                                                                </td>
                                                                <td>एमडीएल वेंडर बैलन्स कन्फ़र्मेशन / MDL Vendor Balance Confirmation
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="rbtnVenderBalanceConfirmation" Enabled="false" runat="server" RepeatDirection="Horizontal" CssClass="width100"
                                                                        AutoPostBack="true">
                                                                        <asp:ListItem Text="" Value="5"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="4"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="3"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="2"></asp:ListItem>
                                                                        <asp:ListItem Text="" Value="1"></asp:ListItem>
        
                                                                    </asp:RadioButtonList>
                                                                </td>
                                                            </tr>
                                                        </caption>
                                                    </table>
                                                    <table width="100%" height="100%" border="0" cellpadding="4" cellspacing="4">
                                                        <caption>
                                                            <br />
                                                            <br />
                                                            <tr id="tr_SuggestionsImprovement" runat="server" visible="false">
                                                                <td width="30%">
                                                                    <strong>Suggestions for Improvement</strong>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txt_SuggestionsForImprovement" runat="server" Height="60px" TextMode="MultiLine"
                                                                        Width="470px"></asp:TextBox>
                                                                    <br />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="30%">
                                                                    <strong>Where you were Highly Satisfied :</strong>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblHighlySatisfied" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="30%">
                                                                    <strong>Where you were Dissatisfied :</strong>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblDissatisfied" runat="server" ></asp:Label>
                                                                </td>
                                                            </tr>
        
                                                        </caption>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </ul>
                    </div>
                
                </div>
            </div>
		</div>
     </div>

</asp:Content>
