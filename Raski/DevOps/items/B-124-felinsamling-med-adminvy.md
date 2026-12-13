# B-124: Felinsamling med adminvy

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-13
- **Klar:** 2026-12-13

## Beskrivning
Fel som uppstår i appen försvinner i dag. Ohanterade undantag i Blazor visar bara felrutan
`#blazor-error-ui`, JS-fel och avvisade promises loggas bara i webbläsarens konsol, och de
drygt hundra `catch`-blocken visar ett meddelande för användaren men sparar inget. Vi vet
alltså inte vilka fel som händer, hur ofta, eller i vilken version.

Appen ska samla in felen i Firestore, grupperade per fel, och visa dem i en adminvy så att vi
ser de vanligaste felen och kan åtgärda dem.

## User story
Som utvecklare och global admin vill jag se vilka fel som uppstår i appen, hur ofta och i
vilken version, så att jag kan prioritera och rätta de vanligaste.

## Acceptanskriterier
- [x] Ohanterade undantag i Blazor sparas. En egen `ILoggerProvider` tar emot de undantag som
  Blazor loggar som `Error`/`Critical`. Även `TaskScheduler.UnobservedTaskException` fångas.
- [x] JS-fel (`window.onerror`) och ohanterade promise-avvisningar (`unhandledrejection`)
  sparas. Fel från en start där Blazor aldrig kom igång sparas i `localStorage` och skickas
  vid nästa start.
- [x] Fel som fångas i `catch`-block rapporteras med `ErrorReporting.Report(ex)`. Komponent och
  metod registreras automatiskt. Alla `catch (Exception)`/`catch (JSException)` i `Features/`
  rapporterar (95 st).
- [x] Varje fel får ett fingeravtryck (källa + feltyp + normaliserat meddelande + översta egna
  stackraden, eller komponent och metod för fångade fel) så att samma fel grupperas, med antal,
  första och senaste tidpunkt, versioner och antal berörda användare.
- [x] Adminvyn `/admin/fel` (länkad från `/admin`) listar felen sorterade på antal, med filter på
  period, version och status, och visar stackspår, sida (route), enhet/webbläsare, berörda
  användare och senaste förekomster.
- [x] En global admin kan markera ett fel som åtgärdat (det kommer tillbaka om det uppstår i
  den version som var släppt när det markerades eller en senare) eller radera det.
- [x] Rapporteringen kan aldrig själv krascha appen eller hamna i en loop: fel i
  rapporteringen sväljs, samma fel skickas högst en gång per session och högst 25 rapporter
  skickas per session.
- [x] Inga personuppgifter utöver uid sparas: e-postadresser rensas ur meddelande och stackspår,
  och sökvägen sparas utan query-sträng. Testmiljön och produktionen har olika
  Firebase-projekt och samlar därför in var för sig.
- [x] `firestore.rules`: inloggade får bara skapa en förekomst med validerade fält och
  storlekar och sin egen uid. Bara global admin får läsa, markera och radera.

## Öppna frågor
- Ska även fel från utloggade användare (t.ex. på `/login`) samlas in? I dag väntar de i minnet
  tills någon loggar in och går förlorade annars. Kräver att reglerna tillåter skrivning utan
  inloggning.
- Ska användaren kunna lägga till en kommentar ("vad gjorde du?") när felrutan visas, likt
  önskemålen?
- Vill vi få en notis vid nya fel (kräver Cloud Function eller liknande, som appen inte har i
  dag) eller räcker adminvyn?

## Tekniska noteringar
- Alternativet Sentry (färdig Blazor WASM-SDK) valdes bort: felen och användardata skulle
  hamna hos en tredjepart, och en egen lösning i Firestore passar arkitekturen utan backend.
- `IErrorReportingService`/`ErrorReportingService` (singleton) samlar allt.
  `ErrorReportingLoggerProvider` skickar vidare ohanterade undantag, och
  `wwwroot/js/error-capture.js` (laddas tidigt i `index.html`) fångar JS-fel och lämnar dem
  till tjänsten när `App.razor` har startat den.
- `ErrorFingerprint` normaliserar bort id:n, siffror, värdnamn, radnummer och hashade
  filnamn och räknar en FNV-1a-hash (16 hex-tecken).
- Datamodell: en förekomst per dokument i `errorReports/{autoId}` (`fingerprint`, `source`
  `unhandled`/`caught`/`js`, `type`, `message`, `stack`, `context`, `route`, `version`, `uid`,
  `createdAt`, `userAgent`). Adminvyn hämtar förekomsterna för perioden och
  grupperar i klienten. Det håller reglerna enkla (bara create) och utan räknare som kan
  manipuleras. Volymen i Raski är liten nog för det. `errorGroups/{fingerprint}` håller
  `resolvedAt`, `resolvedVersion` och `resolvedByUid` när ett fel markerats som åtgärdat.
- Rensning: ingen automatisk. Förekomster ligger kvar tills de raderas i adminvyn. Firestores
  TTL-policyer kräver fakturering (Blaze), och raski-test har den inte påslagen. Behövs
  rensning senare: lägg till ett timestamp-fält och en TTL-policy, eller rensa från adminvyn.
- Tjänster (`Services/`) rapporterar inte sina egna `catch`-block: de är medvetet best effort,
  och `AuthService` kan inte bero på tjänsten (cirkulärt beroende).

## Beslut
- 2026-12-13: Egen lösning i Firestore i stället för Sentry. Typ `Utveckling` bekräftad av
  användaren.
- 2026-12-13: En förekomst per dokument och gruppering i adminvyn, i stället för ett
  uppräknat dokument per fel.
- 2026-12-13: Alla fel behålls till att börja med, ingen automatisk rensning (användarens
  beslut, efter att TTL visat sig kräva fakturering).
