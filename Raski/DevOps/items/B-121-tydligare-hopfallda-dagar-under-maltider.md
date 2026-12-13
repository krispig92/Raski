# B-121: Tydligare hopfällda dagar under Måltider

- **Status:** Pågår
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11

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
- [ ] I en hopfälld dag är måltiderna (typ, titel, ansvarig) det som syns tydligast; datumet är
      visuellt underordnat.
- [ ] Det är lätt att se skillnad på dagar som har planerade måltider och dagar som saknar dem.
- [ ] Informationen från B-120 (ansvariga och taggen "Du lagar") finns kvar och är lika tydlig.
      Alla måltider visas med samma stil; mina måltider är inte längre i fetstil.
- [ ] Fungerar bra på mobil och i mörkt tema, och använder designsystemets tokens och klasser.
- [ ] Utfällda dagar och knappen "Fäll ihop alla/Fäll ut alla" fungerar som i dag.
- [ ] Tillgängligheten är oförändrad eller bättre (rubriknivåer, `aria-expanded`, fokus).

## Öppna frågor
- Hur ska måltiderna visas i hopfällt läge: en rad per måltid i stället för en lång
  sammanfattningsrad med "·"?
- Ska datumet visas kompaktare (t.ex. "Fre 12/12") och kanske bredvid måltiderna i stället för
  som rubrik ovanför?
- Hur visas en dag utan planerade måltider – kort text som "Inget planerat" eller ännu mer
  nedtonat?
- Ska samma grepp användas för förslagspanelen när den är hopfälld?

## Tekniska noteringar
- Berör `Features/Meals/MealList.razor` (dagrubriken `day-header` och `day-summary`, `Summarize`)
  och `MealList.razor.css`.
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
