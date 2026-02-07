<%@ Page Title="Upload Life Certificate : Online Portal for Retired Employees" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="Upload_LC.aspx.cs" Inherits="OnlinePortal_Upload_LC" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .button {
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

    <div class="title-grid">
        Upload Life Certificate Files
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">Upload Life Certificate Files</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <div id="div_msg" runat="server" visible="false">
                <asp:Label ID="lblApproval" runat="server" Font-Size="Medium" Font-Bold="true"></asp:Label>
                <a href="Life_Certificate.aspx" id="a_href" runat="server">
                    <asp:Label runat="server" Font-Size="Medium" Font-Bold="true"> click here to view status</asp:Label></a>
            </div>
            <div id="div_table" runat="server">
                <table width="100%" class="whitetable">
                    <tr>
                        <td valign="top">
                            <strong>Upload File:
                        <br />
                                <span>(File Size limit 1 MB)</span>
                            </strong>
                        </td>
                        <td>
                            <asp:FileUpload ID="fu_UploadFile" AllowMultiple="true" onChange="return validatefile(this)" runat="server" class="file" />
                            <asp:Label ID="listofuploadedfiles" runat="server" Font-Bold="true" Text="<br/>PDF and JPG file allowed only" ForeColor="Green" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="<br/>Invalid File!" Display="Dynamic" Font-Bold="true"
                                ValidationGroup="submit" ValidationExpression="^[^.]+([.]PDF|[.]pdf|[.]jpg|[.]JPG|[.]jpeg|[.]JPEG)$" ControlToValidate="fu_UploadFile"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="req_fu_UploadFile" runat="server" Font-Bold="true" ControlToValidate="fu_UploadFile" ValidationGroup="submit" ErrorMessage="<br/>Please Upload Life Certificate" Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top"></td>
                        <td>
                            <asp:Button ID="btn_submit" runat="server" class="button1" Text="Submit" OnClick="btn_submit_Click"
                                ValidationGroup="submit" />
                        </td>
                    </tr>
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                        ValidationGroup="submit" ShowSummary="false" HeaderText="Please fill data in correct format" />
                </table>
            </div>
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
                var filext = sExt.substring(sExt.lastIndexOf(".") + 1).toLowerCase();
                if (filext == "pdf" || filext == "jpg" || filext == "jpeg") {
                    var file_size = $('#<%=fu_UploadFile.ClientID%>')[0].files[0].size;
                if (file_size > 1000000) {
                    alert("Maximum file size limit is 1 MB.");
                    document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                    return false;
                }
            }
            else {
                alert(" '.pdf','.jpg','.jpeg' formats are allowed.");
                document.getElementById("<%=fu_UploadFile.ClientID%>").value = "";
                    return false;
                }
            }
        }
    </script>
</asp:Content>