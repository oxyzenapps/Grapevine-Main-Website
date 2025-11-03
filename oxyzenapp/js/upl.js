$(document).foundation();

$(document).ready(function() {
  checkSize();
  $(window).resize(checkSize);
});

function checkSize(){
  var rwd_tabs      = $('.responsive-tabs') ;
  var toggl_type    = $('.toggleType') ;
  var tab_wrap      = $('.tab-wrap');
  var tab_title     = $('.tabs-title');
  var active_tab    = $('.tabs .is-active');
  
  // small only
  if ($(".tabs-to-accordions").css("border-radius") == "0px" ){
    if ( rwd_tabs.hasClass('tabs-content') ) {
      tab_wrap.css('display', 'none');
      rwd_tabs.removeClass('tabs-content');
      rwd_tabs.addClass('accordion');
      toggl_type.addClass('accordion-item');
      tab_wrap.addClass('accordion-content');
      rwd_tabs.attr('data-accordion');
      toggl_type.removeClass('tabs-panel');
      $('.toggleType.is-active').children('.tab-wrap').css('display', 'block');
    }   
    
    $('.accordion-title').on('click', function() {
      $(this).children('tab-wrap').css('display', 'none');
      var shared_id = $(this).attr('id') ;
      $('.tabs-title.is-active').removeClass('is-active');
      $('ul.tabs li.' + shared_id).addClass('is-active');
      $('.tabs-title.is-active a').attr('aria-selected', 'true');
    })
  }
 
  // medium
  else {
    if ( rwd_tabs.hasClass('accordion') ) {
      rwd_tabs.removeAttr('data-accordion');
      rwd_tabs.removeClass('accordion');
      tab_wrap.removeClass('accordion-content');
      toggl_type.removeClass('accordion-item');
      rwd_tabs.addClass('tabs-content');
      toggl_type.addClass('tabs-panel');
      tab_wrap.css('display', '');
    }
  }

}