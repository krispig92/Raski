# B-124: Felinsamling med adminvy

- **Status:** Idé
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-13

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
- [ ] Ohanterade undantag i Blazor sparas (fångas centralt, t.ex. via en egen `ILoggerProvider`
  som tar emot det som Blazor loggar som `Critical`/`Error`).
- [ ] JS-fel (`window.onerror`) och ohanterade promise-avvisningar (`unhandledrejection`)
  sparas, även fel som uppstår innan Blazor har startat där det går.
- [ ] Fel som fångas i `catch`-block kan rapporteras med ett anrop (t.ex.
  `ErrorReporter.Report(ex, "MealEditor.Save")`), och de viktigaste befintliga
  `catch`-blocken rapporterar.
- [ ] Varje fel får ett fingeravtryck (feltyp + normaliserat meddelande + översta egna
  stackraden) så att samma fel grupperas, med antal, första och senaste tidpunkt, version och
  antal berörda användare.
- [ ] Adminvyn `/admin/fel` (länkad från `/admin`) listar felen sorterade på antal, med filter på
  version och period, och visar stackspår, sida (route), webbläsare och senaste förekomster.
- [ ] En global admin kan markera ett fel som åtgärdat (och det öppnas igen om det dyker upp i
  en senare version) eller radera det.
- [ ] Rapporteringen kan aldrig själv krascha appen eller hamna i en loop: fel i
  rapporteringen sväljs, samma fel skickas högst en gång per session och antal rapporter per
  session begränsas.
- [ ] Inga personuppgifter utöver uid sparas (inga e-postadresser, inga fritextfält från
  formulär). Testmiljön och produktionen samlar in var för sig.
- [ ] `firestore.rules` uppdateras: inloggade får bara skapa/öka med validerade fält och
  storlekar, bara global admin får läsa, uppdatera status och radera.

## Öppna frågor
- Ska även fel från utloggade användare (t.ex. på `/login`) samlas in? Kräver att reglerna
  tillåter skrivning utan inloggning, med hårdare validering.
- Hur länge ska felen sparas? Förslag: rensa förekomster äldre än 90 dagar, behåll
  grupperingen.
- Ska användaren kunna lägga till en kommentar ("vad gjorde du?") när felrutan visas, likt
  önskemålen?
- Vill vi få en notis vid nya fel (kräver Cloud Function eller liknande, som appen inte har i
  dag) eller räcker adminvyn?

## Tekniska noteringar
- Alternativet Sentry (färdig Blazor WASM-SDK) valdes bort: felen och användardata skulle
  hamna hos en tredjepart, och en egen lösning i Firestore passar arkitekturen utan backend.
- Ny tjänst `IErrorReportingService` (singleton i `Program.cs`) som skriver via
  `FirebaseInterop`. Komponenter anropar tjänsten, aldrig JS direkt.
- Datamodell, förslag: `errorReports/{fingerprint}` med `type`, `message`, `stack`, `source`
  (`blazor`/`js`/`caught`), `count` (ökas med `increment()`), `firstSeen`, `lastSeen`,
  `versions` (`arrayUnion`), `uids` (`arrayUnion`, kapad), `status`; samt
  `errorReports/{fingerprint}/occurrences/{id}` med tid, version, route, user agent och uid.
  Upsert per fingeravtryck håller nere antalet dokument och gör adminvyns sortering billig.
- Versionen tas från `AppInfo.Version`, miljön från `AppEnvironmentOptions`.
- JS-delen läggs i `firebase-interop.js` eller en egen `error-interop.js`. Fel före Blazor-start
  buffras i JS och skickas när tjänsten har startat.
- `[JSInvokable]`-bryggan för JS-fel kräver publika typer, se mönstret för payload-typerna i
  `Services/Firebase/`.
- Adminvyn följer `FeatureRequestAdmin.razor` och reglerna för `featureRequests` i
  `firestore.rules` som förebild.
- Stackspår från WebAssembly kan vara långa: korta ner och normalisera (ta bort
  minnesadresser och radnummer i ramverkskod) innan fingeravtrycket räknas.

## Beslut
- 2026-12-13: Egen lösning i Firestore i stället för Sentry. Typ `Utveckling` bekräftad av
  användaren.
