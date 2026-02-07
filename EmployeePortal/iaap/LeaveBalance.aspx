<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true" CodeFile="LeaveBalance.aspx.cs" Inherits="EmployeePortal_LeaveBalance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="main-section">
	   <!-- pavan extra main div -->
	    <div class="main-section_inner">
		   
		   <div class="section-middle">
		      <!-- pavan extra sub-div 2 -->
		      <div class="middlecontent">
		      	<div class="heading_sectionm">
					<!-- <h5 class="hr">Leave Balance</h5> -->

		      		<h2 class="hr">Leave Balance</h2>
				<p style="font-size:14px;font-style:italic; text-align:justify"><strong>Note: </strong>Leave Balance as on 1st of the month</p>
		        </div>
		        <div class="data-table">
		        	<table class="leave-balance">
					  <tr>
					    <th>Leave Type</th>
					    <th>Deductible from</th>
					    <th>Deductible to</th>
					    <th>Entitlement (DAYS)</th>
					    <th>Remainder (DAYS)</th>
					  </tr>
					  <tr>
					    <td>Casual Leave</td>
					    <td><asp:Label ID="lblCasual_fromDate" runat="server"></asp:Label></td>
					    <td><asp:Label ID="lblCasual_todate" runat="server" ></asp:Label></td>
					    <td><asp:Label ID="lblCasual_entitle" runat="server"></asp:Label> </td>
					    <td><asp:Label ID="lblCasual_remainder" runat="server"></asp:Label> </td>
					  </tr>
					  <tr>
					    <td>Half Pay Sick Leave</td>
					    <td><asp:Label ID="lblHalf_fromDate" runat="server"></asp:Label></td>
					    <td><asp:Label ID="lblHalf_todate" runat="server" ></asp:Label></td>
					    <td><asp:Label ID="lblHalf_entitle" runat="server"></asp:Label> </td>
					    <td><asp:Label ID="lblHalf_remainder" runat="server"></asp:Label> </td>
					  </tr>
                        <tr>
					    <td>Sick Leave</td>
					    <td><asp:Label ID="lblSick_fromDate" runat="server"></asp:Label></td>
					    <td><asp:Label ID="lblSick_todate" runat="server" ></asp:Label></td>
					    <td><asp:Label ID="lblSick_entitle" runat="server"></asp:Label> </td>
					    <td><asp:Label ID="lblSick_remainder" runat="server"></asp:Label> </td>
					  </tr>
					  <tr>
					    <td>Privilege Leave - Encash</td>
					    <td><asp:Label ID="lblPriv_fromDate" runat="server"></asp:Label></td>
					    <td><asp:Label ID="lblPriv_todate" runat="server" ></asp:Label></td>
					    <td><asp:Label ID="lblPriv_entitle" runat="server"></asp:Label> </td>
					    <td><asp:Label ID="lblPriv_remainder" runat="server"></asp:Label> </td>
					  </tr>
                        <tr>
					    <td>Optional Holidays</td>
					    <td><asp:Label ID="lblOpt_fromDate" runat="server"></asp:Label></td>
					    <td><asp:Label ID="lblOpt_todate" runat="server" ></asp:Label></td>
					    <td><asp:Label ID="lblOpt_entitle" runat="server"></asp:Label> </td>
					    <td><asp:Label ID="lblOpt_remainder" runat="server"></asp:Label> </td>
					  </tr>
					</table>
		        </div>
		      </div>
		   </div>
		</div>   
	</div>
</asp:Content>

