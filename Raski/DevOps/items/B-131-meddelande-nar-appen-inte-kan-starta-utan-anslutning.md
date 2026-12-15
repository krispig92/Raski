# B-131: Meddelande när appen inte kan starta utan anslutning

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-15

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
- [ ] Misslyckas starten för att en startfil inte gick att hämta visas ett meddelande på
      svenska, t.ex. "Ingen anslutning. Kontrollera nätet och försök igen.", med knappen
      "Försök igen" som laddar om sidan.
- [ ] Blazors vanliga felruta visas inte samtidigt.
- [ ] Meddelandet fungerar i ljust och mörkt tema och följer designsystemet.
- [ ] Andra fel vid starten visar den vanliga felrutan som i dag.
- [ ] Felet rapporteras fortfarande via `error-capture.js`.

## Öppna frågor
- Ska appen själv försöka igen när webbläsaren säger att den är online igen (`online`-händelsen)?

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

## Beslut
- 2026-12-15: Typ Patch, bekräftad av användaren.
