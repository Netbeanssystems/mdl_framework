var owl = $(".hero-carousal");
owl.owlCarousel({
  smartSpeed: 1000,
  items: 1,
  loop: true,
  margin: 0,
  nav: true,
  dots: true,
  autoplay:true,
  autoplayTimeout:5000,
  //autoplayHoverPause:true
});

const plax1 = document.querySelector(".hero-sec");
window.addEventListener("scroll", function() {
	let offset = window.pageYOffset;
	plax1.style.transform = "translateY(" + offset * 0.7 + "px)";
});


$('.play').on('click',function(){
  owl.trigger('play.owl.autoplay',[5000])
})
$('.stop').on('click',function(){
  owl.trigger('stop.owl.autoplay')
})
$(".owlCtrl-1 span").click(function () {
  $(".owlCtrl-1 span").removeClass("active");
  $(this).addClass("active");   
});


var owl2 = $(".vessels-carousal");
owl2.owlCarousel({
  smartSpeed: 1000,
  items: 7,
  loop: true,
  autoplay:true,
  autoplayTimeout:5000,
  margin: 10,
  nav: true,
  dots: false,
  responsive:{
    0:{items:1, stagePadding: 40},
    500:{items:3},
    769:{items:5},
    1200:{items:7}
}
});
$('.play2').on('click',function(){
  owl2.trigger('play.owl.autoplay',[5000])
})
$('.stop2').on('click',function(){
  owl2.trigger('stop.owl.autoplay')
})
$(".owlCtrl-2 span").click(function () {
  $(".owlCtrl-2 span").removeClass("active");
  $(this).addClass("active");   
});



$('.item').hover(function(e){
  var anchor = $(this).attr('data-id');
  $('.'+anchor).toggleClass('active');
})


var owl3 = $(".gallery-carousal");
owl3.owlCarousel({
  smartSpeed: 1000,
  items: 6,
  margin: 16,
  nav: true,
  dots: false,
  center:true,
  loop: true,
  autoplay:true,
  autoplayTimeout:5000,
  mouseDrag: false,
  touchDrag: false,
  responsive:{
    0:{items:1, stagePadding: 35},
    500:{items:3},
    789:{items:3},
    1201:{items:3}
}
});
$('.play3').on('click',function(){
  owl3.trigger('play.owl.autoplay',[5000])
})
$('.stop3').on('click',function(){
  owl3.trigger('stop.owl.autoplay')
})
$(".owlCtrl-3 span").click(function () {
  $(".owlCtrl-3 span").removeClass("active");
  $(this).addClass("active");   
});


var owl4 = $(".media-carousal");
owl4.owlCarousel({
  smartSpeed: 1000,
  items: 1,
  loop: true,
  margin: 0,
  nav: false,
  dots: true,
  autoplay:true,
  autoplayTimeout:5000
});
$('.play4').on('click',function(){
  owl4.trigger('play.owl.autoplay',[5000])
})
$('.stop4').on('click',function(){
  owl4.trigger('stop.owl.autoplay')
})
$(".owlCtrl-4 span").click(function () {
  $(".owlCtrl-4 span").removeClass("active");
  $(this).addClass("active");   
});


var owl5 = $(".logo-carousal");
owl5.owlCarousel({
  smartSpeed: 1000,
  items: 6,
  margin: 16,
  nav: true,
  dots: false,
  autoplay:true,
  autoplayTimeout:5000,
  loop: true,
  responsive:{
    0:{items:1, stagePadding: 50},
    500:{items:5},
    1199:{items:7},
}
});
$('.play5').on('click',function(){
  owl5.trigger('play.owl.autoplay',[5000])
})
$('.stop5').on('click',function(){
  owl5.trigger('stop.owl.autoplay')
})
$(".owlCtrl-5 span").click(function () {
  $(".owlCtrl-5 span").removeClass("active");
  $(this).addClass("active");   
});


$(document).ready(function(){
  $('.news').easyTicker({
    visible: 2,
    controls: {
      toggle: '.bttest',
  },
  });
  $(".bttest").click(function () {
    $(".bttest").removeClass("active");
    $(this).addClass("active");   
});
});


$(document).ready(function(){
  $('.news2').easyTicker({
    visible: 3,
    controls: {
      toggle: '.bttest2',
  },
  });
  $(".bttest2").click(function () {
    $(".bttest2").removeClass("active");
    $(this).addClass("active");   
});
});


// $(document).ready(function() {
//   $('.image-link').magnificPopup({type:'image'});
// });

$('.image-link').magnificPopup({
  type: 'image',
  closeOnContentClick: true,
  //closeBtnInside: false,
  fixedContentPos: true,
  mainClass: 'mfp-no-margins mfp-with-zoom', // class to remove default margin from left and right side
  image: {
    verticalFit: true
  },
  zoom: {
    enabled: true,
    duration: 300 // don't foget to change the duration also in CSS
  }
});

// -----------------------------------------------------------------



// $('#selector1').lightGallery({
//   selector: '.video-slide-single',
//   subHtmlSelectorRelative: true
// });


// AOS.init({
//   delay: 100,
//   duration: 1000,
//   disable: function() {
//     var maxWidth = 800;
//     return window.innerWidth < maxWidth;
//   },
//   once: true,
// });


$(window).scroll(function(){
  var sticky = $('.nav-holder'),
  scroll = $(window).scrollTop();
  if (scroll >= 100) sticky.addClass('fixed');
  else sticky.removeClass('fixed');
});


$(".site-nav ul li a").each(function(){
  if($(this).parent().find('ul').length > 0){
   $(this).parent().prepend('<span class="subDropAlt"></span>');
   $(this).parent().addClass('has-sub');
  }else{
  }
});

$('.subDropAlt').click(function(){
  $(this).parent().find('> ul').slideToggle();
});


$('.mobClick1').click(function() {
  $(this).toggleClass('open');
  $('.site-nav').toggleClass('act');
});

$('.mobClick2').click(function() {
  $(this).toggleClass('open');
  $('.header-top-right').toggleClass('act');
});
