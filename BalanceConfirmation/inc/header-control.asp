<script type="text/javascript">
$(function(){
	var pathName = window.location.pathname;
	var pathName1 = pathName.split('/');
	var pathName1length = pathName1.length;
	for(i=0;i<pathName1length;i++){
		var j = parseInt(i+1);
		if(pathName1.length==j){
			//alert();
			$('#nav > .jqueryslidemenu > ul li').each(function(){
				var getAnchorlink = $(this).children('a').attr('href');
				if(getAnchorlink==pathName1[i]){
					$(this).children('a').addClass('active').parents('li').addClass('active');
				}
			});
		}
	}
});
</script>
<!--<div id="header">
  <div class="topHeader">
    <div class="container_16">
      <div class="grid_8">
        <div class="topHeaderMenu">
          <br />
        </div>
      </div>
    </div>
    <div class="clear"></div>
  </div>
  <div id="header-inner">
    <div class="container_16">
      <div class="col-sm-5" style="text-align:center;"><a href="http://www.mazagondock.in/"> <img alt="MDL Logo" src="../../images/logo-english.jpg"></a>  </div>
      <div class="col-sm-7"><h2>Mazagon Dock Shipbuilders Limited</h2>
            <h6 style="margin-left:6%"> Vendor Online Balance Confirmation System</h6>
      </div>
    </div>
  </div>
</div>-->

     <%--Added by akash--%>
<header class="site-header header-rti">
		<div class="header-top">
			<div class="logo"><a href="/">
				<img src="/admin/img/logo.png?v=C8UgA3ReryKSGWrgStXTRFGTMPK6C8ZrgZy65RE-YDk" alt="MDL"></a></div>
			<%--  <p class="text-white">Heading</p>--%>
			<h2 class="text-white" align="center">Vendor Online Balance Confirmation System</h2>
		</div>
	</header>
     <%--End--%>
