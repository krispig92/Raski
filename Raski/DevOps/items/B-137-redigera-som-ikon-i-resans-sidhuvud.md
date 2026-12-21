# B-137: Redigera som ikon i resans sidhuvud

- **Status:** Pågår
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-21
- **Önskemål:** wZIoHAOzsj9dfWjruXXQ
- **Önskat av:** Tobias Krispinsson

## Beskrivning
I resans sidhuvud ligger knapparna "Inköpslista" och "Redigera" bredvid varandra. "Redigera"
tar så mycket plats som text att knapparna radbryts och hamnar under varandra på mobilen.
Knappen ska bli en ikonknapp så att båda får plats på en rad.

## User story
Som administratör för en resa vill jag att Redigera-knappen bara är en ikon så att
sidhuvudet håller sig kompakt och knapparna inte hamnar under varandra.

## Acceptanskriterier
- [ ] "Redigera" i resans sidhuvud visas som en ikon (penna) i stället för text.
- [ ] "Inköpslista" visas som en ikon (kundvagn) i stället för text.
- [ ] Knapparna har `aria-label` och `title` ("Redigera resan" resp. "Inköpslista").
- [ ] Båda ikonerna ryms på samma rad på en smal mobilskärm.
- [ ] Knappen visas fortfarande bara för resans administratörer och leder till
      `/resor/{TripId}/redigera`.
- [ ] Fungerar i både ljust och mörkt tema.

## Öppna frågor
- Är det tydligt nog att Inköpslista bara är en ikon, eller behövs text bredvid? Provas i
  testmiljön.
- Raden med ikoner i sidhuvudet kan bli platsen där kostnadsdelningen (B-057) nås, eftersom
  flikraden redan är full med fyra flikar.

## Tekniska noteringar
- Knappen ligger i `Features/Trips/TripOverview.razor` (`page-header` → `row-inline`).
- Använd de globala klasserna `btn btn-secondary btn-icon` i `wwwroot/css/theme.css` och samma
  sorts inline-SVG som andra ikonknappar i appen, så att ingen egen styling behövs.
- Relaterat: B-107 (Flikarna på resan alltid synliga) rör också navigeringen överst på resan.

## Beslut
- 2026-12-21: Kommer från önskemål i appen. Typ Patch: liten förbättring som användaren märker.
- 2026-12-21: Både Inköpslista och Redigera görs till ikonknappar som ett första försök, för att
  frigöra plats i sidhuvudet (bl.a. för en framtida ingång till B-057). Utvärderas i testmiljön.
