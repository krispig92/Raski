# B-136: Måltidstypen Försnacks

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-20
- **Klar:** 2026-12-20

## Beskrivning
Det ska gå att välja "Försnacks" som måltidstyp, för det man äter före förrätten eller
middagen, t.ex. chips, nötter eller tilltugg till fördrinken.

## User story
Som den som planerar måltiderna vill jag kunna lägga in försnacks som en egen måltid så att
de syns på rätt plats under dagen och i inköpslistan.

## Acceptanskriterier
- [x] "Försnacks" finns som typ när man skapar eller redigerar en måltid.
- [x] Under en dag sorteras Försnacks efter Lunch och före Förrätt.
- [x] Inköpslistan har Försnacks som egen kategori i filtret.
- [x] Aktivitetsloggen beskriver måltiden som "försnacks <dag>".

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Models/Meal.cs`: nytt värde i `MealType` (sorteringen under en dag följer enumens ordning,
  `MealList.razor` och `TripTodoCard.razor`), `ToFirestore`/`ParseMealType`/`ToSwedish`.
  Lagras som sträng i Firestore, så ett nytt värde mitt i enumen påverkar inte befintliga
  måltider.
- `Models/ShoppingListItem.cs`: `MealCategories` (konstant, `All`, `For`, `Display`).
- `Features/Meals/MealForm.razor`: alternativet i listan.
- Inga ändringar i `firestore.rules` (typen valideras inte).

## Beslut
- 2026-12-20: Typen Patch bekräftad av användaren. Följer med i release 1.3.1.
