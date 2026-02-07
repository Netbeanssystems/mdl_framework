<!--<footer class="footer_section">
	<div id="sectfoot_wrap">
	   <div id="sectfoot">
	      <div class="foot">
	         <p>Copyright @ 2021 Mazgaon Dock Shipbuilders Limited, ALL Rights Reserved</p>
	      </div>
	      <div class="rfoot">
	         <a href=""> <img class="logo" src="images/ikf_logo.png"> </a>
	      </div>
	   </div>
	</div>
</footer>-->
     <%--Added by akash--%>
  <footer class="site-footer">
    
    <div class="footer-bottom">
      <div class="container">
        <div class="footer-bottom-main">
          <div class="row">
            <div class="col-lg-12">
              <p class="text-center">Copyright © 2022MDL. All Rights Reserved.</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </footer>
 <script src="https://code.jquery.com/jquery-3.6.1.min.js"></script>
  <script src="assets/js/owl.carousel.min.js"></script>
  <script src="assets/js/jquery.easy-ticker.min.js"></script>
  <script src="assets/js/jquery.magnific-popup.min.js"></script>
  <script src="assets/js/custom.js"></script>
     <%--End--%>

<script type="text/javascript">
jQuery(document).ready(function(){
	jQuery('ul.navbar_hamburger li.hamburgerli span.hamburger').click(function(){
		jQuery('.header_inner .navbar ul.navbar_ul').toggleClass('opennav');
		jQuery(this).toggleClass('hamburgeron');
	});
})
</script>

<script type="text/javascript">
  jQuery(document).ready(function(){
    jQuery('.header_inner .navbar ul.navbar_ul li').click(function(){
		 jQuery('.header_inner .navbar ul.navbar_ul li').removeClass("active");
		 jQuery(this).addClass("active");
	});
  });
</script>