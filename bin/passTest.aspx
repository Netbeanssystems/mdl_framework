<%@ Page Language="C#" AutoEventWireup="true" CodeFile="passTest.aspx.cs" Inherits="work.passTest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
           <asp:TextBox ID="txt_username" runat="server" class="input_field inputform form-control" placeholder=" Username" TabIndex="1"></asp:TextBox>
           <asp:TextBox ID="password" runat="server" class="input_field inputform form-control" placeholder="password" TabIndex="1"></asp:TextBox>
            <asp:Button  runat="server" Text="submit" ID="sub_btn" OnClick="sub_btn_Click"/>

        </div>
    </form>
</body>
</html>
