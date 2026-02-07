<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true" CodeFile="AddStacs.aspx.cs" Inherits="control_AddStacs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="container_16">
        <div class="thenotationbox">
            <h1>Add STACS</h1>
            <div class="grid_8">

                <div id="divSuccess" runat="server" visible="false" class="notification msgsuccess"></div>
                <div id="divError" runat="server" visible="false" class="notification msgerror"></div>
                <div id="divForm" runat="server" class="formholder">
                    <div class="fullview">
                        <ul>
                            <li>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <label class="formLabel" for="normal">Tender Category<span class="star"></span> </label>
                                        <asp:DropDownList ID="ddlCategory" runat="server"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfdtenderCategory" ControlToValidate="ddlCategory" runat="server" InitialValue="0" ErrorMessage="Please Enter Tender Category." Display="Dynamic"> </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">Notes (If Any) <span class="star"></span></label>
                                <FCKeditorV2:FCKeditor ID="txtNotes" runat="server" BasePath="~/control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/">
                                </FCKeditorV2:FCKeditor>
                            </li>
                            <li>
                                <div class="tablewrap">
                                     <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                        <ContentTemplate>
                                    <div>
                                        <asp:Label ID="lblST" runat="server" Visible="false">Standard Terms & Conditions</asp:Label>
                                    </div>
                                    <asp:GridView ID="GVST" runat="server" AutoGenerateColumns="false" Visible="false" class="classic-table">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Document Title">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtDocumentTitle" Text='<%#Eval("Document_Name") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Documemt File">
                                                <ItemTemplate>
                                                    <div class="pdfspoorty">
                                                        <asp:Label ID="lblDocument_PDF" runat="server" Text='<%#Eval("Document_PDF") %>'></asp:Label>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Remove">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Terms_id") %>'
                                                        ImageUrl="images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                        OnClick="imgbtndelete_Click" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                                </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </li>


                            <li>
                                <div class="tablewrap">
                                     <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <ContentTemplate>
                                    <div>
                                        <asp:Label ID="lblFormats" runat="server" Visible="false">Formats</asp:Label>
                                    </div>
                                    <asp:GridView ID="gvFormats" runat="server" AutoGenerateColumns="false" Visible="false" class="classic-table">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Document Title">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtFormatDocumentTitle" Text='<%#Eval("Document_Name") %>' runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Documemt File">
                                                <ItemTemplate>
                                                    <div class="pdfspoorty">
                                                        <asp:Label ID="lblFormatDocument_PDF" runat="server" Text='<%#Eval("Document_PDF") %>'></asp:Label>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Remove">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="imgbtnFormatdelete" runat="server" CommandArgument='<%# Eval("Format_Id") %>'
                                                        ImageUrl="images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                        OnClick="imgbtnFormatdelete_Click" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                             </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </li>

                            <li>
                                <div>
                                    <asp:Label ID="lblOther" runat="server" Visible="false">Other</asp:Label>
                                </div>
                                <div class="tablewrap">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="gvOthers" runat="server" AutoGenerateColumns="false" Visible="false" class="classic-table">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Document Title">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtDocumentTitle1" Text='<%#Eval("Document_Name") %>' runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Documemt File">
                                                        <ItemTemplate>
                                                            <div class="pdfspoorty">
                                                                <asp:Label ID="lblDocument_PDF1" runat="server" Text='<%#Eval("Document_PDF") %>'></asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remove">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgbtndeleteOthers" runat="server" CommandArgument='<%# Eval("Other_Id") %>'
                                                                ImageUrl="images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                                OnClick="imgbtndeleteOthers_Click" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </li>



                            <li class="thefilesupplier">
                                <label>Enter Numbers of documents you want for Standard Terms & Condition</label>
                                <asp:TextBox ID="txtNumbsers" MaxLength="2"  autocomplete="off" onkeypress="validateKeypressAllNumber()" runat="server" />
                                <asp:Button ID="btnGenerateRow" runat="server" OnClick="GenerateRows" Text="Generate Rows" />
                                <div class="tablewrap">
                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" class="classic-table">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Document Title">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Documemt File">
                                                <ItemTemplate>
                                                    <asp:FileUpload ID="fuTitleFile" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </li>
                            <li class="thefilesupplier">
                                <label>Enter Numbers of documents you want for Formats</label>
                                <asp:TextBox ID="txtNumbersforFormats" MaxLength="2"  autocomplete="off" onkeypress="validateKeypressAllNumber()" runat="server" />
                                <asp:Button ID="btnGenerateRowsForFormats" runat="server" OnClick="GenerateRowsForForamts" Text="Generate Rows" />
                                <div class="tablewrap">
                                    <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" class="classic-table">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Document Title">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTitle1" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Documemt File">
                                                <ItemTemplate>
                                                    <asp:FileUpload ID="fuTitleFile1" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </li>


                            <li class="thefilesupplier">
                                <label>Enter Numbers of other documents you want to upload</label>
                                <asp:TextBox ID="txtOthers" MaxLength="2"  autocomplete="off" onkeypress="validateKeypressAllNumber()" runat="server" />
                                <asp:Button ID="btnOthers" runat="server" OnClick="GenerateRowsOthers" Text="Generate Rows" />
                                <div class="tablewrap">
                                    <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="false" class="classic-table">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Document Title">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTitle2" placeholder="English" runat="server"></asp:TextBox>
													  <asp:TextBox ID="txttitlehindi" placeholder="Hindi" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Documemt File">
                                                <ItemTemplate>
                                                    <asp:FileUpload ID="fuTitleFile2" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </li>



                        </ul>
                    </div>
                </div>
            </div>

        </div>
        <div class="clear"></div>
        <ul class="centeredalgnbtn">
            <li>
                <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" /></li>
        </ul>
    </div>
</asp:Content>

