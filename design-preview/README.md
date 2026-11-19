# New game design playground

Local reference prototype, separate from the Avalonia application. No packages
or network services are needed:

```powershell
python -m http.server 8765 --bind 127.0.0.1 --directory design-preview
```

Open <http://127.0.0.1:8765>. Compare confirmation first, confirmation after
settings, or a warning on the settings page; one/two setup pages; and the current
or refined layout. Try unfinished, empty, and completed matches. The game board,
setup controls, cancellation, and independent help examples are interactive.
Computer moves are illustrative, not the desktop search implementation.

The desktop implementation currently uses confirmation first and two setup pages.
After confirming, Escape goes from settings to modes and stays on the mode page;
there is no close or Cancel button that returns to the previous match.
Other prototype choices are proposals for review.
