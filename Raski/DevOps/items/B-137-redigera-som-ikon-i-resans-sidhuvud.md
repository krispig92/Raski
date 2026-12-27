# B-137: Redigera som ikon i resans sidhuvud

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-21
- **Klar:** 2026-12-21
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
- [x] "Redigera" i resans sidhuvud visas som en ikon (penna) i stället för text.
- [x] "Inköpslista" visas som en ikon (kundvagn) i stället för text.
- [x] Knapparna har `aria-label` och `title` ("Redigera resan" resp. "Inköpslista").
- [x] Båda ikonerna ryms på samma rad på en smal mobilskärm.
- [x] Redigera visas för den som skapade resan och för globala admins som är med på resan (samma
      regel som redigeringssidan), och leder till `/resor/{TripId}/redigera`.
- [x] Fungerar i både ljust och mörkt tema.

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Knappen ligger i `Features/Trips/TripOverview.razor` (`page-header` → `row-inline`).
- Använd de globala klasserna `btn btn-secondary btn-icon` i `wwwroot/css/theme.css` och samma
  sorts inline-SVG som andra ikonknappar i appen, så att ingen egen styling behövs.
- Relaterat: B-107 (Flikarna på resan alltid synliga) rör också navigeringen överst på resan.

## Beslut
- 2026-12-21: Kommer från önskemål i appen. Typ Patch: liten förbättring som användaren märker.
- 2026-12-21: Både Inköpslista och Redigera görs till ikonknappar som ett första försök, för att
  frigöra plats i sidhuvudet (bl.a. för en framtida ingång till B-057). Utvärderas i testmiljön.
- 2026-12-21: Provat i testmiljön och behålls: båda knapparna är ikoner. Kostnaderna i B-057 nås från
  en ikon med ett dollartecken i samma rad.
- 2026-12-21: Redigera visas även för globala admins som är med på resan, eftersom de redan får
  öppna redigeringssidan men inte såg knappen.
