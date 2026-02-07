<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true"
	CodeFile="PensionDetails.aspx.cs" Inherits="EmployeePortal_PensionDetails" %>

	<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
		<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
			<cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
			<asp:UpdatePanel ID="updatepanel1" runat="server">
				<ContentTemplate>



					<head runat="server">
						<style>
							body {
								font-size: 1rem;
								margin: 0;
								padding: 1rem;
								box-sizing: border-box;
								line-height: 1.5;
							}

							form,
							.main-section,
							.main-section_inner,
							.section-middle,
							.middlecontent,
							.financial-years-Wrap {
								width: 100%;
								max-width: 100%;
								padding: 1rem;
								box-sizing: border-box;
								overflow-x: auto;
							}

							label,
							select,
							h1,
							h2,
							h3,
							span {
								font-size: 1rem;
								width: 100%;
								display: block;
								box-sizing: border-box;
							}

							.dropdown-container {
								width: 100%;
								margin-bottom: 1rem;
							}

							select {
								width: 100%;
								max-width: 100%;
								padding: 0.5rem;
								font-size: 1rem;
							}

							.financial-years-detail {
								display: flex;
								flex-direction: row;
								justify-content: space-between;
								flex-wrap: wrap;
								gap: 0.5rem;
								margin-bottom: 0.75rem;
							}

							.financial-years-detail>div {
								flex: 1 1 45%;
								min-width: 120px;
							}

							@media screen and (max-width: 600px) {

								h1,
								h2,
								h3 {
									font-size: 1.2rem;
								}

								label,
								select,
								span {
									font-size: 1rem;
								}

								.financial-years-detail {
									flex-direction: column;
								}

								.financial-years-detail>div {
									flex: 1 1 100%;
								}
							}


							@media screen and (max-width: 320px),
							screen and (max-height: 256px) {
								body {
									font-size: 0.9rem;
								}

								form {
									padding: 0.2rem;
								}

								label,
								select {
									font-size: 0.9rem;
								}
							}
						</style>


					</head>








					<div class="main-section">
						<!-- pavan extra main div -->
						<div class="main-section_inner">

							<div class="section-middle">
								<!-- pavan extra sub-div 2 -->
								<div class="middlecontent">
									<div class="heading_sectionm">
										//ed
										<!-- <h5 class="hr">Pension Details</h5> -->
										<h1 class="hr">Pension Details</h1>

									</div>
									<!-- <h3>Annual Statement for the Financial Year <asp:Label ID="ddlYear" runat="server"></asp:Label></h3> -->
									<h2>Annual Statement for the Financial Year <asp:Label ID="ddlYear" runat="server">
										</asp:Label>
									</h2>

									<div class="financial-years">


										<form id="form1" runat="server">
											<div class="dropdown-container">
												<label for="ddl_Agency">Agency:</label>
												<asp:DropDownList ID="ddl_Agency" runat="server" AutoPostBack="true"
													CssClass="responsive-dropdown"
													OnSelectedIndexChanged="ddl_Agency_SelectedIndexChanged">
												</asp:DropDownList>
											</div>
										</form>

										<!-- <form action="/action_page.php">
						  <label for="cars">Agency:</label>
						  <asp:DropDownList ID="ddl_Agency" runat="server" OnSelectedIndexChanged="ddl_Agency_SelectedIndexChanged" autoPostBack="true"></asp:DropDownList>
						</form> -->
										<!-- <div class="financial-years-Wrap">
											<div class="financial-years-detail">
												<div>
													<h3>Policy No:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_Policy" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>Customer ID:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_customer" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>Joining Date:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_joiningdt" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>Opening Balance:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_opening_balance" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>Contribution:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_Contribution" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>Interest:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_Interest" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>Claims/Adj:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_claims" runat="server"></asp:Label>
													</span>
												</div>
											</div>
											<div class="financial-years-detail">
												<div>
													<h3>FM Charges:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_fmcharges" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>GST:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_GST" runat="server"></asp:Label>
													</span>
												</div>
											</div>

											<div class="financial-years-detail">
												<div>
													<h3>Closing Balance:</h3>
												</div>
												<div>
													<span>
														<asp:Label ID="lbl_Closingbalance" runat="server"></asp:Label>
													</span>
												</div>
											</div>
										</div> -->




										<div class="financial-years-Wrap" aria-live="polite">
											<dl class="financial-years-detail">
												<dt>Policy No:</dt>
												<dd><asp:Label ID="lbl_Policy" runat="server"></asp:Label></dd>
										
												<dt>Customer ID:</dt>
												<dd><asp:Label ID="lbl_customer" runat="server"></asp:Label></dd>
										
												<dt>Joining Date:</dt>
												<dd><asp:Label ID="lbl_joiningdt" runat="server"></asp:Label></dd>
										
												<dt>Opening Balance:</dt>
												<dd><asp:Label ID="lbl_opening_balance" runat="server"></asp:Label></dd>
										
												<dt>Contribution:</dt>
												<dd><asp:Label ID="lbl_Contribution" runat="server"></asp:Label></dd>
										
												<dt>Interest:</dt>
												<dd><asp:Label ID="lbl_Interest" runat="server"></asp:Label></dd>
										
												<dt>Claims/Adj:</dt>
												<dd><asp:Label ID="lbl_claims" runat="server"></asp:Label></dd>
										
												<dt>FM Charges:</dt>
												<dd><asp:Label ID="lbl_fmcharges" runat="server"></asp:Label></dd>
										
												<dt>GST:</dt>
												<dd><asp:Label ID="lbl_GST" runat="server"></asp:Label></dd>
										
												<dt>Closing Balance:</dt>
												<dd><asp:Label ID="lbl_Closingbalance" runat="server"></asp:Label></dd>
											</dl>
										</div>
										
									</div>

								</div>
							</div>

						</div>
					</div>
				</ContentTemplate>
				<Triggers>
					<asp:AsyncPostBackTrigger ControlID="ddl_Agency" EventName="SelectedIndexChanged" />
				</Triggers>
			</asp:UpdatePanel>
		</asp:Content>