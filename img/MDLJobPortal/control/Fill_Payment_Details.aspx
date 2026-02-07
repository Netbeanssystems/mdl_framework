<%@ Page Title="Fill Payment Details :: Job Portal :: Mazagon Dock Shipbuilders Limited" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="Fill_Payment_Details.aspx.cs" Inherits="MDLJobPortal_control_Fill_Payment_Details" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server" EnableHistory="true"
            EnablePartialRendering="true" EnablePageMethods="true">
        </cc1:ToolkitScriptManager>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">Fill Payment Details</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div id="ShowMsg" runat="server" style="color: red; font-size: large; font-weight: bold;">
                    <asp:Label ID="lblMsg" runat="server"></asp:Label>
                </div>
                <div class="formholder keepmeleft" id="RegForm" runat="server">
                    <br />
                    <label>Note : Enter job registration number to Check candidate is eligible for payment.</label>
                    <br />
                    <br />
                    <table>
                        <tr>
                            <td>
                                <label>Job Registration Number <span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_Job_reg_No" runat="server" placeholder="Job Registration Number"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Job Registration Number" ControlToValidate="txt_Job_reg_No" Display="Dynamic" ValidationGroup="search"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator runat="server" id="rexNumber" controltovalidate="txt_Job_reg_No" validationexpression="^(?!.*<[^>]+>).*" errormessage="Please Enter Valid Job Registration Number!" Display="Dynamic" ValidationGroup="search"/>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Button ID="btn_search" runat="server" OnClick="btn_search_Click" Text="Search" ValidationGroup="search" CssClass="button1" />
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
                <div class="formholder keepmeleft" id="DivFillpayment" runat="server" visible="false">
                    <table>
                        <tr>
                            <td>
                                <label>Candidate Name </label>
                            </td>
                            <td>
                                <asp:Label ID="lblName" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Applied Job Name </label>
                            </td>
                            <td>
                                <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Job Registration Number </label>
                            </td>
                            <td>
                                <asp:Label ID="lblJobRegiNumber" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Transaction Number <span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_payment_reference" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txt_payment_reference" ErrorMessage="Enter Transaction Number" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Fees Ammount <span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_Transaction_Amount" runat="server" MaxLength="4"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_Transaction_Amount" ErrorMessage="Enter Fees Ammount" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                                 <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers, Custom" ValidChars=":" Enabled="true" TargetControlID="txt_Transaction_Amount">
                                                    </cc1:FilteredTextBoxExtender>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Payment Date<span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_DateOfRemitance" runat="server" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txt_DateOfRemitance" ErrorMessage="Enter Payment Date" ValidationGroup="Submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                  <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_DateOfRemitance" ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="Submit" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Payment Type <span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_payment_type" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_payment_type" ErrorMessage="Enter Payment Type" ValidationGroup="Submit"></asp:RequiredFieldValidator>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Payment Details <span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_payment_detail" runat="server"  Width="400px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_payment_detail" ErrorMessage="Enter Payment Details " ValidationGroup="Submit"></asp:RequiredFieldValidator>

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Bank Name<span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_card_bank_name" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_card_bank_name" ErrorMessage="Enter Bank Name" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Card Type<span class="star">*</span>: </label>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_card_type" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_card_type" ErrorMessage="Enter card type" ValidationGroup="Submit"></asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr>
                            <td></td>
                            <td>
                                <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Search" ValidationGroup="Submit" CssClass="button1" />
                            </td>
                        </tr>
                    </table>

                </div>
            </div>
        </div>
    </div>
    <style>
        td {
            padding: 0px 56px 12px;
        }
        .formholder {
            width: 76%;
        }
    </style>

    <asp:HiddenField ID="hf_Job_reg_No" runat="server" />
    <asp:HiddenField ID="hf_Id" runat="server" />
    <asp:HiddenField ID="hf_reg_id" runat="server" />

    <script>
        $(function () {
            $("#<%=txt_DateOfRemitance.ClientID %>").datepicker({
                        changeMonth: true,
                        changeYear: true,
                        yearRange: '2000:<%= DateTime.Now.Year%>',
                    });
        });

        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
</asp:Content>

