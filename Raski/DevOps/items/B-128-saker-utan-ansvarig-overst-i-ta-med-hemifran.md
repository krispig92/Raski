# B-128: Saker utan ansvarig överst i "Ta med hemifrån"

- **Status:** Pågår
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-15
- **Önskemål:** fXdVZ4EsWjlDOccbNQpl
- **Önskat av:** Tobias Krispinsson

## Beskrivning
Under "Ta med hemifrån" i fliken Vem tar med sorteras sakerna i varje lista i bokstavsordning.
Det som ingen har tagit på sig hamnar därför mitt bland det som redan är löst. Saker utan
ansvarig ska stå överst i varje lista, så att det syns direkt vad som återstår.

Varje rad har dessutom upp till fyra textknappar, vilket gör listan rörig, och det syns dåligt
vad man själv tar med. Raden ska bara visa saken, antalet och vem som tar med den, med en
markering på det man själv (eller ens hushåll) tar med.

## User story
Som resedeltagare vill jag se saker som ingen tar med överst i listan så att jag snabbt ser
vad jag kan ta på mig.

## Acceptanskriterier
- [ ] I varje lista under "Ta med hemifrån" (Allmänt och egna sektioner) står saker utan
  ansvarig först och saker med ansvarig efter.
- [ ] Inom varje grupp sorteras sakerna i bokstavsordning som i dag.
- [ ] Ordningen gäller både när listan laddas och direkt efter att en sak lagts till, ändrats
  eller tagits på sig med "Jag tar med".
- [ ] Inköpslistan under samma flik påverkas inte.
- [ ] Det man själv eller ens hushåll tar med har en svag färgton och texten "Du tar med"
  (eller hushållets namn); andra rader visar "<namn> tar med".
- [ ] "Jag tar med" visas bara på saker utan ansvarig. Att ta över en sak görs genom att byta
  ansvarig i redigeringsläget.
- [ ] Ett tryck på raden öppnar redigeringsläget, som även har "Lägg på inköpslistan" och
  "Ta bort" (med bekräftelsedialog). Raden har inga andra knappar.
- [ ] Hovereffekt på raden bara med mus, inte på telefonen.

## Öppna frågor
- När någon trycker "Jag tar med" flyttas saken ner i listan. Räcker det, eller behövs en
  markering så att man ser vart den tog vägen?

## Tekniska noteringar
- `Features/Trips/BringList.razor`: listan filtreras från `BringItemService.GetAsync`, som
  sorterar på namn, och sorteras om på namn i `SaveAsync`. Byt till en gemensam sortering:
  först `!item.HasResponsible`, sedan namn (`StringComparer.CurrentCultureIgnoreCase`).
- Saker utan ansvarig har redan klassen `unassigned` i listan.
- Närliggande: B-043 (markera saker som saknar ansvarig).
- Ingen ändring i datamodell, tjänster eller Firestore-regler.

## Beslut
- 2026-12-15: Typen Patch bekräftad av användaren.
- 2026-12-15: Efter test utökat med tydligare markering av egna saker och färre knappar:
  tryck på raden för att redigera (i stället för en ⋯-meny), och "Jag tar med" bara på saker
  utan ansvarig.
