// Animated transitions between the Sign in and Create account screens.
(function () {
    const shell = document.querySelector('.auth-shell');
    if (!shell) return;

    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    const EXIT_MS = 340;

    function getAuthRoute(pathname) {
        const path = pathname.toLowerCase().replace(/\/+$/, '') || '/';
        // The root route renders the Sign in page (default controller/action).
        if (path === '/auth/login' || path === '/') return 'login';
        if (path === '/auth/register') return 'register';
        return null;
    }

    function isAuthScreenLink(link) {
        if (!link || link.target || link.hasAttribute('download')) return false;
        if (link.origin !== window.location.origin) return false;
        return getAuthRoute(link.pathname) !== null;
    }

    document.addEventListener('click', function (event) {
        if (event.defaultPrevented || event.button !== 0) return;
        if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;

        const link = event.target.closest('a');
        if (!isAuthScreenLink(link)) return;

        const currentRoute = getAuthRoute(window.location.pathname);
        if (getAuthRoute(link.pathname) === currentRoute) return;
        if (reducedMotion.matches) return;

        event.preventDefault();
        shell.classList.add('auth-leaving');

        window.setTimeout(function () {
            window.location.assign(link.href);
        }, EXIT_MS);
    });

    // If the page is restored from the back/forward cache mid-transition,
    // clear the exit state so the form is visible again.
    window.addEventListener('pageshow', function () {
        shell.classList.remove('auth-leaving');
    });
})();
