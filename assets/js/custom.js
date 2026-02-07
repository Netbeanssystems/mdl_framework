document.querySelectorAll('.col-6').forEach(el => {
    el.classList.remove('col-6');
    el.classList.add('col-lg-6');
}); 
document.querySelectorAll('.col-5').forEach(el => {
    el.classList.remove('col-5');
    el.classList.add('col-lg-5');
}); 
document.querySelectorAll('.col-4').forEach(el => {
    el.classList.remove('col-4');
    el.classList.add('col-lg-4');
});  

document.addEventListener('DOMContentLoaded', function () {
// document.querySelectorAll('.title-grid').forEach(el => {
//   const tag = el.closest('.container_16') ? 'h2' : 'h1';
//   const newEl = document.createElement(tag);
//   newEl.className = el.className;
//   newEl.innerHTML = el.innerHTML;
//   Array.from(el.attributes).forEach(attr => {
//     if (attr.name !== 'class') {
//       newEl.setAttribute(attr.name, attr.value);
//     }
//   });
//   el.parentNode.replaceChild(newEl, el);
// });

$(".title-grid").each(function() {
  $(this).replaceWith("<h2 class='title-grid'>" + $(this).html() + "</h2>");
});
   if ($("html").attr("xmlns")) {
    $("html").removeAttr("xmlns").attr("lang", "en");
}
});


const tables = document.querySelectorAll("table");
if (tables.length > 0) {
  tables.forEach(table => {
    table.setAttribute("role", "presentation");
  });
}
document.querySelectorAll('.whatsnew').forEach(function(el) {
  el.setAttribute('alt', 'New update');
});


document.querySelectorAll('.colored-table').forEach(function(table) {
  var wrapper = document.createElement('div');
  wrapper.classList.add('table-responsive', 'tableCustom');
  table.parentNode.insertBefore(wrapper, table);
  wrapper.appendChild(table);
});

var owl = $(".hero-carousal");
if (owl.length) {
  owl.owlCarousel({
    smartSpeed: 1000,
    items: 1,
    loop: true,
    margin: 0,
    nav: true,
    dots: true,
    autoplay: true,
    autoplayTimeout: 5000
    // autoplayHoverPause: true
  });
}

document.querySelectorAll('.aspNetDisabled.active').forEach(el => {
  el.setAttribute('aria-current', 'page');
});

const plax1 = document.querySelector(".hero-sec");
if (plax1) {
  window.addEventListener("scroll", function() {
    let offset = window.pageYOffset;
    plax1.style.transform = "translateY(" + offset * 0.7 + "px)";
  });
}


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
if (owl2.length) {
  owl2.owlCarousel({
    smartSpeed: 1000,
    items: 7,
    loop: true,
    autoplay: true,
    autoplayTimeout: 5000,
    margin: 10,
    nav: true,
    dots: false,
    responsive: {
      0: { items: 1, stagePadding: 40 },
      500: { items: 3 },
      769: { items: 5 },
      1200: { items: 7 }
    }
  });
}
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
if (owl3.length) {
  owl3.owlCarousel({
    smartSpeed: 1000,
    items: 6,
    margin: 16,
    nav: true,
    dots: false,
    center: true,
    loop: true,
    autoplay: true,
    autoplayTimeout: 5000,
    mouseDrag: false,
    touchDrag: false,
    responsive: {
      0: { items: 1, stagePadding: 35 },
      500: { items: 3 },
      789: { items: 3 },
      1201: { items: 3 }
    }
  });
}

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
if (owl4.length) {
  owl4.owlCarousel({
    items: 1,
    loop: true,
    margin: 0,
    nav: false,
    dots: true,
    smartSpeed: 1000,
    autoplay: true,
    autoplayTimeout: 5000
  });
}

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
if (owl5.length){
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
}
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

$(document).ready(function() {
  if ($('.news').length) {
    $('.news').easyTicker({
      visible: 2,
      controls: {
        toggle: '.bttest'
      }
    });

    $('.bttest').on('click', function() {
      $('.bttest').removeClass('active');
      $(this).addClass('active');
    });
  }

  if ($('.news2').length) {
    $('.news2').easyTicker({
      visible: 3,
      controls: {
        toggle: '.bttest2'
      }
    });

    $('.bttest2').on('click', function() {
      $('.bttest2').removeClass('active');
      $(this).addClass('active');
    });
  }
});

 
if ($('.image-link').length) {
  $('.image-link').magnificPopup({
    type: 'image',
    closeOnContentClick: true,
    fixedContentPos: true,
    mainClass: 'mfp-no-margins mfp-with-zoom',
    image: {
      verticalFit: true
    },
    zoom: {
      enabled: true,
      duration: 300
    }
  });
}  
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

// ======================
// module page 

document.querySelectorAll('#main-content-inner  .container .row  .col-lg-6 p').forEach(p => {
  // Check if the text starts with *
  if (p.textContent.trim().startsWith('*')) {
    const text = p.innerHTML.trim();
    
    // Move the asterisk to a span
    const updatedHTML = text.replace('*', '<span class="redap">*</span>');
    p.innerHTML = updatedHTML;
  }
});

document.querySelectorAll(' .header-top > h2 , .header-top > p').forEach(el => {
  const h1 = document.createElement('h1'); 
  h1.className = el.className; 
  h1.innerHTML = el.innerHTML; 
  Array.from(el.attributes).forEach(attr => {
    if (attr.name !== 'class') {
      h1.setAttribute(attr.name, attr.value);
    }
  }); 
  el.parentNode.replaceChild(h1, el);
});

const secondsEl = document.getElementById('seconds');
if (secondsEl) {
  secondsEl.setAttribute('aria-live', 'polite');
  secondsEl.setAttribute('role', 'alert');
}
 
function updateAriaSelected() {
  document.querySelectorAll('select').forEach(select => {
    Array.from(select.options).forEach(option => {
      if (option.selected) {
        option.setAttribute('aria-selected', 'true');
      } else {
        option.setAttribute('aria-selected', 'false');
      }
    });
  });
}
updateAriaSelected();

function attachAriaHandler() {
  const selectEl = document.getElementById('rbtn_DPSU_Vendor');
  if (!selectEl) return;

  const setAriaSelected = () => {
    const options = selectEl.options;
    for (let i = 0; i < options.length; i++) {
      options[i].setAttribute('aria-selected', 'false');
    }
    options[selectEl.selectedIndex].setAttribute('aria-selected', 'true');
  };

  setAriaSelected();
  selectEl.removeEventListener('change', setAriaSelected); 
  selectEl.addEventListener('change', setAriaSelected);
} 

document.addEventListener('DOMContentLoaded', attachAriaHandler);

if (typeof Sys !== 'undefined' && Sys.Application && Sys.Application.add_load) {
  Sys.Application.add_load(attachAriaHandler);
} 

document.querySelectorAll('.accordian-heading').forEach(el => {
  const span = document.createElement('span');
  span.className = el.className;
  span.innerHTML = el.innerHTML; 
  Array.from(el.attributes).forEach(attr => {
    if (attr.name !== 'class') {
      span.setAttribute(attr.name, attr.value);
    }
  }); 
  el.parentNode.replaceChild(span, el);
});

document.querySelectorAll('#captcha img , #UP1 img , #Image1').forEach(imgs => {
  if (imgs.tagName.toLowerCase() === 'img') {
    imgs.setAttribute('alt', 'verification code enter the code shown in the image');
  }
});

document.querySelectorAll('.captchabtn').forEach(el => {
  el.setAttribute('alt', 'Refresh Captcha');
  
});
 
document.querySelectorAll('select').forEach(select => {
  select.addEventListener('change', updateAriaSelected);
});

$(".header-top .logo img").attr({
  alt: "Official Website of Mazagon Dock Shipbuilders Limited, Ministry of Defence, Government of India Undertaking — Shipbuilders to the Nation.",
  title: "Official Website of Mazagon Dock Shipbuilders Limited"
});


  const Emimg = document.querySelectorAll('img'); 
  Emimg.forEach(img => { 
    if (!img.hasAttribute('alt')) { 
      img.setAttribute('alt', ''); 
    }
  });

   const currentUrl = window.location.href.split(/[?#]/)[0]; 
  $('.site-nav li').removeClass('active');
  $('.site-nav li a').removeAttr('aria-current');
  $('.site-nav li a').each(function () {
    const linkUrl = this.href.split(/[?#]/)[0];
    if (linkUrl === currentUrl) { 
      $(this).attr('aria-current', 'page');
      $(this).parent('li').addClass('active');
    }
  });

  const heading = document.querySelector('.heading_sectionm > h5');
if (heading) {
  const newHeading = document.createElement('h2');
  newHeading.innerHTML = heading.innerHTML; 
  for (const attr of heading.attributes) {
    newHeading.setAttribute(attr.name, attr.value);
  }

  heading.replaceWith(newHeading);
}

$('input[type="submit"], input[type="button"]').attr({
  role :"button",
  tabindex:"0"
});

$("ul.jt-menu li:has(ul)").attr("tabindex", "0");
$('.errorSpan, #ContentPlaceHolder1_ShowMsg a').attr({
  role: "status",
  "aria-live": "polite",
  "aria-atomic": "true"
});

$("a:not([href])").attr({
  role: "link",
  href:'#'
})
 
  // $(".jt-menu > li:has(> ul) > a, .jt-menu > li > ul > li:has(> ul) > a").each(function () {
    //   $(this).next("ul").hide();  
    // });
    
  //   $('.jt-menu > li:has(> ul) > a , .jt-menu > li > ul > li:has(> ul) > a').attr("aria-expanded", "false");
  //   $(".jt-menu > li:has(> ul) > a , .jt-menu > li > ul > li:has(> ul) > a").on("click", function (e) {
  //   var isExpanded = $(this).attr("aria-expanded") === "true";
  //   $(this).attr("aria-expanded", !isExpanded);
  //   $(this).parent().find('ul').slideToggle()
  //   e.preventDefault();  
  // });  
  $('.jt-menu > li:has(> ul) > a, .jt-menu > li > ul > li:has(> ul) > a').attr("aria-expanded", "false");

$(".jt-menu > li:has(> ul) > a, .jt-menu > li > ul > li:has(> ul) > a").on("click", function (e) {
    e.preventDefault();
    const $this = $(this);
    const $submenu = $this.parent().find('ul').first();

    if ($submenu.is(':visible')) {
        $submenu.slideUp(200, function () {
            $this.attr("aria-expanded", "false");
        });
    } else {
        $submenu.slideDown(200, function () {
            $this.attr("aria-expanded", "true");
        });
    }
});

$("#ContentPlaceHolder1_ShowMsg a , .Column >span , .ShowMsg").attr({
  "aria-live" :"polite",
  "role" :"status"
});
$("#ContentPlaceHolder1_lbl_success").attr({
  "aria-live" :"polite",
  "role" :"status",
  "aria-atomic" :"true"
});
  
// async function 
async function waitForElement(selector, timeout = 5000) {
  const pollInterval = 100;
  const endTime = Date.now() + timeout;

  return new Promise((resolve, reject) => {
    const check = () => {
      const element = document.querySelector(selector);
      if (element) {
        resolve(element);
      } else if (Date.now() < endTime) {
        setTimeout(check, pollInterval);
      } else {
        reject(new Error(`Element ${selector} not found within timeout`));
      }
    };
    check();
  });
}

(async function () {
  try {
    await waitForElement(".jqueryslidemenu li.active a");
    $(".jqueryslidemenu li.active a").attr("aria-current", "page");
  } catch (e) {
    console.warn(e.message);
  }
})();
// $('.classic-table').parent().addClass("table-responsive");
$(".stepmenu li .current").each(function () {
  $(this).attr("aria-current", "step");
});
$("input.add").attr("alt" , "Add New Product");

$('#gvVendorDocuments img[src$="Yes.png"]').attr("alt", "Uploaded successfully");
$('#gvVendorDocuments img[src$="No.png"]').attr("alt", "Rejected uploaded file");
$('#gvVendorDocuments img[src$="pdf_icon.png"]').attr("alt", "View PDF file");
$('#gvVendorDocuments img[src$="icon_delete.jpg"]').attr("alt", "Remove PDF file");
$('#gvVendorDocuments input[type="file"]').attr("aria-label", "Upload file");
$('head').prepend('<meta name="viewport" content="width=device-width, initial-scale=1.0">');
$('.classic-table').wrap('<div class="table-responsive customTable"></div>');

$("#gvVendorDocuments tr").each(function() { 
    var labelText = $(this).find("td:nth-child(2) span").text().trim(); 
    if(labelText) {
        $(this).find("td:nth-child(3) input[type='file']").attr("aria-label", "Upload file for " + labelText);
    }
});


$('.progress-bar li').each(function () {
  const text = $(this).text().trim();
  $(this).attr('aria-label', text);
  if ($(this).hasClass('activetab')) {
    $(this).attr('aria-current', 'step');
  }
});
$('input[src$="/refresh_new.png"]').each(function () {
  if (!$(this).attr('alt')) {
    $(this).attr('alt', 'Refresh verification code.');
  }
});
$("#txt_login_verify").attr('tabindex' , '0');

$('.table_pagination a').each(function() {
  var pageNo = $(this).text().trim();
  if($.isNumeric(pageNo)) {
    $(this).attr('aria-label','Page ' + pageNo);
  }
});

// pagination 

$('.table_pagination a').each(function() {
  var pageNo = $(this).text().trim();
  if($.isNumeric(pageNo)) {
    $(this).attr('aria-label','Page ' + pageNo);
  }
});

// language  attribute in hindi text 
$(function(){
  let HAS_DEV,HINDI_SEG;
  try{
    HAS_DEV=new RegExp('\\p{Devanagari}','u');
    HINDI_SEG=new RegExp('(\\p{Devanagari}+(?:[ \\u00A0]+(?=\\p{Devanagari})\\p{Devanagari}+)*)','gu');
  }catch(e){
    HAS_DEV=/[\u0900-\u097F]/;
    HINDI_SEG=/([\u0900-\u097F]+(?:[ \u00A0]+(?=[\u0900-\u097F])[\u0900-\u097F]+)*)/g;
  }

  function skip($el){return $el.is('script,style,code,pre,noscript');}
  function inHindi($el){return $el.closest('[lang="hi"]').length>0;}

  function wrapTextNode(tn){
    const txt=tn.nodeValue;
    if(!HAS_DEV.test(txt))return;
    const parts=txt.split(HINDI_SEG); // odd indexes are Hindi segments
    const frag=document.createDocumentFragment();
    for(let i=0;i<parts.length;i++){
      const chunk=parts[i];
      if(!chunk)continue;
      if(i%2===1){
        const span=document.createElement('span');
        span.setAttribute('lang','hi');
        span.textContent=chunk;
        frag.appendChild(span);
      }else{
        frag.appendChild(document.createTextNode(chunk));
      }
    }
    tn.parentNode.replaceChild(frag,tn);
  }

  $('body *').each(function(){
    const $el=$(this);
    if(skip($el)||inHindi($el))return;
    $el.contents().each(function(){
      if(this.nodeType===3&&HAS_DEV.test(this.nodeValue))wrapTextNode(this);
    });
  });
});



// ======================
(function($) {
  // Only run if jQuery UI Datepicker is loaded
  if ($.datepicker) {

    $(".ui-datepicker table a").attr("role", "button");

    const _updateDatepicker = $.datepicker._updateDatepicker;

    if (_updateDatepicker) { // extra safety
      $.datepicker._updateDatepicker = function(inst) {
        _updateDatepicker.call(this, inst);
        makeDatepickerAccessible(inst);
      };
    }

    function makeDatepickerAccessible(inst) {
      const dpDiv = inst.dpDiv;

      dpDiv.attr({
        role: "dialog",
        "aria-modal": "true",
        "aria-label": "Select date"
      });

      dpDiv.find("table.ui-datepicker-calendar").attr({
        role: "grid",
        "aria-label": "Calendar"
      });

      dpDiv.find(".ui-datepicker-prev, .ui-datepicker-next").each(function() {
        const $btn = $(this);
        const isPrev = $btn.hasClass("ui-datepicker-prev");
        const label = isPrev ? "Previous month" : "Next month";
        $btn.attr({
          role: "button",
          "aria-label": label,
          tabindex: "0"
        });
      });

      dpDiv.find("td a").each(function() {
        const $link = $(this);
        const dateText = $link.text();
        const ariaLabel = $link.attr("title") || ("Date " + dateText);

        $link.attr({
          role: "gridcell",
          "aria-label": ariaLabel,
          tabindex: "0"
        });

        $link.off("keydown").on("keydown", function(e) {
          if (e.key === " " || e.key === "Enter") {
            e.preventDefault();
            $(this).trigger("click");
          }
        });
      });
    }

  } else {
    console.warn("jQuery UI Datepicker is not loaded on this page.");
  }
})(jQuery);



$(function() {
  if ($(".date-field").length) {
    $(".date-field").datepicker({
      dateFormat: "dd/mm/yy"
    });
  }
});

 

$(document).ready(function(){
  $('input:disabled , select:disabled').attr("tabindex" ,"0");
 
$('div[style*="margin: 77px 0px 30px 100px"]')
    .css('margin', '')         // remove only the inline margin
    .addClass('marginChange ps-3'); // add your classes
});


if (window.matchMedia("(max-width: 576px)").matches) {
  document.querySelectorAll('.row div').forEach(div => {
    const displayStyle = window.getComputedStyle(div).display;
    if (displayStyle === 'flex') {
      div.style.flexWrap = 'wrap';
    }
  });
}

$(".site-header h2").each(function(){
  $(this).replaceWith("<h1>" + $(this).html() + "</h1>");
});


$(document).ready(function() {
    $('#ContentPlaceHolder1_btn_submit').on('click', function(e) {
      
        var $logoImg = $('.logo a img'); 
        $logoImg.attr('tabindex', '-1').focus(); 
        $logoImg.on('blur', function() {
            $(this).removeAttr('tabindex');
        });
    });
    $("#ContentPlaceHolder1_rbtnRating input").attr("tabindex" , "0");
  });

