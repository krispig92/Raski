# B-127: Dölj ingredienserna på måltidskorten

- **Status:** Pågår
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-15

## Beskrivning
När man öppnar en dag under Måltider visar varje måltidskort alla ingredienser som taggar.
Med flera måltider per dag blir det rörigt. Ingredienserna ska bara visas i popupen som
öppnas när man klickar på måltiden, inte på korten i listan.

## User story
Som resedeltagare vill jag se en ren lista över dagens måltider så att jag snabbt får
överblick, och kunna klicka på en måltid när jag vill se ingredienserna.

## Acceptanskriterier
- [ ] Måltidskorten under en dag i Måltider visar inte längre ingredienserna.
- [ ] Typ, titel, receptmärkning, ansvarig, dryck och knapparna Redigera/Ta bort visas som tidigare.
- [ ] Klick på måltiden öppnar popupen som fortfarande visar ingredienserna med mängder.

## Öppna frågor
- Ska kortet visa antalet ingredienser (t.ex. "5 ingredienser") som en ledtråd? Inte med i
  första versionen.

## Tekniska noteringar
- `Features/Meals/MealList.razor`: ta bort `ingredient-tags`-listan och `FormatIngredient`.
- `Features/Meals/MealList.razor.css`: ta bort reglerna för `.ingredient-tags`.
- `Features/Meals/MealDetail.razor` (popupen) är oförändrad.
- Ingen ändring i datamodell, tjänster eller Firestore-regler.

## Beslut
- 2026-12-15: Typen Patch bekräftad av användaren.
