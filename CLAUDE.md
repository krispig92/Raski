# Raski – instruktioner för Claude Code

Projektets gemensamma instruktioner (arkitektur, mönster, UI, kodstil, backlog, versioner och
branchflöde) ligger i Copilot-filen och gäller fullt ut även för Claude Code:

@.github/copilot-instructions.md

## Det här gäller specifikt för Claude Code

Det som står här går före motsvarande Copilot-/VS-regler ovan.

- **Bygg med `dotnet build Raski/Raski/Raski.csproj`** från repots rot innan du rapporterar
  något som klart, och åtgärda varningar som ändringen orsakat. Visual Studio körs inte
  samtidigt som Claude Code, så reglerna om `run_build` och om att aldrig köra `dotnet` i
  terminalen gäller bara Copilot i VS.
- **En worktree per backlog-objekt:** arbete på ett objekt görs alltid i en egen git-worktree,
  `.claude/worktrees/B-XXX` med branchen `feature/B-XXX-slug` från `origin/develop`. Starta och
  avsluta med skillen `start-backlog-item` i `.claude/skills/`. Flera sessioner körs ofta
  samtidigt, och i samma mapp byter de branch under varandra och får med varandras ändringar i
  commits. Huvudmappen står alltid på `develop`: byt aldrig branch där och gör inget
  feature-arbete där. En session arbetar med ett objekt i taget. Pusha första gången med
  `git push -u origin HEAD`.
- **Backlog-objekt** skapas med skillen `add-backlog-item` i `.claude/skills/`. Arbetet på dem
  startas med `start-backlog-item`.
- **Commits** valideras av commitlint (`.githooks/commit-msg`, Conventional Commits). Ämnesraden
  skrivs på svenska med typ enligt backlog-typen (Funktion/Patch → `feat`, Bugg → `fix`,
  Utveckling → `chore`/`docs`/`refactor`/`ci` …) och med `(B-XXX)` sist när det finns ett objekt.
- **Release ("dags för release"):** börja alltid med en sammanfattning och vänta på att
  användaren godkänner den innan något görs i git. Sammanfattningen visar version och
  höjning, vilka objekt som ingår per typ och vilka `Utveckling`-objekt som följer med utan
  release notes. Den visar också vilka objekt som sätts till Klar vid releasen (LifeHub D-019) och hela den föreslagna posten i `release-notes.json`
  (`highlights` och `notes`) ordagrant. Skapa release-branchen, merga till `main` och tagga först
  efter godkännandet, med användarens ändringar av texten. Gör releasen i en egen worktree,
  `.claude/worktrees/release-vX.Y.Z`, eftersom huvudmappen står på `develop`.
- **Miljö:** Windows. Både PowerShell och Git Bash finns; `node`, `dotnet` och `gh` är installerade.
