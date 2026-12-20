# B-096: Flytta repot till privat GitHub-konto

- **Status:** Idé
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-02

## Beskrivning
Repot ligger i dag på jobbkontot (`tobiasexsitec/Raski`) men är ett privat projekt. Det ska
flyttas till det privata GitHub-kontot så att kod, historik, workflows och deploy till test
och produktion ägs av det privata kontot och inte är beroende av jobbkontot.

## User story
Som utvecklare av Raski vill jag ha repot på mitt privata GitHub-konto så att projektet är
fristående från mitt jobbkonto och finns kvar oavsett anställning.

## Acceptanskriterier
- [ ] Repot finns på det privata kontot med all historik, alla brancher (`main`, `develop`
  m.fl.) och alla taggar (`vX.Y.Z`).
- [ ] Issues, PR:er och releaser följer med (eller har medvetet valts bort).
- [ ] GitHub Actions-secrets (`FIREBASE_SERVICE_ACCOUNT_RASKI`,
  `FIREBASE_SERVICE_ACCOUNT_RASKI_TEST`) och environments (t.ex. `production`) finns i det nya
  repot.
- [ ] Push till `develop` publicerar testmiljön och push till `main` publicerar produktion från
  det nya repot.
- [ ] Branch-skydd och merge-inställningar (rebase för feature-PR:er, merge commit för
  release/hotfix) är uppsatta som tidigare.
- [ ] Lokala klonen pekar på det nya repot (`git remote set-url origin ...`) och SSH-nyckel/
  host-alias för det privata kontot fungerar.
- [ ] Jobbkontot har inte längre åtkomst, eller har bara den åtkomst som medvetet valts.
- [ ] Referenser till det gamla repot/kontot i dokumentation är uppdaterade där de är relevanta.

## Öppna frågor
- Använda GitHubs inbyggda *Transfer ownership* (behåller issues, PR:er, stjärnor och ger
  automatisk omdirigering från den gamla adressen) eller skapa ett nytt repo och pusha med
  `git push --mirror`? Transfer kräver att jobbkontot får överföra repot – är det ett personligt
  konto eller ägs det av en organisation med begränsningar?
- Ska repot vara privat eller publikt på det nya kontot?
- Ska GitHub Pages-arvet (`deploy-github-pages.yml`, `github.io`-omdirigeringen i `index.html`)
  städas bort i samband med flytten, eller hanteras separat?
- Finns det andra tjänster kopplade till repot (Firebase GitHub-integration, Dependabot,
  Copilot, Claude GitHub App) som måste kopplas om?

## Tekniska noteringar
- Nuvarande remote: `git@github.com-exsitec:tobiasexsitec/Raski.git`, dvs. ett SSH-host-alias
  i `~/.ssh/config` för jobbkontot. Det privata kontot behöver ett eget alias/nyckel.
- Workflows: `.github/workflows/deploy-test.yml` och `deploy-github-pages.yml`. De använder
  secrets `FIREBASE_SERVICE_ACCOUNT_RASKI` och `FIREBASE_SERVICE_ACCOUNT_RASKI_TEST`. Secrets
  följer **inte** med vid transfer eller mirror och måste läggas in på nytt (nya nycklar kan
  hämtas från Firebase/Google Cloud-konsolen). Se `deploy/test/README.md` och `deploy/prod/`.
- `deploy-test.yml` räknar commits sedan senaste release-tagg för `-rc.N` – taggarna måste
  följa med.
- Produktion och test ligger på Firebase Hosting med egen domän (B-051), så själva
  app-adresserna påverkas inte av flytten.
- Commitlint-hooken (`.githooks/commit-msg`) är lokal och påverkas inte, men `core.hooksPath`
  behöver sättas om repot klonas på nytt.
- Git-identitet: överväg att sätta `user.email` lokalt i repot till den privata adressen så
  att nya commits inte görs med jobbadressen.
- CostSplits gruppbibliotek publiceras på GitHub Packages på det privata kontot (CostSplit CS-021).
  GitHub Packages kräver inloggning även för läsning. Med Raski på samma konto kan Raskis workflows
  återställa paketet med sin vanliga `GITHUB_TOKEN`, utan en token från det privata kontot som secret.
  Flytten bör därför göras före CS-021 och B-057 (LifeHub D-014).
- Relaterat: B-051 (flytt till domänen krispinsson.se), B-058 (testmiljö), B-062
  (produktionspipelinen deployar Firestore-regler), B-094 (Claude Code).

## Beslut
- 2026-12-02: Typen bekräftad som Utveckling – ingen versionshöjning och ingen release
  notes-post.
