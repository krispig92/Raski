// Captures JavaScript errors from page load onwards (B-124). ErrorReportingService connects once
// Blazor runs. Errors from a start where Blazor never got that far are kept in localStorage and
// sent at the next start.
(function () {
    var storageKey = 'raski-pending-errors';
    var maxPending = 10;
    var pending = [];
    var sink = null;

    try {
        pending = JSON.parse(localStorage.getItem(storageKey) || '[]') || [];
    } catch (e) {
        pending = [];
    }

    function persist() {
        try {
            if (pending.length > 0) {
                localStorage.setItem(storageKey, JSON.stringify(pending));
            } else {
                localStorage.removeItem(storageKey);
            }
        } catch (e) { }
    }

    function describe(value) {
        if (typeof value === 'string') return value;
        try { return JSON.stringify(value) || String(value); } catch (e) { return String(value); }
    }

    // Noise that says nothing about Raski: browser extensions, cross-origin scripts without
    // details, and a harmless layout warning that Chromium reports as an error.
    function isNoise(report) {
        var text = report.message + '\n' + report.stack + '\n' + report.file;
        return /-extension:\/\//.test(text)
            || /ResizeObserver loop/.test(report.message)
            || (report.message === 'Script error.' && !report.stack);
    }

    function deliver(report) {
        try {
            sink.invokeMethodAsync('OnJsError', report).catch(function () { });
        } catch (e) { }
    }

    // The start error that index.html catches and reports can also surface as an unhandled
    // rejection, so the same error is kept once until Blazor runs.
    var seenBeforeStart = {};

    function capture(report) {
        if (isNoise(report)) return;

        if (!sink) {
            var key = report.name + '\n' + report.message;
            if (seenBeforeStart[key]) return;
            seenBeforeStart[key] = true;
        }

        if (sink) {
            deliver(report);
        } else if (pending.length < maxPending) {
            pending.push(report);
            persist();
        }
    }

    function create(kind, error, message, file) {
        var isError = error instanceof Error;
        return {
            kind: kind,
            name: isError ? error.name : (kind === 'rejection' ? 'UnhandledRejection' : 'Error'),
            message: String(isError ? error.message : message || describe(error)).slice(0, 2000),
            stack: String(isError && error.stack || '').slice(0, 8000),
            file: String(file || ''),
            route: location.pathname,
            occurredAt: new Date().toISOString()
        };
    }

    window.addEventListener('error', function (event) {
        // Failed resource loads (img, script) also arrive here but without a message.
        if (!event.message && !event.error) return;
        capture(create('error', event.error, event.message, event.filename));
    });

    window.addEventListener('unhandledrejection', function (event) {
        capture(create('rejection', event.reason, '', ''));
    });

    window.raskiErrorCapture = {
        // For errors that are caught, and so never reach the listeners above, but still count.
        report: function (error) {
            capture(create('rejection', error, '', ''));
        },
        connect: function (dotNetRef) {
            sink = dotNetRef;
            var queued = pending;
            pending = [];
            persist();
            queued.forEach(deliver);
        }
    };
})();
