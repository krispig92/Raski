# B-128: Saker utan ansvarig överst i "Ta med hemifrån"

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-15
- **Klar:** 2026-12-15
- **Önskemål:** fXdVZ4EsWjlDOccbNQpl
- **Önskat av:** Tobias Krispinsson

## Beskrivning
Under "Ta med hemifrån" i fliken Vem tar med sorteras sakerna i varje lista i bokstavsordning.
Det som ingen har tagit på sig hamnar därför mitt bland det som redan är löst. Saker utan
ansvarig ska stå överst i varje lista, så att det syns direkt vad som återstår.

Varje rad har dessutom upp till fyra textknappar, vilket gör listan rörig, och det syns dåligt
vad man själv tar med. Listan ska använda samma designmönster som måltiderna så att man känner
igen sig: rader i kortet, ✎/✕-ikonknappar, "Ansvarig: …" och samma markering av det man själv
(eller ens hushåll) ansvarar för.

## User story
Som resedeltagare vill jag se saker som ingen tar med överst i listan så att jag snabbt ser
vad jag kan ta på mig.

## Acceptanskriterier
- [x] I varje lista under "Ta med hemifrån" (Allmänt och egna sektioner) står saker utan
  ansvarig först och saker med ansvarig efter.
- [x] Inom varje grupp sorteras sakerna i bokstavsordning som i dag.
- [x] Ordningen gäller både när listan laddas och direkt efter att en sak lagts till, ändrats
  eller tagits på sig med "Jag tar med".
- [x] Inköpslistan under samma flik påverkas inte.
- [x] Sakerna visas som rader i kortet med en linje emellan, som måltiderna på en dag, med
  namn och antal, "Ansvarig: <namn>" och ikonknapparna ✎ (redigera) och ✕ (ta bort, med
  bekräftelsedialog).
- [x] Det man själv eller ens hushåll ansvarar för markeras som egna måltider (svag färgton och
  tunn linje till vänster), och kortets rubrik får taggen "Du tar med" som dagens "Du lagar".
- [x] Saker utan ansvarig visar taggen "Ingen ansvarig" och knappen "Jag tar med". Att ta över
  en sak från någon annan görs genom att byta ansvarig i redigeringsläget.
- [x] Ett tryck på raden öppnar redigeringsläget, som även har "Lägg på inköpslistan".
- [x] Sektionernas rubrikknappar är ikonknappar (↑ ↓ ✎ ✕) i stället för text.
- [x] Hovereffekt på raden bara med mus, inte på telefonen.
- [x] Rutan "Vem tar med" överst på fliken visar under texten en kort lista "Du tar med" med
  allt man själv eller ens hushåll ansvarar för i "Ta med hemifrån": namn, antal och sektionens
  namn för egna sektioner. Listan uppdateras direkt när man tar på sig, ändrar eller tar bort
  en sak. Har man inget visas "Du har inte tagit på dig något att ta med än."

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
- 2026-12-15: Användaren gillade inte den första designen. Listan följer i stället måltidernas
  designmönster. Den orange vänsterkanten på saker utan ansvarig tas bort så att den
  inte förväxlas med markeringen av egna saker; taggen "Ingen ansvarig" finns kvar.
  `btn-delete` flyttas till `theme.css` som global klass.
- 2026-12-15: Utökat med en sammanfattning av det man själv tar med i rutan "Vem tar med", så
  att man lätt ser sitt ansvar. Listorna rapporterar sina egna saker till rutan, så ingen extra
  läsning mot Firestore behövs. Görs inom B-128 eftersom objektet inte är släppt.
