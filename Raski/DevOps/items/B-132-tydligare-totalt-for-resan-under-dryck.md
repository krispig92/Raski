# B-132: Tydligare "Totalt för resan" under Dryck

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-17
- **Klar:** 2026-12-17

## Beskrivning
Under Dryck på fliken Måltider är det inte tydligt att listan "Totalt för resan" även räknar med
drycker från måltiderna, och rubriken syns dåligt. Rubriken ändras till "Totalt för resan (inkl.
måltider)" och blir lite större. Listorna under Dryck kan dessutom bli långa, så de förkortas med
"Visa mer" på samma sätt som frukostlistan, Fika/snacks och Övrigt.

## User story
Som deltagare vill jag snabbt se att totalen för dryck även omfattar måltiderna, och slippa
scrolla förbi långa dryckeslistor, så att fliken Måltider blir lättare att överblicka.

## Acceptanskriterier
- [ ] Rubriken heter "Totalt för resan (inkl. måltider)" och är något större än tidigare.
- [ ] Listan med dryck för resan och totallistan visar var för sig bara de första 4 raderna när
      de har fler, samt en knapp "Visa mer (N)".
- [ ] "Visa mer" fäller ut listan och byter text till "Visa mindre".
- [ ] Den hopfällda listan visar halva femte raden och tonar ut, som frukostlistan.
- [ ] Redigeringsläget påverkas inte.
- [ ] Knapparna är tillgängliga (`aria-expanded`, `aria-controls`).

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Berör `Features/Meals/TripDrinksPanel.razor` och dess scoped CSS. Mönstret och utseendet
  kommer från B-119 (`BreakfastPanel.razor`). Utfällt läge är lokalt komponenttillstånd.
- Ingen ändring av datamodell eller Firestore-regler.

## Beslut
- 2026-12-17: Typ satt till Patch (mindre förbättring som användaren märker).
- 2026-12-17: Gränsvärde 4 rader, samma som övriga listor. Gäller både dryck för resan och
  totallistan.
