<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Documents.aspx.cs" Inherits="MDLJobPortal2016_control_Documents" %>
  
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Degree :: Job Portal :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
   
    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>

    <script src="../js/jquery-1.5.1.min.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>

    <script type="text/javascript">
 $(document).ready(function(e){

     $("#btn_submit").click(function(e){
    
     var i=0;
      $("#form1 input[type=text]").each(function() {
                       
                        var p = $(this).val();
                        if (p.match(/([\<])([^\>]{1,})*([\>])/i) != null) {
                            i = i + 1;
                            $(this).val('');
                        }

                    });
                    if (i > 0) {
                        alert("Html Tags not Allowed");
                        e.preventDefault();
                    }
     
     });
 });
 
    </script>

    <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            // Added as ASPX uses SPAN for checkbox

            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;

            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    //elm[i].click();

                    if (elm[i].checked != xState)
                        elm[i].click();
                    //elm[i].checked=xState;

                }
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <!--#include file="../inc/header-control.asp" -->
    <!--#include file="../inc/menu-control.asp" -->
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">
                        Division</div>
                    <div class="content-grid">
                        <fieldset>
                            <legend>Add</legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="20%" align="right" valign="top">
                                        Enter Documents <span class="star">*</span>
                                    </td>
                                    <td width="55%" align="left" valign="top">
                                        <asp:TextBox ID="txt_documents" runat="server" MaxLength="50" class="width460"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="a"
                                            ControlToValidate="txt_documents" ErrorMessage="Please enter division name">*</asp:RequiredFieldValidator>
                                        <br />
                                        <br />
                                    </td>
                                    <td align="left" valign="top">
                                        <asp:Button ID="btn_submit" class="button" runat="server" Text="Add" ValidationGroup="a"
                                            OnClick="btn_submit_Click" />
                                        <asp:HiddenField ID="hf_deg_id" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <div align="center">
                            <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
                            <br />
                            <br />
                            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                        </div>
                        <fieldset id="datetails" runat="server">
                            <legend>List</legend>
                            <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub"
                                Text="Approve" OnClick="btn_approve_Click" />
                            &nbsp;
                            <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub"
                                Text="Block" OnClick="btn_block_Click" />
                            &nbsp;
                            <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub"
                                Text="Delete" OnClick="btn_delete_Click" />
                            <br />
                            <asp:GridView ID="gd_degree_list" runat="server" Width="100%" border="0" CellSpacing="0"
                                CellPadding="0" CssClass="table-list" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                                OnRowDataBound="gd_degree_list_RowDataBound" OnRowCommand="gd_degree_list_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>                                          
                                            <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document Name" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_document_name" runat="server" Text='<%#Eval("document_name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     
                                    <asp:TemplateField HeaderText="Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("status") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Id")%>'
                                                CommandName="Modify"> Edit</asp:LinkButton>
                                            <%--  <a href="degree.aspx?id=<%# Eval("id")%>">Edit</a>--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="left" valign="top">
                                        <asp:Button ID="btn_approve1" runat="server" CausesValidation="false" class="button-sub"
                                            Text="Approve" OnClick="btn_approve_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_block1" runat="server" CausesValidation="false" class="button-sub"
                                            Text="Block" OnClick="btn_block_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub"
                                            Text="Delete" OnClick="btn_delete_Click" />
                                    </td>
                                    <td align="right" valign="middle">
                                        <div class="table_pagination">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                                                            OnClick="lbtnFirst_Click">First</asp:LinkButton>
                                                        <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                                                            OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton>
                                                    </td>
                                                    <td>
                                                        <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                            OnItemDataBound="dlPaging_ItemDataBound">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                                    CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:DataList>
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                                            OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                                        <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                                            OnClick="lbtnLast_Click">Last</asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                        <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                        <asp:ValidationSummary ID="ValidationSummary1" ValidationGroup="a" runat="server"
                            ShowMessageBox="True" ShowSummary="False" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!--#include file="../inc/footer.asp" -->
    </form>
</body>
</html>