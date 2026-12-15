# B-103: Planera matförslag på en befintlig måltid

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Önskemål:** s8VdUzWdJVQgS2anPYAF
- **Önskat av:** Siri Widstrand

## Beskrivning
Från användarfeedback: "När man planerar in en måltid från förslagen kan man inte välja att
sätta den på redan ansvariga för en måltid, utan en ny rätt skapas. Ex: Siri är enligt schema
ansvarig för lunch 1a jan. Jag tar ett matförslag och ska planera in, men måste då välja nya
ansvariga och när jag sparat så finns det två luncher den 1a jan i schemat."

Ofta är schemat med ansvariga lagt innan man vet vad som ska lagas. Då ska ett matförslag
kunna fylla en måltid som redan finns, i stället för att skapa en ny.

## User story
Som ansvarig för en måltid vill jag kunna välja ett matförslag till min planerade måltid så
att schemat inte får dubbla måltider och de ansvariga ligger kvar.

## Acceptanskriterier
- [ ] När man planerar ett förslag kan man välja mellan att skapa en ny måltid och att lägga
      det på en befintlig måltid på resan.
- [ ] Väljer man en befintlig måltid behålls dess datum, typ och ansvariga. Titel,
      receptlänk, kommentar och ingredienser från förslaget läggs på måltiden.
- [ ] Har den befintliga måltiden redan en titel eller ingredienser frågar appen om de ska
      ersättas.
- [ ] Förslaget tas bort från listan när det har planerats, som i dag.

## Öppna frågor
- Ska befintliga måltider som saknar titel föreslås först (t.ex. "Lunch 1 jan – Siri")?
- Ska man också kunna gå åt andra hållet: välja ett förslag från en befintlig måltid?

## Tekniska noteringar
- `MealSuggestionsPanel.StartConvert` skapar alltid en ny `Meal` med tomt id
  (`Date = Trip.StartDate`, `Type = Dinner`), och `MealService.SaveAsync` gör
  `AddDocumentAsync`. Ingen kontroll av befintliga måltider på samma datum och typ.
- Ansvariga ligger i `Meal.Responsibles` (`MealResponsible(Uid, Name)`) och ska inte röras när
  förslaget läggs på en befintlig måltid.
- Relaterat: [B-087](B-087-forslag-pa-mat.md), [B-088](B-088-flera-ansvariga-pa-en-maltid.md),
  [B-102](B-102-bugg-planera-matforslag-hoppar-till-toppen.md).

## Beslut
- 2026-12-11: Skapat från önskemål i appen. Önskemålets första del (hoppet och
  långsamheten) är [B-102](B-102-bugg-planera-matforslag-hoppar-till-toppen.md).
