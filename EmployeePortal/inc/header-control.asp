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

     <%--Added by akash--%>
<header class="site-header header-rti">
		<div class="header-top">
			<div class="logo"><a href="/">
				<img src="/Assets/images/logo.svg" alt=""></a></div>
			<%--  <p class="text-white">Heading</p>--%>
			<h2 class="text-white">Admin : MDL - <i>e</i>Connect</h2>
		</div>
	</header>
     <%--End--%>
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
      <div class="col-sm-5" style="padding-left:0;"> <img alt="MDL Logo" src="../../images/logo-english.jpg" style="width:70%;"> </div>
         
    </div>     
  </div>
     <h2 style="text-align: center; font-weight: 600; color: #35528e; margin-top: 0;">Employee Portal</h2>
</div>-->
