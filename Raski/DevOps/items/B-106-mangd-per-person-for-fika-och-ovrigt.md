# B-106: Mängd per person för fika och övrigt

- **Status:** Idé
- **Typ:** Funktion
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Önskemål:** 8pUQbWyxrHBiX0KFCA33
- **Önskat av:** Siri Widstrand

## Beskrivning
Från användarfeedback: "En beräkningssnurra där man kan räkna ihop ex hur mycket havregryn som
ska köpas för gröt, kaffe och liknande varor som inte har recept."

Frukosten kan redan ange en vara per person och dag. Varor under Fika/Snacks och Övrigt har
bara en fast mängd, så man får räkna ut själv hur mycket kaffe eller havregryn som behövs.

## User story
Som den som handlar vill jag ange hur mycket av en vara som går åt per person (och dag) så att
appen räknar ut hur mycket som ska köpas.

## Acceptanskriterier
- [ ] En vara under Fika/Snacks och Övrigt kan anges antingen som totalmängd (som i dag) eller
      per person och dag, t.ex. "1 dl havregryn per person och dag".
- [ ] Appen visar den uträknade totalen vid varan, och inköpslistan använder totalen.
- [ ] Antalet personer och dagar räknas på samma sätt som för frukosten.

## Öppna frågor
- Räcker "per person och dag", eller behövs även "per person" (hela resan) och ett eget antal
  dagar (t.ex. kaffe bara på helgen)?
- Ska det också finnas en fristående kalkylator som inte sparar något?

## Tekniska noteringar
- Frukostens mönster: `BreakfastIngredient.Scope` (`PerPersonAndDay`/`PerTrip`) och
  `TotalAmount(travelers, days)` i `Models/Breakfast.cs`. Återanvänd det.
- Fika och övrigt: `OtherItemsPanel.razor`, `ExtraItemForm.razor` och `ShoppingExtraDocument`
  (`amount`, `unit`) i `FirestoreDocuments.cs`. Ett nytt fält för scope och skrivningen i
  tjänsten behöver uppdateras.
- Personantalet bör komma från samma beräkning som i [B-105](B-105-barn-i-frukostberakningen.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen.
