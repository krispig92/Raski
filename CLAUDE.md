# Raski – instruktioner för Claude Code

## Arbetssätt

- **Bygg med `dotnet build Raski/Raski/Raski.csproj`** från repots rot innan du rapporterar
  något som klart, och åtgärda varningar som ändringen orsakat.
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

## Vad är Raski?

Blazor WebAssembly-app (.NET 10, PWA) för att planera måltider och inköp inför en resa. Ingen egen backend – klienten pratar direkt med **Firebase** (Authentication + Cloud Firestore) via det modulära Firebase JS SDK v10 genom JS-interop.

## Solution och struktur

Solution: `Raski/Raski.slnx` med ett enda projekt: `Raski/Raski/Raski.csproj` (`Microsoft.NET.Sdk.BlazorWebAssembly`, `net10.0`, nullable + implicit usings på).
Raski/                        # repo-rot
  firebase.json, firestore.rules, firestore.indexes.json
  README.md, APP_PROMPT.md
  Raski/
	Raski.slnx
	Raski/
	  Program.cs              # DI-registrering (alla tjänster är singletons)
	  App.razor               # Router, startar AuthService + ThemeService
	  _Imports.razor          # alla feature-namespace är redan importerade
	  Models/                 # Trip, Meal, Ingredient, ShoppingListItem, UserProfile
	  Services/               # I*Service + implementationer
		Firebase/             # FirebaseInterop, FirestoreQuery, dokument-DTO:er
	  Features/               # UI grupperat per funktion
		Account/ Admin/ Meals/ ShoppingList/ Trips/
	  Layout/                 # MainLayout, NavMenu, EmptyLayout
	  Pages/                  # NotFound
	  Shared/                 # AuthGuard, AutoComplete, Confetti, ThemeToggle
	  wwwroot/
		appsettings.json      # Firebase-konfiguration
		css/theme.css         # designsystem (tokens + globala klasser)
		css/app.css           # Blazor-boilerplate (felruta, laddindikator)
		js/firebase-interop.js, js/theme-interop.js
		service-worker*.js, manifest.webmanifest

## Routes

| Route | Komponent |
| --- | --- |
| `/` | `Features/Trips/TripList.razor` |
| `/login` | `Features/Account/Login.razor` |
| `/on-boarding` | `Features/Onboarding/Onboarding.razor` |
| `/resor/ny`, `/resor/{TripId}/redigera` | `Features/Trips/TripEditor.razor` |
| `/resor/{TripId}` | `Features/Trips/TripOverview.razor` |
| `/resor/{TripId}/inkopslista` | `Features/ShoppingList/ShoppingListView.razor` |
| `/resor/{TripId}/kostnader` | `Features/Trips/TripCosts.razor` |
| `/resor/{TripId}/kostnader/ny-utgift`, `/resor/{TripId}/kostnader/utgifter/{ExpenseId}` | `Features/Trips/TripExpense.razor` |
| `/resor/{TripId}/kostnader/installningar` | `Features/Trips/TripCostSettings.razor` |
| `/about`, `/about/skulder` (så räknas skulderna ut) | `Features/About/About.razor`, `DebtCalculation.razor` |
| `/ingredienser` | `Features/Admin/IngredientAdmin.razor` |
| `/admin` | `Features/Admin/AdminHome.razor` |
| `/not-found` | `Pages/NotFound.razor` |

Routes är på svenska. Följ det mönstret vid nya sidor.

## Dataåtkomst

- All Firestore-åtkomst går genom `Services/Firebase/FirebaseInterop.cs`, en typad wrapper runt `wwwroot/js/firebase-interop.js`. JS-modulen laddas lazily en gång.
- Komponenter anropar **aldrig** `IJSRuntime` direkt mot Firebase – de injicerar en tjänst (`IMealService`, `ITripService`, `IIngredientService`, `IShoppingListService`, `IAuthService`, `IThemeService`).
- Firestore-collections: `users/{uid}`, `trips/{tripId}`, `trips/{tripId}/members/{uid}`, `trips/{tripId}/meals/{mealId}`, `trips/{tripId}/shoppingState/{ingredientId}`, `ingredients/{id}`, `units/{id}`, invitations per lowercased e-post, `errorReports/{id}` och `errorGroups/{fingerprint}` (felinsamling).
- **Resans kostnader (B-057)** ligger i Kronas databas `costsplit` i samma Firebase-projekt och nås bara via paketet `Krona.Groups` (GitHub Packages, `nuget.config`) och `ITripCostService`. Raski har ingen egen kod som läser eller skriver i `costsplit`; resan sparar bara `kronaGroupId`. Paketversionen står i `KronaGroupsVersion` i `Raski.csproj` (lokalt och produktion, alltid en stabil version vid release); testmiljön tar senaste 0.2.x vid varje deploy. Paketets namnrymder importeras bara i kostnadsfilerna, eftersom `Krona.Groups.Models.UserProfile` krockar med Raskis.
- **Gemensam profil (B-138):** Swish-numret ligger i `profiles/{uid}` i databasen `lifehub`, delat med Krona, och nås bara via paketet `LifeHub.Identity` och `ISwishNumberService`. `AuthService` skapar eller uppdaterar profilen vid varje inloggning.
- Åtkomstregler ligger i `firestore.rules`. **Ändrar du datamodellen, kontrollera om reglerna också behöver uppdateras.**

### Dokument-DTO:er (viktigt mönster)

Varje Firestore-dokument har **två** mappningstyper som måste hållas i synk:

1. `Services/Firebase/FirestoreDocuments.cs` – `internal` typer för vanliga queries.
2. `Services/Firebase/MealDocumentPayload.cs` / `ShoppingStatePayload.cs` – `public` typer för realtidslyssnare, eftersom `[JSInvokable]`-metoder kräver publika signaturer.

Lägger du till ett fält på t.ex. `Meal` måste du uppdatera: modellen, `MealDocument`, `MealDocumentPayload` **och** skrivningen i `MealService.SaveAsync`.

Använd `FirestoreFormat` (`ToIso`, `ParseDate`, `UtcNow`) för datum/tider. `DateOnly` i modellerna, ISO-strängar i Firestore.

### Realtidslyssnare

Mönstret finns i `MealService.ObserveMeals` / `ShoppingListService`: en bounded `Channel` med kapacitet 1 och `DropOldest` + en publik bridge-klass med `[JSInvokable] OnSnapshotAsync` / `OnSnapshotAsyncError`. Komponenten konsumerar via `await foreach` i en `Task.Run`, med `CancellationTokenSource` som städas i `IAsyncDisposable.DisposeAsync`. Återanvänd detta mönster för nya lyssnare.

## UI-konventioner

- **Språk i UI: svenska.** Kod, kommentarer, typnamn och identifierare: engelska.
- Komponenter ligger i `Features/<Område>/` med tillhörande `.razor.css` (scoped CSS). Återanvändbart utan domänkoppling hamnar i `Shared/`.
- Använd designsystemet i `wwwroot/css/theme.css` i stället för egna färger/mått:
  - Tokens: `--space-1..6`, `--border`, plus färgtokens; mörkt tema via `[data-theme="dark"]`.
  - Globala klasser: `card`, `card-interactive`, `btn`, `btn-primary`, `btn-secondary`, `btn-danger`, `btn-delete` (dämpad röd ✕-ikonknapp på listrader), `btn-icon`, `btn-sm`, `tag`, `tag-accent`, `field`, `field-label`, `page-header`, `stack`, `row-inline`, `muted`, `spacer`, `empty-state`, `error-banner`, `validation-message`.
  - Scoped CSS ska bara innehålla komponentspecifik layout.
- Mobil först. Tillgänglighet är ett krav: `aria-label` på ikonknappar, `role`/`tabindex` på klickbara ytor, `aria-modal` på dialoger.
- Formulär i appen är oftast handrullade (`@bind` + manuell validering med ett `errorMessage`-fält som visas i en `error-banner`) snarare än `EditForm`. Följ omgivande fils stil.
- **Felinsamling:** ett `catch`-block i en komponent som fångar `Exception` eller `JSException` anropar `ErrorReporting.Report(ex);` (`@inject IErrorReportingService ErrorReporting`) innan felet visas eller sväljs, så att det syns i `/admin/fel`. Komponent och metod registreras automatiskt. Ohanterade undantag och JS-fel fångas centralt och behöver inget anrop. `OperationCanceledException` och `JSDisconnectedException` rapporteras inte.
- Bekräftelsepromptar (t.ex. radera) ska visas som modaldialoger med en bakgrund, inte som inline-sektioner på sidan.

## Kodstil

- C# 13 / .NET 10, file-scoped namespaces, `sealed` klasser, primary constructors för tjänster (`public sealed class MealService(FirebaseInterop interop, ...)`).
- Collection expressions (`[]`, `[.. items]`), `is not null`, target-typed `new`.
- Nullable är påslaget – undvik `!` och lös null-varningar på riktigt.
- Kommentarer är sparsamma och förklarar *varför*, inte *vad*. Lägg inte till brusiga kommentarer.
- Tjänstemetoder tar `CancellationToken ct = default` sist.

## Arbetsflöde

- Bygg innan du är klar. Det finns inga automatiska tester i repot. Bygg med `dotnet build` (se Arbetssätt).
- Nya tjänster registreras som singleton i `Program.cs`.
- Nya feature-namespace läggs till i `_Imports.razor`.
- Hemligheter: `wwwroot/appsettings.json` innehåller Firebase-konfiguration – lägg aldrig till andra hemligheter i repot.
- Backloggen ligger i `Raski/DevOps/`: `backlog.md` är ett **index** (tabellerna Öppna och Klara), varje objekt är en egen fil `items/B-XXX-titel-som-slug.md` skapad från `mall.md`, och beslut som gäller flera objekt ligger i `beslut/`. Skriv på svenska.
- Önskemål från appen (kopierade från `/admin/onskemal`, börjar med `Önskemål <id>`) kopplas till backlog-objekt med raden `- **Önskemål:** <id>, <id>` i objektfilen; motsvarar önskemålet ett befintligt objekt läggs id:t till där. Avböjda önskemål registreras i `Raski/DevOps/onskemal-avbojda.md` (fråga om motiveringen ska visas). Vid bygget skapar `tools/feature-request-status/generate.mjs` filen `wwwroot/feature-request-status.json` (genererad, inte incheckad) som appen visar statusen från. Kräver `node`.
- När en funktion diskuteras eller en ändring begärs, skapa alltid ett backlog-objekt (ny fil i `items/` + rad i tabellen **Öppna** i `backlog.md`) innan eller samtidigt som du implementerar den. Ta fram ID:t med `node tools/backlog-check/check.mjs --next-id` (tittar på `origin/develop`, alla brancher och alla worktrees), inte från tabellerna. `.githooks/pre-push` och CI stoppar ett ID som krockar med ett annat objekt på `develop`. Strukturen följer mallen: ID B-XXX, status, typ, prioritet, skapad-datum, beskrivning, user story, acceptanskriterier, öppna frågor, tekniska noteringar, beslut.
- Varje backlog-objekt har en **Typ**: `Funktion` (märks för användaren som något nytt), `Patch` (mindre förbättring som användaren märker): commit-typ feat, ger patch-höjning och tas med i release notes. `Bugg` (rättar fel som användaren märker) eller `Utveckling` (refaktorering, verktyg, dokumentation, backlog, process – inget användaren märker). Mappning från backlog-typ: Funktion → `feat`, Patch → `feat`, Bugg → `fix`.
- Markera backlog-objekt som "Klar" (sätt **Status: Klar** och **Klar:**-datum i objektfilen och flytta raden från **Öppna** till **Klara** i `backlog.md`) när användaren säger att det är klart, och senast när det släpps till `main`: vid release sätts alla objekt som ingår till Klar automatiskt, utan att fråga (LifeHub D-019). När det är klart, commita och pusha. Versionen i `<Version>` i `Raski/Raski/Raski.csproj` höjs **på `develop`** så fort ett objekt blir klart, så att testmiljön visar rätt kommande version. Höj bara om objektet kräver en större höjning än den som redan gjorts sedan senaste release (t.ex. ligger `1.0.2` redan på `develop` och ett `Funktion`-objekt blir klart → `1.1.0`; blir sedan en `Bugg` klar ändras inget). Testmiljön visar versionen som `X.Y.Z-rc.N`, där N är antalet commits sedan senaste release-tagg (räknas av `deploy-test.yml`). Höjningen beror på typen:
  - `Funktion` (`feat`): höj **minor** och nollställ patch (t.ex. `0.4.2` → `0.5.0`).
  - `Patch` (`feat`): höj **patch** (t.ex. `0.4.2` → `0.4.3`). Tas med i release notes.
  - `Bugg` (`fix`): höj **patch** (t.ex. `0.4.2` → `0.4.3`).
  - `Utveckling` (övriga typer): **ingen** versionshöjning och ingen release notes-post.
  - Innehåller en release minst ett `Funktion`-objekt höjs minor, annars patch om den innehåller `Patch` eller `Bugg`.
  Appen släpptes i version 1.0.0; reglerna ovan för minor och patch gäller fortsatt (major höjs bara när användaren uttryckligen ber om det).
  - Release notes skrivs i `wwwroot/release-notes.json`. `notes` innehåller alla `feat`/`fix`-rader och visas på Om Raski™. Har releasen fler än cirka 4 rader, lägg även till `highlights`: högst cirka 4 punkter grupperade efter vad användaren märker, viktigast först. `highlights` visas i popupen när appen öppnas och ska vara korta och övergripande, en kort mening per punkt som säger vad som blivit bättre utan detaljer om vad som är gjort, t.ex. "Förbättrad användarupplevelse för Måltider och Ta med hemifrån." eller "Snabbare start när du redan är inloggad." Detaljerna hör hemma i `notes`. Innehåller releasen flera `Patch`- eller `Bugg`-objekt som inte ryms i de övriga punkterna ska `highlights` alltid avslutas med punkten "Buggfixar och små förbättringar". Popupen visar `highlights` om det finns, annars `notes`.
  
## Branchflöde
- **Feature:** skapa alltid en ny feature-branch (`feature/B-XXX-slug`) från `develop` innan du börjar arbeta på en ny funktion/backlog-objekt, snarare än att arbeta på den för närvarande checkade branchen. Nya funktioner och ändringar utvecklas i en feature-branch som skapas från `develop` och mergas tillbaka till `develop` först när arbetet är klart. `develop` ska alltid gå att släppa; stora funktioner delas upp eller döljs bakom en konfigurationsflagga.
- **Worktrees:** varje backlog-objekt arbetas med i en egen git-worktree under `.claude/worktrees/B-XXX` (se Arbetssätt), medan huvudmappen står på `develop`. Ändra, flytta eller ta inte bort de mapparna eller deras `feature/`-brancher; de kan höra till en session som pågår. `git worktree list` visar vilka som finns.
- **Test:** push till `develop` publicerar testmiljön (`.github/workflows/deploy-test.yml`, se `deploy/test/README.md`).
- **Release:** skapa `release/vX.Y.Z` från `develop`. Uppdatera release notes, sätt alla objekt som ingår och inte redan är klara till Klar (LifeHub D-019) och fyll i **Released** i backloggen i en commit på release-branchen. Versionen är redan höjd på `develop` för objekt som var klara; kräver ett objekt som blir klart först vid releasen en större höjning, görs den i release-branchen. Öppna en PR `release/vX.Y.Z` → `main` och merga den med **merge commit** (inte rebase, så att `main` och `develop` delar historik). Tagga merge-committen på `main` med `vX.Y.Z` (t.ex. `v0.28.0`). Push till `main` publicerar produktion (en enda körning). Öppna därefter en PR `main` → `develop` och merga den med merge commit så att versionen finns där. Feature-PR:er in i `develop` mergas med rebase.
- **Hotfix:** brådskande buggfixar i produktion görs i `hotfix/B-XXX-slug` från `main`. Höj patch i en commit på hotfix-branchen, öppna en PR mot `main` och merga med merge commit, tagga, och merga sedan `main` tillbaka till `develop` via PR med merge commit. En hotfix-branch kan provas i testmiljön först genom att köra arbetsflödet manuellt (*Run workflow*).
- När du redigerar tabellerna i `Raski/DevOps/backlog.md`, följ reglerna i filen: ersätt alltid hela raden och läs igenom tabellerna efteråt. **Öppna** har kolumnerna ID, Titel, Typ, Status, Prioritet, Skapad i nummerordning; **Klara** har ID, Titel, Typ, Prioritet, Klar, Released med senast klar överst. **Released** lämnas tom tills objektet går till `main`; vid release/hotfix fylls versionen (t.ex. `1.1.0`) i för alla objekt som ingår.

## ⚠️ KRITISKT: Redigering av backlog-tabellerna

Tabellerna i `Raski/DevOps/backlog.md` har gått sönder flera gånger. Ett känt fel: texten som skulle ersättas (`old_string`) matchade bara **slutet** av en rad (t.ex. `| Utveckling | Idé | – | 2026-10-22 |`), så att början av raden med ID och titel försvann. Samma fel har tagit bort början av punkter och rubriker i den här filen och i README, så ersätt alltid hela punkter och stycken även i vanlig text. Följ därför ALLTID detta:

1. Läs tabellen med radnummer **innan** du ändrar.
2. `old_string` och `new_string` ska bestå av **hela rader**, från `| [B-XXX](items/...)` till sista `|`. Matcha aldrig på ett radfragment eller på bara de sista kolumnerna.
3. För att lägga till en rad: ta med hela föregående rad (inkl. ID-länken) i `old_string` och upprepa den oförändrad i `new_string` följt av den nya raden.
4. Läs tabellen igen **efter** ändringen och kontrollera rad för rad att varje rad börjar med `| [B-XXX](items/B-XXX-....md) |`, har rätt antal kolumner och att inga rader har försvunnit eller dubblerats.
5. Rapportera aldrig arbetet som klart förrän denna kontroll är gjord och eventuella fel är rättade.
