<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Procedure_Add.aspx.cs" Inherits="EmployeePortal_Control_Procedure_Add" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <style type="text/css">
        .button {
            background-color: #35528e;
            display: inline-block;
            padding: 7px 20px;
            color: #fff;
            text-decoration: none;
            cursor: pointer;
            border: none;
        }
    </style>

    <div class="title-grid">
        Upload Procedure
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">Upload Procedure</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top">
                        <strong>Procedure Content: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox onkeypress="validateKeypressAllSymbol();" MaxLength="2000" ID="txtProcedureContent" TextMode="MultiLine" runat="server" Width="50%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txtProcedureContent" runat="server" ValidationGroup="submit"
                            ErrorMessage="Enter Procedure Content" ControlToValidate="txtProcedureContent" Display="Dynamic">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Upload File: </strong>

                    </td>
                    <td>
                        <asp:FileUpload ID="fu_UploadFile" runat="server" class="file" />
                        <span style="color: #7a0a0a">Only PDF File allowed.</span>
                        <%--<asp:RequiredFieldValidator ID="rfvUploadFile" runat="server" ControlToValidate="fu_UploadFile" ValidationGroup="submit" ErrorMessage="Select File">*</asp:RequiredFieldValidator>--%>
                        <br />

                        <asp:Label ID="lblFileName" Visible="false" runat="server"></asp:Label>
                        <a id="hrefFile" runat="server" target="_blank" visible="false" style="cursor:pointer"></a>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <label></label>
                    </td>
                    <td>
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click"
                            ValidationGroup="submit" />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
                    </td>
                </tr>

            </table>
            <asp:HiddenField ID="hfTechPanalId" runat="server" />
        </div>
    </div>

    <script>
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>



    <script type="text/javascript">
        function validatefile() {
            var sFile = document.getElementById("<%=fu_UploadFile.ClientID%>").value;

        if (sFile.indexOf('.', sFile.indexOf('.') + 1) != -1) {
            alert("Multiple dot not allowed in filename");
            document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
            return false;
        }

        var aFile = sFile.split(".");
        if (aFile.length > 1) {
            sName = aFile[0];
            sExt = aFile[aFile.length - 1].toLowerCase();
            var filext = sExt.substring(sExt.lastIndexOf(".") + 1);
            if (filext == "pdf" || filext == "PDF") {
                var file_size = $('#<%=fu_UploadFile.ClientID%>')[0].files[0].size;
                if (file_size > 209715200) {
                    alert("Maximum file size limit is 200 MB.");
                    document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                    return false;
                }
            }
            else {
                alert("Only '.pdf' formats are allowed.");
                document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                    return false;
                }
            }
        }
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
         $(document).ready(function () {

             $(document).on("click", ".document", function () {                 
                 $filename = $(this).attr("data-file");                 
                 $document_name = $(this).attr("data-document");
                 window.open(window.location.origin + "/EmployeePortal/Control/ControlDocumentHandler.ashx?filename=" + $filename +"&DocumentName="+$document_name);
             })
         })
     </script>

</asp:Content>

