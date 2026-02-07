(function($) {
    var getPathname = window.location.href;
    var getPathname1 = getPathname.split(SageFrameHostURL);
    jQuery('.navigation ul.sf-menu li').each(function() {
        //$(this).children('ul').before('<span class="dropdown-arrow" />');
        var getAchorHref = jQuery(this).children('a').attr('href');
        //var getAchorHref1 = getAchorHref.split(PagePath);
        if (getAchorHref == getPathname1[1]) {
            jQuery(this).addClass('current');
            jQuery(this).parents('li').addClass('current');
        }
        if (jQuery(this).hasClass('sfParent')) {
            jQuery(this).children('a').after('<span class="dropdown-arrow" />');
        }
    });
	jQuery('.FlagButtonWrapper > ul > li').each(function(){
        var strLanguageTxt = jQuery(this).children('span').children('b').text();
        var strLanguageTxtSplit = strLanguageTxt.split('(');
        jQuery(this).children('span').hide();
        jQuery(this).prepend('<span class="language-text">'+strLanguageTxtSplit[1]+'</span>');
    });
    jQuery('.navigation ul.sf-menu li > .dropdown-arrow').click(function() {
        jQuery(this).toggleClass('active');
        if (jQuery(this).hasClass('active')) {
            jQuery('.navigation ul.sf-menu > li > .dropdown-arrow').removeClass('active');
            jQuery('.navigation ul.sf-menu > li > .dropdown-arrow').next('ul').removeClass('open');
            jQuery(this).next('ul').toggleClass('open');
            jQuery(this).addClass('active');
            jQuery('.navigation ul.sf-menu li .dropdown-arrow.active').parent('li').parent('ul').addClass('open');
            jQuery('.navigation ul.sf-menu li .dropdown-arrow.active').parent('li').parent('ul').prev('.dropdown-arrow').addClass('active');
        }
        else {
            jQuery(this).next('ul').toggleClass('open');
            jQuery(this).removeClass('active');
        }
    });
    $.fn.LoadFirst = function(templateFavIcon) {
        $('div.sfMessage').on("click", function() {
            $(this).slideUp();
        });
        $('a.sfManageControl').on("click", function(e) {
            var $this = $(this);
            $('html, body').animate({ scrollTop: 0 }, 'slow');
            var screen_res = screen.width;
            var align = (screen_res - 800) / 2;
            var url = $(this).attr("rel");
            $('#divFrame').attr("src", url);
            var dialogOptions = {
                "title": $this.parents('.sfModule').find('.sfPosition').text(),
                "width": 800,
                "height": 600,
                "modal": true,
                "position": [align, 150],
                "z-index": 500,
                "close": function() { location.reload(); }
            };
            if ($("#button-cancel").attr("checked")) {
                dialogOptions["buttons"] = { "Cancel": function() {
                    $(this).dialog("close");
                }
                };
            }
            //dialog-extend options
            var dialogExtendOptions = {
                "maximize": true,
                "minimize": false
            };
            //open dialog
            $("#divFrame").dialog(dialogOptions).dialogExtend(dialogExtendOptions);
            $('div.ui-dialog').css("z-index", "3000");
            $('div.ui-dialog').resizable('destroy');
            return false;
        });
        $("#btnScrollTop").hide();
        // fade in #btnScrollTop           
        $(window).scroll(function() {
            if ($(this).scrollTop() > 100) {
                $('#btnScrollTop').fadeIn();
            } else {
                $('#btnScrollTop').fadeOut();
            }
        });

        // scroll body to 0px on click
        $('#btnScrollTop').click(function() {
            $('body,html').animate({
                scrollTop: 0
            }, 800);
            return false;
        });
        var link = document.createElement('link');
        link.type = 'image/x-icon';
        link.rel = 'shortcut icon';
        link.href = templateFavIcon;
        document.getElementsByTagName('head')[0].appendChild(link);
    };
})(jQuery);

