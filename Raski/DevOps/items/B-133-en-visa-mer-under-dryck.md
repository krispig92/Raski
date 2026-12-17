# B-133: En "Visa mer" under Dryck

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-17
- **Klar:** 2026-12-17

## Beskrivning
Med B-132 (släppt i 1.3.0) fick både listan med dryck för resan och totallistan under Dryck var
sin "Visa mer"-knapp. Två knappar i samma kort är onödigt. En gemensam knapp längst ned i kortet
ska fälla ut båda listorna.

## User story
Som deltagare vill jag ha en enda "Visa mer" under Dryck så att kortet blir lugnare.

## Acceptanskriterier
- [ ] Båda listorna fälls ihop till 4 rader som tidigare, men det finns bara en knapp, längst ned
      i kortet.
- [ ] Knappen visas när minst en av listorna har fler än 4 rader och visar "Visa mer (N)", där N
      är antalet dolda rader i båda listorna tillsammans.
- [ ] Knappen fäller ut båda listorna och byter text till "Visa mindre".
- [ ] Knappen har `aria-expanded` och `aria-controls` för båda listorna.

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Berör bara `Features/Meals/TripDrinksPanel.razor`. Görs som hotfix från `main`.
- Ingen ändring av datamodell eller Firestore-regler.

## Beslut
- 2026-12-17: En gemensam knapp för båda listorna (användarens val).
- 2026-12-17: Hotfix utan versionshöjning och utan release notes, enligt användaren.
