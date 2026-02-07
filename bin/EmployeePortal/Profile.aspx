<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true" CodeFile="Profile.aspx.cs" Inherits="EmployeePortal_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="main-section">
	   <!-- pavan extra main div -->
	    <div class="main-section_inner">
		   
		   <div class="section-middle">
		      <!-- pavan extra sub-div 2 -->
		      <div class="middlecontent">
		      	<div class="heading_sectionm">
		      		<h5 class="hr">Personal Details</h5>
		        </div>
		        <h3><%--Annual Statement for the Financial Year <asp:Label ID="ddlYear" runat="server"></asp:Label>--%></h3>
		        	<div class="financial-years">
						<div class="financial-years-Wrap">
                            <div class="financial-years-detail">
							    <div>
								    <h3>Employee Id:</h3>
							    </div>
							    <div>
								    <span><asp:Label ID="lbl_employee" runat="server"></asp:Label></span>
							    </div>
						    </div>
                           <div class="financial-years-detail">
								<div>
									<h3>Name:</h3>
								</div>
								<div>
									<span><asp:Label ID="lblName" runat="server"></asp:Label></span>
								</div>
							</div>
							<div class="financial-years-detail">
								<div>
									<h3>Mobile No:</h3>
								</div>
								<div>
									<span><asp:Label ID="lbl_mobile" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<h3>Alternate Mobile No:</h3>
								</div>
								<div>
									<span><asp:Label ID="lbl_altmobile" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<h3>Primary Email:</h3>
								</div>
								<div>
									<span><asp:Label ID="lbl_email" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<h3>Alernate Email:</h3>
								</div>
								<div>
									<span><asp:Label ID="lbl_altemail" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<h3>Date of Birth:</h3>
								</div>
								<div>
									<span><asp:Label ID="lbl_birth" runat="server"></asp:Label></span>
								</div>
							</div>

							<div class="financial-years-detail">
								<div>
									<h3>Date of Retirement:</h3>
								</div>
								<div>
									<span><asp:Label ID="lbl_retirement" runat="server"></asp:Label></span>
								</div>
							</div>							
						</div>
		        	</div>
		       
		      </div>
		   </div>
                   
		</div>   
	</div>
</asp:Content>

