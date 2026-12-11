/* ==========================================================
   Car Services — main.js
   الشغل اللي هنا كله في المتصفح: الحركة، الفلتر، والسعر التقديري.
   الحساب والحجز والرسائل بقوا على السيرفر (ASP.NET Core)، مش هنا.
   ========================================================== */

/* ---------- كل الرسائل النصية في مكان واحد ---------- */
var MSG = {
  name: 'Enter your full name, 3 characters or more.',
  email: 'Enter a valid email address, like name@example.com.',
  phone: 'Enter a valid mobile number: 11 digits starting with 010, 011, 012 or 015.',
  pass: 'Password must be at least 6 characters.',
  confirm: 'The two passwords do not match.',
  brand: 'Type the car make and model, at least 2 characters.',
  year: 'Enter a year between 1990 and 2026.',
  svc: 'Choose a service or a maintenance plan.',
  date: 'Choose a date from today onward.',
  msg: 'Write your message, 10 characters or more.'
};

function t(key){ return MSG[key] || ''; }

/* تنظيف أي نص قبل ما نحطه في الصفحة */
function esc(value){
  return $('<div>').text(value == null ? '' : String(value)).html();
}

/* تاريخ اليوم بصيغة yyyy-mm-dd */
function todayISO(){
  var d = new Date();
  var m = ('0' + (d.getMonth() + 1)).slice(-2);
  var day = ('0' + d.getDate()).slice(-2);
  return d.getFullYear() + '-' + m + '-' + day;
}

/* ==========================================================
   السعر التقديري في صفحة الحجز
   السيرفر بيحسبه تاني لوحده قبل ما يحفظ الحجز،
   فاللي هنا للعرض بس عشان المستخدم يشوف الرقم قبل ما يبعت.
   ========================================================== */
function svcLabel(){
  var $opt = $('#svc option:selected');
  if (!$opt.length || !$opt.val()) return '';
  return $.trim($opt.text().split('·')[0]);
}

function estimate(){
  var $opt = $('#svc option:selected');
  var base = parseInt($opt.data('price'), 10) || 0;
  var factor = parseFloat($('#size option:selected').data('factor')) || 1;
  var extras = 0;
  var names = [];
  $('.extra:checked').each(function(){
    extras += parseInt($(this).data('v'), 10) || 0;
    names.push($(this).data('n'));
  });
  var scaled = Math.round(base * factor);
  return { base: base, factor: factor, extras: extras, names: names, scaled: scaled, total: scaled + extras };
}

function calculatePrice(){
  if (!$('#bookForm').length) return;

  var $opt = $('#svc option:selected');
  var e = estimate();

  if (!e.base){
    $('#est').text('');
    $('#det').html('<span class="det-row"><span>Choose a service or a plan to see the estimate.</span></span>');
    $('#inc').text('');
    syncEstBar(0);
    return;
  }

  $('#est').text('From ' + e.total + ' EGP');

  var rows = '';
  rows += '<span class="det-row"><span>' + esc(svcLabel()) + '</span><span>' + e.base + ' × ' + e.factor + ' = ' + e.scaled + '</span></span>';
  if (e.extras) rows += '<span class="det-row"><span>Add-ons</span><span>+' + e.extras + '</span></span>';
  rows += '<span class="det-row det-total"><span>Estimated total</span><span>' + e.total + ' EGP</span></span>';
  $('#det').html(rows);

  $('#inc').text('Includes: ' + ($opt.data('items') || ''));
  syncEstBar(e.total);
}

/* الشريط الصغير اللي بيظهر تحت على الموبايل */
function syncEstBar(total){
  var $bar = $('#estBar');
  if (!$bar.length) return;
  $bar.find('.n').text(total ? total + ' EGP' : 'No service yet');
  $bar.toggleClass('show', !!total && $('#bookWrap').is(':visible'));
  $('body').toggleClass('has-est-bar', !!total && $('#bookWrap').is(':visible'));
}

/* ==========================================================
   الأنيميشن: ظهور العناصر مع التمرير
   ========================================================== */
function revealNow(){
  var items = document.querySelectorAll('.reveal:not(.in)');
  if (!('IntersectionObserver' in window)){
    for (var i = 0; i < items.length; i++) items[i].classList.add('in');
    return;
  }
  if (!window.__revealIO){
    window.__revealIO = new IntersectionObserver(function(entries){
      for (var i = 0; i < entries.length; i++){
        if (entries[i].isIntersecting){
          entries[i].target.classList.add('in');
          window.__revealIO.unobserve(entries[i].target);
        }
      }
    }, { rootMargin: '0px 0px -8% 0px', threshold: 0.08 });
  }
  for (var j = 0; j < items.length; j++) window.__revealIO.observe(items[j]);
}

/* ==========================================================
   بداية التشغيل
   ========================================================== */
$(document).ready(function(){

  /* ---------- 1) النافبار عند التمرير + زر الرجوع لأعلى + شريط التقدم ---------- */
  function onScroll(){
    var top = $(window).scrollTop();
    $('#nav').toggleClass('solid', top > 40);
    $('#up').toggleClass('show', top > 500);

    var $prog = $('#prog');
    if ($prog.length){
      var h = document.documentElement.scrollHeight - window.innerHeight;
      $prog.css('width', (h > 0 ? (top / h) * 100 : 0) + '%');
    }
  }
  $(window).on('scroll resize', onScroll);
  onScroll();

  $('#up').on('click', function(e){
    e.preventDefault();
    $('html, body').animate({ scrollTop: 0 }, 500);
  });

  /* قفل قائمة الموبايل بعد اختيار لينك */
  $('#nav .navbar-nav a').on('click', function(){
    if ($('#menu').hasClass('show')) $('#menu').collapse('hide');
  });

  /* ---------- 2) عدّادات الأرقام ---------- */
  function countUp(){
    $('.count').each(function(){
      var $el = $(this);
      if ($el.data('done')) return;
      var to = parseInt($el.data('to'), 10) || 0;
      $el.data('done', true);
      $({ v: 0 }).animate({ v: to }, {
        duration: 1600,
        easing: 'swing',
        step: function(){ $el.text(Math.round(this.v)); },
        complete: function(){ $el.text(to); }
      });
    });
  }

  /* ---------- 3) رسم شرطات العدّاد (السبيدوميتر) ---------- */
  function dialTicks(){
    var g = $('.d-ticks')[0];
    if (!g || g.childNodes.length) return;

    var total = 28;
    var start = -225;
    var sweep = 270;

    for (var i = 0; i < total; i++){
      var angle = start + (sweep / (total - 1)) * i;
      var major = i % 3 === 0;
      var line = document.createElementNS('http://www.w3.org/2000/svg', 'line');
      line.setAttribute('x1', 150);
      line.setAttribute('y1', major ? 24 : 30);
      line.setAttribute('x2', 150);
      line.setAttribute('y2', major ? 44 : 38);
      line.setAttribute('class', 'tick' + (major ? ' major' : ''));
      line.setAttribute('transform', 'rotate(' + angle + ' 150 150)');
      g.appendChild(line);
    }
  }

  function dialOn(){
    setTimeout(function(){ $('.dial').addClass('on'); }, 250);
  }

  /* ---------- 4) فلتر الخدمات + الترتيب ---------- */
  function svcCards(){
    return $('#svcGrid > [data-c]').toArray();
  }

  function filterServices(){
    var f = $('#filters .filter-btn.active').data('f') || 'all';
    var shown = 0;
    $('#svcGrid > [data-c]').each(function(){
      var hit = (f === 'all' || $(this).data('c') === f);
      $(this).toggleClass('d-none', !hit);
      if (hit) shown++;
    });
    $('#svcCount').html('Showing <b>' + shown + '</b> of <b>' + svcCards().length + '</b> services');
  }

  function sortServices(){
    var mode = $('#sort').val() || 'default';
    var $grid = $('#svcGrid');
    var list = svcCards();

    if (mode === 'price-asc' || mode === 'price-desc'){
      list.sort(function(a, b){
        var pa = parseInt($(a).data('price'), 10) || 0;
        var pb = parseInt($(b).data('price'), 10) || 0;
        return mode === 'price-asc' ? pa - pb : pb - pa;
      });
    } else if (mode === 'name'){
      list.sort(function(a, b){
        return String($(a).data('name') || '').localeCompare(String($(b).data('name') || ''));
      });
    }

    for (var i = 0; i < list.length; i++) $grid.append(list[i]);
  }

  $('#filters').on('click', '.filter-btn', function(){
    $('#filters .filter-btn').removeClass('active').attr('aria-pressed', 'false');
    $(this).addClass('active').attr('aria-pressed', 'true');
    filterServices();
  });

  $('#sort').on('change', function(){
    sortServices();
    filterServices();
  });

  if ($('#svcGrid').length){
    /* عدّ الخدمات في كل زر فلتر */
    var counts = { all: svcCards().length };
    $('#svcGrid > [data-c]').each(function(){
      var c = $(this).data('c');
      counts[c] = (counts[c] || 0) + 1;
    });
    $('#filters .filter-btn').each(function(){
      var f = $(this).data('f');
      $(this).find('.n').text(counts[f] || 0);
    });
    filterServices();
  }

  /* ---------- 5) السعر التقديري ---------- */
  $('#date').attr('min', todayISO());
  $('#svc, #size').on('change', calculatePrice);
  $(document).on('change', '.extra', calculatePrice);

  $('#estBar .btn').on('click', function(){
    var el = document.getElementById('bookForm');
    if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
  });

  /* ---------- 6) التحقق من الحقول (السيرفر بيعيد التحقق برضه) ---------- */
  window.checkField = function($el){
    var key = $el.data('check');
    var val = $.trim($el.val() || '');
    var ok = true;

    if (key === 'name'){
      ok = val.length >= 3;
    } else if (key === 'email'){
      ok = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val);
    } else if (key === 'phone'){
      /* الرقم اختياري في فورم الرسائل */
      ok = val === '' || /^01[0125][0-9]{8}$/.test(val);
    } else if (key === 'pass'){
      ok = val.length >= 6;
    } else if (key === 'confirm'){
      ok = val !== '' && val === $('#suPass').val();
    } else if (key === 'brand'){
      ok = val.length >= 2;
    } else if (key === 'year'){
      var y = parseInt(val, 10);
      ok = !isNaN(y) && y >= 1990 && y <= 2026;
    } else if (key === 'svc'){
      ok = val !== '';
    } else if (key === 'date'){
      ok = val !== '' && val >= todayISO();
    } else if (key === 'msg'){
      ok = val.length >= 10;
    }

    $el.toggleClass('is-invalid', !ok).toggleClass('is-valid', ok);
    $el.closest('.field').find('.invalid-feedback').first().text(ok ? '' : t(key));
    return ok;
  };

  window.checkForm = function($form){
    var ok = true;
    $form.find('[data-check]').each(function(){
      if (!checkField($(this))) ok = false;
    });
    return ok;
  };

  $(document).on('blur change', '[data-check]', function(){
    if ($(this).val() !== '') checkField($(this));
  });

  /* الفورم بيتبعت للسيرفر بعد ما نتأكد إن البيانات سليمة */
  $('#bookForm, #contactForm, #loginForm, #signupForm').on('submit', function(e){
    if (!checkForm($(this))) e.preventDefault();
  });

  /* ---------- 7) إلغاء الحجز: أول ضغطة بتسأل، تاني ضغطة بتلغي ---------- */
  $(document).on('click', '[data-cancel]', function(e){
    var $btn = $(this);
    if ($btn.hasClass('confirm')) return true;   // الضغطة التانية بتكمّل عادي

    e.preventDefault();
    $btn.addClass('confirm').text('Tap again to cancel');
    setTimeout(function(){
      if ($btn.hasClass('confirm')) $btn.removeClass('confirm').text('Cancel booking');
    }, 4000);
  });

  /* ---------- تشغيل أول مرة ---------- */
  revealNow();
  dialTicks();
  dialOn();
  countUp();
  calculatePrice();
});
