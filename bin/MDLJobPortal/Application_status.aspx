<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/User.master" ValidateRequest="true" CodeFile="Application_status.aspx.cs" Inherits="Application_status" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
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

    <script src="js/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function (e) {

            $("#btn_Submit").click(function (e) {

                var i = 0;
                $("#form1 input[type=text]").each(function () {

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

    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server"></cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="notes">
                        <strong>You may use <a href="http://www.winzip.com/downwz.htm"
                            target="_blank">WinZip</a> to open a zip file.</strong>
                    </div>
                    <div class="title-grid">
                        Job Application Status
                    </div>
                    <div class="content-grid">
                        <fieldset>
                            <legend>Check Status</legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="20%" align="right" valign="middle">Application No. <span class="star">*</span>
                                    </td>
                                    <td width="45%" align="left" valign="top">
                                        <asp:TextBox ID="txt_app_id" runat="server" class="width300"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="a" runat="server"
                                            ControlToValidate="txt_app_id" ErrorMessage="Please Enter Job Application registered No.">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="20%" align="right" valign="middle">Registered Email-Id <span class="star">*</span>
                                    </td>
                                    <td width="45%" align="left" valign="top">
                                        <asp:TextBox ID="txt_email" runat="server" class="width300"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="a" runat="server"
                                            ControlToValidate="txt_email" ErrorMessage="Please Enter Registered Email-Id">*</asp:RequiredFieldValidator>
                                    </td>

                                </tr>
                                <tr>
                                    <td></td>
                                    <td width="35%" align="left" valign="top">
                                        <asp:Button ID="btn_chk_status" class="button" runat="server" ValidationGroup="a" Text="Search"
                                            OnClick="btn_chk_status_Click" />
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                    </td>

                                </tr>
                            </table>
                        </fieldset>
                        <div align="center">
                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            <br />
                            <br />
                        </div>
                        <asp:Panel ID="Panel1" runat="server" Visible="false">
                            <fieldset id="datetails" runat="server">
                                <legend>Status</legend>
                                <table width="100%">
                                    <tr>
                                        <td width="50%" align="left">
                                            <strong>
                                                <asp:LinkButton ID="lbtn_written_test" runat="server"
                                                    class="jobdiscription" Visible="false" OnClick="lbtn_written_test_Click">Call letter for Written Test</asp:LinkButton>
                                            </strong>
                                        </td>
                                        <td width="50%" align="right">
                                            <strong>
                                                <asp:LinkButton ID="lbtn_personal_interview" runat="server"
                                                    class="jobdiscription" Visible="false" OnClick="lbtn_personal_interview_Click">Call letter for Personal Interview</asp:LinkButton>
                                            </strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lbl_message" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="right" width="30%">
                                            <strong>
                                                <asp:Button ID="lnk_validation_agn" class="button-sub"
                                                    Text="Click here to send validation link again.!!" Visible="false"
                                                    runat="server" OnClick="lnk_validation_agn_Click" /></strong><br />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="grdvw_appl_status" runat="server" Width="100%" border="0" CssClass="table-list"
                                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd"
                                    OnRowCommand="grdvw_appl_status_RowCommand" OnRowDataBound="gd_search_list_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid" runat="server" Text='<%# Eval("Id")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Candidate Full Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_search_name" runat="server" Text='<%#Eval("Candidate_full_name") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Registration Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_reg_no" runat="server" Text='<%#Eval("Job_apply_id") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Job Title" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_job_title" runat="server" Text='<%#Eval("Job_Title") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Email-Id" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Email_id" runat="server" Text='<%#Eval("Com_email") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Apply_sts") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Validation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Validate" runat="server" Text='<%#Eval("Validate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtn_Edit" runat="server" CommandArgument='<%# Eval("Job_id")%>'
                                                    CommandName="Modify"> Edit</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </fieldset>
                        </asp:Panel>
                        <asp:ValidationSummary ID="ValidationSummary1" ValidationGroup="a" runat="server"
                            ShowMessageBox="True" ShowSummary="False" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

