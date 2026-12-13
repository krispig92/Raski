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

**Steg 2:** På måltiden blir tillagda ingredienser och drycker inte längre inmatningsfält.
De visas som en lista, en rad per sak med namn, mängd och enhet, och en redigera-ikon (✎) och
en ta bort-ikon (✕). Nya läggs till via fält längst ned med knappen "Lägg till", och redigering
sker i en dialog, på samma sätt som Fika och Övrigt.

## User story
Som den som planerar en måltid vill jag att ingrediensraderna tar mindre plats så att jag
snabbt kan fylla i och överblicka flera ingredienser, även på mobilen.

## Acceptanskriterier
### Steg 1 (klart)
- [x] På mobil ligger ta bort-knappen (✕) på samma rad som ingrediensnamnet, längst till höger.
- [x] Mängd och enhet delar nästa rad lika (ingen av dem får sin naturliga, breda bredd).
- [x] En ingrediens tar högst två rader på mobil; i frukosten tillkommer högst en rad för
      valet "Per person och dag/För hela resan".
- [x] På bredare skärmar ligger allt fortfarande på en rad.
- [x] Samma layout gäller för ingredienserna i den gemensamma frukosten och de gemensamma
      dryckerna.

### Steg 2: lista med redigera i dialog (måltiden, klart)
- [x] Tillagda ingredienser på en måltid visas som en lista med namn, mängd och enhet på en rad,
      följt av ✎ och ✕.
- [x] Nya ingredienser läggs till via fält för ingrediens, mängd och enhet och knappen
      "Lägg till". Saknas något visas "Fyll i ingrediens, mängd och enhet."
- [x] ✎ öppnar en modaldialog med ingrediens, mängd och enhet. Spara uppdaterar raden, Avbryt,
      Escape och klick på bakgrunden stänger utan ändring.
- [x] ✕ tar bort raden direkt (utan bekräftelse, som tidigare).
- [x] Drycker på måltiden fungerar likadant, med länken som extra fält både när man lägger till
      och i dialogen. Dryckens namn är en länk i listan när länken finns.
- [x] Måltiden sparas i bakgrunden när en rad läggs till, ändras eller tas bort (som när en
      ingrediens läggs till i dag), utom när formuläret används utan autospar.
- [x] Står det något i lägg till-fälten när man trycker "Spara måltid" läggs det till
      automatiskt om det är komplett; annars visas ett fel och inget sparas.
- [x] Escape i dialogen stänger bara dialogen, även när måltidsformuläret själv ligger i en
      dialog ("Planera" från ett matförslag).
- [x] Förslagslistorna (autocomplete) visas korrekt och blir inte avklippta, även i dialogen.
- [x] Ikonknapparna har `aria-label` med namnet på saken.

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Steg 1: grid med namngivna områden i `MealForm.razor.css`, `BreakfastPanel.razor.css` och
  `TripDrinksPanel.razor.css`. Frukosten och de gemensamma dryckerna behåller den layouten.
- Steg 2 gäller bara `Features/Meals/MealForm.razor(.css)`:
  - Listan följer `OtherItemsPanel.razor` (`btn-icon btn-sm` för ✎ och ✕, dialog med
    `.backdrop`/`.dialog` och `.edit-amount`).
  - Lägg till-fälten och dialogen använder knappar i stället för `<form>`, eftersom Enter i
    `AutoComplete` både väljer ett förslag och skulle skicka formuläret.
  - Dialogen redigerar en kopia av raden, så Avbryt lämnar raden orörd. Den stoppar
    `keydown` så att Escape inte når dialogen runt formuläret i `MealSuggestionsPanel`, och får
    fokus när den öppnas så att Escape fungerar direkt.
  - `PersistAsync` går igenom en kopia av raderna, eftersom rader kan läggas till eller tas
    bort medan en sparning väntar på `IngredientService.GetOrCreateAsync`.
  - Den tomma inmatningsraden som tidigare skapades för en ny måltid finns inte längre.
- Ingen påverkan på modeller, tjänster eller Firestore-regler.
- Relaterat: [B-089](B-089-kompaktare-inkopslista.md) (kompaktare inköpslista).

## Beslut
- 2026-12-13: Typen bekräftad som Patch av användaren.
- 2026-12-13: ✕ placeras på raden med ingrediensnamnet. Den hör till hela ingrediensen, som
  identifieras av namnet, och mängd och enhet får då dela sin rad lika. Placeringen fungerar
  likadant i frukosten där valet "Per person och dag/För hela resan" ligger på en egen rad.
- 2026-12-13: Samma layout ska gälla i den gemensamma frukosten och för de gemensamma
  dryckerna (beslutat av användaren). Fika och övrigt berörs inte.
- 2026-12-13: Steg 2 görs under samma objekt eftersom det inte har släppts till produktion
  (beslutat av användaren). Tillagda rader visas som en lista med ✎ och ✕, och redigering sker
  i en dialog.
- 2026-12-13: Steg 2 gäller hela måltiden, alltså både ingredienser och drycker. Frukosten och
  de gemensamma dryckerna behåller layouten från steg 1 (beslutat av användaren).
