(function($){
	/* window */
	var window_width, window_height, scroll_top;

	/* admin bar */
	var adminbar = $('#wpadminbar');
	var adminbar_height = 0;

	/* header menu */
    
	var header = $('#cshero-header');
    var header_nav = $('.header-nav');
	var header_top = 0;

	/* scroll status */
	var scroll_status = '';
	var _e_countdown = [];

	$(document).ready(function($) {
		"use strict";
 
	    $('body.error404').height($(window).height());
	    $('body.admin-bar.error404').height($(window).height() - 32 );
	    
	    $('.tnp-email').attr('placeholder',CMSOptions.nsl_placeholder);
	    
	    transpress_table_cart_content();
	    transpress_table_move_column('.woocommerce-cart-form__contents', '.woocommerce-cart-form__cart-item' ,0, 5, '', '.product-subtotal', '');

	    jQuery( document ).on( 'updated_wc_div', function() {
	        transpress_table_cart_content();
	        transpress_table_move_column('.woocommerce-cart-form__contents', '.woocommerce-cart-form__cart-item' ,0, 5, '', '.product-subtotal', '');
	    } );
	  
		/**
		 * Mobile menu
		 * 
		 * Show or hide mobile menu.
		 * @author Fox
		 * @since 1.0.0
		 */
		
		$('body').on('click', '#cshero-menu-mobile', function(){
			var navigation = $(this).parent().find('#cshero-header-navigation');
			if(!navigation.hasClass('collapse')){
				navigation.addClass('collapse');
			} else {
				navigation.removeClass('collapse');
			}
		});

		/**
		 * Back to top
		 */
		$('body').on('click', '.ef3-back-to-top', function () {
			$('body, html').animate({scrollTop:0}, '1000');
		})

	    /**
		 * Search focus when hover on icon
		 */
	     
	    $('.searchdropdown .dropdown-toggle i').on('hover',function(){
	        $('.custom-search-input .form-control').focus();
	    });
	    
	    $('body').on('click', 'li.wc_payment_method input', function () {
	        $('li.wc_payment_method').removeClass('active');
	        $(this).parent('li').toggleClass('active');
	    });
	    
	     //Scroll on cart
	    setTimeout(function () {
	        $('.widget_shopping_cart_content').css({
	            maxHeight: '420px',
	            overflow: 'hidden'
	        }).bind('mousewheel', function (event) {
	            event.preventDefault();
	            var scrollTop = this.scrollTop;
	            this.scrollTop = (scrollTop + ((event.deltaY * event.deltaFactor) * -1));
	        });
	    }, 1000);
	     
		/**
		 * One page
		 *
		 * @author Fox
		 */
		if(typeof(one_page_options) != "undefined"){
			one_page_options.speed = parseInt(one_page_options.speed);
			$('#site-navigation').singlePageNav(one_page_options);
		}
	    /**
		 * gallery hover js
		 *
		 * @author Fox
		 */
	    $('.cms-gallerys.layout-nopading .cms-gallery-item').each( function() { $(this).hoverdir(); } );
	     

	    $('.cms-accordion').bind('hidden.bs.collapse', toggleChevron);
	    $('.cms-accordion').bind('shown.bs.collapse', toggleChevron);
	    
	       

	    $('.cms-faqs').bind('hidden.bs.collapse', toggleFaqs);
	    $('.cms-faqs').bind('shown.bs.collapse', toggleFaqs);

	});


	/**
	 * window load event.
	 * 
	 * Bind an event handler to the "load" JavaScript event.
	 * @author Fox
	 */
	$(window).on('load', function() {
	   
        if ( $('.wow').length ) {
          initWow(); 
        };
		/** current scroll */
		scroll_top = $(window).scrollTop();

		/** current window width */
		window_width = $(window).width();

		/** current window height */
		window_height = $(window).height();

		/* get admin bar height */
		adminbar_height = adminbar.length > 0 ? adminbar.outerHeight(true) : 0 ;

		/* get top header menu */
		header_top = header_nav.length > 0 ? header_nav.offset().top - adminbar_height : 0 ;

		/* check sticky menu. */
		cms_stiky_menu();
        
        /* auto resize video width */
        cms_auto_post_video_width();
        
        cms_lightbox_popup();
        
        setTimeout(function(){ wp_transpress_countdown(); }, 500);
        
        
	});

	/**
	 * reload event.
	 * 
	 * Bind an event handler to the "navigate".
	 */
	window.onbeforeunload = function(){
	}
	
	/**
	 * resize event.
	 * 
	 * Bind an event handler to the "resize" JavaScript event, or trigger that event on an element.
	 * @author Fox
	 */
	$(window).on('resize', function(event, ui) {
		/** current window width */
		window_width = $(event.target).width();

		/** current window height */
		window_height = $(window).height();

		/** current scroll */
		scroll_top = $(window).scrollTop();

		/* check sticky menu. */
		cms_stiky_menu();
        
        /* auto resize video width */
        cms_auto_post_video_width();
        
	});
	
	/**
	 * scroll event.
	 * 
	 * Bind an event handler to the "scroll" JavaScript event, or trigger that event on an element.
	 * @author Fox
	 */
	$(window).on('scroll', function() {
		/** current scroll */
		scroll_top = $(window).scrollTop();

		/* check sticky menu. */
		cms_stiky_menu();
        cms_back_to_top();
	});


	  /* Wow animation */
    function initWow(){
      var wow = new WOW( { mobile: false, } );
      wow.init();
    };

        /**
	 * LightBox
	 * 
	 * @author Knight
	 * @since 1.0.0
	 */
	function cms_lightbox_popup() {
		$('.magic-popup').magnificPopup({
			// delegate: 'a',
			type: 'image',
			mainClass: 'mfp-3d-unfold',
			removalDelay: 500, //delay removal by X to allow out-animation
			callbacks: {
				beforeOpen: function() {
				// just a hack that adds mfp-anim class to markup 
				this.st.image.markup = this.st.image.markup.replace('mfp-figure', 'mfp-figure mfp-with-anim');
				// this.st.mainClass = this.st.el.attr('data-effect');
				}
			},
			closeOnContentClick: true,
			midClick: true // allow opening popup on middle mouse click. Always set it to true if you don't provide alternative source.
		});
        
        $('.cms-video-popup').magnificPopup({
			//disableOn: 700,
			type: 'iframe',
			mainClass: 'mfp-fade',
			removalDelay: 160,
			preloader: false,

			fixedContentPos: false
		});
        
		/* gallery */
		$('.cms-gallerys').magnificPopup({
			delegate: '.magic-popups',
			type: 'image',
			tLoading: 'Loading image #%curr%...',
			mainClass: 'mfp-3d-unfold',
			removalDelay: 500, //delay removal by X to allow out-animation
			callbacks: {
				beforeOpen: function() {
					// just a hack that adds mfp-anim class to markup 
					this.st.image.markup = this.st.image.markup.replace('mfp-figure', 'mfp-figure mfp-with-anim');
					// this.st.mainClass = this.st.el.attr('data-effect');
				}
			},
			gallery: {
				enabled: true,
				navigateByImgClick: true,
				preload: [0,1] // Will preload 0 - before current, and 1 after the current image
			},
			image: {
				tError: '<a href="%url%">The image #%curr%</a> could not be loaded.',
				//titleSrc: function(item) {
				//return item.el.attr('title') + '<small>by Marsel Van Oosten</small>';
				//}
			}
		});

		/* Carousel */
		/*if ($('.carousel-with-lightbox').length) {
			$('.carousel-with-lightbox').each(function (i, el) {
				var id = $(el).attr('id');

				$(el).find('.owl-item').not('.cloned').addClass('owl-item-popup');

				$('#'+id).magnificPopup({
					delegate: '.owl-item-popup a, .woo-lightbox',
					type: 'image',
					tLoading: 'Loading image #%curr%...',
					mainClass: 'mfp-3d-unfold',
					removalDelay: 500, //delay removal by X to allow out-animation
					callbacks: {
						beforeOpen: function() {
							// just a hack that adds mfp-anim class to markup 
							this.st.image.markup = this.st.image.markup.replace('mfp-figure', 'mfp-figure mfp-with-anim');
							// this.st.mainClass = this.st.el.attr('data-effect');
						}
					},
					gallery: {
						enabled: true,
						navigateByImgClick: true,
						preload: [0,1] // Will preload 0 - before current, and 1 after the current image
					},
					image: {
						tError: '<a href="%url%">The image #%curr%</a> could not be loaded.',
						//titleSrc: function(item) {
						//return item.el.attr('title') + '<small>by Marsel Van Oosten</small>';
						//}
					}
				});
			});
		}*/
		
		
	}
    
    /**
	 * Stiky menu
	 *
	 * Show or hide sticky menu.
	 * @author Fox
	 * @since 1.0.0
	 */
	function cms_stiky_menu() {
	   
		if (header.hasClass('sticky-desktop') && header_top < scroll_top && window_width > 991) {  
			header.addClass('header-fixed');
			$('body').addClass('hd-fixed');

			if($('.sticky_logo').length > 0) {
				$('.sticky_logo').removeClass('hide');
				$('.main_logo').addClass('hide');
			}

		} else {
			header.removeClass('header-fixed');
			$('body').removeClass('hd-fixed');

			if($('.sticky_logo').length > 0) {
				$('.sticky_logo').addClass('hide');
				$('.main_logo').removeClass('hide');
			}
		}
	}
    
    /* Show or hide buttom  */
	function cms_back_to_top(){
		/* back to top */
        if (scroll_top < window_height) {
        	$('.ef3-back-to-top').addClass('off').removeClass('on');
        } else {
        	$('.ef3-back-to-top').removeClass('off').addClass('on');
        }
	}
    /* CMS Countdown. */

	function wp_transpress_countdown() {
		"use strict";
		$('.cms-countdown').each(function () {
			var event_date = $(this).find('.cms-countdown-bar');
			var data_count = event_date.data('count');
			var server_offset = event_date.data('timezone');
			/* get local time zone */
			var offset = (new Date()).getTimezoneOffset();
			offset = (- offset / 60) - server_offset;
			
			if(data_count != undefined){
				var data_label = event_date.attr('data-label');
				
				if(data_label != undefined && data_label != ''){
					data_label = data_label.split(',')
				} else {
					data_label = ['days','hours','minutes','seconds'];
				}
				
				data_count = data_count.split(',')
				
				var austDay = new Date(data_count[0],parseInt(data_count[1]) - 1,data_count[2],parseInt(data_count[3]) + offset,data_count[4],data_count[5]);
				
				_e_countdown.push(event_date.countdown({
					until: austDay,
					layout:'<div class="clearfix text-center"><div class="cms-count-day col-xs-12 col-sm-3 col-md-3"><div class="countdown-item-container"><span class="countdown-amount">{dn}</span> <span class="countdown-period">'+data_label[0]+'</span></div></div><div class="cms-count-hours col-xs-12 col-sm-3 col-md-3"><div class="countdown-item-container"><span class="countdown-amount">{hn}</span> <span class="countdown-period">'+data_label[1]+'</span></div></div><div class="cms-count-minutes col-xs-12 col-sm-3 col-md-3"><div class="countdown-item-container"><span class="countdown-amount">{mn}</span> <span class="countdown-period">'+data_label[2]+'</span></div></div><div class="cms-count-second col-xs-12 col-sm-3 col-md-3"><div class="countdown-item-container"><span class="countdown-amount">{sn}</span> <span class="countdown-period">'+data_label[3]+'</span></div></div></div>'
				}));
			}
		});
	}
    /**
	 * Auto width video iframe
	 * 
	 * Youtube Vimeo.
	 * @author Fox
	 */
	function cms_auto_post_video_width() {  
		$('.format-video iframe').each(function(){
			var v_width =$('.format-video').width();
			var v_height = v_width / (16/9);
            $(this).attr('width',v_width);
			$(this).attr('height',v_height + 35);
		})
        $('.format-video iframe').each(function(){
            $(this).attr('width','100%');
		});
	} 
    
    /**
	 * accordion
	 * @author knight
	 */  
    function toggleChevron(e) {
        $(e.target).prev('.panel-heading').find("i.indicator").toggleClass('fa-arrow-down fa-arrow-right');
    }

    /**
	 * accordion
	 * @author knight
	 */  
  	function toggleFaqs(e) {
    	$(e.target).prev('.panel-heading').find("i.indicator").toggleClass('fa-minus fa-plus');
    }


    function transpress_table_move_column(table, selected ,from, to, remove, colspan, colspan_value) {
        "use strict";
        var rows = jQuery(selected, table);
        var cols;
        rows.each(function() {
            cols = jQuery(this).children('th, td');
            cols.eq(from).detach().insertAfter(cols.eq(to));
        });
        var rows_remove = jQuery(remove, table);
        rows_remove.each(function(){
            jQuery(this).remove(remove);
        });
        var colspan = jQuery(colspan, table);
        colspan.each(function(){
            jQuery(this).attr('colspan',colspan_value);
        });
    }
    function transpress_table_cart_content(){
        "use strict";
        var table = jQuery('.woocommerce-cart-form__contents'),
            table_head = table.find('thead');
            table_head.find('.product-remove').remove();
            table_head.find('.product-thumbnail').remove();
            table_head.find('.product-name').attr('colspan',2);
    }
    
 

})(jQuery);