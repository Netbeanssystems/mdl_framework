<%@ Page Language="C#" AutoEventWireup="true" CodeFile="JSHashTestPage.aspx.cs" Inherits="JSHashTestPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.7.0/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/crypto-js/4.1.1/crypto-js.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label runat="server" ID="lbluser" Text="Hash From C#"></asp:Label>     
            <asp:TextBox runat="server" ID="txtuser" TextMode="MultiLine" ></asp:TextBox>
            <asp:Label runat="server" ID="lblpass" Text="Hash From JS"></asp:Label>     
            <asp:TextBox runat="server" ID="txtpass" TextMode="MultiLine"></asp:TextBox>
        </div>
    </form>
</body>
    
</html>
<script>
    $(document).ready(function () {
        var hash = CryptoJS.SHA512("Admin#123");
        $("#txtpass").val(hash.toString(CryptoJS.enc.Hex));
    });
</script>