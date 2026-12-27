# B-141: Länk till integritetspolicyn

- **Status:** Idé
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-27

## Beskrivning
Svitens integritetspolicy ligger på `https://krispinsson.se/integritet/` (LifeHub L-020) och gäller alla appar.
Raski ska länka till den, så att man kan läsa vad som sparas både innan man loggar in och efteråt.

## User story
Som användare vill jag kunna öppna integritetspolicyn från Raski så att jag vet vad som sparas om mig och hur
jag får det raderat.

## Acceptanskriterier
- [ ] Länk på inloggningssidan (`Features/Account/Login.razor`), synlig utan att man är inloggad.
- [ ] Länk på profilsidan (`/profil`).
- [ ] Länktexten är "Integritetspolicy" och länken går till `https://krispinsson.se/integritet/`.
- [ ] Länken går att nå med tangentbord och har synligt fokus.
- [ ] Släpps till produktion först när policyn är publicerad på `krispinsson.se` (LifeHub L-018, L-019).

## Öppna frågor
- Inga.

## Tekniska noteringar
- Ingen ny data och inga ändrade regler.
- Policyn beskriver vad Raski sparar. Ändras det ska policyn i LifeHub-repot (`site/integritet/`) uppdateras.

## Beslut
- 2026-12-27: Skapad utifrån LifeHub L-020. Typen bekräftad som Patch av användaren.
