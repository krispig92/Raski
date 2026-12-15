# B-131: Meddelande när appen inte kan starta utan anslutning

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-15
- **Klar:** 2026-12-15

## Beskrivning
Kan appen inte hämta sina startfiler, till exempel när mobilen eller datorn tappar
anslutningen, visar den i dag Blazors vanliga felruta ("An unhandled error has occurred") eller
står kvar på laddningscirkeln. Användaren får inte veta att det beror på anslutningen eller vad
hen ska göra.

Det hände i testmiljön 2026-12-15 kl. 10:08 (se B-130).

## User story
Som användare vill jag få veta att appen inte kunde starta för att anslutningen saknas så att
jag kan försöka igen när jag har nät.

## Acceptanskriterier
- [x] Misslyckas starten för att en startfil inte gick att hämta visas ett meddelande på
      svenska, t.ex. "Ingen anslutning. Kontrollera nätet och försök igen.", med knappen
      "Försök igen" som laddar om sidan.
- [x] Blazors vanliga felruta visas inte samtidigt.
- [x] Meddelandet fungerar i ljust och mörkt tema och följer designsystemet.
- [x] Andra fel vid starten visar den vanliga felrutan som i dag.
- [x] Felet rapporteras fortfarande via `error-capture.js`.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `wwwroot/index.html`: `#blazor-error-ui` och laddningscirkeln. Blazor startar automatiskt via
  `_framework/blazor.webassembly.js`; med `autostart="false"` och `Blazor.start()` kan felet
  fångas med `.catch`. Annars går det att lyssna på `unhandledrejection` i
  `wwwroot/js/error-capture.js`.
- Sidan kan inte använda Blazor-komponenter, eftersom Blazor inte har startat. Markup och
  stil hör hemma i `index.html` och `css/app.css`, med tokens från `css/theme.css`.
- Service workern (`service-worker.published.js`) cachar startfilerna i den publicerade appen;
  kontrollera att offline-start fortfarande fungerar när filerna finns i cachen.
- Relaterat: B-130 (märk startfel från nätverket), B-049 (appen laddar om ofta på mobilen).
- Genomfört: `blazor.webassembly.js` har `autostart="false"` och startas från ett skript i
  `index.html`. Prov i Chrome med blockerade startfiler visade att en misslyckad start inte
  alltid avvisar `Blazor.start()`. Skriptet räknar därför starten som misslyckad när något av
  detta händer: `Blazor.start()` avvisas, en ohanterad `Failed to start platform` kommer,
  Blazor visar sin felruta, eller laddningen står still under 100 % i 5 sekunder efter ett
  nätverksfel (dotnet kan hänga utan andra tecken). Har ett nätverksfel setts under starten,
  eller är webbläsaren offline, visas `#start-offline`, annars den vanliga felrutan.
- Ett enda misslyckat hämtförsök av en förladdad fil räcker för att Blazor ska ge upp, eftersom
  dotnet inte hämtar om förladdade filer.
- Ett SRI-fel (filen ändrad efter en deploy) ger också `Failed to fetch` och visas därför som
  ingen anslutning. Omladdningen löser det ändå.
- `error-capture.js` har fått `raskiErrorCapture.report(error)` för fel som fångas, och sparar
  samma fel bara en gång före start, eftersom startfelet kan komma både som avvisning och som
  ohanterad rejection.

## Beslut
- 2026-12-15: Typ Patch, bekräftad av användaren.
- 2026-12-15: Appen laddar om sidan av sig själv när webbläsaren säger att nätet är tillbaka
  (`online`-händelsen) medan meddelandet visas. Bekräftat av användaren.
