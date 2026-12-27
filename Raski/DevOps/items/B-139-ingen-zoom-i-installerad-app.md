# B-139: Ingen zoom i installerad app

- **Status:** Pågår
- **Typ:** Patch
- **Prioritet:** –
- **Skapad:** 2026-12-27

## Beskrivning
I den installerade appen går det att zooma in sidan. Då blir innehållet bredare än skärmen och
sidan kan dras i sidled, vilket är lätt att göra av misstag och inte känns som en app. Zoom ska
därför inte vara möjlig när Raski körs från hemskärmen. I webbläsaren går det att zooma som i dag.

## User story
Som användare som installerat Raski vill jag att sidan alltid ligger still i sidled och inte går
att zooma, så att jag inte råkar hamna snett när jag använder appen.

## Acceptanskriterier
- [ ] I installerat läge går det inte att zooma med nyp eller dubbeltryck, på iPhone och Android.
- [ ] I installerat läge zoomar sidan inte in när ett textfält får fokus.
- [ ] Ingen sida går att dra i sidled i installerat läge.
- [ ] I webbläsaren fungerar zoom som i dag.
- [ ] Vertikal scroll, dra för att uppdatera och dra för att ändra ordning fungerar som tidigare.

## Öppna frågor
- Uppstår sidoscrollen bara efter zoom, eller finns det sidor med innehåll som är bredare än
  skärmen även utan zoom? I så fall ska de sidorna rättas var för sig.

## Tekniska noteringar
- `wwwroot/css/theme.css` har `touch-action: manipulation` på alla element inom
  `@media (display-mode: standalone)` (B-064). Det spärrar dubbeltryck men tillåter nyp-zoom.
  `touch-action: pan-x pan-y` spärrar båda. `[data-reorder-handle]` har `touch-action: none`
  och ska behålla det.
- Viewport-taggen i `wwwroot/index.html` gäller även i webbläsaren. Behövs `maximum-scale=1` eller
  `user-scalable=no` får det bara sättas i installerat läge, t.ex. i förladdningsskriptet.
- iOS zoomar in när ett fält med mindre text än 16 px får fokus. Fälten ärver 1rem från
  `theme.css`; kontrollera att ingen scoped CSS sätter mindre text på ett fält.
- Dölj inte sidoscroll med `overflow-x: hidden` utan att först ha letat efter för brett innehåll.
- Behöver provas på riktiga telefoner i installerat läge.
- Inga ändringar i datamodell eller Firestore-regler.
- Relaterat: B-064 (dubbeltrycks-zoom), B-060 (installerbar app), B-065 (dra för att uppdatera).

## Beslut
- 2026-12-27: Typ bekräftad som Patch.
- 2026-12-27: All zoom spärras i installerat läge, även nyp-zoom. Det ersätter beslutet i B-060 och
  B-064 att alltid tillåta nyp-zoom. I webbläsaren går det fortfarande att zooma, av
  tillgänglighetsskäl.
- 2026-12-27: Zoom spärras med `touch-action`, låst viewport och `gesturestart` (iOS). Långa ord och
  länkar bryts så att de inte gör sidan bredare än skärmen.
