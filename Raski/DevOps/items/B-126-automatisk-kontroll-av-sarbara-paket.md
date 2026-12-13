# B-126: Automatisk kontroll av sårbara paket

- **Status:** Idé
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-13

## Beskrivning
Sårbarheten i `Microsoft.Extensions.Validation` (B-125) upptäcktes bara för att en
byggvarning råkade synas lokalt. Ingenting i repot eller i CI säger till när ett NuGet-paket,
direkt eller transitivt, har en känd sårbarhet. Vi kan därför släppa till produktion med sårbara
paket utan att veta om det.

Sårbara paket ska upptäckas automatiskt på två sätt:

1. **Dependabot** skapar PR:er mot `develop` när det finns säkerhetsuppdateringar för
   NuGet-paketen.
2. **Kontroll i CI:** `dotnet list package --vulnerable --include-transitive` körs i ett
   arbetsflöde och stoppar bygget när ett sårbart paket hittas.

## User story
Som utvecklare vill jag bli varnad automatiskt när ett paket i appen har en känd sårbarhet, så
att jag kan uppdatera det innan det når produktion.

## Acceptanskriterier
- [ ] `.github/dependabot.yml` finns, med `nuget`-ekosystemet för `Raski/Raski` och
  `target-branch: develop`.
- [ ] Dependabot-PR:ernas commit-meddelanden klarar commitlint (t.ex.
  `commit-message.prefix: "chore"` och `include: "scope"`), så att de går att merga med rebase.
- [ ] Ett arbetsflöde kör `dotnet list Raski/Raski/Raski.csproj package --vulnerable
  --include-transitive` på pull requests mot `develop` och `main` och på push till `develop`,
  och fallerar när ett sårbart paket listas.
- [ ] Felet i CI visar vilket paket som är sårbart och länken till säkerhetsrådet.
- [ ] Kontrollen går igenom när B-125 är klar.

## Öppna frågor
- Ska Dependabot även föreslå vanliga versionsuppdateringar, eller bara säkerhetsuppdateringar?
  Vanliga uppdateringar kan begränsas till patch-versioner inom 10.0.x.
- Ska kontrollen även köras schemalagt (t.ex. en gång i veckan), så att nya säkerhetsråd för
  paket som redan används upptäcks utan att någon pushar?
- Ska Dependabot hålla GitHub Actions (`actions/checkout`, `actions/setup-dotnet`)
  uppdaterade också?

## Tekniska noteringar
- `dotnet list package --vulnerable` returnerar exit-kod 0 även vid träff, så steget måste
  läsa utdata (t.ex. leta efter "has the following vulnerable packages") och fallera själv.
- Kör `dotnet restore` före kontrollen. Använd bara nuget.org som källa i CI.
- Dependabot-säkerhetsuppdateringar kräver att "Dependabot security updates" är påslaget i
  repots inställningar på GitHub.
- Kontrollen kan läggas som ett eget jobb i ett nytt arbetsflöde (t.ex.
  `.github/workflows/package-check.yml`) eller som ett steg före publiceringen i
  `deploy-test.yml` och `deploy-github-pages.yml`.
- Relaterat: B-125 (uppdatering av ASP.NET Core-paketen), B-116 (backlog-kontroll i CI som
  mönster för ett kontrollarbetsflöde).

## Beslut
- 2026-12-13: Typ Utveckling, bekräftad av användaren.
- 2026-12-13: Både Dependabot och en kontroll i CI, enligt användarens val.
