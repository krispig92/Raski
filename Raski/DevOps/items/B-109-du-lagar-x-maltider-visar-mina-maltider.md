# B-109: "Du lagar X måltider" visar mina måltider

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Önskemål:** hfNQrevzgkLYaRZ4MXj4
- **Önskat av:** Siri Widstrand

## Beskrivning
Från användarfeedback: "När man klickar i översikten på 'Du lagar X måltider' så vill jag
endast få upp dessa när jag klickar på den knappen, istället för att bara komma till fliken
'Måltider' som i nuläget. Alternativt att mina måltider blir highlightade, eller att man
hamnar vid en av måltiderna direkt så att man slipper scrolla sig ned."

## User story
Som ansvarig för måltider vill jag komma direkt till mina måltider från översikten så att jag
slipper leta efter dem bland alla andras.

## Acceptanskriterier
- [ ] Ett tryck på "Du lagar X måltider" öppnar Måltider och visar bara de måltider jag
      (eller mitt hushåll) ansvarar för.
- [ ] Det syns tydligt att listan är filtrerad, och filtret går att ta bort med ett tryck.
- [ ] Filtret "Mina måltider" går också att slå på direkt under Måltider.

## Öppna frågor
- Filtrera bort andras måltider, eller visa alla och markera mina och scrolla till den första?

## Tekniska noteringar
- `Features/Trips/TripTodoCard.razor`: `myMeals` hämtas via `ResponsibleKeys` (uid eller
  hushållsnyckel), och klicket gör `Go("maltider")` utan parameter. Lägg till en
  query-parameter, t.ex. `maltider?mina=1`, som bilens `inkopslista?bil=min`.
- `Features/Meals/MealList.razor` läser parametern och filtrerar på samma nycklar. Bryt ut
  logiken så att den delas med `TripTodoCard`.
- Relaterat: [B-085](B-085-att-tanka-pa-pa-oversikten.md), [B-108](B-108-fall-ihop-forslag-och-dagar-under-maltider.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen.
