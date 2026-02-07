<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true" CodeFile="Upload_File.aspx.cs" Inherits="control_Upload_File" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<link href="css/style.css" rel="stylesheet" />
      <div class="container_16">
        <div class="titlePage">
            <h2>
                Upload File
            </h2>
            <div class="clear">
            </div>
        </div>
           <div id="divSuccess" runat="server" visible="false" class="notification msgsuccess">
        </div>
          <div class="container formholder therootkeeper">
            <div class="fullview">
                <ul>
                    <li>
                        <label class="formLabel" for="normal">
                           Upload File
                        </label>
                        <asp:FileUpload ID="fu_File" runat="server"/>
                        <asp:RequiredFieldValidator ID="rfvfileuploadJobs" ControlToValidate="fu_File"
                                runat="server" ErrorMessage="<br/>Upload File" Display="Dynamic"
                                SetFocusOnError="true"> </asp:RequiredFieldValidator>
                    </li>
                   <li class="submit thsubtkppr">
                          <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CssClass="button1" />
                    </li>
                </ul>
                </div></div>
          </div>

    <style>
        #ctl00_ContentPlaceHolder1_btnSubmit {
    background: #35528e;
    margin: 0;
    padding: 10px 20px;
    color: #fff;
    font-size: 15px;
}
    </style>
</asp:Content>

