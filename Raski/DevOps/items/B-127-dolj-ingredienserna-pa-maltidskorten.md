# B-127: Dölj ingredienserna på måltidskorten

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-15
- **Klar:** 2026-12-15

## Beskrivning
När man öppnar en dag under Måltider visar varje måltidskort alla ingredienser som taggar.
Med flera måltider per dag blir det rörigt. Ingredienserna ska bara visas i popupen som
öppnas när man klickar på måltiden, inte på korten i listan.

Knapparna Redigera och Ta bort på korten tar också onödigt mycket plats. De blir runda
ikonknappar (✎ och ✕), som i dryck- och övrigt-panelerna. ✕ får en dämpad röd ton.

Typ och Recept låg på samma rad som titeln och knapparna, så raden bröts och knapparna
hamnade på olika rader. Typ och Recept blir en liten rad ovanför titeln, och titeln och
knapparna står på raden under med knapparna alltid bredvid varandra.

Dagarna är också svåra att skilja åt när flera är utfällda, eftersom varje måltid är ett eget
kort. Varje dag blir i stället ett kort med rubriken överst och måltiderna som rader med en
tunn linje emellan.

## User story
Som resedeltagare vill jag se en ren lista över dagens måltider så att jag snabbt får
överblick, och kunna klicka på en måltid när jag vill se ingredienserna.

## Acceptanskriterier
- [x] Måltidskorten under en dag i Måltider visar inte längre ingredienserna.
- [x] Ansvarig och dryck visas som tidigare.
- [x] Typ och Recept står som en liten rad ovanför titeln.
- [x] Redigera och Ta bort är ikonknappar (✎ och ✕) med `aria-label` som innehåller måltidens namn.
- [x] ✕ är dämpat röd, inte lika skarp som `btn-danger`.
- [x] Knapparna står alltid bredvid varandra till höger om titeln, även när titeln är lång.
- [x] Varje dag är ett eget kort, både utfälld och hopfälld, och måltiderna är rader i kortet.
- [x] Hela måltidsraden går att klicka på och markeras när muspekaren är över den, men bara
  på enheter med mus. På telefonen markeras inte raden.
- [x] En måltid som jag är ansvarig för har en mycket svag orange ton och en tunn, dämpad
  accentlinje till vänster.
- [x] Ta bort frågar fortfarande om bekräftelse i en dialog.
- [x] Klick på måltiden öppnar popupen som fortfarande visar ingredienserna med mängder.

## Öppna frågor
- Ska kortet visa antalet ingredienser (t.ex. "5 ingredienser") som en ledtråd? Inte med i
  första versionen.

## Tekniska noteringar
- `Features/Meals/MealList.razor`: ta bort `ingredient-tags`-listan och `FormatIngredient`.
  Redigera/Ta bort använder `btn btn-icon btn-sm` med ✎/✕, samma mönster som
  `TripDrinksPanel` och `OtherItemsPanel`. ✕ har klassen `btn-delete` (scoped CSS) med
  `--danger` som textfärg och en ram blandad mot `--border`.
- Kortets huvud är `.meal-title` (typraden `.meal-meta` + titel, får krympa och radbrytas)
  och `.meal-actions` (krymper aldrig).
- Dagen är en `section class="card day"`, som förslags- och dryckespanelerna. Måltiderna är
  `article class="meal"` utan eget kort, med `border-top` som avdelare. Formuläret för att
  skapa eller redigera en måltid (`MealForm`) är fortfarande ett kort inuti dagen.
- Egna måltider får klassen `is-mine` utifrån `IsMine`, samma som styr taggen "Du lagar".
- `Features/Meals/MealList.razor.css`: ta bort reglerna för `.ingredient-tags`.
- `Features/Meals/MealDetail.razor` (popupen) är oförändrad.
- Ingen ändring i datamodell, tjänster eller Firestore-regler.

## Beslut
- 2026-12-15: Typen Patch bekräftad av användaren.
- 2026-12-15: Efter test lades ikonknappar för Redigera/Ta bort till i samma objekt.
- 2026-12-15: Typ och Recept flyttas ovanför titeln (användaren valde det bland tre
  layoutförslag), och ✕ får en dämpad röd ton.
- 2026-12-15: Varje dag blir ett kort med måltiderna som rader, i samma objekt.
- 2026-12-15: Hover-markeringen på måltidsraden visas bara med mus
  (`@media (hover: hover) and (pointer: fine)`), eftersom den fastnade efter tryck på telefonen.
- 2026-12-15: Efter att objektet blev klart lades en svag markering av egna måltider till i
  samma objekt, eftersom det inte var släppt (användarens önskemål).
- 2026-12-15: Markeringen av egna måltider gjordes mer subtil efter test (bakgrund 4 % i
  stället för 8 %, linje 2 px med 55 % accent i stället för 3 px full accent).
