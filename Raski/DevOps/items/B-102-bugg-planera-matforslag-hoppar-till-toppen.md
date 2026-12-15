# B-102: Bugg: Planera matförslag hoppar till toppen och går långsamt

- **Status:** Klar
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11
- **Önskemål:** s8VdUzWdJVQgS2anPYAF
- **Önskat av:** Siri Widstrand

## Beskrivning
Från användarfeedback: "När man ska konvertera ett matförslag till en planerad måltid måste
man scrolla högst upp på sidan när man tryckt 'planera'. Planering bör ske där man befinner
sig i listan. Det går också långsamt när man trycker 'planera'."

Formuläret för att planera öppnas högst upp i kortet "Förslag på mat", ovanför hela listan,
i stället för vid förslaget man tryckte på. Med många förslag hamnar formuläret utanför
skärmen, och det tar tid innan det går att använda.

## User story
Som deltagare vill jag planera ett matförslag där jag står i listan så att jag inte behöver
leta upp formuläret och kan planera flera förslag snabbt.

## Acceptanskriterier
- [ ] Formuläret öppnas som en dialog där man står, och fokus hamnar i dialogen. Samma
      gäller formuläret för nytt och redigerat förslag.
- [ ] Sidan hoppar inte när formuläret öppnas eller stängs.
- [ ] Formuläret visas utan märkbar fördröjning efter att man tryckt "Planera".
- [ ] Trycker man "Avbryt" skapas ingen måltid, även om man hunnit lägga till ansvariga.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/Meals/MealSuggestionsPanel.razor`: `StartConvert` sätter `convertingMeal`, och
  `<MealForm>` renderas ovanför `<ul class="suggestion-list">` (rad ~45–52). Ingen
  `scrollIntoView`/`FocusAsync` finns i Meals.
- Långsamt: `MealForm.OnParametersSetAsync` väntar alltid på
  `HouseholdService.GetForMembersAsync` (ingen cache). Efter sparning väntar
  `OnConvertedAsync` på `DeleteAsync` och laddar om alla förslag, och måltidslyssnaren i
  `MealList.razor` renderar om hela fliken.
- `MealForm` autosparar när ansvariga läggs till eller tas bort (rad ~392–463), så måltiden
  skapas i Firestore innan "Spara". "Avbryt" lämnar då kvar måltiden, och förslaget tas inte
  bort.
- Fördröjningen när man tryckt "Planera" berodde främst på att formuläret öppnades utanför
  skärmen. `MealForm` renderas innan hushållen hämtats, så den syns direkt i dialogen.
  Hushållen läggs till bland ansvariga när de kommit.
- `MealForm` har parametern `AutoSave`. Den stängs av när ett förslag planeras, så att
  ingen måltid skapas innan "Spara". Förslaget tas bort ur listan direkt efter sparning,
  innan borttagningen i Firestore är klar.
- Bygger på [B-110](B-110-bugg-redigera-ingrediens-oppnas-utom-synhall.md): samma
  dialogmönster, och Esc i en öppen `AutoComplete`-lista stänger bara listan.
- Relaterat: [B-087](B-087-forslag-pa-mat.md), [B-103](B-103-planera-matforslag-pa-befintlig-maltid.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen. Önskemålets andra del (befintlig måltid) är
  [B-103](B-103-planera-matforslag-pa-befintlig-maltid.md).
- 2026-12-11: Användaren valde dialog, samma lösning som
  [B-110](B-110-bugg-redigera-ingrediens-oppnas-utom-synhall.md). Planera-dialogen stängs
  inte av ett klick bredvid, eftersom formuläret är långt och lätt att tappa.
