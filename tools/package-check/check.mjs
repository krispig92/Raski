// Fails when a NuGet package, direct or transitive, has a known vulnerability (B-126).
// `dotnet list package --vulnerable` exits with 0 even when it finds something, so the JSON
// output is read here instead. The project must be restored first.
//
// Usage: node tools/package-check/check.mjs [path/to/project.csproj]
import { execFileSync } from 'node:child_process';

const project = process.argv[2] ?? 'Raski/Raski/Raski.csproj';
const inGitHubActions = process.env.GITHUB_ACTIONS === 'true';

let output;
try {
  output = execFileSync(
    'dotnet',
    ['list', project, 'package', '--vulnerable', '--include-transitive', '--format', 'json'],
    { encoding: 'utf8', stdio: ['ignore', 'pipe', 'inherit'] },
  );
} catch (error) {
  console.error(`dotnet list package misslyckades: ${error.message}`);
  process.exit(1);
}

const report = JSON.parse(output);
const findings = [];
const problems = [...(report.problems ?? [])];

for (const proj of report.projects ?? []) {
  problems.push(...(proj.problems ?? []));
  for (const framework of proj.frameworks ?? []) {
    const packages = [
      ...(framework.topLevelPackages ?? []).map((p) => ({ ...p, kind: 'direkt' })),
      ...(framework.transitivePackages ?? []).map((p) => ({ ...p, kind: 'transitivt' })),
    ];
    for (const pkg of packages) {
      for (const vulnerability of pkg.vulnerabilities ?? []) {
        findings.push({
          id: pkg.id,
          version: pkg.resolvedVersion,
          kind: pkg.kind,
          framework: framework.framework,
          severity: vulnerability.severity,
          url: vulnerability.advisoryurl,
        });
      }
    }
  }
}

for (const problem of problems) {
  const text = problem.text ?? JSON.stringify(problem);
  console.error(inGitHubActions ? `::error::${text}` : `Fel: ${text}`);
}

for (const f of findings) {
  const text = `${f.id} ${f.version} (${f.kind}, ${f.framework}) har en känd sårbarhet, allvarlighet ${f.severity}: ${f.url}`;
  console.error(inGitHubActions ? `::error title=Sårbart paket ${f.id}::${text}` : text);
}

if (findings.length > 0 || problems.length > 0) {
  if (findings.length > 0) {
    console.error(
      `\n${findings.length} sårbarhet(er) hittades. Uppdatera paketet, eller det direkta paket som drar in det transitiva.`,
    );
  }
  process.exit(1);
}

console.log(`Inga kända sårbarheter i ${project}.`);
