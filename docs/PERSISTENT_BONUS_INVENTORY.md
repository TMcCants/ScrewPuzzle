# Persistent bonus inventory and eight-hole overflow

November 14, 2026. User approved persistent unused tools, a maximum of eight overflow holes, and crash recovery. Preserve the opening screen and all twenty-four approved board designs.

## Player rules

- Brooms, magnets and drills are saved with the player's local wallet. Unused quantities survive board changes, wins, losses, retries, app restarts and recompilation. There is no gameplay inventory cap of 999.
- Using an owned tool spends exactly one. An ineligible action does not spend stock or coins. Board buttons display owned quantities; the rescue dialog says USE OWNED TOOL.
- Overflow starts with five holes. Three drills can add three holes, up to eight. A drill cannot rescue a full overflow tray. Expansion and extra color trays stay with an unfinished attempt on resume, then reset for a new attempt. Unused tools do not reset.
- Broom clears overflow; magnet completes one randomly selected eligible active tray, including blocked matching screws. Those behaviors and the physical blocking rules are unchanged.
- Existing gifts still occur once per eligible level, but now add tools to persistent stock. Prices remain broom 200, magnet 250 and drill 150 coins; extra color trays cost 150 then 250. Coin purchases still activate immediately. A completed rewarded tool offer activates when eligible; an earned tool received after leaving/retrying stays in inventory instead of being lost or automatically applied to another board.
- Extra color tray unlocks remain attempt-specific effects. They are separate from drills and are not a banked tool type.

## Storage and recovery

The existing economy JSON stores coins, tool counts, reward/payment receipts and policy version 2. Each stock grant/debit/return and its receipt are committed together. Gift counts and their once-per-level marker are also committed together. The migration preserves all available old wallet stock plus unused active-attempt stock, keeps coins/progress/reward history, and saves the prior economy JSON under BeforePersistentInventory. It does not resurrect tools already spent or expired in older builds.

The durable bonus journal is prepared before a debit. The run action is saved before the journal certifies application. Recovery checks both proof locations. A committed effect stays spent and resumes from the run. An interrupted owned-tool debit returns that tool once; an unapplied coin purchase refunds coins once. An earned ad tool with no committed effect remains one unused tool, rather than automatically modifying the resumed board. Returned/refunded transaction IDs cannot authorize another effect. Repeated callbacks/recovery cannot duplicate stock, refunds or effects.

Existing nine-hole saves are backed up per attempt. A fourth drill is removed from the normalized action log and returned once. If the ninth hole was occupied, the game retains the valid eight-hole checkpoint, returns unapplied later tool effects (or color-tray coin value), and adds one recovery broom without charging a life. The original action log remains in the backup. Subsequent resume uses the normalized log and does not repeat compensation.

## Verification and delivery

See Logs/PersistentInventoryValidation.json for final results, source/asset hashes, APK verification and earlier test reports. Coverage includes persistent counts above 999; old-stock migration; interrupted debits; saved effects before/after run cleanup; earned/late/duplicate ads through a test provider; refund transaction reuse; portrait/tablet eight-hole controls; win/loss/retry/resume; all twenty-four boards; both forms of old nine-hole saves; guide/refill UI; existing purchases, lives, opening, profiles, navigation and free-tray puzzle routes.

All 79 distinct latest Unity cases passed. Four additional probes abruptly terminated only their guarded isolated editor processes (observed exit code -1), then launched fresh processes to recover saved data. An unapplied owned debit returned stock from two to three; a committed run action retained two; an earned ad receipt produced one unused tool (three to four); and an unapplied 150-coin debit returned 1,850 to 2,000 without granting a tool. Repeated recovery did not change those results. The temporary probe helper never enters the root project or player build. Evidence is in Logs/InventoryDiskCrash-*.json.

Preserved 509 of 516 existing runtime/resource/scene files. Only seven shared economy/puzzle/HUD/test-wallet/guide files changed. Source/resources/scenes match both test copies and the APK builder. Earlier fixture failures remain in XML evidence and are superseded by passing reruns: fresh progression needed explicit migration flags, and captured test coroutines needed to be created after Play-mode domain reload.

APK: Logs/UnscrewWonders-PersistentBonuses.apk, 66,250,401 bytes (about 66 MB). Build succeeded with zero errors; twelve existing SDK remote-source/manifest-fetch warnings remain. Signature and the prior debug certificate/package are verified. ARM64, API 25 minimum/36 target, version 0.9.0/code 6, all 29 build scenes. No physical installation was performed because no Android device was connected.

This is local saving using the existing PlayerPrefs system. Tests exercise interrupted transaction boundaries and reloads; they do not establish resilience to arbitrary storage corruption, cloud/device synchronization, physical Android performance or Apple compatibility. Live ad/billing accounts and paid bundle integration remain separate roadmap work.

The internal test build retains test coins. Home → Settings → REFILL TEST COINS + TOOLS raises the wallet to at least 10,000 coins and at least three of each tool, without reducing larger balances or changing a saved attempt. Automatic editor coin refills do not repeatedly replenish tools. Disable the existing internal playtest flags before public release.

## Short phone checklist

1. Refill the test wallet. Use one drill: holes become six and three drills become two. Leave and resume; both counts should stay correct.
2. Change boards or restart: holes return to five; the two unused drills remain. Use three drills on one fresh attempt and confirm eight is the maximum, with no fourth charge. A full tray must reject a drill.
3. Use a broom and magnet and confirm each count drops by one. Finish or lose a board; unused tools must remain.
4. Close/reopen after a tool use: its saved effect and spent count should both remain, with no extra charge. If a transaction is interrupted before its effect saves, the tool/coins should return once.
5. Confirm the approved opening and toys are unchanged. If resuming an old occupied nine-hole save, use the supplied recovery sweep and check the returned drill.
