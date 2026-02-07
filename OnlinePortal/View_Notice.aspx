<%@ Page Language="C#" AutoEventWireup="true" CodeFile="View_Notice.aspx.cs" Inherits="OnlinePortal_View_Notice" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width" />
  <title>MDL Retired Executive :: Mazagon Dock Shipbuilders Limited</title>
    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <%--<script src="js/jquery-1.5.1.min.js" type="text/javascript"></script>--%>
    <script type="text/javascript">
        $(function () {
            $('#dlNewsAdmin > span:odd').addClass('odd');
        });
    </script>
</head>
<body>
    <!--#include file="inc/header.asp" -->

    <div class="row">
    <div class="container_16">
        <div class="col-md-12 col-sm-12 col-xs-12">

    <form id="form1" runat="server">
        <div id="main-content">
            <div id="main-content-inner" style="padding: 40px 0 25px;">
               <asp:Label runat="server" Font-Size="X-Large" Font-Bold="true" CssClass="lbl_align_center"></asp:Label> 
                <div class="news-wrapper" style="margin-top: 10px;">
                    <strong><i class="fa fa-newspaper-o" aria-hidden="true"></i>
                        <label>News</label>
                    </strong>
                    <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                            <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>' />
                            <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/MDLJobPortal/images/WhatsNew.gif" Class="whatsnew" />
                            <a id="hrefNoticeFile" runat="server" target="_blank">
                                <asp:Label ID="lbl_Title" CssClass="news-title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
                            <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                                Visible="false"></asp:Label>
                        </ItemTemplate>
                    </asp:DataList>
                    <div align="center" id="div_nonews" runat="server" visible="false">
                        <label style="margin-bottom: 20px;">No Notice Available </label>
                    </div>
                </div>
            </div>
        </div>
    </form>
        </div>
    </div>
</div> 
    <!--#include file="inc/footer.asp" -->
</body>
</html>
