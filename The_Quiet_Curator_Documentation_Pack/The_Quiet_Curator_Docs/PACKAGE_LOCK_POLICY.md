# Package Lock Policy

This project must commit `Packages/manifest.json` and `Packages/packages-lock.json`.

Do not copy package version numbers from an unrelated Unity project or documentation page. The exact package version must be the one resolved by the selected Editor and validated in Package Manager.

At project kickoff record:
- Unity Editor full version string.
- URP package version.
- Shader Graph package version.
- Input System package version.
- TextMeshPro package version.
- Unity Test Framework package version.
- AI Inference package version if installed.
- Target platform and scripting backend.

A package update requires:
1. A separate branch.
2. A clean package resolution.
3. Compilation.
4. Rendering/audio smoke test.
5. Windows player build.
6. Updated version record and decision log.
