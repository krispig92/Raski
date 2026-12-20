# B-135: Bugg: Frukost räknas på resans första dag

- **Status:** Klar
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-20
- **Klar:** 2026-12-20

## Beskrivning
Frukostvaror som anges per person och dag räknas i dag på alla resans dagar, inklusive den
första. Man kommer fram under dagen och äter inte frukost på plats den första dagen, så
mängderna i frukostpanelen och inköpslistan blir för stora.

När man skapar eller redigerar en resa ska man kunna välja om det blir frukost på den sista
dagen. Man ska också kunna välja frukost på den första dagen, men det är avstängt som
standard.

## User story
Som den som planerar frukosten vill jag att beräkningen bara räknar de dagar vi faktiskt äter
frukost på plats så att vi inte köper för mycket.

## Acceptanskriterier
- [x] Resans formulär (ny och redigera) har två val: "Frukost första dagen" (standard nej)
      och "Frukost sista dagen" (standard ja).
- [x] Antalet frukostdagar = resans dagar, minus första dagen om den är bortvald, minus sista
      dagen om den är bortvald. Aldrig under 0. En endagsresa räknas som en dag om något av
      valen är på.
- [x] Frukostpanelen ("Totalt för N resenärer och M dagar") och inköpslistan använder samma
      antal dagar.
- [x] Befintliga resor utan sparade val beter sig som standardvalen (ingen frukost första
      dagen, frukost sista dagen).

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Models/Breakfast.cs`: `TotalAmount(travelers, days)` / `ToMeal(travelers, days)`. `days` är
  `Trip.Days().Count()` i `BreakfastPanel.razor` och `ShoppingListService.cs`. Lägg en
  gemensam beräkning, t.ex. `Trip.BreakfastDays()`, så att de inte glider isär.
- Nya fält på `Trip` (t.ex. `BreakfastOnFirstDay`, `BreakfastOnLastDay`): uppdatera
  `TripDocument` i `FirestoreDocuments.cs`, skrivningen i `TripService` och eventuella
  payload-typer för realtidslyssnare. Kontrollera `firestore.rules` om fälten valideras.
- UI i `Features/Trips/TripEditor.razor`.
- Relaterat: [B-105](B-105-barn-i-frukostberakningen.md) (antalet personer i samma
  beräkning).

## Beslut
- 2026-12-20: Typen Bugg angiven av användaren.
- 2026-12-20: Frukost sista dagen är på som standard, frukost första dagen är av.
