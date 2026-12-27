# Avböjda önskemål

Önskemål från appen (Om Raski™ → Önska en funktion) som inte blir något backlog-objekt.
Önskemål som blir eller motsvarar ett objekt länkas i stället med fältet
`- **Önskemål:** <id>` i objektfilen (även dubbletter av ett befintligt objekt).

Tabellen läses vid bygget av `tools/feature-request-status/generate.mjs` och visar status
*Avböjd* för användaren. **Motivering** visas bara när **Visa motivering** är `ja`; annars
kommer den aldrig med i appen. Repot kan vara publikt, så skriv motiveringen med det i
åtanke även när den inte visas.

Önskemålets id kopieras från admin-sidan `/admin/onskemal`.

| Önskemål | Motivering | Visa motivering |
| --- | --- | --- |
| 8NsGbXlXdIP7qlJz6J3j | Testinlägg när funktionen byggdes. | nej |
| P6Qwpq181tfPRWLRF8qp | Det är tänkt så: "Jag tar med" på en sak under Inköpslista (Övrigt) flyttar tillbaka den till Ta med hemifrån, så att någon kan ta med den i stället för att den köps. | ja |
