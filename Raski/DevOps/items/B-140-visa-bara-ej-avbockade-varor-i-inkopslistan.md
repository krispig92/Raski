# B-140: Visa bara ej avbockade varor i inköpslistan

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-27

## Beskrivning
I inköpslistan ligger avbockade varor kvar bland de andra. När mycket är handlat är det svårt att
se vad som är kvar. Man ska kunna filtrera listan så att bara varor som inte är avbockade visas.
Filtret ska nås med ett tryck, eftersom det mest används i butiken.

## User story
Som den som handlar vill jag kunna visa bara det som inte är avbockat så att jag snabbt ser vad
som är kvar att köpa.

## Acceptanskriterier
- [ ] En knapp vid sökfältet visar bara varor som inte är avbockade. Den syns utan att avancerad
      filtrering öppnas.
- [ ] Filtret är av som standard, och det syns tydligt när det är på.
- [ ] Filtret gäller alla varor: ingredienser, dryck, fika och övrigt, både i den osorterade listan
      och grupperat per avdelning. Rubriker utan varor kvar döljs.
- [ ] Filtret kan kombineras med sökningen och de avancerade filtren, och nollställs med "Rensa".
- [ ] När någon annan bockar av en vara uppdateras den filtrerade listan direkt.
- [ ] Är allt avbockat visas ett meddelande om det i stället för "Inga varor matchar filtret."
- [ ] "X av Y ihandlade" räknar fortfarande alla varor.
- [ ] Knappen har `aria-pressed` och en tydlig etikett, och får plats på mobil.

## Öppna frågor
- Ska en vara försvinna direkt när man bockar av den, eller ligga kvar en kort stund så att man
  hinner ångra ett feltryck?
- Ska det gå att lägga till varor medan filtret är på? Formulären döljs i dag när något filter är
  aktivt.

## Tekniska noteringar
- `Features/ShoppingList/ShoppingListView.razor` (+ `.razor.css`): ett nytt fält som kontrolleras i
  `Matches` mot `item.Checked` och tas med i `IsFiltering` och `ClearFilters`. Det ska inte räknas i
  `AdvancedFilterCount`.
- `item.Checked` uppdateras redan i realtid av lyssnaren och direkt i `ToggleAsync`.
- Inga ändringar i datamodell eller Firestore-regler.
- Relaterat: B-021 (sök och filtrera), B-082 (avancerad filtrering), B-123 (osorterad inköpslista).

## Beslut
- 2026-12-27: Typ bekräftad som Patch.
- 2026-12-27: Filtret ligger synligt vid sökfältet, inte under avancerad filtrering.
