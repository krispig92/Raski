# B-098: Aktivitetslogg på resan

- **Status:** Klar
- **Typ:** Funktion
- **Prioritet:** –
- **Skapad:** 2026-12-06
- **Klar:** 2026-12-17

## Beskrivning
En händelselogg per resa som i en lista visar vad deltagarna har gjort, så att man snabbt ser
vad som hänt sedan man senast var inne. Exempel:

- "Emil la till köttbullar och makaroner på tisdag 24/12"
- "Hanna röstade i omröstningen Vilken dag ska vi åka skidor?"
- "Tobias la till Makaroner på inköpslistan"
- "Hanna röstade Ja på omröstningen Ska vi hyra skidor?"

Loggen är tillgänglig för alla deltagare på resan.

Arbetet görs i två steg:

1. **Adminvy först:** loggen skrivs för alla resor men visas bara på adminsidan (`/admin`),
   så att det går att testa hur händelserna och texterna fungerar i verklig användning.
2. **Alla deltagare:** när formatet sitter visas loggen för deltagarna på respektive resa
   (eget objekt eller fortsättning här, beslutas efter steg 1).

## User story
Som deltagare på en resa vill jag se en lista över vad de andra har gjort sedan jag senast var
inne så att jag hänger med i planeringen utan att behöva leta igenom alla flikar.

## Acceptanskriterier

### Steg 1: adminvy
- [ ] Händelser loggas när deltagare ändrar något på en resa (se omfattningen nedan).
- [ ] Adminsidan har en vy, t.ex. `/admin/aktivitet`, med händelser i omvänd tidsordning för
      alla resor, med resans namn, vem, vad och när, och med filtrering per resa.
- [ ] Bara globala admins kan läsa loggen i steg 1 (Firestore-regler).
- [ ] Ingen förändring syns för vanliga användare utöver att händelserna skrivs.
- [ ] Avbockningar på inköpslistan loggas.
- [ ] Täta ändringar av samma slag av samma person slås ihop till en rad, men alla ändringar
      syns i raden (t.ex. "Tobias la till Makaroner, Ost och Mjölk på inköpslistan").
- [ ] Händelser tas bort en månad efter resans slutdatum (av adminvyn, se tekniska noteringar).

### Steg 2: alla deltagare
- [ ] Varje resa har en aktivitetslogg som alla deltagare på resan kan se.
- [ ] Loggen visar händelser i omvänd tidsordning med vem, vad och när (t.ex. "för 2 timmar sedan").
- [ ] Händelser som tillkommit sedan användarens förra besök markeras som nya, och det syns
      (t.ex. med en räknare) att det finns nya händelser.
- [ ] Loggen omfattar minst: måltider (skapad, ändrad, borttagen, ansvarig), omröstningar (skapad,
      röst med valt svar), "Vem tar med", inköpslistan (egna rader tillagda, ändrade och
      borttagna, avbockat) och deltagare (tillagd, borttagen).
- [ ] Texterna är på svenska och läsbara, med användarens visningsnamn och t.ex. måltidens dag och
      datum.
- [ ] Egna händelser visas också, men räknas inte som nya.
- [ ] Bara deltagare på resan kan läsa och skriva loggen (Firestore-regler).
- [ ] Loggen fungerar på mobil och uppfyller tillgänglighetskraven.

## Öppna frågor
- Var ska loggen visas för deltagarna i steg 2: egen flik på resan, ett kort på översikten
  ("Senaste händelser") eller båda? Avgörs efter att adminvyn har prövats.
- Vad betyder "sedan jag loggade in senast"? `lastLoginAt` uppdateras bara vid inloggning, och i en
  installerad PWA är man inloggad i veckor. Förslaget är i stället "sedan jag senast tittade på
  loggen" per resa.
- Ska man kunna klicka på en händelse för att komma till måltiden eller omröstningen?

## Tekniska noteringar
- Ny subcollection `trips/{tripId}/activity/{activityId}`, med `tripId` även som fält så att
  adminvyn kan läsa alla resor med en `collectionGroup('activity')`-query sorterad på
  `createdAt` (kräver ett collection group-index i `firestore.indexes.json` och en regel
  `match /{path=**}/activity/{id}` för `isGlobalAdmin()`). Händelsen har t.ex. `type`, `actorUid`,
  `actorName`, `createdAt`, `targetId` och några färdiga visningsfält (måltidsnamn, datum,
  omröstningens fråga), så att loggen kan visas utan att slå upp borttagna objekt.
- Utan egen backend skriver klienten händelsen själv i samma tjänstanrop som ändringen, helst i en
  `writeBatch` i `firebase-interop.js` så att ändring och logg skrivs atomärt. Berörda tjänster:
  `MealService`, `PollService`, `BringItemService`, `ShoppingListService`, `TripService`,
  `BreakfastService`, `TripDrinkService` m.fl. Ett alternativ är Cloud Functions med
  Firestore-triggers (kräver Blaze-planen, se [B-090](B-090-push-notiser.md)), som ger en
  manipuleringssäker logg utan att varje tjänst behöver ändras.
- Ny modell `ActivityEntry`, ny tjänst `IActivityService`/`ActivityService` (singleton i
  `Program.cs`), med DTO i `FirestoreDocuments.cs` och publik payload för realtidslyssnaren.
  Lyssnaren följer mönstret i `MealService.ObserveMeals` och ska begränsas med `orderBy` +
  `limit`, och troligen behövs ett index i `firestore.indexes.json`.
- "Senast sett" sparas per användare och resa, t.ex. som `activitySeenAt` på
  `trips/{tripId}/members/{uid}`, så att räknaren fungerar oberoende av inloggning
  (jämför `UserProfile.LastLoginAt`).
- Inköpslistans egna rader hanteras av `ShoppingListService.AddExtraAsync`,
  `UpdateExtraAsync` och `DeleteExtraAsync`; avbockning av `SetCheckedAsync`.
- `firestore.rules`: i steg 1 får deltagare bara skapa (inte läsa) och bara globala admins
  läsa. I steg 2 får deltagare läsa och skapa med `actorUid == request.auth.uid` och ska inte
  kunna ändra eller ta bort händelser. Kontrollera även vilka fält en deltagare får skriva på sitt
  eget member-dokument.
- Gallring en månad efter resans slut: varje händelse får fältet `expireAt` (resans slutdatum
  + 1 månad, ISO-datum). TTL-policyer i Firestore kräver Blaze-planen, som projektet inte har,
  så adminvyn tar bort utgångna händelser (`collectionGroup('activity')` med
  `expireAt < idag`) när den öppnas. Ändras resans datum efteråt räknas `expireAt` inte om för
  händelser som redan skrivits.
- Implementation i steg 1: `ActivityService` skriver händelserna i bakgrunden efter ändringen
  (inte i samma batch), så att loggen aldrig gör en ändring långsammare eller får den att
  misslyckas. Läget före ändringen läses från Firestores lokala cache
  (`FirebaseInterop.TryGetDocumentPreferCacheAsync`) för att räkna fram vad som ändrats och
  visa borttagna sakers namn. Texter och ihopslagning finns i `Models/Activity.cs`
  (`ActivityText`, `ActivityGroup`), diffen för måltider, frukost och dryck i
  `Services/ActivityDiff.cs` och adminvyn i `Features/Admin/ActivityAdmin.razor`.
- Loggas inte i steg 1: bil för en rad på inköpslistan, barn som följer med eller inte,
  personliga dryckesval och behörighet att hantera policyer.
- Händelsetexterna byggs i klienten utifrån `type` och fälten, inte som färdig text i Firestore,
  så att formuleringar kan ändras i efterhand.
- Relaterat: [B-090](B-090-push-notiser.md) (samma händelser kan trigga notiser),
  [B-044](B-044-dashboard-med-nedrakning-till-resan.md) (översikten/dashboarden),
  [B-024](B-024-omrostningar-pa-en-resa.md) (omröstningar).

## Beslut
- 2026-12-06: Typ bekräftad som Funktion.
- 2026-12-17: Loggen byggs först som en adminvy på `/admin` för att testa hur den fungerar,
  och lyfts sedan till alla deltagare. Röster visar vad man röstade på ("Hanna röstade Ja på
  …"), och tillagda rader på inköpslistan loggas.
- 2026-12-17: Avbockningar på inköpslistan loggas. Täta ändringar slås ihop till en rad, men
  alla ändringar ska synas. Händelser sparas till en månad efter resans slut. Var loggen ska
  visas för deltagarna avgörs efter att adminvyn har prövats.
- 2026-12-17: Ändringar slås ihop om det går högst 3 minuter mellan dem, vid visning (varje
  ändring sparas som en egen händelse). Borttagna saker visas med sitt gamla namn.
- 2026-12-17: Gallringen görs av adminvyn i stället för med TTL, eftersom TTL kräver
  Blaze-planen.
