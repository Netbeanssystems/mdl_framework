<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true" CodeFile="PensionDetails.aspx.cs" Inherits="EmployeePortal_PensionDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>

<asp:UpdatePanel ID="updatepn2" runat="server">  
 
	<ContentTemplate>
<div class="main-section">
	   <!-- pavan extra main div -->
	    <div class="main-section_inner">
		   
		   <div class="section-middle">
		      <!-- pavan extra sub-div 2 -->
		      <div class="middlecontent">
		      	<div class="heading_sectionm">
		      		<h2 class="hr">Pension Details</h2>
		        </div>
		        <h3>Annual Statement for the Financial Year <asp:Label ID="ddlYear" runat="server"></asp:Label></h3>
		        	<div class="financial-years">
		        		<form action="/action_page.php">
						  <label for="ContentPlaceHolder1_ddl_Agency">Agency:</label>
						  <asp:DropDownList ID="ddl_Agency" runat="server" aria-live="polite" OnSelectedIndexChanged="ddl_Agency_SelectedIndexChanged" autoPostBack="true"></asp:DropDownList>
						</form>
						<div class="financial-years-Wrap">
							<div class="financial-years-detail">
								<div>
									<div>Policy No:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_Policy" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>Customer ID:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_customer" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>Joining Date:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_joiningdt" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>Opening Balance:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_opening_balance" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>Contribution:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_Contribution" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>Interest:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_Interest" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>Claims/Adj:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_claims" runat="server"></asp:Label></span>
								</div>
							</div>
							<div class="financial-years-detail">
								<div>
									<div>FM Charges:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_fmcharges" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>GST:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_GST" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<div>Closing Balance:</div>
								</div>
								<div>
									<span><asp:Label ID="lbl_Closingbalance" runat="server"></asp:Label></span>
								</div>
							</div>
						</div>
		        	</div>
		       
		      </div>
		   </div>
                   
		</div>   
	</div>
	</ContentTemplate>
   
</asp:UpdatePanel>

    

                   </ContentTemplate>
               <Triggers>
                   <asp:AsyncPostBackTrigger ControlID="ddl_Agency" EventName="SelectedIndexChanged"/>
               </Triggers>
               </asp:UpdatePanel>
			 </asp:Content>

