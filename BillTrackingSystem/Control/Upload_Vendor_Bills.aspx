<%@ Page Title="" Language="C#" MasterPageFile="~/BillTrackingSystem/Control/Admin.master" AutoEventWireup="true" CodeFile="Upload_Vendor_Bills.aspx.cs" Inherits="BillTrackingSystem_Control_Upload_Vendor_Bills" %>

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

        function FileSizeValidation(id) {
            var uploadField = document.getElementById(id);
            var filePath = uploadField.value;
            var fileSize = uploadField.files[0].size
            var allowedExtensions = /(\.xls|\.xlsx)$/i;
            if (!allowedExtensions.exec(filePath)) {
                alert('Please upload file having extensions .xls/.xlsx only.');
                uploadField.value = '';
            }
        }
    </script>
    <div class="title-grid">Vendors Bill List</div>
    <div class="content-grid accordian-wrapper master-pages">
        <div align="center">
            <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>

        </div>


        <h2 data-id="basic-info" class="accordian-heading">जोड़े / Add</h2>
        <div class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <asp:Label runat="server" ID="lbl_msg"></asp:Label>
                <tr>
                    <td colspan="2">
                        <span class="download"><a id="href_download" runat="server">Download Vendor Bill Sample Excel</a>
                    </td>
                    <td></td>
                    <td><a href="Dashboard.aspx" class="button" style="float: right">Back</a></td>
                </tr>
                <tr>
                    <td colspan="4"></td>
                </tr>
                <tr width="100%">
                    <td width="15%" valign="top">
                        <strong>Upload File</strong><span class="star">*</span>
                    </td>
                    <td width="25%" valign="top" align="left">
                        <asp:FileUpload ID="fu_file" runat="server" onchange="FileSizeValidation(this.id)"/>
                        <asp:RequiredFieldValidator ID="rfv_fu_file" runat="server" ValidationGroup="Add" ErrorMessage="Please upload file." ControlToValidate="fu_file"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="rev_fu_file" runat="server" ErrorMessage="Invalid File!"
                            ValidationGroup="Add" ValidationExpression="^[^.]+([.]xls|[.]XLS|[.]xlsx|[.]XLSX)$"
                            ControlToValidate="fu_file"></asp:RegularExpressionValidator>
                    </td>
                    <td width="20%" valign="top">
                        <asp:Button ID="btn_Submit" class="button" runat="server" ValidationGroup="Add" Text="Submit" OnClick="btn_submit_Click" />
                        <asp:HiddenField ID="hfflagXls" runat="server" />
                    </td>
                    <td width="40%" valign="top"></td>
                </tr>
            </table>
            <div>
                <asp:Label ID="lbl_SuccessCount" runat="server" Font-Bold="True" ForeColor="Green" Visible="false"></asp:Label>
                <asp:Label ID="lbl_not_insert_Count" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label>
                <asp:Label ID="lbl_Successmsg" runat="server" Font-Bold="True" ForeColor="Green" Visible="false"></asp:Label>
                <asp:Label ID="lbl_errormsg" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label>
            </div>
        </div>

        <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
        <div class="accordian-content">
            <div>
                <table width="100%">
                    <tr width="100%" style="margin-bottom: 10px">
                        <td width="20%"><strong>Vendor Code </strong></td>
                        <td width="30%">
                            <asp:TextBox ID="txt_Vendor_Code" autocomplete="off" MaxLength="32" runat="server" Width="200px"></asp:TextBox></td>
                        <td width="20%"><strong>Vendor Invoice Number </strong></td>
                        <td width="30%">
                            <asp:TextBox ID="txt_InvoiceNumber" autocomplete="off" MaxLength="64" runat="server" Width="200px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <br />
                        </td>
                    </tr>
                    <tr style="margin-bottom: 10px;display:none" >
                        <td><strong>Receipt Date (From)</strong></td>
                        <td>
                            <asp:TextBox ID="txtFromDate" runat="server" autocomplete="off" Width="200px" onkeyup="validCal(this)"></asp:TextBox>
                        </td>
                        <td><strong>Receipt Date (To) </strong></td>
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
                <div style="float: right">
                    <span class="download">
                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                </div>
                <br />
                <label>Total No of Bills   :</label>
                <label id="lbl_count" runat="server"></label>
                <br />
                <asp:GridView ID="gd_trade_list" runat="server" Width="100%" border="1" PageSize="1000" CellSpacing="0" CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                    OnRowDataBound="gd_trade_list_RowDataBound">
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
                            <HeaderStyle HorizontalAlign="Left" Width="8%" />
                            <ItemStyle HorizontalAlign="Left" Width="8%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Discipline">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Discipline" runat="server" Text='<%#Eval("Discipline") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" />
                            <ItemStyle HorizontalAlign="Left" Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vendor Invoice Number">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Invoice_Number" runat="server" Text='<%#Eval("Invoice_Number") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="11%" />
                            <ItemStyle HorizontalAlign="Left" Width="11%" />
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
                            <HeaderStyle HorizontalAlign="Left" Width="8%" />
                            <ItemStyle HorizontalAlign="Left" Width="8%" />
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
                            <HeaderStyle HorizontalAlign="Left" Width="9%" />
                            <ItemStyle HorizontalAlign="Left" Width="9%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Paid Status">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Paid_Status" runat="server" Text='<%#Eval("Paid_Status") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="5%" />
                            <ItemStyle HorizontalAlign="Left" Width="5%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Left">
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
                <div style="margin-top: 15px">
                    <p><strong>Note : </strong>1) In case of discrepancy please contact respective Commercial Executives.</p>
                    <p style="margin-left: 3%">2) : Bill status of 1) All Unpaid Bills, 2)Paid Bills from 01 st April 2016 onwards can be viewed here.</p>
                </div>
            </div>
            <div id="div_empty" runat="server" visible="false">
                <asp:Label ID="Label1" runat="server" Style="color: red; font: bold 15px verdana;">No Record Found</asp:Label>
            </div>
        </div>
    </div>
    <%--  </ContentTemplate>
    </asp:UpdatePanel>--%>

    <script type="text/javascript">
        $(function () {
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
          });
              function validCal(f) {
                  var value = f.value;
                  f.value = f.value.replace(value, "");
                  return false;
              }
    </script>
</asp:Content>



