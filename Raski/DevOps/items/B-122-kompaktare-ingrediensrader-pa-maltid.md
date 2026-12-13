# B-122: Kompaktare ingrediensrader på måltid

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-13

## Beskrivning
När man lägger till en ingrediens på en måltid hamnar krysset (ta bort-knappen) på en egen rad,
och fältet för enhet blir väldigt brett. Varje ingrediens tar därför mycket plats, särskilt på
mobilen, och raden känns inte naturlig att fylla i. Raderna ska bli kompaktare så att fler
ingredienser syns samtidigt och mängd, enhet och ta bort-knappen hänger ihop visuellt.

## User story
Som den som planerar en måltid vill jag att ingrediensraderna tar mindre plats så att jag
snabbt kan fylla i och överblicka flera ingredienser, även på mobilen.

## Acceptanskriterier
- [ ] På mobil ligger ta bort-knappen inte på en egen rad, utan på samma rad som ingrediensen
      eller som mängd och enhet.
- [ ] Enhetsfältet är inte bredare än det behöver vara; mängd och enhet delar raden på ett
      rimligt sätt.
- [ ] Varje ingrediens tar högst två rader på mobil (t.ex. ingrediens + ✕ på första raden,
      mängd + enhet på andra).
- [ ] På bredare skärmar ligger allt fortfarande på en rad.
- [ ] Förslagslistorna (autocomplete) för ingrediens och enhet visas fortfarande korrekt och
      blir inte avklippta.
- [ ] Ta bort-knappen behåller sin `aria-label` och har fortsatt en tillräckligt stor tryckyta.
- [ ] Dryckesraderna på måltiden får samma kompakta stil där det passar.

## Öppna frågor
- Ska ✕ ligga på raden med ingrediensnamnet (överst) eller sist på raden med mängd och enhet?
- Behövs samma ändring på andra ställen med liknande rader (t.ex. frukost, fika och övrigt)?

## Tekniska noteringar
- Formuläret är `Features/Meals/MealForm.razor` med scoped CSS i `MealForm.razor.css`.
- Orsak: på mobil har `.ingredient-row` `grid-template-columns: 1fr auto` och `.name` spänner
  över hela raden. Mängd hamnar då i första kolumnen, enheten i `auto`-kolumnen (som blir lika
  bred som `AutoComplete`-fältets naturliga bredd) och ta bort-knappen bryts ner till en tredje
  rad. Från `30rem` används `minmax(0, 2fr) minmax(0, 1fr) minmax(0, 1fr) auto` och allt ligger
  på en rad.
- Trolig lösning: en grid med namngivna områden, t.ex. `"name remove" "amount unit"` eller
  `"name name name" "amount unit remove"` med `minmax(0, 1fr)` för mängd och enhet, så att inget
  fält får `auto`-bredd.
- `.drink-row` (`minmax(0, 1fr) minmax(0, 1fr) auto`) har liknande uppbyggnad och bör kontrolleras.
- Ingen påverkan på modeller, tjänster eller Firestore-regler.
- Relaterat: [B-089](B-089-kompaktare-inkopslista.md) (kompaktare inköpslista).

## Beslut
- 2026-12-13: Typen bekräftad som Patch av användaren.
