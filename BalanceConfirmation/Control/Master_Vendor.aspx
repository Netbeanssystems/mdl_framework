<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="Master_Vendor.aspx.cs" Inherits="BalanceConfirmation_Control_Master_Vendor" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            // Added as ASPX uses SPAN for checkbox 
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;

            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    //elm[i].click();

                    if (elm[i].checked != xState)
                        elm[i].click();
                    //elm[i].checked=xState; 
                }
        }
    </script>
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="title-grid">विक्रेता / Vendors</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">जोड़े / Add</h2>
                <div class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td width="20%" valign="top">
                                <strong>Vendor Code</strong><span class="star">*</span><br />
                                <br />
                                <asp:TextBox ID="txtVendorCode" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Vendor" ControlToValidate="txtVendorCode"></asp:RequiredFieldValidator><br />
                            </td>
                            <td width="30%" align="left" valign="top">
                                <strong>Vendor Name</strong><span class="star">*</span>
                                <br />
                                <br />
                                <asp:TextBox ID="txt_VendorName" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Vendor Name" ControlToValidate="txt_VendorName"></asp:RequiredFieldValidator><br />
                            </td>
                            <td width="20%" align="left" valign="top">
                                <strong>PAN No</strong><span class="star">*</span>
                                <br />
                                <br />
                               <asp:TextBox ID="txtPanNumber" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Pan Number" ControlToValidate="txtPanNumber"></asp:RequiredFieldValidator><br />
                            </td>

                             <td width="30%" align="left" valign="top">
                                <strong>Email ID</strong><span class="star">*</span>
                                <br />
                                <br />
                               <asp:TextBox ID="txtEmailID" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                               <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Email ID" ControlToValidate="txtEmailID"></asp:RequiredFieldValidator><br />
                                 <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmailID" ErrorMessage="<br/>Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator></td>
                            </td>

                            <td align="left" width="10%" valign="middle">
                                  <asp:HiddenField ID="hf_VendorId" runat="server" />
                                <asp:Button ID="btn_submit" class="button" runat="server" ValidationGroup="Add" Text="Add" OnClick="btn_submit_Click" />
                                <asp:Button ID="btn_update" class="button" runat="server" ValidationGroup="Add" Text="Update" OnClick="btn_update_Click" Visible="false" />
                            </td>
                        </tr>
                    </table>
                </div>

                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="details" runat="server">
                    <asp:Button ID="btn_approve" runat="server" class="button-sub marTop0" CausesValidation="false"
                        Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                    &nbsp;
                <asp:Button ID="btn_block" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                    &nbsp;
                <asp:Button ID="btn_delete" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                    <br />
                    <asp:GridView ID="gd_trade_list" runat="server" Width="100%" border="1"
                        CellSpacing="0" CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                        OnRowDataBound="gd_trade_list_RowDataBound" OnRowCommand="gd_trade_list_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="id" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblid" runat="server" Text='<%# Eval("Vendor_Id")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="क्र.सं. / Sr.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                 <asp:Label ID="lbl_rn" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label></ItemTemplate>
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="Vendor Code" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Vendor_Code" runat="server" Text='<%#Eval("Vendor_Code") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Vendor Name" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Vendor_Name" runat="server" Text='<%#Eval("Vendor_Name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PAN No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PAN_No" runat="server" Text='<%#Eval("PAN_No") %>' Style="cursor: none;"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Email ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_EmailID" runat="server" Text='<%#Eval("EmailID") %>' Style="cursor: none;"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="स्थिति / Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>' Style="cursor: none;"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="एडिट करे / Edit" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Vendor_Id")%>'
                                        CommandName="Modify"> Edit</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top">
                                <asp:Button ID="btn_approve1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                    Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                                &nbsp;
                      <asp:Button ID="btn_block1" runat="server" CausesValidation="false" class="button-sub marBot0"
                          Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                                &nbsp;
                      <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0"
                          Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                            </td>
                            <td align="right" valign="middle">
                                <div class="table_pagination">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                                                    OnClick="lbtnFirst_Click">First</asp:LinkButton>
                                                <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                                                    OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton></td>
                                            <td>
                                                <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                    OnItemDataBound="dlPaging_ItemDataBound" Height="16px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                            CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:DataList></td>
                                            <td>
                                                <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                                    OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                                <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                                    OnClick="lbtnLast_Click">Last</asp:LinkButton></td>
                                        </tr>
                                    </table>
                                </div>
                                <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


