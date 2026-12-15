# B-108: Fäll ihop förslag och dagar under Måltider

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11
- **Önskemål:** RULk3aQuOCHQIAvY397z
- **Önskat av:** Siri Widstrand

## Beskrivning
Från användarfeedback: "Jag vill kunna dölja information i ex 'Förslag på mat' och ta fram om
jag vill se det som står under fliken. Samma gäller planerade måltider. Gör att det blir
lättare att få en överblick och går snabbare att komma ner till måltider sent under veckan."

Fliken Måltider visar först alla matförslag och sedan varje dag med alla måltider fullt
utfällda. På en lång resa blir det mycket att scrolla förbi.

## User story
Som deltagare vill jag kunna fälla ihop förslagen och dagarna under Måltider så att jag får
överblick och snabbt hittar en viss dag.

## Acceptanskriterier
- [ ] "Förslag på mat" kan fällas ihop och ut. Ihopfällt visas rubriken och antalet förslag.
- [ ] Varje dag kan fällas ihop och ut. Ihopfälld visar dagen en kort sammanfattning, t.ex.
      måltidernas typ och titel.
- [ ] Det går att fälla ihop och ut allt på en gång (både "Förslag på mat" och alla dagar)
      med knappen "Fäll ihop alla"/"Fäll ut alla".
- [ ] Användarens val (ihopfällt/utfällt) kommas ihåg per enhet och resa.
- [ ] Passerade dagar är ihopfällda från början, om användaren inte själv har fällt ut dem.
- [ ] Dagens och kommande dagar samt "Förslag på mat" är utfällda från början.
- [ ] Det fungerar med tangentbord och skärmläsare.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/Meals/MealList.razor`: `MealSuggestionsPanel` överst och sedan ett `.day`-block per
  `Trip.Days()`. Ingen ihopfällning finns i dag.
- `<details>`/`<summary>` används redan i `TripPolicies.razor` och `MyFeatureRequests.razor`
  och ger tangentbordsstöd utan extra JS. "Visa mer" finns i `OtherItemsPanel.razor`.
- Valet sparas i `localStorage` per resa (mönster finns i `theme-interop.js`/`ThemeService`),
  via en tjänst och inte genom `IJSRuntime` direkt i komponenten. Spara bara uttryckliga val, så
  att en dag som passerar fälls ihop automatiskt om användaren inte har valt något för den.
- Relaterat: [B-076](B-076-visa-mer-for-fika-och-snacks-under-maltider.md),
  [B-109](B-109-du-lagar-x-maltider-visar-mina-maltider.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen.
- 2026-12-11: Ihopfällt/utfällt kommas ihåg per enhet. Passerade dagar är ihopfällda från
  början. Ingen snabbnavigering till en viss dag (inga datumknappar).
- 2026-12-11: Dagens och kommande dagar samt "Förslag på mat" är utfällda från början, så att
  inget som ska lagas eller planeras göms. Bara uttryckliga val sparas.
- 2026-12-11: Efter test: knappen fäller ihop och ut även "Förslag på mat", inte bara dagarna,
  och heter "Fäll ihop alla"/"Fäll ut alla". Rättas inom B-108 eftersom objektet inte är
  släppt.
