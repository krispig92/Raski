# B-105: Barn i frukostberäkningen

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Önskemål:** anZEnYJJoqCx9PF9WSdj
- **Önskat av:** Hanna Krispinsson

## Beskrivning
Från användarfeedback: "Räkna barn upp till 5 år som 0,5 vuxen. Barn över 5 år som hel
vuxen."

Frukostvaror som anges per person och dag räknas i dag bara på resans inloggade medlemmar.
Barn räknas inte alls, och inte heller deltagare som är inbjudna men inte har loggat in.

## User story
Som den som planerar frukosten vill jag att barnen räknas in så att mängderna i
inköpslistan räcker till alla.

## Acceptanskriterier
- [ ] Antalet personer i frukostberäkningen tar med barnen på resan. Barn under 5 år räknas
      som 0,5 person, barn från 5 år som 1 person. Åldern räknas på resans startdatum.
- [ ] Barn som är bortvalda för resan räknas inte.
- [ ] Frukostpanelen visar vad beräkningen bygger på, t.ex. "6 vuxna + 2 barn = 7 portioner".
- [ ] Inköpslistan använder samma antal.

## Öppna frågor
- Ska inbjudna som inte har loggat in än också räknas?
- Ska åldersgränsen och faktorn gå att ändra per resa?

## Tekniska noteringar
- `Models/Breakfast.cs`: `TotalAmount(travelers, days)` för `PerPersonAndDay`. `travelers` är
  `Trip.MemberUids.Count` i både `BreakfastPanel.razor` och `ShoppingListService.cs`. Bryt ut
  antalet till en gemensam beräkning så att de inte glider isär.
- Barn: `Household.Children` (`Models/Household.cs`) med `BirthDate` och `AgeOn(date)`.
  Bortvalda barn i `trips/{tripId}/excludedChildren/{childId}` (`HouseholdService`).
- `MembersPanel.razor` räknar redan "N personer (X vuxna, Y barn)". Återanvänd logiken.
- Talet blir ett decimaltal (0,5). `TotalAmount` och visningen behöver hantera det.
- Relaterat: [B-005](B-005-gemensam-frukost-for-hela-resan.md), [B-047](B-047-barn-och-sallskap-pa-deltagare.md),
  [B-106](B-106-mangd-per-person-for-fika-och-ovrigt.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen.
