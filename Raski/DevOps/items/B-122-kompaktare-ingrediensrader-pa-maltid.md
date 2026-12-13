# B-122: Kompaktare ingrediensrader på måltid

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-13
- **Klar:** 2026-12-13

## Beskrivning
När man lägger till en ingrediens på en måltid hamnar krysset (ta bort-knappen) på en egen rad,
och fältet för enhet blir väldigt brett. Varje ingrediens tar därför mycket plats, särskilt på
mobilen, och raden känns inte naturlig att fylla i. Raderna ska bli kompaktare så att fler
ingredienser syns samtidigt och mängd, enhet och ta bort-knappen hänger ihop visuellt.

Samma sorts rader finns i den gemensamma frukosten och bland de gemensamma dryckerna, och de
ska få samma kompakta layout.

## User story
Som den som planerar en måltid vill jag att ingrediensraderna tar mindre plats så att jag
snabbt kan fylla i och överblicka flera ingredienser, även på mobilen.

## Acceptanskriterier
- [x] På mobil ligger ta bort-knappen (✕) på samma rad som ingrediensnamnet, längst till höger.
- [x] Mängd och enhet delar nästa rad lika (ingen av dem får sin naturliga, breda bredd).
- [x] En ingrediens på en måltid tar högst två rader på mobil; i frukosten tillkommer högst en
      rad för valet "Per person och dag/För hela resan".
- [x] På bredare skärmar ligger allt fortfarande på en rad.
- [x] Samma layout gäller för dryckesraderna på måltiden, ingredienserna i den gemensamma
      frukosten och de gemensamma dryckerna.
- [x] Förslagslistorna (autocomplete) för ingrediens och enhet visas fortfarande korrekt och
      blir inte avklippta.
- [x] Ta bort-knappen behåller sin `aria-label` och har fortsatt en tillräckligt stor tryckyta.

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Måltidsformuläret är `Features/Meals/MealForm.razor` med scoped CSS i `MealForm.razor.css`.
  På mobil har `.ingredient-row` `grid-template-columns: 1fr auto` och `.name` spänner över
  hela raden. Mängd hamnar då i första kolumnen, enheten i `auto`-kolumnen (som blir lika bred
  som `AutoComplete`-fältets naturliga bredd) och ta bort-knappen bryts ner till en tredje rad.
  Från `30rem` används `minmax(0, 2fr) minmax(0, 1fr) minmax(0, 1fr) auto` och allt ligger på
  en rad. `.drink-row` (`minmax(0, 1fr) minmax(0, 1fr) auto`) i samma fil ska få samma layout.
- `Features/Meals/BreakfastPanel.razor(.css)` och `Features/Meals/TripDrinksPanel.razor(.css)`
  har `1fr 1fr auto` där både `.name` och `.scope` spänner över hela raden, så att ✕ hamnar
  ensam på en fjärde rad.
- Lösning: grid med namngivna områden på mobil, t.ex.
  `"name remove" "amount unit"` (måltid) och `"name remove" "amount unit" "scope scope"`
  (frukost/dryck), med `minmax(0, 1fr)` för mängd och enhet. Ta bort-knappen behöver då en
  egen klass/area. Behåll en rad från `30rem`.
- `.ingredient-row` är dubblerad i tre scoped CSS-filer. Överväg att flytta den gemensamma
  layouten till en global klass i `wwwroot/css/theme.css` om det blir enklare.
- `Features/Meals/OtherItemsPanel.razor` (fika och övrigt) har inga sådana rader: saker
  redigeras i en dialog och tas bort med `btn-sm`-ikonknappar i listan. Ingen ändring där.
- Ingen påverkan på modeller, tjänster eller Firestore-regler.
- Relaterat: [B-089](B-089-kompaktare-inkopslista.md) (kompaktare inköpslista).

## Beslut
- 2026-12-13: Typen bekräftad som Patch av användaren.
- 2026-12-13: ✕ placeras på raden med ingrediensnamnet. Den hör till hela ingrediensen, som
  identifieras av namnet, och mängd och enhet får då dela sin rad lika. Placeringen fungerar
  likadant i frukosten där valet "Per person och dag/För hela resan" ligger på en egen rad.
- 2026-12-13: Samma layout ska gälla i den gemensamma frukosten och för de gemensamma
  dryckerna (beslutat av användaren). Fika och övrigt berörs inte.
