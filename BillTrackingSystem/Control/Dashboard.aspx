<%@ Page Title="" Language="C#" MasterPageFile="~/BillTrackingSystem/Control/Admin.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="BillTrackingSystem_Control_Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content-grid accordian-wrapper master-pages">
        <label style="margin-top: 50px">Welcome Admin</label>
        <br />
         <br />
        <div>
            <table>
                <tr>
                    <td><a href="Upload_Vendor_Bills.aspx"><strong>ALL VENDOR BILL REPORT</strong></a></td>
                </tr>
                <tr>
                    <td><a href="Vendor_List.aspx"><strong>ALL VENDOR LIST</strong></a></td>
                </tr>
                <tr>
                    <td><a href="Upload_Vendor_Bills.aspx"><strong>UPLOAD VENDOR BILL REPORT </strong></a></td>
                </tr>
                <tr>
                    <td><a href="Vendor_List.aspx"><strong>UPLOAD VENDOR LIST</strong> </a></td>
                </tr>
            </table>
        </div>
        <div align="center">
            <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            <br />
            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
        </div>
        <div>
            <div style="margin:10px 0px 10px 0px">
                <strong><label>Search Vendor Bill Report by Vendor Code.</label></strong>
            </div>
            <div>
                <table width="100%">
                    <tr width="100%" style="margin-bottom: 10px">
                        <td width="20%"><strong>Vendor Code </strong></td>
                        <td width="30%">
                            <asp:TextBox ID="txt_Vendor_Code" MaxLength="32" autocomplete="off" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" placeholder="Vendor Code" runat="server" Width="200px"></asp:TextBox></td>
                        <td width="20%">
                            <asp:Button ID="btnSearch" runat="server" Text="Go  " CssClass="button" OnClick="btnSearch_Click" /></td>
                        <td width="30%"></td>
                    </tr>
                </table>
            </div>
             
            <div id="div_grid" runat="server">
                <br />
                  <table width="100%" border="0">
            <tr width="100%">
                <td width="20%">
                <strong>    <label>Vendor Code </label></strong>
                </td>
                <td width="80%">:<asp:Label ID="lbl_Vendor_Code" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td>
                 <strong>    <label>Vendor Name </label></strong>
                </td>
                <td>:<asp:Label ID="lbl_Vendor_Name" runat="server"></asp:Label></td>
            </tr>
            <tr runat="server" visible="false">
                <td>
                <strong>     <label>PAN No </label></strong>
                </td>
                <td>:<asp:Label ID="lbl_PAN_No" runat="server"></asp:Label></td>
            </tr>
          <tr>
                <td>
                <strong>     <label>Vendor Email Id</label></strong>
                </td>
                <td>:<asp:Label ID="lbl_VendorEmailId" runat="server"></asp:Label></td>
            </tr>
             <tr>
                <td>
                   <strong>  <label>Total No of Bills </label></strong>
                </td>
                <td>:<asp:Label ID="lbl_TotalNo_Bills" runat="server"></asp:Label></td>
            </tr>
        </table>
                <br />
                <asp:GridView ID="gd_trade_list" runat="server" Width="100%" border="1"
                    CellSpacing="0" CellPadding="0" CssClass="table-list colored-table" PageSize="1000" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                    OnRowDataBound="gd_trade_list_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr.No">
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
                            <HeaderStyle HorizontalAlign="Left" Width="12%" />
                            <ItemStyle HorizontalAlign="Left" Width="12%" />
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
                        <asp:TemplateField HeaderText="Vendor Invoice Date">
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
                            <HeaderStyle HorizontalAlign="Left" Width="9%" />
                            <ItemStyle HorizontalAlign="Left" Width="9%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="SAP Invoice Number">
                            <ItemTemplate>
                                <asp:Label ID="lbl_SAP_InvoiceNumber" runat="server" Text='<%#Eval("SAP_InvoiceNumber") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" />
                            <ItemStyle HorizontalAlign="Left" Width="8%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Receipt Date">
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
                        <asp:TemplateField HeaderText="Payment Date">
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
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" />
                            <ItemStyle HorizontalAlign="Left" Width="6%" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top"></td>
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

                  <div>
            <p><strong> Note : </strong>1) In case of discrepancy please contact respective Commercial Executives.</p>
             <p style="margin-left:3%">2) : Bill status of 1) All Unpaid Bills, 2)Paid Bills from 01 st April 2012 onwards can be viewed here.</p>
                        <p style="margin-left:3%">3) : All the Date format in DD.MM.YYYY</p>
       </div>
            </div>
            <div id="div_empty" runat="server" visible="false">
                <asp:Label ID="Label1" runat="server" Style="color: red; font: bold 15px verdana;">No Record Found</asp:Label>
            </div>
        </div>
    </div>
</asp:Content>

