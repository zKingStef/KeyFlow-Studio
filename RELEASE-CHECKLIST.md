# Before publishing

- Confirm the project name and copyright attribution (DarkSolutions), and verify the rights to the logo and dependency redistribution terms. Include any required third-party notices with the release.
- Build on Windows; test the self-contained EXE on a clean Windows x64 machine without .NET installed.
- Test typing in Notepad, Enter delimiters, Unicode, stop during delays, finite/unlimited repeats, hotkeys and conflicts, compact mode, both languages, sheet import/export/save/delete, and settings after restart.
- Verify no private sheet data, credentials, personal settings or Git history containing secrets will be published. This source snapshot excludes .git, .vs, bin and obj; publishing an existing Git repository retains its history.
- Back up existing sheets before migration. Old settings are read as a fallback; legacy sheets next to the executable are imported once. Other old sheets can be imported manually.
- Review dependency vulnerabilities and licensing. Consider code signing and a current supported .NET version before long-term distribution.
- Run the workflow manually to obtain a test artifact, then push a version tag. The tag workflow creates a draft release. Download its EXE, test it, and publish the draft manually only after passing.
- Add actual screenshots to README if desired; no unverified screenshots included.
