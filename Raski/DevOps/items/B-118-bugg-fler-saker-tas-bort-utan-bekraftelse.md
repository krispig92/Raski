# B-118: Bugg: Fler saker tas bort utan bekräftelse

- **Status:** Klar
- **Typ:** Bugg
- **Prioritet:** –
- **Skapad:** 2026-12-11
- **Klar:** 2026-12-11

## Beskrivning
En genomgång efter B-117 visade tre ställen där något tas bort utan en bekräftelse i en
modaldialog:

1. **Ta med-listan:** knappen "Ta bort" på en sak raderar den direkt, utan någon bekräftelse.
2. **Onboarding, hushållssteget:** att ta bort kopplingen till en partner och att ta bort ett
   barn bekräftas i en ruta på sidan i stället för i en modaldialog. Barnet tas bort för alla i
   hushållet, så det ska vara svårt att göra av misstag. Samma åtgärder i profilen har redan en
   modal.
3. **Redigera omröstning:** tar man bort ett alternativ som har röster och sparar, försvinner
   rösterna utan varning.

## User story
Som deltagare på en resa vill jag få bekräfta innan något tas bort så att jag inte råkar
radera saker eller andras röster av misstag.

## Acceptanskriterier
- [x] "Ta bort" på en sak i ta med-listan visar en modaldialog ("Ta bort <namn>?") med Ta bort
      och Avbryt. Saken tas bort först när man bekräftar.
- [x] Att ta bort kopplingen till en partner i onboardingens hushållssteg bekräftas i en
      modaldialog med bakgrund, med samma text som i dag.
- [x] Att ta bort ett barn i onboardingens hushållssteg bekräftas i en modaldialog med
      bakgrund, med samma text som i dag.
- [x] När man sparar en omröstning där ett eller flera borttagna alternativ har röster visas
      först en modaldialog som säger hur många röster som försvinner. Avbryt återgår till
      redigeringen utan att något sparas.
- [x] Tar man bara bort alternativ utan röster sparas omröstningen direkt, som i dag.
- [x] Dialogerna följer appens mönster: `role="dialog"`/`alertdialog`, `aria-modal="true"`,
      `aria-labelledby`, Escape och klick på bakgrunden stänger, fokus på Avbryt.
- [x] Bekräftelserna för att ta bort en omröstning och en policy visas som modaler med bakgrund
      (de saknade stilar och hamnade mitt på sidan).

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/Trips/BringList.razor`: knappen anropar `DeleteAsync(item)` direkt. Lägg till ett
  `deleting`-fält och en modal som i `BringSections.razor` eller `MealList.razor` (B-117).
- `Features/Onboarding/HouseholdOnboarding.razor`: `confirmUnlink` och `childToRemove` visas i
  `<div class="confirm" role="alert">`. Byt till modal enligt
  `Features/Profile/HouseholdSection.razor`.
- `Features/Trips/PollCard.razor`: när ändringen sparas tas borttagna alternativ bort med
  `DeleteOptionAsync`, och röster som inte har något alternativ kvar tas bort med
  `DeleteVoteAsync`. Räkna berörda röster innan sparningen och visa en modal om antalet är
  större än noll.
- `PollCard.razor` och `TripPolicies.razor` hade redan en bekräftelse, men ingen scoped CSS för
  `.backdrop`/`.dialog`, så dialogen visades utan bakgrund mitt i sidan. Stilarna läggs till.
- Onboardingen har `perspective` på `.onboarding`, vilket gör den till containing block för
  `position: fixed`. Dialogen täcker därför sidan bara när den inte är scrollad; fokus på Avbryt
  scrollar dialogen till synlig yta. Dialogen sätter `color: var(--text)` eftersom onboardingen
  har vit text.
- Allergier i profilen och ansvarig på en måltid tas bort direkt, men ingår inte: de är små
  ändringar och lätta att göra om.
- Inga ändringar i datamodell eller Firestore-regler.
- Relaterat: B-117 (måltid tas bort utan bekräftelse).

## Beslut
- 2026-12-11: Typ Bugg bekräftad av användaren. Allergier i profilen ingår inte;
  omröstningens alternativ med röster ingår.
- 2026-12-11: Röstvarningen räknar röster. Med en röst per hushåll är en röst ett hushålls röst,
  så antalet blir rätt i båda lägena. En röst med flera val försvinner inte helt, bara valet av
  det borttagna alternativet; den räknas ändå, eftersom den ändras.
