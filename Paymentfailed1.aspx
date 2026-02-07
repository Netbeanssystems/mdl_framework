<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Paymentfailed.aspx.cs" Inherits="Paymentfailed" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
 <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
    <style>
        @media only screen and (max-width: 800px) {
    
    /* Force table to not be like tables anymore */
	#no-more-tables table, 
	#no-more-tables thead, 
	#no-more-tables tbody, 
	#no-more-tables th, 
	#no-more-tables td, 
	#no-more-tables tr { 
		display: block; 
	}
 
	/* Hide table headers (but not display: none;, for accessibility) */
	#no-more-tables thead tr { 
		position: absolute;
		top: -9999px;
		left: -9999px;
	}
 
	#no-more-tables tr { border: 1px solid #ccc; }
 
	#no-more-tables td { 
		/* Behave  like a "row" */
		border: none;
		border-bottom: 1px solid #eee; 
		position: relative;
		padding-left: 50%; 
		white-space: normal;
		text-align:left;
	}
 
	#no-more-tables td:before { 
		/* Now like a table header */
		position: absolute;
		/* Top/left values mimic padding */
		top: 6px;
		left: 6px;
		width: 45%; 
		padding-right: 10px; 
		white-space: nowrap;
		text-align:left;
		font-weight: bold;
	}
 
	/*
	Label the data
	*/
	#no-more-tables td:before { content: attr(data-title); }
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" style="margin-top: 80px;">
    <div class="row gap-4">
          <div class="col-md-12 text-center">
          <img src="assets/images/wronglogo.png" height="80" alt="Logo" />
        </div>
        <div class="col-md-12">
            <h5 class="text-center">
                
              Thank you for your payment attempt. Unfortunately, your payment was not successful.
            </h5>
            <h5 class="text-center">
               We would like to acknowledge your payment. Please <a href="#">click here</a> to download payment receipt.
            </h5>
        </div>
        <div id="no-more-tables">
            <table class="col-md-12 table table-bordered">
        		<thead class="cf">
        			<tr>
        				<th>Order Number</th>
        				<th>Transaction No.</th>
        				<th class="numeric">Bank Payment Status</th>
        				<th class="numeric">Transaction Date and Time</th>
        				<th class="numeric">Amount</th>
        				<th class="numeric">Currency Code</th>
        				
        			</tr>
        		</thead>
        		<tbody>
        			<tr>
        				<td data-title="Code"><asp:Label ID="lblordernum" runat="server"></asp:Label></td>
        				<td data-title="Company"><asp:Label ID="lbltrannum" runat="server"></asp:Label></td>
        				<td data-title="Price" class="numeric"><asp:Label ID="lblstatus" runat="server"></asp:Label></td>
        				<td data-title="Change" class="numeric"><asp:Label ID="lbldate" runat="server"></asp:Label></td>
        				<td data-title="Change %" class="numeric"><asp:Label ID="lblamount" runat="server"></asp:Label></td>
        				<td data-title="Open" class="numeric"><asp:Label ID="lblcurrency" runat="server"></asp:Label></td>
        			
        			</tr>
        			
        		</tbody>
        	</table>
        </div>
		<h5 class="text-center">
              <asp:button ID="btnredirect" runat="server" OnClick="btnredirect_Click" class="btn btn-primary"  Text="Home Page" />
            </h5>
    </div>
  <%--  <div class="row">
        <p class="bg-success" style="padding:10px;margin-top:20px"><small><a href="http://elvery.net/demo/responsive-tables/#no-more-tables" target="_blank">Link</a> to original article</small></p>
    </div>--%>
</div>
          </form></body>
</html>
