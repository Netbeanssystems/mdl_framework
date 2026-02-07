<%@ Page Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Upload_EPS_Details.aspx.cs" Inherits="OnlinePortal.Control.Upload_EPS_Details" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.18.5/xlsx.full.min.js"></script>
    <script language="javascript" type="text/javascript">

        var data = [
            ["Employee ID", "Fin Year", "Year - Month", "PF Wages", "EPS Contribution Remitted", "EPS Contribution New", "EPS Contribution Additional", "Interest", "Interest Bearing Balance","Interest Rate","Total Amt.to be paid(EPS Add. + Interest)"],
        ];

        //document.getElementById("demo").onclick = () => {
        //    var workbook = XLSX.utils.book_new(),
        //        worksheet = XLSX.utils.aoa_to_sheet(data);
        //    workbook.SheetNames.push("First");
        //    workbook.Sheets["First"] = worksheet;
        //    XLSX.writeFile(workbook, "demo.xlsx");
        //};

        //var data = [

        //];
        function generateExcel() {
            debugger;
            var workbook = XLSX.utils.book_new(),
                worksheet = XLSX.utils.aoa_to_sheet(data);
            workbook.SheetNames.push("Sheet1");
            workbook.Sheets["Sheet1"] = worksheet;
            XLSX.writeFile(workbook, "EPS-95.xlsx");
        }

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
            
                   // var data = [

                   // ];
                   //function generateExcel() {
                   //     debugger;
                   //     var header = 'Employee ID, Fin Year, Year-Month,PF Wages,EPS Contribution Remitted,EPS Contribution New,EPS Contribution Additional,Interest,Interest Bearing Balance,Interest Rate,Total Amt. to be paid (EPS Add. + Interest)\n';
                   //      data.forEach(function(row) {
                   //          header += row.join(',');
                   //          header  += "\n";
                   //      });
                   //     var hiddenElement = document.createElement('a');
                   //     hiddenElement.href = 'data:application/vnd.ms-excel;charset=utf-8,' + encodeURI(header);
                   //     hiddenElement.target = '_blank';
                   //     hiddenElement.download = 'EPS.xls';
                   //     hiddenElement.click();
                   //}


    


              
    </script>
    <div class="title-grid">Upload EPS Details</div>
    <div class="content-grid accordian-wrapper master-pages">
        <div align="center">
            <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            <br />
            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
        </div>
        <h2 data-id="basic-info" class="accordian-heading">जोड़े / Add</h2>
        <div class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr width="100%">
                    <td width="50%" valign="top">
                        <span>
                        <img src="../images/excel_icon.png" onclick="generateExcel()" />
                       <%--   <asp:ImageButton ID="imgbtnShortlisted" runat="server" ToolTip="Export EPS Details to Excel"
                                ImageUrl="~/OnlinePortal/images/excel_icon_green.png"  OnClick="imgbtnShortlisted_Click1"/>
             --%>           </span>
                    </td>
                    <td width="50%" valign="top"></td>
                </tr>
            </table>
            <hr />
            <div style="margin:10px 10px 20px 10px;">
                <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label><br />
            </div>
            <table class="wrap-tbl">
                <tr>
                    <td valign="top">
                        <label>Upload File</label><span class="star">*</span>
                    </td>
                    <td>
                        <asp:FileUpload ID="fu_PensionDetails" runat="server" CssClass="txtWidth" onchange="FileSizeValidation(this.id)"></asp:FileUpload><br />
                        <span style="color: #7a0a0a">Only XLS or XLSX File allowed.</span>
                        <br />
                        <asp:RequiredFieldValidator ValidationGroup="submit" ID="RequiredFieldValidator2" Display="Dynamic" runat="server" ErrorMessage="Upload EPS Details" ControlToValidate="fu_PensionDetails"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="Dynamic" ErrorMessage="Invalid File!" ValidationExpression="^[^.]+([.]xls|[.]XLS|[.]xlsx|[.]XLSX)$"
                            ControlToValidate="fu_PensionDetails"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                        <asp:Button ID="btn_submit" runat="server" ValidationGroup="submit"  Text="Upload" CssClass="button1-sub" OnClick="btn_submit_Click" />
                    </td>
                </tr>
            </table>
        </div>

    </div>
    <style>
       .wrap-tbl tr td {
    padding: 0px 20px 20px 10px;
}
    </style>
</asp:Content>