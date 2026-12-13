# B-121: Tydligare hopfällda dagar under Måltider

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-13

## Beskrivning
När alla dagar är hopfällda på fliken Måltider syns det dåligt vad som är planerat på de olika
dagarna. Datumet i dagrubriken tar mer fokus än själva maten, som bara visas som en dämpad
sammanfattningsrad under. Det är bakvänt: i hopfällt läge är det måltiderna man vill överblicka.
Designen av de hopfällda dagarna ska göras om så att det planerade (måltider och ansvariga) står
i fokus och datumet blir en sekundär rubrik.

## User story
Som deltagare vill jag snabbt se vad som är planerat varje dag när dagarna är hopfällda, så att
jag får överblick över resans måltider utan att fälla ut dagarna.

## Acceptanskriterier
- [x] I en hopfälld dag visas varje måltid på en egen rad, t.ex. "Lunch: Korv med bröd i backen
      – Alexander S", med titeln i vanlig textfärg och typ och ansvariga dämpade.
- [x] Det är lätt att se skillnad på dagar som har planerade måltider och dagar som saknar dem.
- [x] Informationen från B-120 (ansvariga och taggen "Du lagar") finns kvar och är lika tydlig.
      Alla måltider visas med samma stil; mina måltider är inte längre i fetstil.
- [x] Knappen "+ Måltid" bryts inte på två rader på mobil; datumet bryts i stället.
- [x] Fungerar bra på mobil och i mörkt tema, och använder designsystemets tokens och klasser.
- [x] Utfällda dagar och knappen "Fäll ihop alla/Fäll ut alla" fungerar som i dag.
- [x] Tillgängligheten är oförändrad eller bättre (rubriknivåer, `aria-expanded`, fokus).

## Öppna frågor
- ~~Hur ska måltiderna visas i hopfällt läge?~~ En textrad per måltid (se Beslut).
- ~~Ska datumet visas kompaktare?~~ Nej, datumrubriken lämnas som den är tills vidare.
- ~~Hur visas en dag utan planerade måltider?~~ Som förut: "Inget planerat än."
- ~~Ska samma grepp användas för förslagspanelen?~~ Inte i det här objektet.

## Tekniska noteringar
- Berör `Features/Meals/MealList.razor` (dagrubriken `day-header` och listan `day-summary`) och
  `MealList.razor.css`. Korta namn kommer från `MealResponsible.ShortName` och
  `Meal.ResponsibleShortSummary`.
- Bygger vidare på B-108 (fäll ihop förslag och dagar) och B-120 (ansvarig när dagen är
  hopfälld).
- Ingen ändring av datamodell eller Firestore-regler.

## Beslut
- 2026-12-11: Typ föreslagen som Patch (förbättring användaren märker). Inte bekräftad av
  användaren ännu.
- 2026-12-13: Första steg att prova: en rad per måltid i hopfällt läge i stället för en
  sammanfattningsrad där måltiderna skiljs med "·". Typ, titel och ansvariga står i egna
  kolumner, och titeln har vanlig textfärg i stället för dämpad.
- 2026-12-13: Tre kolumner gav för många radbrytningar på mobil. Varje måltid skrivs i stället
  som en textrad, t.ex. "Lunch: Korv med bröd i backen – Alexander S". Ansvariga visas med kort
  namn (förnamn + efternamnets initial, hushåll utan "Hushåll" framför); hela namnen syns som
  tooltip.
- 2026-12-13: Fetstilen för mina måltider (från B-120) tas bort i hopfällt läge; alla måltider
  ska se likadana ut. Taggen "Du lagar" i dagrubriken visar fortfarande att jag lagar något.
