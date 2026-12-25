# B-138: Använd LifeHub.Identity för profilen

- **Status:** Idé
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-22

## Beskrivning
Raski ska använda paketet `LifeHub.Identity` (LifeHub L-001), så att användarens gemensamma profil i
databasen `lifehub` finns och Swish-numret kan anges oavsett om man börjar i Raski eller Krona. Raski
anropar `EnsureAsync` vid inloggning, och sidan Min profil (`/profil`) får ett fält för Swish-nummer som
sparas i profilen i `lifehub`.

Användarna flyttas inte. Kontona ligger redan i Firebase Auth med samma användar-ID i alla appar, och
inget kopieras från Raski: profilen skapas eller kompletteras vid inloggning (LifeHub L-001, beslut
2026-12-21). Raskis egna fält, som allergier, telefon, tema och `isGlobalAdmin`, stannar i `users/{uid}`
i `(default)`.

## User story
Som användare av både Raski och Krona vill jag ange mitt Swish-nummer en gång så att det fungerar i
båda apparna.

## Acceptanskriterier
- [ ] Raski refererar `LifeHub.Identity` `0.2.0` eller senare (LifeHub L-016) och registrerar det med `AddLifeHubIdentity()`.
- [ ] Profilen i `lifehub` skapas eller kompletteras vid varje inloggning med `EnsureAsync`, i bakgrunden
      och utan att inloggningen väntar eller misslyckas om `lifehub` inte svarar. Inget som användaren själv
      har ändrat skrivs över.
- [ ] Min profil har ett fält för Swish-nummer som läses från och sparas i `profiles/{uid}` i `lifehub`.
      Numret kontrolleras på samma sätt som i Krona innan det sparas.
- [ ] Är Swish-numret tomt och telefonnumret ifyllt, erbjuder Min profil telefonnumret som förslag. Det
      sparas bara om användaren väljer det.
- [ ] Raski frågar också självmant, så att användaren inte behöver hitta förslaget på Min profil:
  - I introduktionen för nya användare (`Features/Onboarding/Onboarding.razor`) går det att välja att
    telefonnumret i steget "Ditt telefonnummer" också ska vara Swish-numret.
  - En användare som har telefonnummer men inget Swish-nummer får en gång frågan "Vill du använda
    070-… som Swish-nummer?", med Ja, Ange ett annat (till Min profil) och Nej tack. Frågan visas inte
    igen efter ett svar.
- [ ] Ett nummer som anges i Raski syns i Krona, och tvärtom.
- [ ] Namnet läses från `profiles/{uid}` i `lifehub` överallt där Raski visar en användare, till exempel i
      deltagarlistorna. Saknar användaren profil i `lifehub` visas namnet från Raskis `users/{uid}`.
- [ ] Namnet går inte att ändra på Min profil. Det kommer från inloggningen (Krona KR-028).
- [ ] Raskis data i `(default)` är oförändrad.

## Öppna frågor
- Var visas frågan för befintliga användare: efter inloggningen, på startsidan eller på resans
  kostnadsflik (B-057), där Swish används?
- Var sparas att användaren har svarat: i Raskis `users/{uid}` (följer med mellan enheter) eller i
  `localStorage` (enklare, men frågan kommer igen på en ny enhet)?
- Ska valet i introduktionen vara förvalt? Beslutet 2026-12-22 säger att numret bara sparas om användaren
  väljer det, vilket talar för att det inte är förvalt.

## Tekniska noteringar
- **Paketet:** privat i GitHub Packages på `krispig92`. `nuget.config` behöver källan
  `https://nuget.pkg.github.com/krispig92/index.json` med `packageSourceMapping` (`LifeHub.*` därifrån,
  allt annat från nuget.org) och en token. Deploy-workflows behöver `packages: read` och token. B-057 gör
  samma sak för `CostSplit.*`. Det objekt som görs först sätter upp källan och det andra lägger bara till
  sin mappning. Krona har gjort samma sak med `KRISPIG92_PACKAGES_TOKEN` (Krona CS-005).
- **Användning:** README i paketet, `src/LifeHub.Identity/README.md` i LifeHub-repot. `IProfileService`
  har `GetAsync`, `GetManyAsync`, `EnsureAsync` och sparmetoder för den publika och den privata delen.
  JS-modulen öppnar `lifehub` i Raskis Firebase-app, så ingen ny konfiguration behövs.
- **Inloggning:** anropet läggs i `AuthService.CompleteSignInAsync`, efter att Raskis egen profil är
  laddad, på samma sätt som `FirebaseAuthService` i Krona.
- **Min profil:** `Features/Profile/Profile.razor`, bredvid formuläret för telefonnummer.
- **Namnen:** listor med flera användare läser namnen med `GetManyAsync`, som läser parallellt och cachar.
  `DisplayName` i Raskis `users/{uid}` ligger kvar som reserv för användare som inte har loggat in sedan
  B-138 och därför saknar profil i `lifehub`.
- **Regler:** inga ändringar i Raskis `firestore.rules`. Reglerna för `lifehub` kommer från LifeHub-repot
  och är i prod (D-017).
- **Namnet i `lifehub`** följer Google-inloggningen vid varje inloggning från och med paketet `0.2.0`
  (LifeHub L-016), som Raskis eget `DisplayName` redan gör. Skicka Google-namnet till `EnsureAsync`, inte
  Raskis reserv med e-posten, eftersom namnet i `lifehub` är publikt (D-017).
- **Frågan om Swish-numret** sparar numret i `profiles/{uid}` i `lifehub` som det skrevs, efter samma kontroll
  som på Min profil (`SwishLink.NormalizeNumber` i `Krona.Groups`, eller samma regel om paketet inte finns
  ännu). Är telefonnumret inget giltigt Swish-nummer ställs frågan inte.
- **Relaterat:** Krona KR-029 (Krona förklarar i Gör upp när mottagaren saknar Swish-nummer),
  LifeHub L-001 (klar), LifeHub L-016 (krävs), LifeHub L-015 (Raskis hushåll flyttar till `lifehub` senare), B-057
  (Kronas grupper i Raski).

## Beslut
- 2026-12-22: Typen är Utveckling, bekräftat av användaren.
- 2026-12-22: Namnet läses från `lifehub`, så att användaren har ett namn i alla appar. Bekräftat av
  användaren.
- 2026-12-22: Telefonnumret erbjuds som förslag till Swish-numret men fylls inte i automatiskt, eftersom
  inget kopieras från Raski (LifeHub L-001). Bekräftat av användaren.
- 2026-12-22: Användaren ska inte kunna ändra sitt namn i någon app. Att det går i Krona är en bugg (Krona
  KR-028). Bekräftat av användaren.
- 2026-12-25: Raski frågar självmant om telefonnumret ska användas som Swish-nummer, i introduktionen och en
  gång för befintliga användare, och inte bara som förslag på Min profil. Numret sparas fortfarande bara om
  användaren väljer det. Bekräftat av användaren.
