# AGENTS.md

**Reread this file often and never drop a rule from it.** This repository is public: write everything (code,
comments, docs, commits, issues, PRs) as neutral project text for any reader. No personal names, private hosts or
IPs, tokens, local setup details, or "you" addressed to a maintainer.

A BepInEx 5 plugin that fixes the XInput memory leak in Stick Fight: The Game. See [README.md](README.md).

## Build and check

Put `BepInEx.dll`, `0Harmony.dll` and `UnityEngine.dll` in `refs/` (never commit them: they belong to BepInEx and the
game), then `dotnet build -c Release` with warnings as errors. Before a release, measure leaked blocks per second with
and without the plugin on the same build and put the numbers in the PR.

## Rules

- The plugin changes only `GamePad.GetState`: free the buffer after the state is copied out. Nothing else.
- If the method already frees its buffer, leave it alone and log that.
- Target .NET 3.5 so it runs on the 32-bit and 64-bit game.
- No game code or game assets in the repo.
- Every release is a tagged build with the DLL's SHA-256 in its notes.

## GitHub workflow

- An issue for every task and bug. One branch per topic, one PR per branch with `Fixes #N`.
- Label every issue and PR (type, area, priority p0-p2) and put it in a milestone.
- Conventional Commits for commits and PR titles. PR body: What, Tested, checklist.
- Merge your own PR once the build and the diff review are clean.
- Few, short markdown files; notes and measurements go in the PR or issue.
- Author `milescoviello`. No emojis.
