<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="payment_status.aspx.cs" Inherits="MDLJobPortal2016_control_payment_status" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
        }
    </script>
    <style type="text/css">
        .ajax__calendar {
            z-index: 9999000 !important;
        }
    </style>
    <style type="text/css">
        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 600px;
            height: auto;
            overflow: auto;
        }
    </style>

    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                <asp:Label ID="lbl_title" runat="server">भुगतान की स्थिति / Payment Status</asp:Label>
            </div>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:HiddenField ID="hf_chk1" runat="server" />
                <asp:HiddenField ID="hf_chk" runat="server" />
                <asp:HiddenField ID="hf_id" runat="server" />
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <h2 data-id="basic-info" class="accordian-heading">फ़िल्टर / Filter</h2>
                <div class="accordian-content" id="filter_details" runat="server">
                    <table width="100%">
                        <tr>
                            <td valign="top">

                                <asp:DropDownList ID="ddlsearchbyAcceptanceStatus" runat="server" Width="97%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Candidate First Name</asp:ListItem>
                                    <asp:ListItem Value="2">Candidate Last Name</asp:ListItem>
                                    <%--   <asp:ListItem Value="3">Username</asp:ListItem>--%>
                                    <asp:ListItem Value="4">Email Id</asp:ListItem>
                                    <asp:ListItem Value="5">Job Registration No</asp:ListItem>
                                </asp:DropDownList>
                            </td>

                            <td valign="top">
                                <asp:TextBox ID="txtSearch" runat="server" Width="92%"></asp:TextBox>
                                <br />
                            </td>

                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>श्रेणी के अनुसार फिल्टर / Filter By Category:</strong><br />
                                <br />
                                <asp:DropDownList ID="ddlcategory" runat="server" Width="97%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                    <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                                    <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                    <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                    <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:Button ID="btn_submit" runat="server" class="button" Text="खोज / Search" ValidationGroup="search"
                                    OnClick="btn_submit_Click" />
                            </td>
                        </tr>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ValidationGroup="search" ShowSummary="false" HeaderText="Please fill data in correct format" />
                    </table>
                </div>
                <asp:Panel ID="Panel1" runat="server">
                    <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                    <div class="accordian-content" id="datetails" runat="server">
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="right" colspan="2">
                                    <strong>
                                        <asp:LinkButton ID="lbtnback" runat="server" class="jobdiscription" OnClick="lbtnback_Click">वापस / Back To Job List</asp:LinkButton>
                                    </strong>
                                </td>
                            </tr>
                            <tr>
                                <td width="24%" valign="top">&nbsp; &nbsp;
                                     
                                </td>
                            </tr>
                        </table>
                        <div class="clear">
                        </div>
                        <asp:GridView ID="gd_job_response_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_job_response_list_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderStyle-HorizontalAlign="Center" Visible="false" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" Visible="false" />
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_IsCompleted" runat="server" Text='<%#Eval("IsCompleted") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="id" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="क्र.सं. / Sr.No" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उम्मेदवार का पूरा नाम / Candidate Full Name" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                            CommandName="View" CommandArgument='<%# Eval("reg_Id")%>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Registration Number" HeaderStyle-HorizontalAlign="Center" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Unique_Reg_Id" runat="server" Text='<%#Eval("Unique_Reg_Id") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="जॉब पंजीकरण संख्या / Job Registration Number" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ईमेल आईडी /Email Id" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmailId" Visible="true" runat="server" Text='<%#Eval("primary_email") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="दिव्यांग उम्मीदवार / Person With Disability" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPerson_With_Disability" Visible="false" runat="server" Text='<%#Eval("Person_With_Disability") %>'></asp:Label>
                                        <asp:Label ID="lblDisability_Type" runat="server" Text='<%#Eval("Disability_Type") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="लिंग / Gender" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="श्रेणी / Category" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="भुगतान राशि / Amount Paid" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTransaction_Amount" Visible="false" runat="server" Text='<%#Eval("Transaction_Amount") %>'></asp:Label>
                                        <asp:LinkButton ID="lbtnPaymentDetail" runat="server" CommandArgument='<%#Eval("ProcessingFees_Id") %>'
                                            OnClick="lbtnPaymentDetail_OnClick" Text="View Detail" Visible="true" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="भुगतान पावती / Payment Receipt" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>

                                        <asp:Label ID="lblChalanFileName" runat="server" Visible="false" Text='<%#Eval("ChalanFileName") %>'></asp:Label>
                                        <a id="hrefChalanFileName" runat="server" target="_blank" visible="false"></a>
                                        <asp:Label ID="lblpaymentReceiptmsg" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPayment_Mode" runat="server" Visible="false"  Text='<%#Eval("Payment_Mode") %>'></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="भुगतान स्थिति / Payement Status" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPayementStatus" runat="server" Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                    </div>
                    <div>
                        <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none;" />
                        <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel"
                            TargetControlID="Button1" PopupControlID="panalPaymentDetail" BackgroundCssClass="modalBackground">
                        </cc1:ModalPopupExtender>
                        <asp:Panel ID="panalPaymentDetail" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                            <strong>
                                <label>Payment Detail</label></strong><br />
                            <table width="98%" border="1" cellpadding="10" cellspacing="0" style="margin-right: auto">
                                <tr width="100%">
                                    <td width="50%">Full Name :</td>
                                    <td width="50%">
                                        <asp:Label ID="lblFullName" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Job Registration Number : </td>
                                    <td>
                                        <asp:Label ID="lblJobRegiNumber" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Job Title :</td>
                                    <td>
                                        <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Payment Mode:</td>
                                    <td>
                                        <asp:Label ID="lbl_payment_mode" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            <div id="divOffline" runat="server">
                                <table width="98%" border="1" cellpadding="10" cellspacing="0" style="margin-right: auto">
                                    <tr width="100%">
                                        <td width="50%">Bank Branch :</td>
                                        <td width="50%">
                                            <asp:Label ID="lblBankBranch" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Bank Code :</td>
                                        <td>
                                            <asp:Label ID="lblBankCode" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Journal Number :</td>
                                        <td>
                                            <asp:Label ID="lblJournal_number" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Date Remitance :</td>
                                        <td>
                                            <asp:Label ID="lblDateRemitance" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Transaction Amount :</td>
                                        <td>
                                            <asp:Label ID="lblTransaction_Amount" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div id="divOnline" runat="server" visible="false">
                                <table width="98%" border="1" cellpadding="10" cellspacing="0" style="margin-right: auto">
                                    <tr width="100%">
                                        <td width="50%">Transaction Number :</td>
                                        <td width="50%">
                                            <asp:Label ID="lbl_payment_referenceOnline" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Payment Detail:</td>
                                        <td>
                                            <asp:Label ID="lbl_payment_detailOnline" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Transaction Amount:</td>
                                        <td>
                                            <asp:Label ID="lbl_Transaction_AmountOnline" runat="server"></asp:Label>&nbsp;INR
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Transaction Date:</td>
                                        <td>
                                            <asp:Label ID="lbl_payment_dateOnline" runat="server" Text=""></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Payment Type:</td>
                                        <td>
                                            <asp:Label ID="lbl_payment_typeOnline" runat="server" Text=""></asp:Label>
                                        </td>
                                    </tr>

                                </table>

                            </div>

                            <br />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" />
                        </asp:Panel>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>

