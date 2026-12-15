# B-130: Märk startfel från nätverket som nätverksfel

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-15
- **Klar:** 2026-12-15

## Beskrivning
När appen inte kan hämta sina startfiler, till exempel för att wifi eller VPN kopplar om eller
datorn just har vaknat, misslyckas Blazors start med `Failed to fetch`. Felen sparas av
`error-capture.js` och skickas vid nästa start. På `/admin/fel` ser de ut som buggar i appen,
fast de beror på användarens anslutning.

Det hände i testmiljön 2026-12-15 kl. 10:08. Tre rapporter kom från samma start, med
fingeravtrycken `011ca0b32a080768`, `580b5809c8c07481` och `135c30bfaefdee90`:
`Failed to fetch`, `download '…/Raski.<hash>.wasm' … failed 0 TypeError: Failed to fetch` och
`Failed to start platform. Reason: TypeError: Failed to fetch dynamically imported module:
…/dotnet.<hash>.js`. Ingen deploy pågick. Grupperna markerades som åtgärdade i 1.2.3-rc.26.

## User story
Som admin vill jag se vilka fel som beror på nätverket så att jag kan lägga tiden på fel som
beror på appen.

## Acceptanskriterier
- [x] Fel där en hämtning misslyckas på nätverksnivå (`Failed to fetch`, `download … failed 0`,
      `Failed to fetch dynamically imported module`, `NetworkError` i Firefox och
      `Load failed` i Safari) märks som nätverksfel när de sparas.
- [x] `/admin/fel` visar nätverksfel med en egen tagg och tar inte med dem i antalet öppna fel.
      De går fortfarande att se.
- [x] Ett och samma avbrott vid starten ger en grupp och inte tre, så att olika filnamn med hash
      inte ger nya fingeravtryck.
- [x] Andra fel påverkas inte.

## Öppna frågor
- Ska nätverksfel sparas alls, eller räcker en räknare per dag? De säger något om hur ofta
  användarna har problem att starta appen. Tills vidare sparas de som vanliga rapporter, högst
  en per session, eftersom acceptanskriterierna förutsätter att de går att se.

## Tekniska noteringar
- `wwwroot/js/error-capture.js` fångar felen före start och skickar dem till
  `ErrorReportingService.OnJsError`. Klassningen kan göras där eller i tjänsten.
- `Models/ErrorReport.cs` (`ErrorSource`, `ErrorGroup`) och `Features/Admin/ErrorAdmin.razor`
  visar grupperna. Ett nytt fält (t.ex. `category`) på `errorReports` behöver finnas i
  `ErrorReportDocument` i `Services/Firebase/FirestoreDocuments.cs`.
- Fingeravtrycket räknas fram i `ErrorReportingService`. Hasharna i filnamnen under
  `_framework/` bör tas bort innan det räknas fram.
- `firestore.rules` för `errorReports` kan behöva tillåta det nya fältet.
- Relaterat: B-124 (felinsamling), B-131 (meddelande när appen inte kan starta).
- Genomfört: `ErrorFingerprint.IsNetworkFailure` klassar på meddelandet (även Safaris
  `Importing a module script failed`, Firefox `error loading dynamically imported module` och
  Firebase `auth/network-request-failed`; `download … failed 404` räknas inte). Nätverksfel får
  `category: "network"` och ett eget fingeravtryck (`ComputeNetwork`): för JavaScript-fel bara
  källan, för .NET-fel källan och platsen. Hela starten blir då en grupp, och eftersom samma
  fingeravtryck bara rapporteras en gång per session blir det en rapport. Vanliga fel skrivs
  utan `category`, precis som förut. Regeln tillåter bara `category == 'network'`.
- `/admin/fel`: taggen Nätverksfel, valet Visa: Nätverksfel, och Ej åtgärdade visar inte
  nätverksfel men räknar dem i en rad ("N nätverksfel visas inte"). Gamla rapporter utan
  `category` klassas inte om.

## Beslut
- 2026-12-15: Typ Utveckling, bekräftad av användaren.
