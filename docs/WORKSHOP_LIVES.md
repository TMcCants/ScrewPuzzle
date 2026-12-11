# Game Over and lives

The five-space holding rack now ends the round as soon as its fifth screw arrives
and automatic transfers have finished. A matching three-screw color tray still
clears normally; it is not a failure. After Game Over, taps, hints, and bonus-tray
opening cannot recover that failed round.

Lives are shared by all six Workshop boards:

- New players start with five lives; five is always the maximum.
- Game Over spends one life. Repeated taps, leaving the board, or reopening its
  saved loss cannot spend that same life twice.
- One life returns every 15 minutes until five are available. UTC timestamps are
  saved, so recovery includes time spent outside the app.
- Losing another life does not reset a refill already in progress. Time spent
  at five lives is not banked for later.
- Winning and restarting an unfinished round do not spend a life.
- At zero lives, play and retry are blocked. The next-life countdown is visible;
  retry becomes available when a life returns.
- Failed runs are removed from Continue. Unfinished runs on other boards remain
  available; if opened with no lives, they can continue after a refill.

The life count and countdown appear on Home, the Toy Shop, and puzzle screens.
The Game Over screen offers Try Again and Back to Shop. At zero lives, Try Again
is disabled and shows the countdown.

## Phone check

1. On the gumball board, collect enough optional base screws to fill the rack.
   The fifth stored screw must immediately produce Game Over and spend one life.
2. Try another screw and a bonus tray: neither should continue the failed round.
3. Retry with lives remaining. The board resets; retry does not spend another life.
4. After five losses, confirm zero lives and a disabled retry button.
5. Close the app, wait 15 minutes, and return. One life should be available; after
   enough time away the total must stop at five.
6. Complete a board successfully and confirm no life is spent.

Automated tests use a controlled clock to check interval boundaries, multiple
offline refills, the five-life cap, duplicate-loss protection, closing during the
fifth screw's flight, zero-life retry gating, and preserving another unfinished board.

Validation: 21 targeted project tests and the isolated UI capture check passed
across the initial and follow-up runs. The latest result for each is recorded in
`Logs/WorkshopLivesVerification.json`. Game Over, out-of-lives, and shop renders
were reviewed at 540 × 960 and in the landscape Game View.

Phone build: `Logs/UnscrewWonders-Lives-20261025.apk` built with zero errors. Its
signature verifies and matches the previous Workshop test APK. Install over that
app; no automatic device installation has been performed. A previously saved run
whose rack is already full now resolves as Game Over once when resumed.
