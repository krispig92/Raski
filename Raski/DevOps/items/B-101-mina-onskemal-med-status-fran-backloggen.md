# B-101: Mina önskemål med status från backloggen

- **Status:** Klar
- **Typ:** Funktion
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11
- **Önskemål:** bh2WLqDzgn81OxXSz1vX
- **Önskat av:** Siri Widstrand

## Beskrivning
Från användarfeedback: "En sammanställning längst ner av inskickade önskemål, så att man
inte råkar skicka dubbelt. Bör vara en flik som utvidgas med förslagen när man trycker på
den. Önskvärt att förslagen grönmarkeras när de har hanterats."

Användaren ska kunna se sina egna inskickade önskemål på Om Raski™. Har ett önskemål blivit
ett backlog-objekt visas dess nummer och status, och önskemålet markeras grönt när det är
släppt.

Kopplingen mellan önskemål och backlog-objekt ska inte matas in för hand i appen. Den
skrivs i backlog-objektets fil när objektet skapas (av Claude Code via skillen
`add-backlog-item`), och appens status räknas fram från backloggen vid bygget.

## User story
Som användare vill jag se mina inskickade önskemål och vad som har hänt med dem så att jag
inte skickar samma sak två gånger och vet när det jag önskat finns i appen.

## Acceptanskriterier
- [x] Under formuläret "Önska en funktion" på Om Raski™ finns en fällbar sektion
      "Mina önskemål (N)" som visar den inloggade användarens egna önskemål, nyast först.
- [x] Varje önskemål visar titel, datum och status: *Mottagen*, *I backloggen (B-XXX)*,
      *Klar – kommer i nästa version*, *Släppt i vX.Y.Z* eller *Avböjd*.
- [x] Släppta önskemål är grönmarkerade (färgtoken från `theme.css`, inte bara färg – även
      text/ikon för tillgänglighet).
- [x] Användare kan bara läsa sina egna önskemål; globala admins kan fortfarande läsa alla.
- [x] Admin-sidan `/admin/onskemal` visar varje önskemåls id och har en knapp som kopierar
      id, titel och beskrivning, så att det kan klistras in till Claude Code när ett
      backlog-objekt skapas.
- [x] Backlog-objekt kan ange ett eller flera önskemål i ett fält `- **Önskemål:** <id>, <id>`
      (mallen `mall.md` uppdaterad).
- [x] Skillen `add-backlog-item` fyller i fältet när ett önskemåls-id finns i underlaget.
- [x] Vid bygget genereras en statusfil (t.ex. `wwwroot/feature-request-status.json`) från
      `backlog.md` och objektfilerna: önskemåls-id → backlog-ID, status och Released.
      Den innehåller inga titlar eller beskrivningar.
- [x] Ingen manuell inmatning av backlog-ID eller status i appen.
- [x] Dubbletter: ett önskemål som motsvarar ett befintligt objekt kopplas till det objektet
      (fältet tar flera id) och visar dess status. Det gäller även om objektet redan är klart
      eller släppt.
- [x] Avböjda önskemål visas med status *Avböjd*. De registreras i
      `Raski/DevOps/onskemal-avbojda.md` med önskemåls-id, motivering och en kolumn
      *Visa motivering* (ja/nej) som väljs per önskemål när det avböjs.
- [x] Motiveringen tas med i statusfilen och visas för användaren bara när *Visa
      motivering* är ja; annars visas bara statusen.
- [x] Befintliga önskemål gås igenom när funktionen byggs och kopplas till befintliga
      objekt, eller registreras som avböjda.

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Bygger på B-026: collection `featureRequests/{id}`, `IFeatureRequestService` /
  `FeatureRequestService`, `Features/About/About.razor`,
  `Features/Admin/FeatureRequestAdmin.razor`.
- `firestore.rules`: `allow read` för `featureRequests` ändras till
  `isGlobalAdmin() || resource.data.createdByUid == request.auth.uid`. Ny metod
  `GetMineAsync` som frågar på `createdByUid` (regeln kräver att queryn filtrerar på uid).
  `FeatureRequest`/`FeatureRequestDocument` behöver exponera dokument-id.
- Statusfilen `wwwroot/feature-request-status.json` genereras av MSBuild-targetet
  `GenerateFeatureRequestStatus` i `Raski.csproj`, som kör
  `tools/feature-request-status/generate.mjs` med `node` före varje bygge (lokalt och i
  `deploy-test.yml`/`deploy-github-pages.yml`). Filen är genererad och ligger i
  `.gitignore`; targetet lägger till den som `Content` så att den kommer med även när den
  inte fanns vid evaluering. Skriptet skriver bara om filen när innehållet ändrats.
  Produktion byggs från `main` och visar därför "Släppt" först när objektet har
  release-version i backloggen.
- Statusfilen är publik men innehåller bara slumpmässiga dokument-id, B-ID, status,
  version och motiveringar markerade `ja`.
- Statusmappning: Öppna-tabellen → *I backloggen*, med status Pågår → *Under arbete*;
  Klara utan Released → *Klar – kommer i nästa version*; Klara med Released → *Släppt i
  vX.Y.Z*; Borttagna eller listad i `onskemal-avbojda.md` → *Avböjd*. Önskemål utan
  koppling → *Mottagen*. Är ett önskemål kopplat till flera objekt gäller det minst
  färdiga. Okända B-ID och önskemål som är både länkade och avböjda ger byggvarningar.
- `FeatureRequestService.GetStatusAsync` läser statusfilen en gång per session; saknas den
  visas allt som *Mottagen*. Komponenterna `MyFeatureRequests` och
  `FeatureRequestStatusTag` i `Features/About/`. Ny global klass `tag-success`.
- Fällbar sektion med `<details>`/`<summary>` (tangentbordsåtkomligt utan extra JS).
  Kopiering på admin-sidan med `navigator.clipboard.writeText`.

## Beslut
- 2026-12-11: Typ Funktion.
- 2026-12-11: Kopplingen önskemål → backlog-objekt anges aldrig för hand i appen. Den
  skrivs i backlog-objektets fil när objektet skapas, och status räknas fram från
  backloggen vid bygget.
- 2026-12-11: Användare ser bara sina egna önskemål (inte andras), av integritetsskäl.
- 2026-12-11: Avböjda önskemål och dubbletter visas. Dubbletter kopplas till det befintliga
  objektet; avböjda registreras i repot, inte i appen.
- 2026-12-11: Befintliga önskemål kopplas i efterhand till objekt som redan finns.
- 2026-12-11: Om motiveringen för ett avböjt önskemål visas väljs per önskemål när det
  avböjs. Motiveringar som inte visas kommer aldrig med i den publika statusfilen.
