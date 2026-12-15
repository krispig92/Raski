# B-107: Flikarna på resan alltid synliga

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Önskemål:** mlwYfKXipeYAx72TVFyg, DiDofgIqqWRAI9jQrc6D
- **Önskat av:** Siri Widstrand, Siri Widstrand

## Beskrivning
Från användarfeedback:
- "Huvudmenyn bör vara låst så att man alltid kan klicka sig mellan olika flikar, oavsett hur
  långt ner man scrollat. [...] Jag vill kunna se huvudmenyn hela tiden, eller åtminstone en
  knapp med 'huvudmeny' som jag alltid kan klicka på."
- "Knapp som möjliggör att hoppa direkt till fliken 'Måltider' när man står i fliken
  'Inköpslista'."

Resans flikar (Översikt, Måltider, Vem tar med, Omröstningar) scrollar bort, så man måste
upp till toppen för att byta flik. Inköpslistan är en egen sida utanför flikarna och har ingen
direkt väg till Måltider.

## User story
Som deltagare vill jag alltid kunna byta flik på resan, även från inköpslistan, så att jag
snabbt kan växla mellan till exempel måltiderna och inköpslistan.

## Acceptanskriterier
- [ ] Flikraden ligger kvar under headern när man scrollar.
- [ ] Inköpslistan nås från flikraden och har samma flikrad, så att man kommer direkt till
      Måltider därifrån.
- [ ] Flikraden tar inte för stor plats på mobil och fungerar i båda temana.
- [ ] Aktiv flik är markerad och flikarna går att nå med tangentbord.

## Öppna frågor
- Ska Inköpslista bli en egen flik, eller räcker en knapp i flikraden?
- Flikrad överst eller en bottenmeny på mobil?

## Tekniska noteringar
- Flikarna renderas i `Features/Trips/TripOverview.razor` (`nav.trip-tabs`) och är inte
  sticky (`TripOverview.razor.css`). Headern `.app-bar` i `Layout/MainLayout.razor.css` är
  sticky med `top: 0` och `--header-height`, så flikraden kan få
  `position: sticky; top: var(--header-height)`.
- Inköpslistan är en egen route (`Features/ShoppingList/ShoppingListView.razor`) och nås via en
  knapp i sidhuvudet på resan. Flikraden bör brytas ut till en egen komponent som båda sidorna
  använder.
- Dra för att uppdatera ([B-065](B-065-dra-for-att-uppdatera.md)) flyttar innehållet under
  headern. Kontrollera att en sticky flikrad fungerar med den.

## Beslut
- 2026-12-11: Skapat från två önskemål i appen (låst huvudmeny och genväg från inköpslistan
  till Måltider). De löses av samma ändring.
