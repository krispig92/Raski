# B-114: Dra och släpp ingredienser i frukosten

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-15
- **Önskemål:** uHqUo4NQfFRWFxTh5qTa
- **Önskat av:** Hanna W

## Beskrivning
Ingredienserna i frukostlistan visas i den ordning de lades till, och det går inte att ändra
ordningen utan att ta bort och lägga till rader igen. Man ska kunna flytta en ingrediens
högre upp eller längre ner i listan med drag och släpp. Önskemålet kom in muntligt från en
användare.

## User story
Som resenär som planerar frukosten vill jag kunna dra en ingrediens till en ny plats i listan
så att frukosten står i en ordning som är logisk för mig.

## Acceptanskriterier
- [x] I redigeringsläget finns en knapp "Ändra ordning" under texten om frukosten (när listan har minst två rader). Den visar ett draghandtag (⋮⋮) på varje rad i stället för ✎/✕, och "Klar med ordningen" tar tillbaka ✎/✕.
- [x] Man drar i handtaget för att flytta raden uppåt eller nedåt.
- [x] Dragningen fungerar både med mus och med touch på mobilen, och sidan scrollar inte medan man drar i handtaget.
- [x] Den nya ordningen sparas med "Spara frukost" och visas i samma ordning i visningsläget och efter omladdning; "Avbryt" ångrar även flyttarna.
- [x] Ingrediens, mängd, enhet och "Mängd gäller" följer med raden när den flyttas, också i fält som har en öppen förslagslista.
- [x] Handtaget går att nå med tangentbordet och flyttar raden med pil upp/ner, och det har en `aria-label` som anger ingrediens och position (t.ex. "Flytta Ost, rad 2 av 5").

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Ingredienserna sparas redan som en array i `trips/{tripId}/breakfast/default`
  (`BreakfastService.SaveAsync`), så ordningen följer med. Ingen ändring i modell, DTO:er eller
  `firestore.rules`.
- UI: `Features/Meals/BreakfastPanel.razor` (+ `.razor.css`). Ordningen ändras i `rows`.
- Använd pointer events i en liten JS-modul (`pointerdown`/`pointermove`/`pointerup` med
  `setPointerCapture`) i stället för HTML5:s inbyggda drag och släpp, som inte fungerar med
  touch. JS flyttar raden visuellt under draget och anropar .NET en gång vid släpp med
  `(från, till)`. Handtaget får `touch-action: none`.
- Inget bibliotek (t.ex. SortableJS), eftersom det ändrar DOM:en bakom Blazor.
- Raderna måste få `@key`, annars kan `AutoComplete` behålla internt tillstånd från fel rad när
  ordningen ändras.
- Lägg JS-modulen så att den går att återanvända (t.ex. `wwwroot/js/reorder-interop.js`), eftersom måltider och drycker kan få samma sak senare.

## Beslut
- 2026-12-11: Typen Patch är bekräftad.
- 2026-12-11: Flytt görs bara i redigeringsläget och sparas med "Spara frukost".
- 2026-12-11: Bara frukosten i första steget. Måltider och drycker kan få samma sak senare.
- 2026-12-15: Handtaget tog för mycket plats bredvid ✎/✕. Det visas i stället bara efter ett tryck på "Ändra ordning" och ersätter då ✎/✕.
