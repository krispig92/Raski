# B-096: Flytta repot till privat GitHub-konto

- **Status:** Klar
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-02
- **Klar:** 2026-12-20

## Beskrivning
Repot låg på jobbkontot (`tobiasexsitec/Raski`) men är ett privat projekt. Det flyttas till det
privata GitHub-kontot (`krispig92/Raski`) så att kod, historik, workflows och deploy till test
och produktion ägs av det privata kontot och inte är beroende av jobbkontot.

## User story
Som utvecklare av Raski vill jag ha repot på mitt privata GitHub-konto så att projektet är
fristående från mitt jobbkonto och finns kvar oavsett anställning.

## Acceptanskriterier
- [x] Repot finns på det privata kontot med all historik, alla brancher (`main`, `develop`
  m.fl.) och alla taggar (`vX.Y.Z`).
- [x] Issues, PR:er och releaser följer med (eller har medvetet valts bort).
- [x] GitHub Actions-secrets (`FIREBASE_SERVICE_ACCOUNT_RASKI`,
  `FIREBASE_SERVICE_ACCOUNT_RASKI_TEST`) och environments (`production`, `test`) finns i det nya
  repot.
- [ ] Push till `develop` publicerar testmiljön och push till `main` publicerar produktion från
  det nya repot.
  Test är provat med en deploy av feature-branchen; prod provas vid nästa release.
- [x] Merge-inställningar (rebase för feature-PR:er, merge commit för release/hotfix) är kvar.
- [x] Lokala klonen pekar på det nya repot (`git remote set-url origin ...`) och SSH-nyckel/
  host-alias för det privata kontot fungerar.
- [x] Jobbkontot har inte längre åtkomst, eller har bara den åtkomst som medvetet valts.
- [x] Referenser till det gamla repot/kontot i dokumentation är uppdaterade där de är relevanta.
- [x] GitHub Pages är borttaget: Pages-jobben i prod-workflowet, `github.io`-hanteringen i
  `index.html`, Pages på repot och environmentet `github-pages`.

## Öppna frågor
- ~~Transfer ownership eller nytt repo med `git push --mirror`?~~ Transfer. `tobiasexsitec` är
  ett personligt konto och inte en organisation, så inget hindrar det.
- ~~Ska repot vara privat eller publikt på det nya kontot?~~ Publikt som tidigare.
- ~~Ska GitHub Pages-arvet städas bort i samband med flytten?~~ Ja, nu.
- ~~Finns det andra tjänster kopplade till repot?~~ Firebase-deployen använder bara
  tjänstekontonycklar som secrets, ingen GitHub-integration. Dependabot styrs av
  `.github/dependabot.yml` och följer med.

## Tekniska noteringar
- Gammal remote: `git@github.com-exsitec:tobiasexsitec/Raski.git`. Ny remote:
  `git@github.com-privat:krispig92/Raski.git` (SSH-host-alias `github.com-privat` i
  `~/.ssh/config`).
- Vid transfer följer issues, PR:er, taggar, secrets, environments och inställningar med, och
  den gamla adressen skickas vidare till den nya. GitHub Pages-adresser skickas däremot **inte**
  vidare, så `tobiasexsitec.github.io/Raski` slutar fungera vid flytten.
- Den parallella GitHub Pages-versionen från B-051 fick aldrig någon flyttbanner. Användare som
  fortfarande använder `github.io`-adressen informeras direkt om `raski.krispinsson.se`.
- Prod-workflowet heter nu `deploy-prod.yml` och deployar bara till Firebase Hosting.
- `deploy-test.yml` räknar commits sedan senaste release-tagg för `-rc.N` – taggarna måste
  följa med.
- Produktion och test ligger på Firebase Hosting med egen domän (B-051), så själva
  app-adresserna påverkas inte av flytten.
- Commitlint-hooken (`.githooks/commit-msg`) är lokal och påverkas inte, men `core.hooksPath`
  behöver sättas om repot klonas på nytt.
- Git-identitet: `user.email` är satt lokalt i repot till `krispig92`:s noreply-adress
  (`4319075+krispig92@users.noreply.github.com`), så att nya commits inte görs med jobbadressen.
- CostSplits gruppbibliotek publiceras på GitHub Packages på det privata kontot (CostSplit CS-021).
  GitHub Packages kräver inloggning även för läsning. Med Raski på samma konto kan Raskis workflows
  återställa paketet med sin vanliga `GITHUB_TOKEN`, utan en token från det privata kontot som secret.
  Flytten bör därför göras före CS-021 och B-057 (LifeHub D-014).
- `tobiasexsitec.github.io` kan tas bort från *Authorized domains* i Firebase Authentication
  (prod) när det passar.
- Relaterat: B-051 (flytt till domänen krispinsson.se), B-058 (testmiljö), B-062
  (produktionspipelinen deployar Firestore-regler), B-094 (Claude Code).

## Beslut
- 2026-12-02: Typen bekräftad som Utveckling – ingen versionshöjning och ingen release
  notes-post.
- 2026-12-20: Flytt med *Transfer ownership* till `krispig92`, repot förblir publikt. GitHub
  Pages städas bort i samma objekt. Den gamla `github.io`-adressen får sluta fungera utan
  flyttbanner; användarna informeras direkt.
- 2026-12-20: Commits i repot görs med `krispig92`:s noreply-adress.
- 2026-12-20: Jobbkontot `tobiasexsitec` togs bort som collaborator och har ingen åtkomst till repot.
