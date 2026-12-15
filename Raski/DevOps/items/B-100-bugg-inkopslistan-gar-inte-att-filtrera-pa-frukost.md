# B-100: Bugg: Inköpslistan går inte att filtrera på frukost

- **Status:** Klar
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11
- **Önskemål:** KhtRmMZ3ne6Gt3HbJRuw
- **Önskat av:** Siri Widstrand

## Beskrivning
När man lägger till varor på resans frukost och sedan filtrerar inköpslistan på taggen
"frukost" visas inte allt som ligger på frukosten. Taggfiltret filtrerar på ingrediensernas
globala taggar, som gäller i alla resor och alla måltider. Det säger alltså inget om vilken
måltid en vara används till på just den här resan. En vara som inte har taggen "frukost" syns
inte, även om den ligger på frukosten. En vara som har taggen syns, även om den bara används
till en middag.

Det fanns redan ett filter som utgick från måltiden ("Maträtt" → "Frukost"), men det låg
dolt bland de avancerade filtren och visade en rad per rätt.

## User story
Som deltagare vill jag kunna filtrera inköpslistan på frukost (och andra måltider) så att jag
ser exakt vad som ska handlas till frukosten på den här resan.

## Acceptanskriterier
- [ ] Inköpslistan har filtret **Måltid** med valen Frukost, Lunch, Förrätt, Middag, Efterrätt,
      Annan, Dryck, Fika/Snacks och Övrigt. Det bygger på var varan används på resan, inte på
      ingrediensens taggar. Bara val som finns i listan visas.
- [ ] Det går att välja flera måltider samtidigt. En vara visas om den används till någon av dem.
- [ ] Filtret Frukost visar allt som ligger på resans frukost, och mängden visas som "x (av y)"
      när varan också används till annat, på samma sätt som filtret Ansvarig.
- [ ] Varor som har taggen "frukost" men inte används till frukost på resan visas inte när man
      filtrerar på Frukost.
- [ ] Måltid ersätter filtret Maträtt.
- [ ] Taggfiltret heter **Avdelning**.
- [ ] Måltider kan ha typen **Annan**. Den räknas inte som frukost i inköpslistan.
- [ ] Globala administratörer kan ta bort egna taggar under Ingredienser. Taggen tas då bort
      från registret och från alla ingredienser som har den. De inbyggda taggarna kan inte tas bort.
- [ ] Badgen på knappen för avancerad filtrering räknar även Ansvarig och Måltid.

## Öppna frågor
- Ska det gå att skapa taggar som heter som en måltid (frukost, lunch, middag …)? Inte
  spärrat i den här ändringen.

## Tekniska noteringar
- `ShoppingListSource` har fått `Category` (se `MealCategories` i `Models/ShoppingListItem.cs`)
  i stället för `MealKey`/`MealTitle`. `ShoppingListAggregator.Aggregate` tar
  `ShoppingListMeal(Meal, Category)`, och `ShoppingListService.BuildAsync` sätter kategorin:
  resans frukost → frukost, vanliga måltider efter `Meal.Type`, drycker (både måltidernas och
  resans) → dryck, och övrigt-varorna → fika eller övrigt.
- Filtreringen ligger i `Features/ShoppingList/ShoppingListView.razor` (`MatchesSource`,
  `AvailableCategories`, `ToggleCategory`).
- `MealType.Other` lagras som `"other"` i Firestore. Äldre versioner av appen läser okända typer
  som middag. Fältet `type` valideras inte i `firestore.rules`.
- `IngredientService.DeleteTagAsync` tar först bort taggen från ingredienserna och sedan
  dokumentet i `tags/`. `firestore.rules` tillåter nu att globala administratörer raderar i
  `tags/{tagId}`. Reglerna måste deployas för att borttagningen ska fungera.
- Taggen "frukost" tas bort manuellt via Ingredienser → Egna taggar när ändringen är ute.

## Beslut
- 2026-12-11: Typen Bugg bekräftad av användaren. Felet uppstod med taggfiltret ("Tagg" →
  "frukost").
- 2026-12-11: Ingen måltidstyp Frukost. I stället läggs typen Annan till, och den räknas inte
  som frukost i inköpslistan.
- 2026-12-11: Taggen "frukost" ska tas bort, och det ska gå att ta bort taggar.
- 2026-12-11: Förrätt och Efterrätt är egna val i måltidsfiltret, och man kan välja flera.
- 2026-12-11: Måltidsfiltret ersätter Maträtt.
