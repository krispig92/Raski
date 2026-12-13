# B-119: Visa mer för frukostlistan

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
På fliken Måltider kan listan med frukostingredienser bli lång och ta väldigt mycket plats, så
att man måste scrolla förbi den. Listan ska förkortas till de första fyra ingredienserna och
resten ska gå att fälla ut med en "Visa mer"-knapp, på samma sätt som för Fika/snacks och
Övrigt (B-076).

## User story
Som deltagare vill jag att frukostlistan förkortas när den blir lång så att jag inte behöver
scrolla så mycket på fliken Måltider.

## Acceptanskriterier
- [ ] När frukosten har fler än 4 ingredienser visas bara de första 4 samt en knapp "Visa mer".
- [ ] "Visa mer" fäller ut hela listan och byter text till "Visa mindre".
- [ ] När frukosten har 4 ingredienser eller färre visas ingen knapp.
- [ ] Den hopfällda listan visar halva femte raden och tonar ut, på samma sätt som Fika/snacks
      och Övrigt.
- [ ] Utfällt läge behöver inte kommas ihåg.
- [ ] Redigeringsläget visar alltid alla rader (ingen "Visa mer").
- [ ] Knappen är tillgänglig (tydlig text, `aria-expanded`).

## Öppna frågor
- Inga just nu.

## Tekniska noteringar
- Berör `Features/Meals/BreakfastPanel.razor` (den skrivskyddade `breakfast-list`) och dess
  scoped CSS. Utfällt läge hålls som lokalt komponenttillstånd.
- Återanvänd mönstret och utseendet från B-076 (`OtherItemsPanel.razor`) och B-066 (Övrig info
  på översikten). Finns logiken på flera ställen kan den med fördel brytas ut till en
  gemensam komponent i `Shared/`.
- Ingen ändring av datamodell eller Firestore-regler.

## Beslut
- 2026-12-11: Typ bekräftad som Patch.
- 2026-12-11: Gränsvärde 4 ingredienser, samma utseende som Fika/snacks och Övrigt.
