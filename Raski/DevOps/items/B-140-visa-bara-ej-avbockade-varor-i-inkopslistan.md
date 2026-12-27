# B-140: Visa bara ej avbockade varor i inköpslistan

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-27
- **Klar:** 2026-12-27

## Beskrivning
I inköpslistan ligger avbockade varor kvar bland de andra. När mycket är handlat är det svårt att
se vad som är kvar. Man ska kunna filtrera listan så att bara varor som inte är avbockade visas.
Filtret ska nås med ett tryck, eftersom det mest används i butiken.

## User story
Som den som handlar vill jag kunna visa bara det som inte är avbockat så att jag snabbt ser vad
som är kvar att köpa.

## Acceptanskriterier
- [x] En knapp vid sökfältet visar bara varor som inte är avbockade. Den syns utan att avancerad
      filtrering öppnas.
- [x] Filtret är av som standard, och det syns tydligt när det är på.
- [x] Filtret gäller alla varor: ingredienser, dryck, fika och övrigt, både i den osorterade listan
      och grupperat per avdelning. Rubriker utan varor kvar döljs, om de inte har
      ett formulär för att lägga till varor.
- [x] Filtret kan kombineras med sökningen och de avancerade filtren, och nollställs med "Rensa".
- [x] En vara som bockas av ligger kvar en kort stund innan den försvinner, så att man hinner ångra
      ett feltryck. Bockas den ur under tiden ligger den kvar.
- [x] Det går att lägga till varor när bara det här filtret är på. Är även sökningen eller ett
      avancerat filter aktivt döljs formulären som i dag.
- [x] När någon annan bockar av en vara uppdateras den filtrerade listan utan omladdning.
- [x] Är allt avbockat visas ett meddelande om det i stället för "Inga varor matchar filtret."
- [x] "X av Y ihandlade" räknar fortfarande alla varor.
- [x] Knappen har `aria-pressed` och en tydlig etikett, och får plats på mobil.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/ShoppingList/ShoppingListView.razor` (+ `.razor.css`): ett nytt fält som kontrolleras i
  `Matches` mot `item.Checked` och tas med i `IsFiltering` och `ClearFilters`. Det ska inte räknas i
  `AdvancedFilterCount`.
- Formulären (`ExtraItemForm`) styrs i dag av `!IsFiltering` och behöver ett eget villkor som bortser
  från det här filtret. Rubriken för en tom sektion behöver då vara kvar om den har ett formulär.
- Fördröjningen kräver att nyss avbockade varor hålls kvar i komponenten tills tiden gått ut.
- `item.Checked` uppdateras redan i realtid av lyssnaren och direkt i `ToggleAsync`.
- Inga ändringar i datamodell eller Firestore-regler.
- Relaterat: B-021 (sök och filtrera), B-082 (avancerad filtrering), B-123 (osorterad inköpslista).

## Beslut
- 2026-12-27: Typ bekräftad som Patch.
- 2026-12-27: Filtret ligger synligt vid sökfältet, inte under avancerad filtrering.
- 2026-12-27: En avbockad vara ligger kvar en kort stund innan den försvinner, så att man hinner ångra.
- 2026-12-27: Det går att lägga till varor när bara det här filtret är på.
- 2026-12-27: Knappen heter "Kvar". Varor ligger kvar i 3 sekunder; varje ny avbockning startar om
  tiden så att raderna inte flyttar sig medan man bockar av flera i följd.
