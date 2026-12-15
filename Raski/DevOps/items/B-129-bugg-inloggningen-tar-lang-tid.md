# B-129: Bugg: Inloggningen tar lång tid

- **Status:** Idé
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-15

## Beskrivning
När appen startas står spinnern "Loggar in…" kvar länge innan startsidan visas, även för en
användare som redan är inloggad. Det har blivit märkbart på senare tid.

`AuthGuard` visar spinnern tills `AuthService.IsInitialized` är satt. Innan dess väntar appen in
flera nätverksanrop efter varandra:

1. `getRedirectResult` i `AuthService.InitializeAsync`, vid varje start, fast inloggningen
   normalt sker med Google Identity Services-knappen och redirect bara är en reserv. Anropet
   laddar en iframe från `authDomain` och kan vara långsamt när webbläsaren blockerar
   tredjepartslagring (iOS, Safari, allt oftare Chrome). Lyssnaren på inloggningsstatus
   registreras först efter detta.
2. `onAuthStateChanged`, som förnyar token mot Google om den har gått ut.
3. `getDoc users/{uid}`. `getDoc` går mot servern även med persistent cache.
4. `setDoc users/{uid}` med bland annat `lastLoginAt`. Ett väntat skrivanrop blir klart först när
   servern har bekräftat det.
5. Frågan mot `invites/{email}/trips` (`ClaimInviteAsync`).
6. Frågan mot `trips` med `pendingEmails array-contains` (`ClaimPendingMembershipsAsync`).

Det blir minst fyra Firestore-anrop i följd plus redirect-kontrollen. På mobilnät blir det lätt
flera sekunder. Bara profilen (steg 3) behövs för att kunna visa appen.

## User story
Som inloggad användare vill jag komma in i appen direkt när jag öppnar den så att jag inte
behöver vänta på en spinner varje gång.

## Acceptanskriterier
- [ ] Tiden för varje steg i inloggningen har mätts (t.ex. med `performance.mark`/`measure`)
      före och efter ändringen, på mobil och dator, och resultatet står under Beslut.
- [ ] `getRedirectResult` körs bara när en inloggning med redirect faktiskt har startats.
- [ ] Spinnern "Loggar in…" släpps så fort profilen är känd. Skrivningen av `lastLoginAt`/profil
      och övertagandet av inbjudningar och väntande medlemskap väntas inte in.
- [ ] En återkommande användare får profilen från cachen och väntar inte på något
      Firestore-anrop. Profilen hämtas sedan från servern och uppdateras om den har ändrats
      (t.ex. adminflagga, tema eller onboarding).
- [ ] Fel i bakgrundsstegen rapporteras via `ErrorReporting` och hindrar inte inloggningen.
- [ ] Första inloggningen fungerar som förut: `users/{uid}` skapas och onboarding visas.
- [ ] Inbjudningar och väntande medlemskap tas fortfarande över. Har användaren lagts till i
      någon resa hämtar startsidan resorna igen, så att resan syns utan att sidan laddas om.
- [ ] Inloggning med redirect (reserv när popup blockeras) fungerar fortfarande.

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- `Services/AuthService.cs`: `InitializeAsync` (redirect-kontrollen) och
  `OnAuthStateChangedAsync` (sätter `IsInitialized` efter alla steg). `EnsureUserDocumentAsync`,
  `ClaimInviteAsync` och `ClaimPendingMembershipsAsync` kan delas så att bara läsningen av
  profilen väntas in.
- `wwwroot/js/firebase-interop.js`: sätt en flagga i `sessionStorage` före
  `signInWithRedirect` och låt `completeRedirectSignIn` hoppa över `getRedirectResult` när
  flaggan saknas. `experimentalAutoDetectLongPolling` kan förlänga första anslutningen; ta med i
  mätningen.
- `Shared/AuthGuard.razor` visar spinnern; `ErrorReportingService` skickar väntande rapporter på
  `StateChanged` och påverkas inte.
- Inga ändringar i datamodell eller `firestore.rules` väntas.
- Relaterat: B-080 (snabbare laddning med Firestore-cache), B-049 (appen laddar om ofta på
  mobilen), B-063 (Google-inloggning i installerad app).

## Beslut
- 2026-12-15: Typ Bugg, bekräftad av användaren. Symptomet är spinnern "Loggar in…", inte
  Blazors laddningscirkel.
- 2026-12-15: Profilen läses från cachen först (`getDocFromCache`) och därefter från servern.
  Finns den inte i cachen (första inloggningen, ny enhet eller rensad cache) väntas
  serveranropet in som i dag.
- 2026-12-15: Startsidan (`TripList`) hämtar inte resorna i realtid, utan en gång med
  `GetMyTripsAsync`. När övertagandet i bakgrunden faktiskt har lagt till användaren i en resa
  skickar `AuthService` en händelse, och `TripList` hämtar då resorna igen. Det händer bara vid
  inloggning efter en inbjudan, så i övrigt blir det ingen extra hämtning. En reselista i
  realtid vore en större ändring och ingår inte här.
