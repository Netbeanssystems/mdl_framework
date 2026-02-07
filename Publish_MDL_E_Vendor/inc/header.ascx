<%@ Control Language="C#" AutoEventWireup="true" CodeFile="header.ascx.cs" Inherits="inc_header" %>
<div id="header">
       <%--Added by akash--%>
<header class="site-header header-rti">
 <link rel="stylesheet" href="../assets/css/custom.css" type="text/css">
		<div class="header-top">
			<div class="logo"><a href="http://www.mazdock.com/"  >
				<img src="/Assets/images/logo.svg" alt="Official Website of Mazagon Dock Shipbuilders Limited, Ministry of Defence, Government of India Undertaking Shipbuilders to the nation."></a></div>
			<%--  <p class="text-white">Heading</p>--%>
			<h2 class="text-white"> Official Website of Mazagon Dock Shipbuilders Limited</h2>
		</div>
	</header>
     <%--End--%>
    <div id="header-inner">
       <%-- <div class="header-left">
           <img src="images/logo.jpg" alt="Official Website of Mazagon Dock Shipbuilders Limited, Ministry of Defence, Government of India Undertaking Shipbuilders to the nation." />
        </div>--%>
          
        <div class="header-right-1">
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                <tr id="trVendor" runat="server" visible="false">
                    <td width="19%" align="right" valign="middle">
                        Vendor Code&nbsp;&nbsp; </td>
                    <td width="20%" align="left" valign="middle">
                        <strong>:
                        <asp:Label ID="lbl_vendor_code" runat="server"></asp:Label>
                  </strong>                  </td>
                    <td width="15%" align="right" valign="middle">Vendor Name&nbsp;&nbsp;</td>
                    <td align="left" valign="middle"><strong>:&nbsp;
                        <asp:Label ID="lbl_vendor_name" runat="server"></asp:Label>
                    </strong> </td>
                </tr>
          </table>
        </div>
    </div>
</div>
