<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLApprentice/User.master" CodeFile="ProcessingFees.aspx.cs" Inherits="MDLJobPortal2016_ProcessingFees" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function pageLoad() {
            var DateOfRemitance = $('#<%= txtDateOfRemitance.ClientID %>');
            $(DateOfRemitance).datepicker({
                changeMonth: true,
                changeYear: true, 
                yearRange: '2017:<%= DateTime.Now.Year + 1 %>',
            });
        }
    </script>
    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
    </script>
    <style>
        #footer {
            margin-top: 340px;
        }
    </style>
    <div id="main-content-inner">
        <asp:ScriptManager ID="ScriptManager2" runat="server">
        </asp:ScriptManager>
        <div class="title-grid">Processing Fee Payment Details</div>
        <br />
        <asp:Label ID="lbl_ErrorMsg" runat="server" Visible="false" ForeColor="Red"></asp:Label>
        <div runat="server" id="divProcessingFees">
            <div class="content-grid accordian-wrapper master-pages" style="padding: 0;">
                <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;" id="divBankDetails" runat="server">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td width="100%" align="left" valign="top">
                                <strong>Note: Refer the Advertisement. As per the Advertisement, Candidates who are
                                                                not applicable to Pay Application Fee can write NA in the below Bank Detail fields.</strong>
                            </td>
                        </tr>
                    </table>
                    <fieldset>
                        <legend>Pending processing fees for Jobs <span class="star">*</span></legend>
                        <br />
                        <div class="formholder keepmeleft">
                            <ul>
                                <li>
                                    <label>Job Name<span class="star">*</span></label>
                                    <asp:DropDownList ID="ddlJobList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlJobList_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlJobList" ValidationGroup="upload"
                                        ErrorMessage="Select Job" Display="Dynamic" InitialValue="0" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </li>
                            </ul>
                        </div>
                    </fieldset>
                    <fieldset>
                        <legend>Bank <span class="star">*</span></legend>
                        <div class="formholder keepmeleft">
                            <ul>
                                <li>
                                    <label>Date of Remitance<span class="star">*</span></label>
                                    <asp:TextBox ID="txtDateOfRemitance" runat="server" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                    <br />
                                    <asp:RequiredFieldValidator ID="rfvtxtSSCYOP" runat="server" ValidationGroup="upload" ErrorMessage="Please enter Date Of Remitance" ControlToValidate="txtDateOfRemitance">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator11" runat="server" ValidationGroup="upload"
                                        ControlToValidate="txtDateOfRemitance" ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                </li>
                                <li>
                                    <label>Bank Code<span class="star">*</span></label>
                                    <asp:TextBox ID="txtBankCode" runat="server"></asp:TextBox>
                                    <br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="upload" ErrorMessage="Please enter Bank Code" ControlToValidate="txtBankCode">*</asp:RequiredFieldValidator></li>
                                <li>
                                    <label>Bank Branch<span class="star">*</span></label>
                                    <asp:TextBox ID="txtBankBranch" runat="server"></asp:TextBox>
                                    <br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter Bank Branch" ValidationGroup="upload" ControlToValidate="txtBankBranch">*</asp:RequiredFieldValidator></li>

                                <li>
                                    <label>Journal Number<span class="star">*</span></label>
                                    <asp:TextBox ID="txtDDNo" runat="server" MaxLength="50" class="width130"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtDDNo" runat="server" ValidationGroup="upload" ErrorMessage="Journal number" ControlToValidate="txtDDNo">*</asp:RequiredFieldValidator>
                                </li>

                                <li>
                                    <label>Transaction Amount<span class="star">*</span></label>
                                    <div class="spanvalid" style="float: left;padding:0 10px">
                                        <asp:Label ID="lbl_amount" runat="server"></asp:Label></div>&nbsp;&nbsp;
                                    <div style="float: left">
                                        <img src="images/indian-rupees-symbol.jpg" width="23" height="16" alt="" /></div>
                                    <br />
                                </li>
                                <li>
                                    <label>Upload Chalan<span class="star">*</span></label>
                                    <asp:Label ID="lblchalanname" runat="server" Visible="false"></asp:Label>
                                    <a id="hrefFile" data-fancybox-type="iframe" runat="server" target="_blank" class="fancybox" rel="group" visible="false">Click here To see Document</a>
                                    <asp:FileUpload ID="fu_chalan" runat="server" class="file" />
                                    <asp:RequiredFieldValidator ID="rfv_fu_chalan" runat="server" ControlToValidate="fu_chalan" ErrorMessage='Please Upload Chalan.'
                                        Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="rev_fu_chalan" runat="server" ValidationExpression="^.*\.(jpg|pdf|PDF|jpeg|JPG|JPEG|PNG|png|GIF|gif)$"
                                        ControlToValidate="fu_chalan" ForeColor="Red" ErrorMessage="Please select only jpg, jpeg, png, bmp and gif pdf file." ValidationGroup="upload"
                                        Display="Dynamic" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                                    <span class="extrainfo">(Maximum upload size is 700KB. .jpg, .jpeg,
                                                        .bmp, .png, .gif .pdf files allowed.)</span> 
                                </li>
                                <li>
                                    <label></label>
                                    <asp:ValidationSummary ID="ValidationSummary3" ValidationGroup="upload" runat="server" ShowMessageBox="True" ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                                    <asp:Button ID="btn_Fees" runat="server" Text="Submit" ValidationGroup="upload" Width="100px" CssClass="button" OnClick="btn_Fees_Click" />
                                </li>
                            </ul>
                        </div>
                    </fieldset>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

