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
ikonknappar (✎ och ✕), som i dryck- och övrigt-panelerna.

## User story
Som resedeltagare vill jag se en ren lista över dagens måltider så att jag snabbt får
överblick, och kunna klicka på en måltid när jag vill se ingredienserna.

## Acceptanskriterier
- [ ] Måltidskorten under en dag i Måltider visar inte längre ingredienserna.
- [ ] Typ, titel, receptmärkning, ansvarig och dryck visas som tidigare.
- [ ] Redigera och Ta bort är ikonknappar (✎ och ✕) med `aria-label` som innehåller måltidens namn.
- [ ] Ta bort frågar fortfarande om bekräftelse i en dialog.
- [ ] Klick på måltiden öppnar popupen som fortfarande visar ingredienserna med mängder.

## Öppna frågor
- Ska kortet visa antalet ingredienser (t.ex. "5 ingredienser") som en ledtråd? Inte med i
  första versionen.

## Tekniska noteringar
- `Features/Meals/MealList.razor`: ta bort `ingredient-tags`-listan och `FormatIngredient`.
  Redigera/Ta bort använder `btn btn-icon btn-sm` med ✎/✕, samma mönster som
  `TripDrinksPanel` och `OtherItemsPanel`.
- `Features/Meals/MealList.razor.css`: ta bort reglerna för `.ingredient-tags`.
- `Features/Meals/MealDetail.razor` (popupen) är oförändrad.
- Ingen ändring i datamodell, tjänster eller Firestore-regler.

## Beslut
- 2026-12-15: Typen Patch bekräftad av användaren.
- 2026-12-15: Efter test lades ikonknappar för Redigera/Ta bort till i samma objekt.
