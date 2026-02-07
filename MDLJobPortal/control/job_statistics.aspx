<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    ValidateRequest="true" CodeFile="job_statistics.aspx.cs" Inherits="control_job_statistics" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function pageLoad() { 
            $("#<%=txt_From_date.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                onSelect: function (selected) {
                    $("#<%=txt_To_date.ClientID %>").datepicker("option", "minDate", selected)
                }
            });
            $("#<%=txt_To_date.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                onSelect: function (selected) {
                    $("#<%=txt_From_date.ClientID %>").datepicker("option", "maxDate", selected)
                }
            }); 
        }
    </script>
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemainjs" runat="server">
        <ContentTemplate>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">
                      जॉब स्टटिस्टिक्स / Job Statistics</div>
                    <div align="center">
                        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid;
                            padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    </div>
                    <div class="content-grid accordian-wrapper master-pages">
                        <h2 data-id="basic-info" class="accordian-heading">
                           खोज / Search</h2>
                        <div class="accordian-content" id="Fieldset1" runat="server">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td valign="top" width="30%">
                                        <strong>
                                            <asp:Label ID="lbl_From_date" runat="server" Text="तिथि से / From Date :"></asp:Label></strong>
                                        &nbsp;
                                        <asp:TextBox ID="txt_From_date" runat="server"></asp:TextBox><span class="smltxt"> &nbsp;(DD/MM/YYYY)</span>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_From_date"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SHOW">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td valign="top" width="30%">
                                        <strong>
                                            <asp:Label ID="lbl_To_date" runat="server" Text="तिथि तक / To Date :"></asp:Label></strong>
                                        &nbsp;
                                        <asp:TextBox ID="txt_To_date" runat="server"></asp:TextBox><span class="smltxt"> &nbsp;(DD/MM/YYYY)</span>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_To_date"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SHOW">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td valign="top" width="30%">
                                        <strong>
                                            <asp:Label ID="lblCategory" runat="server" Text="श्रेणी / Category"></asp:Label></strong>
                                        &nbsp;
                                        <asp:DropDownList ID="ddlCategory" runat="server">
                                            <asp:ListItem Value="0" Text="All"></asp:ListItem>
                                            <asp:ListItem Value="Y" Text="EXECUTIVE"></asp:ListItem>
                                            <asp:ListItem Value="N" Text="NON-EXECUTIVE"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top" width="10%"> 
                                        <asp:Button ID="btn_Display_statistics" runat="server" Text="रिकॉर्ड दिखाएं / Show Record" class="button-sub"
                                            ValidationGroup="SHOW" OnClick="btn_Display_statistics_Click" Style="margin: 0;" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <asp:Panel ID="Panel1" runat="server">
                            <div style="text-align: center;">
                                <asp:Label ID="lbl_date" runat="server" Visible="false" Style="border: 1px solid;
                                    padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                            </div>
                            <h2 data-id="basic-info" class="accordian-heading">
                               सूची / List</h2>
                            <div class="accordian-content" id="Fieldset2" runat="server">
                                <asp:GridView ID="gd_job_statistics" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" AllowSorting="True" PageSize="20" 
                                    OnRowDataBound="gd_job_statistics_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblid" runat="server" Text='<%# Eval("Id")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField> 
                                        <asp:TemplateField HeaderText="क्र.सं. / Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSrNo" runat="server" Text='<%# Eval("Sr_No")%>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="जॉब शीर्षक / Job Title" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Job_title" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="श्रेणी / Category" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Job_Category" runat="server" Text='<%#Eval("IsExecutive") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="जॉब पोस्टिंग तिथि / Job Posting Date" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Job_post_date" runat="server" Text='<%#Eval("Job_post_date") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="आवेदन करने की अंतिम तिथि / Last Date to Apply" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Last_date_apply" runat="server" Text='<%#Eval("Last_date_apply") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="प्रतिक्रिया / Response" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtn_response" Text='<%#Eval("Response_Count")%>' runat="server"
                                                    CommandArgument='<%#Eval("Id") %>' CommandName='<%#Eval("Job_title") %>' OnClick="lbtn_response_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="योग्य उम्मीदवार / Eligible Candidates" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtn_eligible_candidate" Text='<%#Eval("Eligible_Count") %>'
                                                    runat="server" CommandArgument='<%#Eval("Id") %>' CommandName='<%#Eval("Job_title") %>'
                                                    OnClick="lbtn_eligible_candidate_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="अस्वीकृत उम्मीदवार / Rejected Candidates" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtn_rejected_cand" Text='<%#Eval("Rejected_Count")%>' runat="server"
                                                    CommandArgument='<%#Eval("Id") %>' CommandName='<%#Eval("Job_title") %>' OnClick="lbtn_rejected_cand_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <AlternatingRowStyle CssClass="odd" />
                                </asp:GridView>
                                <br />
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td align="right" valign="middle">
                                            <div class="table_pagination">
                                                <table border="0" cellspacing="0" cellpadding="0">
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                                                                OnClick="lbtnFirst_Click">First</asp:LinkButton>
                                                            <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                                                                OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton>
                                                        </td>
                                                        <td>
                                                            <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                                OnItemDataBound="dlPaging_ItemDataBound">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                                        CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:DataList>
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                                                OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                                            <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                                                OnClick="lbtnLast_Click">Last</asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </asp:Panel>
                        <div align="center">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                ShowSummary="False" ValidationGroup="SHOW" HeaderText="Below fields are mandatory to process your application" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
