# B-142: Läsregler för profiler och hushåll

- **Status:** Idé
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-27

## Beskrivning
Läsrätten till `users` och `households` ska följa svitens riktlinje att inloggning aldrig ensam ger läsrätt till
någon annans data (LifeHub D-011, `app-guidelines.md` punkt 9). Det finns redan som krav i LifeHub L-009, men görs
här för sig så att det inte behöver vänta på resten av L-009.

## User story
Som användare vill jag att bara de jag reser med eller delar hushåll med kan läsa mina uppgifter så att jag vågar
fylla i dem.

## Acceptanskriterier
- [ ] En profil läses i sin helhet bara av användaren själv, och av de som delar en resa eller ett hushåll med
      användaren i den mån de behöver uppgifterna.
- [ ] Ett hushåll läses bara av medlemmarna, och av deltagarna på en resa där någon i hushållet är med.
- [ ] Det går fortfarande att bjuda in en befintlig användare till en resa och att koppla en partner, utan att
      hela användarlistan hämtas till klienten.
- [ ] Deltagarlistan, måltiderna, inköpslistan, omröstningarna, "Vem tar med" och kostnaderna visar samma
      uppgifter som i dag.
- [ ] Globala admins kan fortfarande använda adminvyerna.
- [ ] Befintliga användare och resor fungerar efter ändringen, även med en äldre version av appen öppen.
- [ ] Reglerna är testade för deltagare, hushållsmedlem, admin och en inloggad användare utan koppling.
- [ ] Integritetspolicyn (LifeHub L-020, avsnittet "Vem som ser uppgifterna") är uppdaterad.

## Öppna frågor
- Hur ska läsrätten avgöras? Reglerna kan inte söka efter en gemensam resa. Alternativ: kopiera det resan behöver
  till dokument under `trips/{tripId}`, eller dela profilen i en publik och en privat del som i `lifehub` (D-017).
- Hur ska man hitta någon att bjuda in: bara med hela e-postadressen, eller bland dem man har rest med tidigare?

## Tekniska noteringar
- Hela användarlistan hämtas med `UserService.GetAllAsync` i `MembersPanel`, `HouseholdSection` och
  `HouseholdOnboarding`, och i adminvyerna. `TripService` och `HouseholdService` söker i `users` med en fråga.
- `HouseholdService.GetForMembersAsync` används av bl.a. `MembersPanel`, `MealForm`, `CarAdmin`, `BringList`,
  `PollsPanel` och `TripCostService`.
- `trips/{tripId}/members` har redan en kopia av namn, e-post, bild och alkoholval.
- Regler deployas före appen, så övergången behöver ske i steg: skriv den nya datan, byt läsningen, stäng sedan
  den gamla läsrätten.

## Beslut
- 2026-12-27: Skapad utifrån genomgången för integritetspolicyn (LifeHub L-020). Typen bekräftad som Utveckling
  av användaren.
