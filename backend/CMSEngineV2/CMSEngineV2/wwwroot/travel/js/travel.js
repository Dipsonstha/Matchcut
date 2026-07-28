/* Cheerful Holiday — frontend interactions */
(function () {
    'use strict';

    /* sticky glass nav */
    var header = document.querySelector('.site-header');
    function onScroll() {
        if (!header) return;
        header.classList.toggle('is-solid', window.scrollY > 40);
        var toTop = document.querySelector('.to-top');
        if (toTop) toTop.classList.toggle('show', window.scrollY > 700);
    }
    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();

    /* mobile nav */
    var toggle = document.querySelector('.nav-toggle');
    var links = document.querySelector('.nav-links');
    if (toggle && links) {
        toggle.addEventListener('click', function () {
            links.classList.toggle('open');
            document.body.classList.toggle('nav-open');
        });
        links.addEventListener('click', function (e) {
            if (e.target.tagName === 'A') {
                links.classList.remove('open');
                document.body.classList.remove('nav-open');
            }
        });
    }

    /* back to top */
    var toTop = document.querySelector('.to-top');
    if (toTop) toTop.addEventListener('click', function () { window.scrollTo({ top: 0, behavior: 'smooth' }); });

    /* scroll reveal (IntersectionObserver — no dependency) */
    var io = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting) {
                entry.target.classList.add('in');
                io.unobserve(entry.target);
            }
        });
    }, { threshold: 0.12, rootMargin: '0px 0px -40px 0px' });
    document.querySelectorAll('.reveal, .reveal-stagger').forEach(function (el) { io.observe(el); });

    /* stagger children delays */
    document.querySelectorAll('.reveal-stagger').forEach(function (group) {
        Array.prototype.forEach.call(group.children, function (child, i) {
            child.style.transitionDelay = (i * 90) + 'ms';
        });
    });

    /* lazy image fade-in + skeleton removal */
    document.querySelectorAll('img.lazyimg').forEach(function (img) {
        function done() {
            img.classList.add('loaded');
            var wrap = img.closest('.skeleton');
            if (wrap) wrap.classList.remove('skeleton');
        }
        if (img.complete && img.naturalWidth > 0) done();
        else {
            img.addEventListener('load', done);
            img.addEventListener('error', done);
        }
    });

    /* counters */
    function animateCount(el) {
        var target = parseFloat(el.dataset.count || '0');
        var suffix = el.dataset.suffix || '';
        var dur = 1800, start = null;
        function step(ts) {
            if (!start) start = ts;
            var p = Math.min((ts - start) / dur, 1);
            var eased = 1 - Math.pow(1 - p, 3);
            el.textContent = Math.round(target * eased).toLocaleString() + suffix;
            if (p < 1) requestAnimationFrame(step);
        }
        requestAnimationFrame(step);
    }
    var cio = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting) {
                animateCount(entry.target);
                cio.unobserve(entry.target);
            }
        });
    }, { threshold: 0.4 });
    document.querySelectorAll('[data-count]').forEach(function (el) { cio.observe(el); });

    /* hero slider (dependency-free crossfade) */
    var hero = document.querySelector('[data-hero-slider]');
    if (hero) {
        var slides = hero.querySelectorAll('.hero-slide');
        var dots = hero.querySelectorAll('.hero__dots button');
        var idx = 0, timer = null;
        function show(n) {
            idx = (n + slides.length) % slides.length;
            slides.forEach(function (s, i) {
                s.style.opacity = i === idx ? '1' : '0';
                s.style.zIndex = i === idx ? '1' : '0';
            });
            dots.forEach(function (d, i) { d.classList.toggle('active', i === idx); });
            var texts = hero.querySelectorAll('.hero-slide-text');
            texts.forEach(function (t, i) { t.style.display = i === idx ? '' : 'none'; });
        }
        function auto() { timer = setInterval(function () { show(idx + 1); }, 6500); }
        dots.forEach(function (d, i) {
            d.addEventListener('click', function () { clearInterval(timer); show(i); auto(); });
        });
        if (slides.length > 1) { show(0); auto(); } else if (slides.length === 1) { show(0); }
    }

    /* itinerary accordion */
    document.querySelectorAll('.itin-item__head').forEach(function (head) {
        head.addEventListener('click', function () {
            head.closest('.itin-item').classList.toggle('open');
        });
    });
    var expandAll = document.querySelector('[data-expand-all]');
    if (expandAll) {
        expandAll.addEventListener('click', function () {
            var items = document.querySelectorAll('.itin-item');
            var anyClosed = Array.prototype.some.call(items, function (i) { return !i.classList.contains('open'); });
            items.forEach(function (i) { i.classList.toggle('open', anyClosed); });
            expandAll.textContent = anyClosed ? 'Collapse all' : 'Expand all';
        });
    }

    /* gallery filtering */
    var pills = document.querySelectorAll('.filter-pills button');
    pills.forEach(function (pill) {
        pill.addEventListener('click', function () {
            pills.forEach(function (p) { p.classList.remove('active'); });
            pill.classList.add('active');
            var cat = pill.dataset.filter;
            document.querySelectorAll('.masonry__item').forEach(function (item) {
                item.style.display = (cat === 'all' || item.dataset.category === cat) ? '' : 'none';
            });
        });
    });

    /* gallery infinite scroll (progressive reveal of pre-rendered items) */
    var moreSentinel = document.querySelector('[data-gallery-sentinel]');
    if (moreSentinel) {
        var batch = 12;
        var hidden = document.querySelectorAll('.masonry__item.is-hidden');
        var gio = new IntersectionObserver(function (entries) {
            if (!entries[0].isIntersecting) return;
            var shown = 0;
            document.querySelectorAll('.masonry__item.is-hidden').forEach(function (item) {
                if (shown < batch) { item.classList.remove('is-hidden'); shown++; }
            });
            if (!document.querySelector('.masonry__item.is-hidden')) gio.disconnect();
        }, { rootMargin: '400px' });
        if (hidden.length) gio.observe(moreSentinel);
    }

    /* page transition veil on internal navigation */
    var veil = document.querySelector('.page-veil');
    if (veil) {
        document.body.classList.add('page-enter');
        document.addEventListener('click', function (e) {
            var a = e.target.closest('a');
            if (!a || a.target === '_blank' || a.hasAttribute('download')) return;
            var href = a.getAttribute('href');
            if (!href || href.startsWith('#') || href.startsWith('mailto:') || href.startsWith('tel:') || href.startsWith('javascript')) return;
            var url = new URL(a.href, location.href);
            if (url.origin !== location.origin) return;
            e.preventDefault();
            veil.classList.add('show');
            setTimeout(function () { location.href = a.href; }, 260);
        });
        window.addEventListener('pageshow', function (e) {
            if (e.persisted) veil.classList.remove('show');
        });
    }

    /* light parallax on hero media */
    var media = document.querySelector('.hero__media, .page-hero__media');
    if (media && window.matchMedia('(prefers-reduced-motion: no-preference)').matches) {
        window.addEventListener('scroll', function () {
            var y = window.scrollY;
            if (y < window.innerHeight * 1.2) {
                media.style.transform = 'translateY(' + (y * 0.25) + 'px)';
            }
        }, { passive: true });
    }
})();
