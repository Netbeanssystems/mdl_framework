<%@ Page Title="" Language="C#" MasterPageFile="~/BillTrackingSystem/Control/Admin.master" AutoEventWireup="true" CodeFile="AddVendorBill.aspx.cs" Inherits="BillTrackingSystem_Control_AddVendorBill" %>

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
                    <%--  <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>--%>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">जोड़े / Add</h2>
                <div class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td width="30%" align="left" valign="top">
                                <strong>Vendor Code</strong><span class="star">*</span>
                                <br />
                                <br />
                                <asp:TextBox ID="txtVendorCode" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Vendor Code" ControlToValidate="txtVendorCode"></asp:RequiredFieldValidator><br />
                            </td>
                            <td width="20%" align="left" valign="top">
                                <strong>Discipline</strong>
                                <br />
                                <br />
                                <asp:TextBox ID="txtdiscipline" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                              <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="Add" ErrorMessage="Please enter discipline" ControlToValidate="txtdiscipline"></asp:RequiredFieldValidator>--%><br />
                            </td>

                            <td width="30%" align="left" valign="top">
                                <strong>Vendor Invoice Number</strong> 
                                <br />
                                <br />
                                <asp:TextBox ID="txtInvoiceNumber" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Vendor Invoice Number" ControlToValidate="txtInvoiceNumber"></asp:RequiredFieldValidator>--%><br />
                            </td>

                            <td width="20%" align="left" valign="top">
                                <strong>Vendor Invoice Date </strong> 
                                <br />
                                <br />
                                <asp:TextBox ID="txtInvoiceDate" runat="server" MaxLength="100" onkeyup="validCal(this)" class="clscalender width460" Width="97%"></asp:TextBox>
                              <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Vendor Invoice Number" ControlToValidate="txtInvoiceNumber"></asp:RequiredFieldValidator>--%><br />
                            </td>

                        </tr>
                        <tr>
                            <td width="30%" align="left" valign="top">
                                <strong>PO Number</strong> 
                                <br />
                                <br />
                                <asp:TextBox ID="txtPONumber" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="Add" ErrorMessage="Please enter PO Number" ControlToValidate="txtPONumber"></asp:RequiredFieldValidator>--%><br />
                            </td>

                            <td width="20%" align="left" valign="top">
                                <strong>SAP Invoice Number</strong> 
                                <br />
                                <br />
                                <asp:TextBox ID="txtSAPInvoiceNumber" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                              <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="Add" ErrorMessage="Please enter SAP Invoice Number" ControlToValidate="txtSAPInvoiceNumber"></asp:RequiredFieldValidator>--%><br />
                            </td>

                            <td width="30%" align="left" valign="top">
                                <strong>Receipt Date</strong> 
                                <br />
                                <br />
                                <asp:TextBox ID="txtReceiptDate" runat="server" MaxLength="100" onkeyup="validCal(this)" class="clscalender width460" Width="97%"></asp:TextBox>
                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Receipt Date" ControlToValidate="txtReceiptDate"></asp:RequiredFieldValidator>--%><br />
                            </td>

                            <td width="20%" align="left" valign="top">
                                <strong>Payment Document Number</strong>
                                <br />
                                <br />
                                <asp:TextBox ID="txtPaymentDocNumber" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="Add" ErrorMessage="Please enter document number" ControlToValidate="txtPaymentDocNumber"></asp:RequiredFieldValidator>--%><br />
                            </td>
                        </tr>
                        <tr>

                            <td width="30%" align="left" valign="top">
                                <strong>Payment Date</strong>
                                <br />
                                <br />
                                <asp:TextBox ID="txtPaymentDate" runat="server" MaxLength="100" onkeyup="validCal(this)" class="clscalender width460" Width="97%"></asp:TextBox>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Payment Date" ControlToValidate="txtPaymentDate"></asp:RequiredFieldValidator>--%><br />
                            </td>

                            <td width="20%" align="left" valign="top">
                                <strong>Paid Amount (INR)</strong>
                                <br />
                                <br />
                                <asp:TextBox ID="txtPaidAmount" runat="server" MaxLength="100" class="width460" Width="97%"></asp:TextBox>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Paid Amount (INR)" ControlToValidate="txtPaidAmount"></asp:RequiredFieldValidator>--%><br />
                            </td>

                            <td width="30%" align="left" valign="top">
                                <strong>Paid Status</strong><span class="star">*</span>
                                <br />
                                <br />
                                <asp:DropDownList ID="ddlPaidStatus" runat="server">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="PAID">PAID</asp:ListItem>
                                    <asp:ListItem Value="UNPAID">UNPAID</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ValidationGroup="Add" InitialValue="0" ErrorMessage="Please Select Paid Status" ControlToValidate="ddlPaidStatus"></asp:RequiredFieldValidator><br />
                            </td>
                            <td width="20%" align="left" valign="top">&nbsp;
                            </td>

                            <tr>
                                <td align="centre" valign="middle" colspan="4">
                                    <asp:HiddenField ID="hf_BillId" runat="server" />
                                    <asp:Button ID="btn_submit" class="button" runat="server" ValidationGroup="Add" Text="Add" OnClick="btn_submit_Click" />
                                </td>
                            </tr>
                        </tr>
                    </table>
                </div>

                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="details" runat="server">
                    <div>
                        <table width="100%">
                            <tr width="100%" style="margin-bottom: 10px">
                                <td width="20%"><strong>Vendor Code </strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txt_Vendor_Code" runat="server" Width="200px"></asp:TextBox></td>
                                <td width="20%"><strong> Vendor Invoice Number </strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txt_InvoiceNumber" runat="server" Width="200px"></asp:TextBox>
                                </td>
                            </tr>
                               <tr>
                                <td colspan="4"> 
                                    <br />
                                </td>
                            </tr>
                             <tr style="margin-bottom: 10px;display:none;">
                                <td><strong> Receipt Date (From)</strong></td>
                                <td>
                                      <asp:TextBox ID="txtFromDate" runat="server" autocomplete="off" Width="200px" onkeyup="validCal(this)"></asp:TextBox>
                                    </td>
                                <td><strong> Receipt Date (To) </strong></td>
                                <td>
                                    <asp:TextBox ID="txtToDate" runat="server" autocomplete="off" Width="200px" onkeyup="validCal(this)"></asp:TextBox></td>
                            </tr>
 
                         
                            <tr height="60px">
                                <td colspan="3"></td>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="खोज / Search" CssClass="button" OnClick="btnSearch_Click" /></td>
                            </tr>
                        </table>
                    </div>
                    <div id="div_grid" runat="server">
                        <asp:Button ID="btn_approve" runat="server" class="button-sub marTop0" CausesValidation="false"
                            Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                        &nbsp;
                <asp:Button ID="btn_block" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                        &nbsp;
                <asp:Button ID="btn_delete" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                        <br />
                        <label>Total No of Bills   :</label> <label id="lbl_count" runat="server"></label>
                        <br />
                        <asp:GridView ID="gd_trade_list" runat="server" Width="100%" border="1" PageSize="1000"
                            CellSpacing="0" CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                            OnRowDataBound="gd_trade_list_RowDataBound" OnRowCommand="gd_trade_list_RowCommand">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="क्र.सं. / Sr.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_rn" runat="server" Text='<%#Eval("rn") %>'></asp:Label>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("Bill_Id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Code">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Vendor_Code" runat="server" Text='<%#Eval("Vendor_Code") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                    <ItemStyle HorizontalAlign="Left" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Discipline">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Discipline" runat="server" Text='<%#Eval("Discipline") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                    <ItemStyle HorizontalAlign="Left" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Invoice Number">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Invoice_Number" runat="server" Text='<%#Eval("Invoice_Number") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Invoice Date (DD.MM.YYYY)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Invoice_Date" runat="server" Text='<%#Eval("Invoice_Date") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Purchase Order Number">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_PurchaseOrderNumber" runat="server" Text='<%#Eval("PurchaseOrderNumber") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SAP Invoice Number">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_SAP_InvoiceNumber" runat="server" Text='<%#Eval("SAP_InvoiceNumber") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Receipt Date (DD.MM.YYYY)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Receipt_Date" runat="server" Text='<%#Eval("Receipt_Date") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Payment Document Number">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_payment_Document_Number" runat="server" Text='<%#Eval("payment_Document_Number") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="6%" />
                                    <ItemStyle HorizontalAlign="Left" Width="6%" />
                                </asp:TemplateField>

                               <asp:TemplateField HeaderText="Payment Date (DD.MM.YYYY)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Payment_Date" runat="server" Text='<%#Eval("Payment_Date") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Paid Amount (INR)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Paid_Amount" runat="server" Text='<%#Eval("Paid_Amount") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="6%" />
                                    <ItemStyle HorizontalAlign="Left" Width="6%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Paid Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Paid_Status" runat="server" Text='<%#Eval("Paid_Status") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="6%" />
                                    <ItemStyle HorizontalAlign="Left" Width="6%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="एडिट करे / Edit" ItemStyle-HorizontalAlign="Left">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                        <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Bill_Id")%>' CommandName="Modify"> Edit</asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="6%" />
                                    <ItemStyle HorizontalAlign="Left" Width="6%" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="left" valign="top">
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
                    <div id="div_empty" runat="server" visible="false">
                        <asp:Label ID="Label1" runat="server" Style="color: red; font: bold 15px verdana;">No Record Found</asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>


      <script type="text/javascript">
          function pageLoad() {
              $("#ctl00_ContentPlaceHolder1_txtFromDate").datepicker({
                  changeMonth: true,
                  changeYear: true,
                  yearRange: '2010:<%= DateTime.Now.Year + 2 %>',
                  onSelect: function (selected) {
                      $("#<%=txtToDate.ClientID %>").datepicker("option", "minDate", selected)
                  }
              });
              $("#ctl00_ContentPlaceHolder1_txtToDate").datepicker({
                  changeMonth: true,
                  changeYear: true,
                  yearRange: '2010:<%= DateTime.Now.Year + 2 %>',
                  onSelect: function (selected) {
                      $("#<%=txtFromDate.ClientID %>").datepicker("option", "maxDate", selected)
                  }
              });

              $(".clscalender").datepicker({
                  changeMonth: true,
                  changeYear: true,
                  yearRange: '1940:2050'
              });
          }
          function validCal(f) {
              var value = f.value;
              f.value = f.value.replace(value, "");
              return false;
          }
        </script>
</asp:Content>
