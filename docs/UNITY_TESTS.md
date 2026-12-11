# Running Unity tests while the project is open

From PowerShell in the project folder:

```powershell
.\tools\Run-UnityTests.ps1
```

The default selection runs the physical blocking geometry, radio interaction,
and gumball tests. To select another fixture or run the complete EditMode suite:

```powershell
.\tools\Run-UnityTests.ps1 -TestFilter 'ScrewPuzzle.Tests.WorkshopHintTests'
.\tools\Run-UnityTests.ps1 -TestFilter ''
```

The script reads the required Unity version from `ProjectSettings/ProjectVersion.txt`.
Use `-UnityPath` if Unity is installed outside the standard Unity Hub location.

Each run copies Assets, Packages, and ProjectSettings into a fresh project under
`.utmp/UnityTests/`. It changes the copied company/product names so test PlayerPrefs
do not overwrite normal game progress. The open project and its Library stay in place.
Graphics remain enabled for shader and RenderTexture tests.
Scenes disabled in the shipping build profile are enabled in the copy so legacy
2D runtime tests can load and restart their levels.

Results, the Editor log, standard output, and standard error are saved under
`Logs/UnityTests/<run-id>/`. The script fails if Unity exits before creating results
or if tests fail. Both the snapshots and logs are Git-ignored.

Unity permits only one Editor instance per project. Starting batch tests against
an already-open project exits with code 1 and reports the project lock in standard
output; that explanation may be absent from the file selected with `-logFile`.
Use the isolated runner instead of removing `Temp/UnityLockfile` or stopping the
interactive Editor.
