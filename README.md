# Raski

Blazor WebAssembly-app (.NET 10, PWA) för att planera mat och inköp inför en resa.
All data ligger i Cloud Firestore och inloggning sker med Firebase Authentication
(Google sign-in). Appen har ingen egen backend – klienten pratar direkt med Firebase
via det modulära Firebase JS SDK v10 genom JS-interop.

## Funktioner

- Google-inloggning och delade resor med deltagare
- Måltidsplanering per dag (lunch/middag) med ansvarig person
- Ingredienser med mängd och enhet, med autocomplete mot ett gemensamt register
- Automatiskt genererad inköpslista, grupperad per varutyp och summerad per enhet
- Avbockning i inköpslistan som synkas i realtid mellan alla deltagare
- Adminsida för ingrediensregistret med taggar, standardenhet och sammanslagning
- Mörkt/ljust tema per användare, mobil först, tangentbords- och skärmläsarvänligt
- Delade kostnader på resan via en grupp i CostSplit (utgifter, saldon och uppgörelse)

## Kom igång

### 1. Skapa ett Firebase-projekt

1. Gå till <https://console.firebase.google.com> och skapa ett projekt.
2. Aktivera **Authentication → Sign-in method → Google**.
3. Lägg till din utvecklingsdomän (`localhost`) under **Authentication → Settings →
   Authorized domains**.
4. Skapa en **Cloud Firestore**-databas (produktionsläge).
5. Registrera en webbapp under **Project settings → Your apps** och kopiera
   konfigurationen.

### 2. Konfigurera appen

Fyll i värdena i `Raski/Raski/wwwroot/appsettings.json`:

```json
{
  "Firebase": {
	"ApiKey": "...",
	"AuthDomain": "ditt-projekt.firebaseapp.com",
	"ProjectId": "ditt-projekt",
	"StorageBucket": "ditt-projekt.appspot.com",
	"MessagingSenderId": "...",
	"AppId": "..."
  }
}
```

Firebase-webbnycklar är inte hemligheter – de identifierar projektet. Skyddet
ligger i security rules.

### 3. Kör lokalt

Resans kostnader använder paketet `CostSplit.Groups`, som ligger i GitHub Packages på kontot
`krispig92` och kräver inloggning även för att läsa. Skapa en token (classic) på `krispig92` med
bara scopet `read:packages` och lägg den i en miljövariabel för användaren en gång. Starta om
terminalen och editorn efteråt. `nuget.config` läser variabeln; token läggs aldrig i repot.

```powershell
[Environment]::SetEnvironmentVariable('KRISPIG92_PACKAGES_TOKEN', '<token>', 'User')
```

```powershell
dotnet run --project Raski/Raski/Raski.csproj
```

### 4. Commit-meddelanden

Commits följer [Conventional Commits](https://www.conventionalcommits.org/) och valideras
lokalt med commitlint via en `commit-msg`-hook. Aktivera en gång per klon (kräver Node):

```powershell
npm install --prefix tools/commitlint
git config core.hooksPath .githooks
```

| Typ | Används för | Version |
| --- | --- | --- |
| `feat` | Ny funktion | minor (`0.4.2` → `0.5.0`) |
| `fix` | Buggfix | patch (`0.4.2` → `0.4.3`) |
| `chore`, `docs`, `refactor`, `style`, `test`, `build`, `ci` | Utvecklarändringar | ingen höjning |

Samma `core.hooksPath` aktiverar också en `pre-push`-hook som kör
`tools/backlog-check/check.mjs`. Den stoppar en push där backloggen är trasig eller där ett
backlog-ID redan används av ett annat objekt på `develop`. Samma kontroll körs i CI
(`backlog-check.yml`). Nästa lediga ID får du med:

```powershell
node tools/backlog-check/check.mjs --next-id
```

### 5. Sårbara paket

`package-check.yml` stoppar pull requests mot `develop` och `main`, och push till `develop`,
när ett NuGet-paket (direkt eller transitivt) har en känd sårbarhet. Den körs även varje
måndag mot `main`. Samma kontroll lokalt:

```powershell
node tools/package-check/check.mjs
```

Dependabot (`.github/dependabot.yml`) skapar PR:er mot `develop`: patch-uppdateringar och
säkerhetsuppdateringar för NuGet varje vecka, och uppdateringar av GitHub Actions varje månad.
Säkerhetsuppdateringarna kräver att *Dependabot security updates* är påslaget under
*Settings → Code security* på GitHub.

## Deploya security rules

Reglerna ligger i `firestore.rules` i repots rot.

Push till `main` deployar regler och index (`firestore.rules`,
`firestore.indexes.json`) till produktion innan appen publiceras, och push till
`develop` gör detsamma för testmiljön. Produktionsjobbet kräver hemligheten
`FIREBASE_SERVICE_ACCOUNT_RASKI` (som *environment secret* i `production`), en
JSON-nyckel för ett tjänstekonto, t.ex. `github-deploy`, med rollerna *Firebase Rules
Admin*, *Cloud Datastore Index Admin* och *Service Usage Consumer*. Misslyckas regeldeployen
publiceras inte appen. Manuell deploy:
```powershell
npm install -g firebase-tools
firebase login
firebase use --add            # välj ditt projekt
firebase deploy --only firestore:rules
```

### Vad reglerna gör

- `users/{uid}` – alla inloggade kan läsa (för deltagarlistor), bara ägaren skriver.
- `trips/{tripId}` – bara medlemmar läser och skriver. Endast ägaren får ändra
  `memberUids` eller ta bort resan. Kopplingen till kostnadsgruppen i CostSplit
  (`costSplitGroupId`) ändras bara av dem som hanterar deltagarna.
- `trips/{tripId}/meals` och `.../shoppingState` – fritt för resans medlemmar,
  vilket är det som gör realtidssamarbetet möjligt.
- `ingredients` och `units` – gemensamma register som alla inloggade får läsa och
  utöka. Enheter kan inte raderas.
- `invites/{email}/trips/{tripId}` – ägaren skriver inbjudan, och bara den
  inbjudna e-postadressen kan läsa och konsumera den. Det behövs eftersom
  Firestore inte kan slå upp en e-postadress till ett uid när reglerna körs;
  inbjudan växlas in till medlemskap vid första inloggningen.

## Deploya appen

```powershell
dotnet publish Raski/Raski/Raski.csproj -c Release
firebase deploy --only hosting
```

## Arkitektur i korthet

| Lager | Ansvar |
| --- | --- |
| `Features/*` | Sidor och vyer per område (Trips, Meals, ShoppingList, Admin, Account) |
| `Shared/*` | Återanvändbara komponenter, bl.a. tillgänglig `AutoComplete` och `Confetti` |
| `Services/*` | Typade tjänster för auth, resor, måltider, ingredienser, inköpslista, tema |
| `Services/Firebase/*` | JS-interop-brygga och Firestore-DTO:er |
| `wwwroot/js/firebase-interop.js` | Enda stället som pratar med Firebase JS SDK |

Datan är avsiktligt denormaliserad: måltider bäddar in sina ingredienser så att
hela inköpslistan kan byggas från en enda query. Aggregeringen sker i den rena,
testbara `ShoppingListAggregator`, som summerar per ingrediens och enhet utan att
konvertera mellan enheter. Sammanslagna ingredienser markeras med `mergedIntoId`
i stället för att raderas, så att äldre måltider fortfarande kan lösas upp.
