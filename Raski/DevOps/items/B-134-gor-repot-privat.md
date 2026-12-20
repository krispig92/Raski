# B-134: Gör repot privat

- **Status:** Idé
- **Typ:** Utveckling
- **Prioritet:** –
- **Skapad:** 2026-12-20

## Beskrivning
Repot `krispig92/Raski` är publikt sedan tiden på jobbkontot (B-096). Det ska bli privat så att
koden, backloggen, besluten och önskemålen från användarna inte är synliga för alla.

## User story
Som utvecklare av Raski vill jag att repot är privat så att kod, backlog och användarnas
önskemål bara syns för mig.

## Acceptanskriterier
- [ ] Repot `krispig92/Raski` är privat.
- [ ] Push till `develop` publicerar fortfarande testmiljön och push till `main` produktion.
- [ ] Firebase-nycklarna (`FIREBASE_SERVICE_ACCOUNT_RASKI`, `FIREBASE_SERVICE_ACCOUNT_RASKI_TEST`)
  är åtkomliga för workflowen även när repot är privat.
- [ ] Övriga workflows (`backlog-check.yml`, `package-check.yml`) och Dependabot fungerar.
- [ ] Texter som motiverar regler med att repot är publikt är uppdaterade där det är relevant.

## Öppna frågor
- GitHub Free eller GitHub Pro? På gratisplanen finns inte environments, environment secrets
  och deployment branches för privata repon. Med Free måste nycklarna flyttas till secrets på
  repo-nivå och `environment:` tas bort ur workflowen. Pro behåller dagens upplägg.
- Med nycklarna på repo-nivå kan alla workflows på alla brancher läsa prodnyckeln. Godtagbart när
  bara ägaren har skrivrätt?
- Räcker 2000 Actions-minuter per månad (gratisplanen för privata repon)? Deploy, backlog- och
  paketkontroll körs vid varje push, och testdeploy körs även manuellt per feature-branch.
- Ska regeln "bara namn, aldrig e-post" för önskemål ligga kvar när repot är privat?

## Tekniska noteringar
- `.github/workflows/deploy-prod.yml` (environment `production`) och `deploy-test.yml`
  (environment `test`) läser nycklarna som environment secrets.
- `deploy-test.yml` räknar commits sedan senaste release-tagg för `-rc.N`. Det påverkas inte.
- Regeln om bara namn för önskemål motiveras med att repot är publikt i
  `Raski/DevOps/mall.md`, `Raski/DevOps/onskemal-avbojda.md`,
  `.claude/skills/add-backlog-item/SKILL.md` och en kommentar i
  `Features/Admin/FeatureRequestAdmin.razor`.
- Om repot är privat kan workflows återställa CostSplits paket från GitHub Packages med
  `GITHUB_TOKEN` (B-096), så länge paketet ger Raski-repot åtkomst.
- GitHub Pages är redan borttaget (B-096), så det hinder som Pages på privata repon innebär
  finns inte.
- Relaterat: B-096 (flytt till privat konto), B-058 (testmiljö), B-062 (prod-pipelinen).

## Beslut
- 2026-12-20: Typen bekräftad som Utveckling – ingen versionshöjning och ingen release
  notes-post.
