// Reorders rows in a list rendered by Blazor. Markup: a container with [data-reorder-list="name"]
// whose direct children are the rows, each with a [data-reorder-handle] button. The rows only move
// visually while dragging; on drop .NET gets OnReorder(name, from, to) and re-renders the list,
// so Blazor stays the owner of the DOM. Pointer events instead of HTML5 drag and drop, which does
// not work with touch.

const edgeSize = 48;
const maxScrollStep = 14;

function rowsOf(list) {
    return Array.from(list.children).filter(el => el.querySelector("[data-reorder-handle]"));
}

function clearStyles(rows) {
    for (const row of rows) {
        row.style.transition = "none";
        row.style.transform = "";
        row.classList.remove("reorder-dragging");
    }
    // Flushes the reset before transitions are turned back on, so nothing animates back.
    void rows[0]?.offsetHeight;
    for (const row of rows) {
        row.style.transition = "";
    }
}

export function init(container, dotNetRef) {
    let drag = null;

    const notify = (list, from, to) =>
        dotNetRef.invokeMethodAsync("OnReorder", list.dataset.reorderList ?? "", from, to);

    const targetIndex = () => {
        const { tops, heights, from } = drag;
        const center = tops[from] + heights[from] / 2 + drag.offset;
        let to = from;

        for (let i = from + 1; i < tops.length && center > tops[i] + heights[i] / 2; i++) {
            to = i;
        }
        for (let i = from - 1; i >= 0 && center < tops[i] + heights[i] / 2; i--) {
            to = i;
        }
        return to;
    };

    const render = () => {
        const { rows, row, from, heights } = drag;
        drag.offset = drag.pointerY + window.scrollY - drag.startY;
        row.style.transform = `translateY(${drag.offset}px)`;

        const to = targetIndex();
        drag.to = to;

        rows.forEach((other, i) => {
            if (other === row) {
                return;
            }
            let shift = 0;
            if (from < to && i > from && i <= to) {
                shift = -heights[from];
            } else if (to < from && i >= to && i < from) {
                shift = heights[from];
            }
            other.style.transform = shift ? `translateY(${shift}px)` : "";
        });
    };

    // Touch scrolling is off on the handle, so the page scrolls by itself near the screen edges.
    const autoScroll = () => {
        if (!drag) {
            return;
        }

        const y = drag.pointerY;
        let step = 0;
        if (y < edgeSize) {
            step = -Math.ceil(((edgeSize - y) / edgeSize) * maxScrollStep);
        } else if (y > window.innerHeight - edgeSize) {
            step = Math.ceil(((y - (window.innerHeight - edgeSize)) / edgeSize) * maxScrollStep);
        }

        if (step) {
            const before = window.scrollY;
            window.scrollBy(0, step);
            if (window.scrollY !== before) {
                render();
            }
        }

        drag.frame = requestAnimationFrame(autoScroll);
    };

    const end = async commit => {
        if (!drag) {
            return;
        }

        const { list, rows, row, from, to, frame, handle, pointerId } = drag;
        drag = null;
        cancelAnimationFrame(frame);
        document.documentElement.classList.remove("reordering");
        if (handle.hasPointerCapture(pointerId)) {
            handle.releasePointerCapture(pointerId);
        }

        if (!commit || to === from) {
            // Animates the rows back to where they started.
            row.classList.remove("reorder-dragging");
            row.style.transition = "";
            for (const r of rows) {
                r.style.transform = "";
            }
            return;
        }

        row.style.transition = "none";
        try {
            // Blazor has moved the rows when this returns, so the offsets can go without a jump.
            await notify(list, from, to);
        } finally {
            clearStyles(rows);
        }
    };

    const onPointerDown = e => {
        const handle = e.target.closest?.("[data-reorder-handle]");
        if (!handle || !container.contains(handle) || drag || (e.pointerType === "mouse" && e.button !== 0)) {
            return;
        }

        const list = handle.closest("[data-reorder-list]");
        const row = list && Array.from(list.children).find(el => el.contains(handle));
        if (!row) {
            return;
        }

        const rows = rowsOf(list);
        const rects = rows.map(r => r.getBoundingClientRect());

        e.preventDefault();
        handle.setPointerCapture(e.pointerId);
        document.documentElement.classList.add("reordering");
        row.classList.add("reorder-dragging");
        row.style.transition = "none";

        drag = {
            list,
            rows,
            row,
            handle,
            pointerId: e.pointerId,
            from: rows.indexOf(row),
            to: rows.indexOf(row),
            tops: rects.map(r => r.top + window.scrollY),
            heights: rects.map(r => r.height),
            startY: e.clientY + window.scrollY,
            pointerY: e.clientY,
            offset: 0,
            frame: 0
        };
        drag.frame = requestAnimationFrame(autoScroll);
    };

    const onPointerMove = e => {
        if (!drag || e.pointerId !== drag.pointerId) {
            return;
        }
        drag.pointerY = e.clientY;
        render();
    };

    const onPointerUp = e => {
        if (drag && e.pointerId === drag.pointerId) {
            end(true);
        }
    };

    const onPointerCancel = e => {
        if (drag && e.pointerId === drag.pointerId) {
            end(false);
        }
    };

    const onKeyDown = async e => {
        if (drag || (e.key !== "ArrowUp" && e.key !== "ArrowDown")) {
            return;
        }

        const handle = e.target.closest?.("[data-reorder-handle]");
        const list = handle?.closest("[data-reorder-list]");
        if (!handle || !list || !container.contains(handle)) {
            return;
        }

        e.preventDefault();
        const rows = rowsOf(list);
        const from = rows.findIndex(r => r.contains(handle));
        const to = from + (e.key === "ArrowUp" ? -1 : 1);
        if (from < 0 || to < 0 || to >= rows.length) {
            return;
        }

        await notify(list, from, to);

        // Moving a focused element in the DOM drops its focus, so it is given back.
        rowsOf(list)[to]?.querySelector("[data-reorder-handle]")?.focus();
    };

    container.addEventListener("pointerdown", onPointerDown);
    container.addEventListener("pointermove", onPointerMove);
    container.addEventListener("pointerup", onPointerUp);
    container.addEventListener("pointercancel", onPointerCancel);
    container.addEventListener("keydown", onKeyDown);

    return {
        dispose() {
            end(false);
            container.removeEventListener("pointerdown", onPointerDown);
            container.removeEventListener("pointermove", onPointerMove);
            container.removeEventListener("pointerup", onPointerUp);
            container.removeEventListener("pointercancel", onPointerCancel);
            container.removeEventListener("keydown", onKeyDown);
        }
    };
}
