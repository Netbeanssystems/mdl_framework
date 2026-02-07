<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" CodeFile="pemeList.aspx.cs" Inherits="MDLJobPortal2016_control_pemeList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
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
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="title-grid">
        पिईएमई दस्तावेज़ का सत्यापन करे / Verify PEME Document
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">पिईएमई दस्तावेज़ का सत्यापन करे / Verify PEME Document</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>श्रेणी / Category: </strong>
                    </td>
                    <td width="70%">
                        <asp:DropDownList ID="ddlCategory" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                            <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                            ErrorMessage="Please Select Category" SetFocusOnError="true" Display="Dynamic"
                            InitialValue="0" ForeColor="Red" ValidationGroup="Manual"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>जॉब सूची / Job List : </strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlJobList" runat="server" ControlToValidate="ddlJobList"
                            ErrorMessage="Please Select Job Title" SetFocusOnError="true" Display="Dynamic"
                            InitialValue="0" ForeColor="Red" ValidationGroup="Manual"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnManual" runat="server" class="button" Text="खोज / Search" OnClick="btnManual_Click"
                            ValidationGroup="Manual" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>

                <tr id="trcategary" runat="server" visible="false">
                    <td>
                        <asp:Button ID="btnPEMEDocVerify" runat="server" class="button" Text="सत्यापित करें / Verify"
                            OnClick="btnPEMEDocVerify_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btn_Re_Invite" runat="server" class="button" Text="पुनः आमंत्रण / Re-Invite" OnClick="btn_Re_Invite_Click" Visible="false" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        Search By Categary
                        <asp:DropDownList ID="ddlUserCategary" runat="server" OnSelectedIndexChanged="ddlUserCategary_SelectedIndexChanged"
                            AutoPostBack="True">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            <asp:ListItem Value="General" Text="General"></asp:ListItem>
                            <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                            <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                            <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                            <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td></td>
                    <td>
                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>Download to XLS</strong></asp:LinkButton></span>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:GridView ID="gvShortlisted_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gvShortlisted_list_RowDataBound">
                            <EmptyDataRowStyle Font-Bold="true" ForeColor="Red" />
                            <EmptyDataTemplate>
                                <div id="divgridError" runat="server" visible="true">
                                    <p id="error" class="info">
                                        <span class="info_inner">
                                            <asp:Label ID="lbl_divError" runat="server" Text="No Record Found....."></asp:Label>
                                        </span>
                                    </p>
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" />
                                        <asp:Label ID="lblApplicantID" Text='<%# Eval("Applicant_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या / श्रेणी / लिंग | Name / Registration No. / Category / Gender">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>'></asp:Label>
                                        </a>/<br />
                                        <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>/
                                         <asp:Label ID="lblCategory" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                        / 
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="22%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="पिईएमई परीक्षा के लिए चयनित / Shortlisted for PEME Exam">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_ShortlistedForFinal" runat="server" Text='<%#Eval("sh_final") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="पिईएमई प्रपत्र / PEME FORM">
                                    <ItemTemplate>
                                        <%-- <asp:Label ID="lblPEME_File" runat="server" Text='<%#Eval("PEME_File") %>' Visible="false"></asp:Label>--%>
                                        <a id="hrefPEME_File" runat="server" target="_blank" visible="false">View PEME Form</a>
                                        <asp:Label ID="lblPEME_upload_u_date" runat="server" Text='<%#Eval("PEME_upload_u_date") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblPEME_upload_u_sts" runat="server" Text='<%#Eval("PEME_upload_u_sts") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="24%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पिईएमई परीक्षा तारीख / PEME Exam Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPEME_Date" runat="server" Text='<%#Eval("PEME_Date") %>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पुलिस सत्यापन / सत्यापन फार्म <br/> Police Verification / Attestation form" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPolice_VerificationFile" runat="server" Text='<%#Eval("Police_VerificationFile") %>' Visible="false"></asp:Label>
                                        <a id="hrefPolice_VerificationFile" runat="server" target="_blank" visible="false" class="aButton">View</a>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="16%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पिईएमई परीक्षा पुनः आमंत्रण तारीख 1 / PEME Exam ReInvite Date 1" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPEME_Date_2" runat="server" Text='<%#Eval("PEME_Date_2") %>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पिईएमई परीक्षा पुनः आमंत्रण तारीख 2 / PEME Exam ReInvite Date 2" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPEME_Date_3" runat="server" Text='<%#Eval("PEME_Date_3") %>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="सत्यापित स्थिति / Verify Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPEME_Doc_Verify_Sts" runat="server" Text='<%#Eval("PEME_Doc_Verify_Sts") %>' Visible="true"></asp:Label>
                                        <asp:Label ID="lblPEME_Doc_Verify_date" runat="server" Text='<%#Eval("PEME_Doc_Verify_date") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblUserAttestation_UploadDate" runat="server" Text='<%#Eval("UserAttestation_UploadDate") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblUserAttestation_Verify_Status" runat="server" Text='<%#Eval("UserAttestation_Verify_Status") %>' Visible="false"></asp:Label>
                                        
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="26%" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
