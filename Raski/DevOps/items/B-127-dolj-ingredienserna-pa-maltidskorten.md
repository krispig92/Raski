# B-127: Dölj ingredienserna på måltidskorten

- **Status:** Pågår
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-15

## Beskrivning
När man öppnar en dag under Måltider visar varje måltidskort alla ingredienser som taggar.
Med flera måltider per dag blir det rörigt. Ingredienserna ska bara visas i popupen som
öppnas när man klickar på måltiden, inte på korten i listan.

Knapparna Redigera och Ta bort på korten tar också onödigt mycket plats. De blir runda
ikonknappar (✎ och ✕), som i dryck- och övrigt-panelerna. ✕ får en dämpad röd ton.

Typ och Recept låg på samma rad som titeln och knapparna, så raden bröts och knapparna
hamnade på olika rader. Typ och Recept blir en liten rad ovanför titeln, och titeln och
knapparna står på raden under med knapparna alltid bredvid varandra.

## User story
Som resedeltagare vill jag se en ren lista över dagens måltider så att jag snabbt får
överblick, och kunna klicka på en måltid när jag vill se ingredienserna.

## Acceptanskriterier
- [ ] Måltidskorten under en dag i Måltider visar inte längre ingredienserna.
- [ ] Ansvarig och dryck visas som tidigare.
- [ ] Typ och Recept står som en liten rad ovanför titeln.
- [ ] Redigera och Ta bort är ikonknappar (✎ och ✕) med `aria-label` som innehåller måltidens namn.
- [ ] ✕ är dämpat röd, inte lika skarp som `btn-danger`.
- [ ] Knapparna står alltid bredvid varandra till höger om titeln, även när titeln är lång.
- [ ] Ta bort frågar fortfarande om bekräftelse i en dialog.
- [ ] Klick på måltiden öppnar popupen som fortfarande visar ingredienserna med mängder.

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
- `Features/Meals/MealList.razor.css`: ta bort reglerna för `.ingredient-tags`.
- `Features/Meals/MealDetail.razor` (popupen) är oförändrad.
- Ingen ändring i datamodell, tjänster eller Firestore-regler.

## Beslut
- 2026-12-15: Typen Patch bekräftad av användaren.
- 2026-12-15: Efter test lades ikonknappar för Redigera/Ta bort till i samma objekt.
- 2026-12-15: Typ och Recept flyttas ovanför titeln (användaren valde det bland tre
  layoutförslag), och ✕ får en dämpad röd ton.
