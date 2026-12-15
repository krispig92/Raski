# B-104: Kommentar på drycker

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-15
- **Önskemål:** BEIufsoLE9TxVZLgbaci
- **Önskat av:** Hanna Krispinsson

## Beskrivning
Från användarfeedback: "Lägg till kommentar till dryck."

En dryck har i dag namn, mängd, enhet och länk men ingen kommentar. Måltider har redan en
kommentar ([B-017](B-017-forratt-efterratt-och-kommentar-pa-maltider.md)).

## User story
Som deltagare vill jag kunna skriva en kommentar på en dryck (t.ex. "till barnen" eller
"köps på Systembolaget i Sälen") så att den som handlar vet vad som gäller.

## Acceptanskriterier
- [x] En dryck på en måltid och en dryck för hela resan kan ha en valfri kommentar.
- [x] Kommentaren visas vid drycken och kan redigeras.
- [x] Länkar i kommentaren är klickbara, som i övriga fritextfält ([B-033](B-033-klickbara-lankar-i-texter.md)).
- [x] Kommentaren visas i inköpslistan vid varan.

## Öppna frågor
- ~~Ska kommentaren synas i inköpslistan, eller bara på måltiden och dryckespanelen?~~ Ja, se
  beslut 2026-12-15.

## Tekniska noteringar
- Modell `MealDrink` i `Models/Meal.cs` används både för måltidens och resans drycker.
- Nytt fält `comment` i `MealDrinkPayload` (`Services/Firebase/MealDocumentPayload.cs`), som
  används av både `MealDocument` och `TripDrinksDocument`. Skrivning i `MealService.SaveAsync`
  och `TripDrinkService`.
- UI: `Features/Meals/MealForm.razor` och `Features/Meals/TripDrinksPanel.razor`.
- `firestore.rules`: kontrollera om fälten i `drinks` valideras.

## Beslut
- 2026-12-11: Skapat från önskemål i appen.
- 2026-12-15: Kommentaren visas även i inköpslistan, som en liten text under varan. Har flera
  drycker på samma rad olika kommentarer visas var och en på en egen rad. Samma lilla text under
  drycken används på måltiden och i dryckespanelen. Totalsumman för resan visar ingen kommentar,
  eftersom den slår ihop drycker från flera måltider.
