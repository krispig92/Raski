# B-120: Visa ansvarig när dagen är hopfälld

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
När en dag är hopfälld på fliken Måltider visar sammanfattningen bara måltidstyp och titel,
till exempel "Frukost: Gröt · Middag: Tacos". Det står inget om vem som är ansvarig, så man
måste fälla ut varje dag för att se om man själv ska laga något. Sammanfattningen ska visa
ansvariga per måltid, och dagar där jag (eller mitt hushåll) är ansvarig för någon måltid ska
märkas tydligt även när dagen är hopfälld.

## User story
Som deltagare vill jag se vem som är ansvarig för måltiderna och om jag själv lagar något även
när dagarna är hopfällda, så att jag slipper fälla ut varje dag för att hitta mina måltider.

## Acceptanskriterier
- [ ] I en hopfälld dag visar sammanfattningen ansvariga per måltid, t.ex.
      "Frukost: Gröt (Anna) · Middag: Tacos (Tobias)". Måltider utan ansvarig visas som i dag.
- [ ] Mina måltider i sammanfattningen skrivs i fetstil.
- [ ] Är jag eller mitt hushåll ansvarig för någon måltid den dagen visas en tagg "Du lagar"
      vid dagen, som syns även när dagen är hopfälld.
- [ ] "Mina" räknas på samma sätt som "Du lagar X måltider" på översikten (min uid eller mitt
      hushålls nyckel).
- [ ] Utfällda dagar fungerar som i dag.
- [ ] Markeringen är tillgänglig (text, inte bara färg).

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Berör `Features/Meals/MealList.razor` (`Summarize` och dagrubriken) och dess scoped CSS.
- Mina nycklar räknas fram som i `Features/Trips/TripTodoCard.razor` (`myKeys`: uid +
  `ResponsibleOptions.HouseholdKey` via `IHouseholdService.GetMineAsync`) och matchas mot
  `Meal.ResponsibleKeys`. Kan med fördel brytas ut så att båda ställena delar logiken.
- Namn tas från `Meal.ResponsibleSummary`/`Responsibles`.
- Relaterat: B-109 ("Du lagar X måltider" visar mina måltider).
- Ingen ändring av datamodell eller Firestore-regler.

## Beslut
- 2026-12-11: Typ bekräftad som Patch.
- 2026-12-11: Både ansvarigas namn per måltid i sammanfattningen och en tagg "Du lagar" vid
  dagar där jag är ansvarig.
