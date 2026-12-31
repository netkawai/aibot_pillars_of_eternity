# Assembly inspection helpers (kept for reference)

These small C# tools use Mono.Cecil (bundled with the game at
`<game>\BepInEx\core\Mono.Cecil.dll`) to inspect the installed game's
`Assembly-CSharp.dll` without modifying it. They were used to diagnose the Od
Nua achievement tracking and save behavior.

Compile (PowerShell 5.1 / .NET Framework csc):

```powershell
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$cecil = 'C:\Users\kawai\AppData\Local\Programs\Steam\steamapps\common\Pillars of Eternity\BepInEx\core\Mono.Cecil.dll'
$dll = 'C:\Users\kawai\AppData\Local\Programs\Steam\steamapps\common\Pillars of Eternity\PillarsOfEternity_Data\Managed\Assembly-CSharp.dll'
foreach ($src in 'DumpAch.cs','DumpIL.cs','FindCalls.cs','FindField.cs') {
    $exe = [IO.Path]::ChangeExtension($src, '.exe')
    & $csc /nologo /out:$exe /r:$cecil $src
}
# Copy Mono.Cecil.dll next to the compiled tools (or run from that folder), then:
.\DumpIL.exe $dll type 'AchievementTracker'
.\DumpIL.exe $dll meth 'AchievementTracker::OnLevelLoaded'
.\FindCalls.exe $dll 'TrackedAchievementStat'
.\FindField.exe $dll 'm_trackedAchievementStatCount'
```

Useful discovery notes:
- `AchievementTracker/TrackedAchievementStat.NumLevelsOfOdNua` is index 23.
- Each Od Nua level has an `OnLevelLoaded` ScriptEvent calling
  `Void IncrementTrackedAchievementStat(TrackedAchievementStat)` with parameter
  `NumLevelsOfOdNua`.
- `AchievementTracker` state (including `m_trackedAchievementStatCount` and
  `m_trackedUniqueValues`) is serialized in `MobileObjects.save` inside the
  `.savegame` archive, so loading an older save resets tracked achievement
  progress to that save's values.
- `poe-save.ps1` / `read-achievement-stats.ps1` can read the saved counts
  without loading the save.
