<%@ Page Language="C#" AutoEventWireup="true"  CodeFile="Default.aspx.cs" Inherits="_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="Label1" runat="server" Text="MDL E VEndor Registration"></asp:Label>
        <asp:ImageButton ID="ImageButton1" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
    
        <asp:CalendarExtender ID="CalendarExtender1" TargetControlID="TextBox1" runat="server">
        </asp:CalendarExtender>  
        
    </div>
    </form>
</body>
</html>
