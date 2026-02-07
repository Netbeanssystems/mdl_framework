<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="View_notices.aspx.cs" Inherits="OnlinePortal_View_notices" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="news-wrapper">
        <strong><i class="fa fa-newspaper-o" aria-hidden="true"></i>
            <label>Notice List</label>
        </strong>
        <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
            <ItemTemplate>
                <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>' />
                <a id="hrefNoticeFile" runat="server" target="_blank">
                      <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/MDLJobPortal/images/WhatsNew.gif"/>
                    <asp:Label ID="lbl_Title" CssClass="news-title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
                <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                    Visible="false"></asp:Label>
            </ItemTemplate>
        </asp:DataList>
              <div align="center" id="div_nonews" runat="server" visible="false">
                            <label style="margin-bottom:20px;">No Notice Available </label>
                        </div>
    </div>
</asp:Content>

