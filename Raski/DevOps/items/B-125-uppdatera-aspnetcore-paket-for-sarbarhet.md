# B-125: Uppdatera ASP.NET Core-paketen för sårbarhetsvarning

- **Status:** Idé
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-13

## Beskrivning
Bygget ger varningen NU1903: det transitiva paketet `Microsoft.Extensions.Validation` 10.0.12
har en känd sårbarhet med hög allvarlighetsgrad
([GHSA-rqwp-67g9-2w53](https://github.com/advisories/GHSA-rqwp-67g9-2w53), CVE-2026-136568,
Denial of Service i ASP.NET Core). Versionerna 10.0.0 till och med 10.0.15 är drabbade, och
sårbarheten är rättad i 10.0.16.

Paketet dras in via `Microsoft.AspNetCore.Components.WebAssembly` 10.0.12. Raski är en ren
WASM-klient utan egen server, så risken för användarna bedöms som liten, men varningen ska bort
och paketen hållas uppdaterade.

## User story
Som utvecklare vill jag att bygget är fritt från sårbarhetsvarningar så att verkliga varningar
inte drunknar och appen inte levereras med kända sårbara paket.

## Acceptanskriterier
- [ ] `Microsoft.AspNetCore.Components.WebAssembly` och
  `Microsoft.AspNetCore.Components.WebAssembly.DevServer` är uppdaterade till 10.0.16 (eller
  senare 10.0.x).
- [ ] `dotnet build Raski/Raski/Raski.csproj` ger inte längre NU1903 för
  `Microsoft.Extensions.Validation`.
- [ ] Appen startar och fungerar i testmiljön efter uppdateringen (inloggning, resor, måltider,
  inköpslista).

## Öppna frågor
- Ska vi samtidigt införa ett sätt att få reda på sårbara paket automatiskt (t.ex. Dependabot
  eller `dotnet list package --vulnerable` i CI)? I så fall som ett eget objekt.

## Tekniska noteringar
- Paketversionerna står i `Raski/Raski/Raski.csproj`. Håll båda paketen på samma version.
- Stanna på 10.0.x. 11.0.x finns men är ett byte av huvudversion och hör inte hit.
- CI använder `dotnet-version: '10.0.x'` i `deploy-test.yml` och `deploy-github-pages.yml`, så
  ingen ändring av arbetsflödena behövs.
- Varningen NU1900 (kan inte hämta sårbarhetsdata från Exsitecs Azure DevOps-flöde) kommer från
  en lokal NuGet-källa på utvecklarens dator och inte från repot. Den ingår inte här.

## Beslut
- 2026-12-13: Typ Utveckling, bekräftad av användaren. Användaren märker inget, så ingen
  versionshöjning och ingen post i release notes.
