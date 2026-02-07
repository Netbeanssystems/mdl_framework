<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="reject_remark.aspx.cs" Inherits="control_reject_remark" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Job Response :: Job Portal :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>

    <script type="text/javascript">
    function RefreshParent() {    

//        window.opener.location.href = window.opener.location.href        

        self.close()

    }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table width="55%" border="0" cellpadding="0" cellspacing="0" class="jobtitle" style="margin-left: 40px;">
            <tr>
                <td colspan="3">
                <asp:Panel ID = "Panel1" runat="server" Visible="false">
                Following is the data of same candidate applied for more then on post:
                <fieldset id="Fieldset2" runat="server">
                            <legend>List</legend>
                <asp:GridView ID="gd_search_list"  runat="server" Width="100%" border="0" CssClass="table-list"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_search_list_RowCommand" AllowSorting="True">
                                <Columns>
                                    <asp:TemplateField HeaderText="id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Candidate Full Name" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbl_search_name" runat="server" Text='<%#Eval("Candidate_full_name") %>'
                                            CommandArgument='<%#Eval("Id") %>' CommandName="View"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Registration Number" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_reg_no" runat="server" Text='<%#Eval("Job_apply_id") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Job Title" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_job_title" runat="server" Text='<%#Eval("Job_Title") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Category" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                            <asp:Label ID="lbl_can_category" runat="server" Text='<%#Eval("Candidate_category") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Gender" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("Candidate_gender") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Email-Id" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Email_id" runat="server" Text='<%#Eval("Com_email") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Email-Validation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Validate" runat="server" Text='<%#Eval("Validate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="dob" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldob" runat="server" Text='<%# Eval("Candidatedob")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                    
                                </Columns>
                            </asp:GridView>
                            </fieldset>
                            </asp:Panel>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:Label ID="lbl_message" runat="server"></asp:Label>
                </td>
            </tr>  <tr style="height: 10px;">
                <td colspan="3">
                </td>
            </tr>
            <tr style="height: 20px;" runat="server" id="reject1">
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Rejection Remark  :"></asp:Label>
                </td>
                <td style="margin-left: 40px">
                    <asp:DropDownList ID="ddl_reject_remark" runat="server">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator_remark" runat="server" ControlToValidate="ddl_reject_remark"
                     ErrorMessage="Select Remark" InitialValue="0" Display="Dynamic" ValidationGroup="reject">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr style="height: 20px;">
                <td>
                    <asp:Label ID="lbl_rejection_remark" runat="server"></asp:Label>
                </td>
            </tr>
            <tr runat="server" id="accept">
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Accept Remark  :"></asp:Label>
                </td>
                <td style="margin-left: 40px">
                    <asp:TextBox ID="txt_acccept" runat="server" TextMode="MultiLine" class="width300"
                        onKeyUp="TextBoxMaxLength1(this, '', 950)" cols="30" Rows="3" MaxLength="950"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enetr rejection remark."
                        ControlToValidate="ddl_reject_remark">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr runat="server" id="reject">
                <td>
                    <asp:Label ID="Label3" runat="server" Text="Reject Remark  :"></asp:Label>
                </td>
                <td style="margin-left: 40px">
                    <asp:TextBox ID="txt_reject" runat="server" TextMode="MultiLine" class="width300"
                        onKeyUp="TextBoxMaxLength1(this, '', 950)" cols="30" Rows="3" MaxLength="950"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enetr rejection remark."
                        ControlToValidate="txt_reject">*</asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td align="center" valign="middle"><asp:Button ID="btn_submit" runat="server" Text="Reject" CssClass="button" Width="83px"
                        OnClick="btn_submit_Click" ValidationGroup="reject"></asp:Button></td>
                <td align="left" valign="middle">&nbsp;&nbsp;&nbsp;<asp:Button ID="btn_cancel" 
                        runat="server" Text="Close" CssClass="button" Width="83px"
                        onclientclick="RefreshParent()" CausesValidation="false" ></asp:Button></td>
            </tr>
        </table>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
            ShowSummary="False" />
    </div>
    </form>
</body>
</html>
