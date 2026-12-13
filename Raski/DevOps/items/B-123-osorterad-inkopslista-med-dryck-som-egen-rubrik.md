# B-123: Osorterad inköpslista med Dryck som egen rubrik

- **Status:** Klar
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-13
- **Klar:** 2026-12-13

## Beskrivning
Inköpslistan grupperas i dag efter ingrediensernas tagg i en fast ordning (Kylvara, Grönsak,
Torrvara, Frys, Kryddor, Drycker, Bröd), så Kylvara hamnar alltid högst upp. Efter dem kommer
sektionerna Fika/snacks och Övrigt, var och en med ett eget fält för att lägga till varor.

Som standard ska listan i stället vara en lång lista utan taggrubriker. Den enda sektionen ska
vara **Dryck**, med egen rubrik. Egna varor (i dag under Fika/snacks och Övrigt) ska stå i den
långa listan, och det ska finnas ett enda fält för att lägga till varor. Den som vill kan
fortfarande gruppera efter taggar genom ett val i filtret.

## User story
Som deltagare som handlar inför resan vill jag se inköpslistan som en enda lista med drycken för
sig, så att jag inte behöver hoppa mellan många rubriker när jag handlar.

## Acceptanskriterier
- [ ] Som standard visas alla varor utom drycker i en lista utan rubriker, sorterad i
	  bokstavsordning.
- [ ] Drycker visas i en egen sektion med rubriken Dryck.
- [ ] Egna varor (i dag Fika/snacks och Övrigt) står i samma långa lista. Sektionerna
	  Fika/snacks och Övrigt försvinner.
- [ ] Det finns ett enda fält för att lägga till egna varor, under listan.
- [ ] I filtret finns ett val för att gruppera efter taggar som i dag. Osorterat är standard.
- [ ] Filtren (ansvarig, måltid, bil), avbockning och bilväljaren fungerar som förut i båda
	  vyerna.

## Öppna frågor
- Inga.

## Tekniska noteringar
- `Features/ShoppingList/ShoppingListView.razor`: i dag loopas `groups` per tagg (utom
  `IngredientTags.Uncategorized`), och därefter `ExtraCategories.Snacks` och
  `ExtraCategories.Other` med varsin `ExtraItemForm`. `Regroup()` bygger grupperna.
- `Services/ShoppingListAggregator.GroupByTag` sorterar grupper efter `TagOrder`
  (`IngredientTags.All`, där `kylvara` står först).
- Drycker känns igen på taggen `drycker`. `ShoppingListService` sätter `DrinkTag` på
  dryckesvaror från resans och måltidernas dryck som saknar tagg.
- Egna varor har `ExtraCategory` och summeras per kategori i `ShoppingListService`.
  Datamodellen i Firestore behöver troligen inte ändras.
- Relaterat: [B-089](B-089-kompaktare-inkopslista.md) (Kompaktare inköpslista).

## Beslut
- 2026-12-13: Typen Patch bekräftad.
- 2026-12-13: Fika/snacks och Övrigt slås ihop med den långa listan, med ett enda fält för egna
  varor.
- 2026-12-13: Gruppering efter taggar finns kvar som ett val i filtret. Osorterat är standard.
- 2026-12-13: Valet att gruppera sparas inte mellan besök; listan visas alltid osorterad när
  sidan öppnas.
- 2026-12-13: Nya egna varor från det gemensamma fältet får kategorin Övrigt. I den grupperade
  vyn finns Fika/snacks och Övrigt kvar med varsitt fält.
- 2026-12-13: Dryck visas efter den långa listan.
- 2026-12-13: En vara som finns både som egen vara och från en måltid är redan en rad
  (`ShoppingListService.AttachExtras`), så det behålls.
