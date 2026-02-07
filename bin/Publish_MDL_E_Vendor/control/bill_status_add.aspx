<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true"
    ValidateRequest="false" CodeFile="bill_status_add.aspx.cs" Inherits="control_bill_status_add"
    Title="Bill Status :: Vendor Registration :: Mazagon Dock Limited" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Bill Status :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="../js/according.js"></script>

    <script type="text/javascript" src="../js/datepicker.js"></script>

    <!-- according menu -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="valid_box" runat="server" id="success" visible="false">
                <asp:Label ID="lbl_success" runat="server"></asp:Label>
            </div>
            <div class="error_box" runat="server" id="error" visible="false">
                <asp:Label ID="lbl_error" runat="server"></asp:Label>
            </div>
            <div class="content-grid">
                <fieldset>
                    <legend>Upload Bill </legend><span class="flRight"><a class="listbtn fr" href="bill_status_list.aspx">
                        &nbsp;</a></span>
                    <div class="clear">
                    </div>
                    <div class="clear">
                    </div>
                    <table cellspacing="0" cellpadding="5" border="0" width="100%">
                        <tbody>
                            <tr>
                                <td align="left" valign="middle" colspan="3">
                                    <div class="notes">
                                        Only .XLS files can be uploaded with max 20 MB file size.
                                        <br />
                                        Save files name as <b style="font-size:small;">vendormaster.xls</b> and sheet name as <b style="font-size:small;">vendormaster</b>.
                                        <br />
                                        Follow the XLS format as per the <a href="../writedata/vendormaster_demo.xls" 
                                            target="_blank" style="text-decoration: underline">SAMPLE FILE</a>.
                                        <br />
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" width="20%" valign="middle">
                                    Upload File
                                </td>
                                <td align="left" width="28%" valign="middle">
                                    <asp:FileUpload ID="File_Upload" runat="server" />
                                </td>
                                <td align="left" width="52%" valign="middle">
                                    <asp:Button ID="btn_submit" runat="server" Text="Upload and Save" CssClass="button"
                                        OnClick="btn_submit_Click" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </fieldset>
            </div>
        </div>
    </div>
</asp:Content>
