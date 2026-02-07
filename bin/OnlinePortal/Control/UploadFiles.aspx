<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="UploadFiles.aspx.cs" Inherits="OnlinePortal_Control_UploadFiles" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     
    <style type="text/css">
        .button
        {
            background-color: #35528e;
            display: inline-block;
            padding: 7px 20px;
            color: #fff;
            text-decoration: none;
            cursor: pointer;
            border: none;
            margin-left: -347px;
        }
    </style>
 
    <div class="title-grid">दस्तावेज अपलोड करे / Upload Files
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid;
            padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">
           दस्तावेज अपलोड करे /  Upload Files</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top">
                        <strong>दस्तावेज अपलोड करें / Upload File: (EmployeeID_Lifecertificate.pdf Format) </strong>

                    </td>
                    <td>
                        <asp:FileUpload ID="fu_UploadFile" AllowMultiple="true" onChange="return validatefile(this)" runat="server" class="file" />
                        <asp:Label ID="listofuploadedfiles" runat="server" />  
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click"
                            ValidationGroup="submit" />
                    </td>
                </tr>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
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
                if (file_size > 2000000) {
                    alert("Maximum file size limit is 2 MB.");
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
</script>


</asp:Content>



