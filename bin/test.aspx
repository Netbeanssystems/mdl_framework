<%@ Page Language="C#" AutoEventWireup="true" CodeFile="test.aspx.cs" Inherits="work.test" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
         <asp:Label runat="server" ID="lbluser" Text="user"></asp:Label>     
            <asp:TextBox runat="server" ID="txtuser" ></asp:TextBox>
            <asp:Label runat="server" ID="lblpass" Text="pass"></asp:Label>     
            <asp:TextBox runat="server" ID="txtpass" ></asp:TextBox>
            <asp:Button  runat="server" ID="submit" Text="submit" OnClick="submit_Click"/> 
        </div>
    </form>
</body>
</html>
