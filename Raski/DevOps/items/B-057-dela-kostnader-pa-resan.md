# B-057: Dela kostnader på resan

- **Status:** Klar
- **Typ:** Funktion
- **Prioritet:** –
- **Skapad:** 2026-10-26
- **Klar:** 2026-12-27

## Beskrivning
En Splitwise-liknande funktion där deltagarna skriver in sina utlägg på resan och appen
räknar ut hur mycket varje person ska betala, och till vem, för att alla ska vara kvitt.

Själva kostnadsappen heter Krona och utvecklas fristående i ett eget repo med egen backlogg
(`LifeHub/apps/krona`, tidigare `costsplit`). Det här objektet gäller Raskis sida: att koppla en resa till en
Krona-grupp och visa gruppen på en egen sida för resans kostnader, utan att byta app och utan att
logga in igen (LifeHub D-014). Sidan nås från en ikonknapp med ett dollartecken i resans sidhuvud,
bredvid Inköpslista och Redigera (B-137), inte från en ny flik.

## User story
Som deltagare på en resa vill jag registrera vad jag har lagt ut, se vem som är skyldig vem och göra upp,
direkt i Raski, så att vi enkelt kan göra upp ekonomin efter resan.

## Acceptanskriterier
- [ ] En resa kan kopplas till en ny eller en befintlig Krona-grupp av resans ägare eller en global
      admin.
- [ ] Alla deltagare på resan är automatiskt med i gruppen, även de som går med i resan efter att
      gruppen kopplats. De läggs till med namn och e-post (om de har en) och kopplas till sitt konto när
      de loggar in, som i Krona. Inget mejl skickas. Deltagare utan konto läggs till som deltagare
      utan konto.
- [ ] När gruppen kopplas, till en ny eller en befintlig grupp, får man frågan om resans barn ska vara
      med i gruppen. Standardvalet är nej. Barnen kan läggas till i gruppen i efterhand.
- [ ] När resans ägare bjuder in någon till resan läggs personen samtidigt till i gruppen.
- [ ] När någon som får lägga till deltagare i gruppen öppnar kostnadssidan läggs de deltagare på resan
      som saknas i gruppen till.
- [ ] En deltagare som lämnar eller tas bort från resan tas bort ur gruppen om den inte finns i några
      utgifter eller betalningar, även uppgjorda. Annars ligger den kvar i gruppen.
- [ ] Resan har en sida för kostnader med utgifter, saldon, uppgörelse och (när Krona CS-005 finns)
      Swish.
- [ ] Kostnadssidan nås från en ikonknapp med ett dollartecken i resans sidhuvud, bredvid Inköpslista och
      Redigera, med `aria-label` och `title` ("Kostnader"). Flikraden på resan ändras inte.
- [ ] Inget extra inloggningssteg i Raski.
- [ ] Gruppen syns och går att använda i Krona-appen, och kostnadssidan länkar dit ("Öppna i
      Krona").
- [ ] UI-texterna i Raski är på svenska och fungerar bra på mobil.
- [ ] "Markera betald" frågar i en modal om man är säker, och man kan ångra betalningar man själv är med i.
      Görs i Krona-paketet (Kronas CS-004 och KR-023), med i `0.2.0-rc.57`.
- [ ] Om Raski™ (`/about`) har ett avsnitt "Så räknas skulderna ut" med Kronas förenklade förklaring och en länk
      till en egen sida, `/about/skulder`, med den detaljerade förklaringen och räkneexemplet. Sidan har en väg
      tillbaka till Om Raski™. Texterna kommer från Krona-paketet (Krona KR-032) och skrivs inte om i Raski.
- [ ] Samma förklaring nås från resans kostnader med en i-ikon bredvid kugghjulet. Därifrån leder tillbakaknappen
      till kostnaderna.
- [ ] Alla användare får en gång, första gången de öppnar Raski inloggade efter releasen, ett steg i introduktionen
      som berättar om kostnaderna och Krona och frågar om telefonnumret också ska användas till Swish:
  - Befintliga användare ser bara de steg som är nya för dem, inte hela introduktionen. Nya användare får
    steget direkt efter "Ditt telefonnummer".
  - Med telefonnummer: en bockruta "Samma nummer för Swish" med numret, inte ibockad från början. Så länge den inte är
    ibockad visas ett fält för ett annat Swish-nummer.
  - Utan telefonnummer, eller om det inte är ett giltigt Swish-nummer: bara fältet för Swish-nummer.
  - Lämnas rutan obockad och fältet tomt heter knappen "Hoppa över" och inget sparas.
  - Har användaren redan ett Swish-nummer (angivet i Krona) är det ifyllt: rutan är ibockad om det är samma som
    telefonnumret, annars står numret i fältet.
  - Steget visas inte igen efter ett svar, inte heller på en annan enhet. Numret sparas bara om användaren
    väljer det, och går att ändra på Min profil (B-138).
  - Går det inte att spara numret visas ett fel, och användaren kan ändå gå vidare.
- [ ] Den som ska betala ser "Betala med Swish" i Raski när mottagaren har ett Swish-nummer.

## Öppna frågor
- Ska Översikt också visa ett kort med ens eget saldo (t.ex. "Du är skyldig 230 kr →") som leder till
  kostnadssidan?

## Tekniska noteringar
- Raski använder Kronas paket (Krona CS-020 och CS-021) med modeller, tjänster och
  komponenter. Raski har ingen egen kod som läser eller skriver i databasen `costsplit` (D-014).
- Apparna ligger i samma Firebase-projekt (D-002, D-012), så användaren är redan inloggad. Paketet
  använder Raskis Firebase-app och öppnar databasen `costsplit` på den. Ingen backend, Cloud Function eller
  custom token behövs.
- Kronas regler gäller oförändrade: Raski kan bara det användaren kan i Krona.
- Resan sparar gruppens ID (t.ex. `KronaGroupId` på `Trip`). Uppdatera `Trip`, `TripDocument`,
  `TripService` och vid behov `firestore.rules` för `(default)`.
- Paketets tjänster registreras i `Program.cs` med Kronas databasnamn från appsettings. Raski
  implementerar `ICurrentUser`, anropar `IParticipantLinker` efter inloggning, ger komponenterna
  adresser till Raskis egna sidor och skapar gruppen med ett eget formulär. Detaljerna står i Kronas
  README (CS-021).
- **Återställa paketet** (privat i GitHub Packages på `krispig92`, se "Lägga till paketet" i Kronas
  README):
  - `nuget.config`: lägg till källan `https://nuget.pkg.github.com/krispig92/index.json` med
    `packageSourceMapping` (`Krona.*` från den, allt annat från nuget.org) och inloggning med
    `%KRISPIG92_PACKAGES_TOKEN%`. Token läggs aldrig i repot.
  - Workflows som återställer (`deploy-test.yml`, `deploy-prod.yml`, `package-check.yml`): lägg till
    `packages: read` under `permissions` och `KRISPIG92_PACKAGES_TOKEN: ${{ secrets.GITHUB_TOKEN }}` under
    `env`.
  - Redan gjort (2026-12-20): paketet ger `krispig92/Raski` läsrätt (Manage Actions access), och lokalt
    finns användarvariabeln `KRISPIG92_PACKAGES_TOKEN` med en token som har `read:packages`.
  - Test använder `X.Y.Z-rc.N` (från Kronas `develop`) och produktion en stabil `X.Y.Z` (från `main`).
- Firebase-versionen i Raski och i paketet måste vara densamma (idag 10.12.5).
- Swish-numret sparas i den gemensamma profilen i `lifehub` (D-014, Krona CS-005).
- Ordning: Krona CS-020 (biblioteket), B-096 (flytt till privat konto) och Krona CS-021
  (paketet publiceras), sist det här objektet. CS-020 och B-096 är klara (2026-12-20). CS-021 är klart
  utom återställningen i Raskis `nuget.config` och workflows, som görs här (2026-12-20).
- **Genomförande (2026-12-21):**
  - Kostnadsappen bytte namn från CostSplit till Krona (Kronas CS-022). Raski använder `Krona.Groups`
    0.2 (tidigare `CostSplit.Groups` 0.1.x). Versionen står i `KronaGroupsVersion` i `Raski.csproj`
    (`0.2.0-rc.62`) och används lokalt och i produktion. Testmiljön tar i stället alltid senaste 0.2.x
    (`-p:KronaGroupsVersion="0.2.*-*"` i `deploy-test.yml`), så en ny Krona-version kräver bara en ny deploy, och
    körningens sammanfattning visar vilken version som byggdes. **Före release till produktion** måste den stabila
    `0.2.0` (från Kronas `main`) stå i `Raski.csproj`. En ny minor i 0.x är brytande och ändras på båda ställena.
    Databasen heter fortfarande `costsplit`.
  - Krona-appens adress ligger per miljö i appsettings (`Krona:AppUrl`): `krona-test.krispinsson.se` i test och
    `krona.web.app` i produktion tills den egna domänen kopplas där (Kronas CS-015).
  - Resan sparar `kronaGroupId` och `kronaIncludesChildren`. Bara de som hanterar deltagarna
    (`canManageMembers`) får ändra dem (`keepsKrona` i `firestore.rules`).
  - `ITripCostService` håller gruppen i takt med resan. En deltagare på resan känns igen i gruppen på uid eller
    e-post, och ett barn på deltagar-id:t `raski-child-{childId}` eller, om barnet lagts till för hand i
    Krona, på namnet (deltagare utan e-post och konto). Nya deltagare läggs till utan konto och kopplas av
    Krona när personen loggar in.
  - `IParticipantLinker` anropas efter varje inloggning (även återställd session) och när kostnadssidan öppnas,
    så att en deltagare som redan är inloggad kommer in direkt. `emailVerified` hämtas från Firebase.
  - Kugghjulet i kostnadsvyn leder till Raskis egen inställningssida för kostnaderna
    (`/resor/{TripId}/kostnader/installningar`). Där finns "Öppna i Krona" (ny flik), och för ägaren eller en
    global admin "Lägg till barnen" i efterhand och "Koppla bort" gruppen från resan (gruppen ligger kvar i
    Krona).
  - Paketets globala `.avatar` nollställs i deltagarpanelen, och `.amount` stylas bara under `.trip-costs`.
  - Paketets fält med "Utgift" och "Spara" (`.action-bar`) ligger på mobil fast allra längst ner och täcker
    Raskis bottennavigering, som är ungefär lika hög, i stället för att läggas ovanpå den och ta dubbelt så mycket
    plats. På större skärmar svävar det ovanför navigeringen, vars höjd ligger i token `--tab-bar-space` (som
    sidfoten också använder).
- **Så räknas skulderna ut:** `DebtCalculationSummary` (med `DetailsHref="about/skulder"`) och
  `DebtCalculationDetails` i `Krona.Groups` från `0.2.1`. `KronaGroupsVersion` höjs därför till minst `0.2.1`, och
  det är den stabila `0.2.1`, inte `0.2.0`, som behövs före release till produktion. `.amount` stylas i dag bara under
  `.trip-costs` i `theme.css` och måste gälla även på de här sidorna. Lägg till routen i `CLAUDE.md`.
- **Frågan om Swish-numret:**
  - Förslag på text: rubriken "Dela kostnader på resan" och "Nu kan ni lägga in era utlägg i Raski och se vem
    som ska betala vad till vem. Det sköts i vår app Krona som du kommer åt direkt från Raski. Vill du att de andra ska kunna swisha dig på
    070-123 45 67?"
  - Höj `UserProfile.CurrentOnboardingVersion` från 2 till 3. `AuthGuard` skickar då alla till `/on-boarding`, och
    svaret sparas som `onboardingVersion` i `users/{uid}`. `Onboarding.razor` går i dag alltid till hushållssteget
    för befintliga användare och måste i stället välja steg efter användarens version: version 1 får hushåll och
    Swish, version 2 bara Swish. "Nej tack" räknas som ett svar.
  - Numret sparas med `IProfileService.SaveSwishNumberAsync` i `LifeHub.Identity`, som kräver att `EnsureAsync` har
    körts. Den delen av B-138 är därför gjord i den här branchen. Numret kontrolleras
    med `SwishLink.NormalizeNumber` i `Krona.Groups`.
  - Swish-knappen kräver att Raski registrerar en egen `ISwishNumberProvider` som läser numren med
    `IProfileService.GetManyAsync`, och ger `GroupDetail` en `ProfileHref` till Min profil.
- **Genomförande (2026-12-26):** paketen är låsta till de stabila `Krona.Groups` `0.2.1` och `LifeHub.Identity`
  `0.2.0`, så versionskravet för produktion är uppfyllt. `krispig92/Raski` måste ha läsrätt till båda paketen i GitHub
  Packages. Kronas `GroupDetail` har ingen plats för en egen knapp, så i-ikonen läggs ovanpå slutet av gruppens
  sidhuvud från Raski (`TripCosts.razor.css`). Swish-steget är steg 2 i `Onboarding.razor`.
- **Krona 0.2.2 (2026-12-27):** `KronaGroupsVersion` är den stabila `0.2.2`, så versionskravet för produktion är uppfyllt.
  Utgifter i fliken Aktivitet går att klicka på och ändra (Krona KR-033), och en utgift vars andelar inte stämmer med
  beloppet går inte att spara och räknas inte med i saldona (Krona KR-031).
- **Krona 0.2.3 (2026-12-27):** `KronaGroupsVersion` är höjd till den stabila `0.2.3`. Gör upp förklarar varför Swish-knappen
  saknas när mottagaren inte har något nummer, och den som får betalt påminns om att ange sitt nummer (Krona KR-029).
  Raskis kod behövde inte ändras.

## Beslut
- 2026-10-26: Typ bekräftad som Funktion.
- 2026-10-26: Kostnadsappen utvecklas fristående med egen backlog; detta objekt gäller bara Raskis
  integration och är blockerat tills appens API finns.
- 2026-12-20: Omskrivet efter LifeHub D-014. Raski visar resans Krona-grupp i en egen flik via
  Kronas paket. Det ersätter den tidigare inriktningen med eget Firebase-projekt och custom token
  (ersatt av D-002) och djuplänken i v1 (D-008).
- 2026-12-21: Bara resans ägare och globala admins får koppla en grupp.
- 2026-12-21: När kopplingen skapas kan man välja om barnen (B-047) ska vara med i gruppen, med nej som
  standard. Deltagare utan konto läggs till i gruppen.
- 2026-12-21: Alla deltagare på resan är automatiskt med i Krona-gruppen, så frågan om hur fliken ser
  ut för en deltagare som inte är medlem i gruppen faller bort.
- 2026-12-21: En deltagare som lämnar eller tas bort från resan tas bort ur gruppen om den inte finns i
  några utgifter eller betalningar (även uppgjorda). Annars ligger den kvar.
- 2026-12-21: Frågan om barnen ställs även när resan kopplas till en befintlig grupp, och barnen kan
  läggas till i gruppen i efterhand.
- 2026-12-21: Raski skriver i Krona som den inloggade användaren, och bara gruppens medlemmar med rätt
  att lägga till deltagare kan lägga till nya. Därför lägger den som bjuder in till resan också till
  personen i gruppen, i samma steg. Som reserv lägger kostnadssidan till de deltagare på resan som saknas
  i gruppen när den öppnas av någon som får lägga till deltagare. Borttagning ur gruppen görs på samma
  sätt, av den som tar bort någon från resan. Inget nytt behövs i Krona.
- 2026-12-21: "Markera betald" ska bekräftas i en modal, och man ska kunna ångra sina egna betalningar, det
  vill säga de där man själv är den som betalade. Det görs i Krona-paketet av Krona-sessionen (D-014), och
  B-057 väntar på den paketversionen innan objektet blir klart.
- 2026-12-21: Testmiljön använder alltid senaste Krona-versionen inom 0.2 (flytande), så att en ny Krona-version
  bara kräver en ny deploy. Produktion använder en fast version.
- 2026-12-21: Krona bestämde i KR-023 att både den som betalade och den som tog emot får ångra en betalning,
  inte bara den som betalade. Raski följer Krona (bekräftat samma dag). Med `0.2.0-rc.57` kom också gruppens aktivitetslogg (fliken
  Aktivitet, KR-023) och felmeddelanden som toast ovanför knapparna (KR-024). Efter 0.2.0 kan äldre versioner av
  paketet inte längre skriva i `costsplit`.
- 2026-12-21: "Lägg till barnen" och "Koppla bort" ligger på en inställningssida för kostnaderna, inte på
  kostnadssidan. Knapparna för att lägga till och spara en utgift ligger alltid fast längst ner på skärmen.
- 2026-12-21: Kostnaderna får ingen egen flik, eftersom flikraden redan är full med fyra flikar. De nås
  i stället från en ikonknapp med ett dollartecken i resans sidhuvud, i samma rad som ikonerna för
  Inköpslista och Redigera (B-137).
- 2026-12-26: Förklaringen av hur skulderna räknas ut (Krona KR-032) ska finnas i Raski också. Den görs här och
  inte som ett eget objekt, eftersom kostnaderna inte är släppta än.
- 2026-12-26: Alla användare får frågan om telefonnumret också ska användas till Swish i introduktionen, första
  gången de öppnar Raski efter releasen. Den görs här i stället för i B-138, så att den släpps tillsammans med
  kostnaderna.
- 2026-12-26: Förklaringen ska också nås från resans kostnader, med en i-ikon bredvid kugghjulet.
- 2026-12-27: Frågan om Swish-numret ställs med en bockruta, "Samma nummer för Swish", som användaren själv måste bocka
  i. Är den inte ibockad visas ett fält för ett annat nummer. Det gäller både introduktionen och Min profil, och ersätter
  knapparna "Ja, använd numret", "Ange ett annat" och "Nej tack".
