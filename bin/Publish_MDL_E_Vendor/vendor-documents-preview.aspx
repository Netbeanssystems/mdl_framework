<%@ Page Language="C#" AutoEventWireup="true" CodeFile="vendor-documents-preview.aspx.cs" Inherits="Publish_MDL_E_Vendor_vendor_documents_preview" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Original Documents :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>
    <script src="js/jquery.min.js" type="text/javascript"></script>
    <%------%>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <!-- according menu -->

    <!-- Session Code -->

    <script type="text/javascript">
        function SessionExpireAlert(timeout) {
            var seconds = timeout / 1000;

            document.getElementsByName("seconds").innerHTML = seconds;
            setInterval(function () {
                seconds--;
                document.getElementById("seconds").innerHTML = seconds;

            }, 1000);
            setTimeout(function () {
                //Show Popup before 20 seconds of timeout.
                $find("mpeTimeout").show();
            }, timeout - 20 * 1000);
            setTimeout(function () {
                window.location = "Index.aspx?s=0";
            }, timeout);
        };
    </script>

    <!--Session Code Ends here -->
</head>
<body>
 <%--   <MDL:Header ID="header" runat="server" />
    <div id="menu" runat="server">
        <!--#include file="inc/menu.asp" -->
    </div>
    <div id="dashboard_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_menu.asp" -->
    </div>--%>
    <form id="form1" runat="server">
        <div>
            <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div id="main-content">
                <br />
                <div style="float: right; color: black;">
                    Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
                </div>
                <br />

                <div id="main-content-inner">
                    <div class="valid_box" runat="server" id="success" visible="false">
                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                    </div>
                    <div class="error_box" runat="server" id="error" visible="false">
                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                    </div>
                    <div class="error_box" runat="server" id="divCommonError" visible="false">
                    </div>
                    <div class="stepmenu">
                        <ul>
                            <li><a href="organization-information-preview.aspx"><span>Step
                            <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" /></span> Organization
                            Information</a></li>
                            <li id="legal" runat="server"><a href="legal-information-preview.aspx"><span>Step
                            <asp:Label ID="lbl_legal" runat="server" Text="2" CssClass="deactive" /></span>
                                Legal Information</a></li>
                            <li><a href="financial-information-preview.aspx"><span>Step
                            <asp:Label ID="lbl_finance" runat="server" Text="3" CssClass="deactive" /></span>
                                Financial Information</a></li>
                            <li><a href="vendor-documents-preview.aspx" class="current"><span class="active">Step
                            <asp:Label ID="lbl_original" runat="server" Text="4" CssClass="deactive" /></span>
                                Original Documents</a></li>
                        </ul>
                    </div>
                    <div class="clear">
                    </div>
                    <div class="content-grid">
                        <fieldset>
                            <legend>Documents To Upload </legend>

                            <table width="100%" border="0" cellspacing="0" cellpadding="5">

                                <tr style="height: 10px;">
                                    <td width="35%" colspan="2" align="left" valign="middle"></td>
                                </tr>
                                <div class="tablewrap">
                                    <asp:GridView ID="gvVendorDocuments" runat="server" CellPadding="0" CellSpacing="0"
                                        class="classic-table table-list" Width="100%" AutoGenerateColumns="False" OnRowDataBound="gvVendorDocuments_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="#">
                                                <HeaderStyle Width="3%" HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSrNo" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                                    &nbsp;
                                                   
                                                    <asp:Label ID="lbl_Vendor_document_Id" Visible="false" Text='<%# Eval("Vendor_document_Id") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Document Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_Is_Mandatory" Visible="false" Text='<%# Eval("Is_Mandatory") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lbl_Vendor_Document_Name" Text='<%# Eval("Vendor_Document_Name") %>' runat="server"></asp:Label>
                                                    <span id="span_Star" runat="server" class="star">*</span>
                                                </ItemTemplate>
                                                <HeaderStyle Width="76%" HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Document File">
                                                <ItemTemplate>
                                                    <asp:FileUpload ID="fu_file" runat="server" Width="174px" Visible="false" />
                                                    <asp:RegularExpressionValidator ID="reg_fu_file" Display="Dynamic" ControlToValidate="fu_file" runat="server"
                                                        ErrorMessage="Invalid File - Only pdf file is allowed" ValidationExpression="^[^.]+([.]pdf|[.]PDF)$" ForeColor="Red" ValidationGroup='<%# "Group_" + Container.DataItemIndex %>'></asp:RegularExpressionValidator>
                                                    <asp:RequiredFieldValidator ID="rfd_fu_file" Display="Dynamic" ControlToValidate="fu_file" runat="server"
                                                        ErrorMessage="Please Upload Document File" ForeColor="Red" ValidationGroup='<%# "Group_" + Container.DataItemIndex %>'></asp:RequiredFieldValidator>

                                                    <a id="a_file" runat="server" visible="false" target="_blank">
                                                        <asp:Label ID="lblExpiryDateValue" runat="server" Visible="false" Text='<%#Eval("Document_Expiry_Date") %>'></asp:Label>
                                                        <asp:Label ID="lblFileName" runat="server" Visible="false" Text='<%#Eval("Orginal_Document_Name") %>'></asp:Label>
                                                        <asp:Image ID="img_file" runat="server" ImageUrl="images/pdf_icon.png" Width="25px" Height="24px" /></a>
                                                    <asp:LinkButton ID="lbtn_DocumentFile" runat="server" CommandArgument='<%#Eval("Vendor_document_Id") %>' OnClick="lbtn_RemoveDocumentFile_Click" Visible="false">
                                                        <asp:Image ID="img_Delete" runat="server" Width="15px" Height="15px" ImageUrl="images/icon_delete.jpg" />
                                                    </asp:LinkButton>

                                                    <asp:Label ID="lbl_document_msg" runat="server" Visible="false"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Width="12%" HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Document Expiry Date">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_ExpiryDate" onblur="return CheckExpiryDate(this.value)" runat="server" Visible="false" />
                                                    <cc1:CalendarExtender ID="cal_ExpiryDate" runat="server" TargetControlID="txt_ExpiryDate"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>

                                                    <asp:RequiredFieldValidator ID="rfd_txt_ExpiryDate" ControlToValidate="txt_ExpiryDate" runat="server"
                                                        ErrorMessage="Please Enter Expiry Date" Display="Dynamic" ForeColor="Red" ValidationGroup='<%# "Group_" + Container.DataItemIndex %>'></asp:RequiredFieldValidator>

                                                    <cc1:MaskedEditExtender ID="MaskedEditExtender4" runat="server" Mask="99/99/9999"
                                                        MaskType="Date" TargetControlID="txt_ExpiryDate">
                                                    </cc1:MaskedEditExtender>

                                                    <asp:Label ID="lblExpiryDate" Visible="false" Text='<%#Eval("Vendor_Is_Expiry_Date") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lbl_Document_Expiry_Date1" runat="server" Visible="true" Text='<%#Eval("Document_Expiry_Date1") %>'></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle Width="12%" HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Action" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnUpdate" runat="server" Text="Upload" ValidationGroup='<%# "Group_" + Container.DataItemIndex %>' OnClick="btnUpdate_Click" CommandArgument='<%#Eval("Vendor_document_Id") %>' />
                                                </ItemTemplate>
                                                <HeaderStyle Width="5%" HorizontalAlign="Center" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Upload Status" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Image ID="img_Yes" runat="server" Visible="false" ImageUrl="images/Yes.png" Width="25px" Height="24px" />
                                                    <asp:Image ID="img_No" runat="server" Visible="false" ImageUrl="images/No.png" Width="25px" Height="24px" />
                                                </ItemTemplate>
                                                <HeaderStyle Width="3%" HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                            </asp:TemplateField>

                                        </Columns>
                                        <EmptyDataTemplate>
                                            Record Not Found
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </table>
                            <asp:HiddenField ID="hdd_today" runat="server" />
                            <asp:HiddenField ID="hdd_exp_date" runat="server" />
                            <asp:HiddenField ID="hf_nature_of_bussiness" runat="server" />
                            <asp:HiddenField ID="hf_industry_type" runat="server" />
                            <asp:HiddenField ID="hf_Vendor_DPSU_Status" runat="server" />
                            <asp:HiddenField ID="hf_VendotType" runat="server" />

                            <asp:HiddenField ID="hf_VendorDocuments" runat="server" />
                        </fieldset>


                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                    <p align="center">
                                        <a href="financial-information-preview.aspx" id="hrf_fincial_1" runat="server" class="button"
                                            visible="true">Previous</a>
                                        &nbsp;&nbsp;&nbsp; <a href="Vendor_documents.aspx"
                                            class="button">Edit</a>
                                        &nbsp;&nbsp;&nbsp; <a href="success.aspx"
                                            class="button">Save & Submit</a>
                                    </p>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <!--#include file="inc/footer.asp" -->

    <script type="text/javascript">
        function CheckExpiryDate(lnk) {

            debugger;
            var grid = document.getElementById('<%=gvVendorDocuments.ClientID%>');

            var sel_date = lnk;
            var follow_up_date = $('#hdd_today').val();
            var exp_date = $('#hdd_exp_date').val();

            if (sel_date != '') {
                $.ajax({
                    type: "POST",
                    url: "Vendor_documents.aspx/DateCheck",
                    data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "',exp_date:'" + exp_date + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != '') {
                            alert(msg.d);

                            for (var i = 0; i < grid.rows.length - 1; i++) {
                                var txt_ExpiryDate = $("input[id*=txt_ExpiryDate]")

                                if (txt_ExpiryDate[i].value == lnk) {
                                    txt_ExpiryDate[i].value = "";
                                }
                            }
                        }
                    },
                    failure: function (msg) {
                        alert(msg.d);
                    }
                });
            }

        }
    </script>

</body>
</html>
