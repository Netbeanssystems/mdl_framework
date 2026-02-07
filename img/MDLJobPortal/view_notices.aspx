<%@ Page Language="C#" AutoEventWireup="true" CodeFile="view_notices.aspx.cs" Inherits="MDLJobPortal2016_view_notices" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>View Notices :: Job Portal :: Mazagon Dock Limited</title>
    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        #header
        {
            border-bottom: 5px solid #35528e;
        }
        .news-wrapper{ width: 100%; position: static; padding: 0; border-bottom: 0; }
        .news-wrapper > strong{ margin: 0; padding-left: 20px; text-align: left; }
    </style>
    <script src="js/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $('#dlNewsAdmin > span:odd').addClass('odd');
        });
    </script>
</head>
<body>
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
    <div id="main-content">
        <div id="main-content-inner" style="padding: 60px 0 25px;">
            <div class="news-wrapper">
                <strong><i class="fa fa-newspaper-o" aria-hidden="true"></i> <label>News</label> </strong>
                <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                    <ItemTemplate>
                        <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                        <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>' />
                        <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/MDLJobPortal/images/WhatsNew.gif" Class="whatsnew" />
                        <a id="hrefNoticeFile" runat="server" target="_blank">
                            <asp:Label ID="lbl_Title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
                        <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                            Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:DataList>
            </div>
        </div>
    </div>
    </form>
    <!--#include file="inc/footer.asp" -->
</body>
</html>
