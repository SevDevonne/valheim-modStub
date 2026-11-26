# Development Guidelines

Development standards and implementation constraints for Valheim mods. This reference is primarily intended for AI coding assistants and agents. Read it before modifying the project and apply its rules throughout implementation, debugging and delivery.

The current source, verified dependency versions, runtime evidence and explicit maintainer requirements take precedence over generic examples. Treat these guidelines as constraints, not a request to redesign existing code. Adapt project-specific conventions only when authorised.

## 1. Working rules

- Inspect the current source, project file, configuration, metadata and relevant logs before editing. Identify the implementation actually being tested. Do not rely on outdated conversation summaries or assumptions.
- Address the requested behaviour or root cause with the smallest compatible change. Preserve working features, architecture, dependencies, user interface and established workflows. Do not introduce speculative features, unrelated refactors or new tooling.
- Verify API signatures, Harmony targets, prefab names, config keys and network fields against the exact game and dependency versions. Never invent APIs or present pseudocode as working code. If essential evidence is unavailable, identify the precise missing information.
- Distinguish confirmed facts, hypotheses, implemented changes, compilation and runtime verification. Incorporate failed tests into subsequent reasoning rather than repeating unsuccessful fixes.
- Preserve plugin GUIDs, assembly names, versions, public APIs, asset IDs, prefab names, configuration keys, ZDO keys and save schemas unless explicitly authorised to change them. Document migrations and compatibility implications.
- Keep responses concise and technical. For debugging, report the cause or uncertainty, exact fix and smallest useful verification test. Identify affected files and methods. Do not claim success without evidence.

### Instruction hierarchy and scope

1. Follow the maintainer's explicit current request, including authorised exceptions.
2. Respect verified source contracts, runtime evidence and exact dependency APIs. If a requested change conflicts with them, explain the conflict rather than silently breaking compatibility.
3. Follow the project-specific instructions at the end of this document, then the reusable rules above them. Resolve stale documentation against the current implementation and record confirmed corrections.

Classify the task as a bug fix, feature, refactor or breaking change. Identify the affected feature, files, existing contracts and acceptance criteria before editing. Do not turn a fix into an unrelated refactor.

| Always | Ask first | Never |
|---|---|---|
| Inspect current source and direct dependencies | Add dependencies or change architecture | Invent APIs, identifiers or test results |
| Preserve working features and local changes | Rename public identifiers or change versions | Delete unrelated features or expose private config |
| Remove confirmed dead code within scope | Change saves, networking contracts or UI design beyond the request | Publish game DLLs, credentials or private data |
| Report evidence, regressions and outstanding tests | Run destructive operations or formatting beyond the normal build scope | Repeat failed fixes without new evidence |

Explicit authorisation in the current request satisfies the corresponding approval requirement. In a Git checkout, inspect `git status --short` and relevant diffs before editing. Preserve unrelated staged and unstaged changes. Do not reset, clean, force-push or discard work. Do not commit or push unless requested.

### Local configuration and privacy

- `ModConfig.jsonc` and legacy `ModConfig.json` and `ModConfig.props` are private, machine-specific and maintainer-owned. Never create, edit, replace, reset or delete any of these files unless the maintainer explicitly requests that exact action. Build errors do not constitute permission. Ask the maintainer to correct local setup or use a temporary isolated test configuration instead.
- Never stage, commit, push, publish, attach or include any private configuration file in any public or shared archive, patch, log excerpt or response, even if asked to update the local file. Keep its Git ignore rule and package exclusions intact. Only share `ModConfig.example.jsonc`, with empty machine-specific paths and public metadata.
- Before committing or packaging, check that no local configuration is tracked or included. The project setup target removes tracked private configuration from the Git index without changing files on disk, including for manual builds. This stages a removal, not a commit or push. Keep this protection in place. Warn that existing Git history may still contain the configuration. Do not rewrite history without explicit approval. Redact personal paths and private data from shared diagnostics.

## 2. Project structure and code

- Group source files by feature and responsibility. Keep feature-specific Harmony patches with their feature. Add separate compatibility modules only where useful. Folder and namespace structures need not be identical.
- Prefer short, descriptive filenames and identifiers, ideally a single word where clear (`Baker.cs`, `Spawner.cs`, `Menu.cs`). Follow existing conventions and preserve external identifiers. Avoid redundant product prefixes and vague manager classes.
- Aim for 200 to 400 lines per substantive C# file. Review larger files for cohesive splits and combine small files only when responsibilities genuinely overlap. Small entry points and isolated patches are valid exceptions.
- Keep the `BaseUnityPlugin` entry point limited to initialisation, registration, patching and teardown. Keep Harmony patches narrow and put substantive logic in ordinary methods.
- Use straightforward control flow, meaningful names and small methods. Avoid clever expressions, excessive abstraction, duplicated logic and scattered mutable global state.
- Comment only where the reason, constraint or unusual engine behaviour is not apparent. Use plain English and precise API names. Do not narrate obvious code.
- Review changed files and direct dependencies for unused imports, dead helpers, obsolete compatibility paths and abandoned diagnostics. Remove confirmed redundancy without expanding the scope. Check indirect references through Unity callbacks, Harmony, reflection, serialization, runtime discovery and external integrations before deleting code.
- At every implementation pass, check touched code and its direct dependencies for safe simplification, repeated logic, unnecessary allocations, excess indirection and avoidable work. At feature milestones and before release, review the wider project for optimisation and code condensation. Consolidate genuinely related code, but preserve readability and behaviour. Do not introduce speculative rewrites or remove externally used code. Report broader opportunities separately if outside scope.
- Preserve configuration names and semantics. Do not introduce new CFG options for internal cleanup, optimisation or diagnostics without approval, except where already part of the project's debugging convention.
- For optimisation claims, establish a representative baseline, repeat the same workload, and report measured changes and trade-offs. If profiling is unavailable, describe the expected improvement as unverified.
- Avoid expensive scene searches, allocations and indiscriminate `Update()` polling in frequently invoked paths. Cache only where justified and invalidate caches correctly. Check null and destroyed Unity references at lifecycle boundaries.
- Keep normal operation quiet. Log actionable warnings and errors with useful context, deduplicated or rate-limited. Optional dependencies being absent is normal. Detailed diagnostics must be opt-in and off by default. A Debug build fingerprint is a deliberate exception. Never hide genuine failures or silently swallow exceptions.

### Formatting and examples

- Follow `.editorconfig` for C# whitespace. Use four spaces, Allman braces, and UTF-8. Use PascalCase for types, methods and properties, camelCase for locals and parameters, and the project's existing convention for fields. Preserve API-required and existing public names.
- Prefer ordinary blocks, explicit control flow and descriptive names. Use `var` when the type is evident and an explicit type when it improves clarity. Do not introduce language features unsupported by the project or installed runtime.
- Use the normal build workflow, which applies whitespace formatting to `src/` before compilation. Outside that workflow, format only edited files. Do not run analyzer fixes or semantic rewrites as incidental cleanup. Review formatting-only changes separately from behaviour changes. Formatting does not validate semantics, compilation or runtime behaviour.

Prefer:

```csharp
private static bool HasStock(int available, int requested)
{
    if (requested <= 0)
    {
        return false;
    }

    return available >= requested;
}
```

Avoid compressed, ambiguous code such as `bool Check(int a, int b) => b > 0 && a >= b;` when the surrounding logic benefits from descriptive names and distinct validation. These are plain C# examples, not Valheim API specifications.

## 3. APIs and dependencies

- Prefer existing dependencies and built-in functionality. Assess licence, target framework, runtime availability and distribution requirements before proposing a new library.
- Establish the relevant Valheim, Unity, BepInEx, Harmony, Jötunn and other dependency versions. Use matching installed assemblies or verified source/signatures. Do not compile decompiled game types into the plugin.
- Use `DLL references` in the configuration example to document additional compiler DLL filenames. Do not add manual project references where name-based resolution suffices. Declare hard runtime dependencies only when required. Keep optional integrations conditional and safe when absent. Verify compile-time references separately from BepInEx and package dependencies.
- Prefer typed calls when supported. Verify reflection signatures and handle missing members gracefully, with a concise warning when functionality is affected.
- Inspect Harmony ordering and other patches before changing shared behaviour. A prefix returning `false` does not necessarily prevent all other prefixes from running. Patch another plugin's prefix only as a last resort, scoped to the mod's own objects.

## 4. Unity and prefab lifecycle

- Distinguish registered network prefabs, UI/display objects, placement proxies, placement ghosts and real world objects. Keep construction, preview, placement and persistence separate.
- Account for `Awake`, `OnEnable`, `Start`, `OnDisable` and `OnDestroy`. `Instantiate` may execute callbacks before a marker can be attached. Clean up subscriptions, pooled controls and destroyed component references on teardown or rebuild.
- Preserve the components and lifecycle required by cloned vanilla prefabs. Verify callers before removing `WearNTear`, `ZNetView`, `Piece`, `ItemStand` or similar components.
- Avoid global suppression of network initialisation. If unavoidable and verified, restore flags in `finally` blocks. Scope temporary modifications and restore native UI and pooled component state completely.
- Ensure preview-only geometry and state do not persist in placed objects or ZDOs. Verify actual appearance, interaction, resource consumption, dismantling and save/reload. A successful placement log is not proof of a working object.
- For procedural content, test both clean and existing worlds, including unloaded and reloaded zones.

## 5. Multiplayer and persistence

- Determine which functionality is client-side and which requires the server or every client. Respect existing authority and ownership. Validate `ZNetView` and ownership before ZDO writes or owner-sensitive RPCs.
- Do not assume Unity component fields survive save/load. Persist required state deliberately with stable keys and an explicit migration plan for any authorised schema change.
- Validate gameplay transactions at the authoritative execution path, including eligibility, prices, quantities, stock, ownership and permissions. Guard against duplication, loss, concurrent actions and interrupted sessions. UI state is not authority.
- For world-state changes, test host and remote clients, late joins, reconnects, server restarts and ownership transfers. Record client/server installation requirements.

## 6. User interfaces

Preserve established design and behaviour. Do not redesign an interface as a side effect of a functional fix.

- Use verified Valheim UI assets and existing shared components where appropriate. Inspect actual prefabs and test in-game before claiming a vanilla appearance. Restore native controls and pooled state when leaving custom menus.
- Give each screen a clear purpose and hierarchy. Use natural labels, consistent typography, alignment, spacing and component dimensions. Remove repeated headings, redundant status text, decorative punctuation and unnecessary separators. Explain actual progression benefits rather than just changing numbers.
- Group requirements, progress, rewards and actions around the player's next decision. Reduce empty space and excessive padding before reducing font sizes. Keep primary actions visible and variable-length content in its own scrollable area.
- Define consistent normal, hover/focus, pressed, selected, disabled, locked, out-of-stock and invalid states. Disabled controls must be non-interactable. Use neutral styling for unavailable states, strong accents for primary actions and selected states, and red for actual warnings. Keep names, values and reasons readable.
- Prefer direct navigation, inline controls and filters to unnecessary nested menus. Every secondary view needs a discoverable entry and return path. Do not put important controls outside visible or interactable panels.
- Quantity controls must show current quantity and total price, update immediately, support valid typed input where applicable, and clamp to current limits and stock. Use actual currency names. Progress indicators must reflect authoritative values, including after sync and reopening.
- Reuse UI components and listeners safely. Preserve scroll position, selection and input focus during refresh. Avoid per-frame allocations, stale references and duplicated handlers. Revalidate all actions at their existing authoritative path.
- Reserve modals for focused or consequential decisions. Use consistent confirmations that state costs and gains. Refresh the originating view after success and avoid redundant completion screens. Preserve clear failure and recovery paths.
- Keep movement, camera and mouse-look behaviour intentional. Test Escape, distance-based closing where applicable, scene transitions and cleanup of input blocking.
- Test supported resolutions, UI scale, scrolling, long translations, clipping, mouse and keyboard/controller focus, overlays, disabled/empty/loading/locked and maximum-tier states. Compare against established workflows and fallback UI for functional parity. Screenshots alone do not verify interaction or transactions.

## 7. Debugging and verification

1. Establish the active profile, exact build or fingerprint, loaded DLL path, game/dependency versions and reproducible triggering action.
2. Inspect the first relevant exception and complete stack trace. Separate repeated occurrences from distinct faults. Trace the data and lifecycle to the failing source method. Do not blame a plugin solely because it appears in the stack.
3. Establish a minimal baseline test. Isolate optional dependencies or external prefab/blueprint entries in a disposable profile or copy where necessary.
4. Make one hypothesis-driven correction and repeat the same test. Avoid bundling independent fixes. Revert failed changes unless verified safe and independently necessary.
5. Verify affected functionality and likely regressions. Compile against matching dependencies when possible. Record exactly what was tested and what remains unverified.

For build/placement mods, cover startup and fingerprint, menu navigation/search, preview/rotation, placement and materials, interaction/dismantling, save/reload, multiplayer and relevant optional integrations. Apply only the relevant tests to other mod types.

Use a compact issue record: environment, observed and expected behaviour, minimal reproduction, first relevant exception, build identity and current status. Saving data or generating an archive is not proof of runtime correctness.

## 8. Documentation

- Treat current implementation and verified behaviour as the source of truth. Maintain one primary README and avoid separate notes files for individual fixes. Preserve author-written structure, wording, credits, licence notices, humour and declarations unless explicitly asked to change them.
- Do not create, rewrite or regenerate a README as part of an unrelated code change. Update documentation only when requested or necessary for an approved change to remain accurately documented. Keep changes narrowly scoped. Preserve existing headings, order, voice, credits, links and author-owned declarations verbatim unless a specific change is requested. Prefer a small correction or addition over a rewrite.
- Use a short introduction, meaningful feature subsections and only relevant headings: Requirements, Installation, Usage, Configuration, Troubleshooting, Performance and limitations, Compatibility, Changelog, Source code and issues, and Acknowledgements. Include disclosures only where appropriate and required by the maintainer. Never assume AI was used or that generated code was reviewed.
- Prefer concise, impersonal technical prose, short purposeful bullets and numbered instructions for procedures. Use tables for comparable data. Avoid marketing language, repeated claims, excessive emphasis, em dashes and semicolons in new prose. Preserve existing author-owned quotations verbatim. Format exact UI labels, paths, commands, keys and version strings as inline code.
- Separate mandatory requirements and optional integrations. Document verified installation steps, active profile requirements, tested versions, compatibility limits and client/server or save-migration requirements. Do not guarantee universal compatibility based on representative tests.
- For shipped settings, document exact keys, types, defaults, permitted values, sync scope and restart requirements. Mark unknown details as unverified. Do not publish placeholders as real settings.
- Place screenshots under relevant sections and verify their files or URLs before publication. Do not invent links, credits, version history or compatibility claims. Keep private paths, credentials and full logs out of public documentation.
- Distinguish **implemented** (source exists), **compiled** (actual build passed), **tested** (specified runtime test passed), **experimental** (unvalidated or unstable), **planned** (not implemented) and **known issue** (documented limitation). Never describe a source-only change as a verified fix.
- Update existing project decisions when an approved design changes. Record rationale, feature ownership, stable identifiers and behavioural constraints in the appropriate existing documentation. Remove superseded instructions. Keep project-specific decisions separate from reusable rules where practical.

## 9. Build, release and handoff

### Stub commands

Run from the project directory with the correct local `ModConfig.jsonc` (or legacy `ModConfig.props`) and installed dependencies. These commands have deployment and packaging side effects in this stub, not in ordinary .NET projects.

| Command | Expected result |
|---|---|
| `build.cmd` | Run Debug clean/build and Release clean/build commands. Keep existing deployed files until compilation succeeds. |
| `dotnet msbuild -t:CheckSetup` | Validate setup without compiling, formatting or deploying |
| `dotnet clean -c Debug` | Clean Debug output and, when configured, the mod's deployed DLL, symbols and manifest |
| `dotnet build -c Debug` | Load and validate configuration, format, compile and deploy only when a destination is configured |
| `dotnet clean -c Release` | Clean Release output and package staging |
| `dotnet build -c Release` | Load and validate configuration, format, compile and create installable and full-source ZIPs |
| `dotnet format whitespace . --folder --include src/ --verify-no-changes` | Check C# source formatting without rewriting it |
| `dotnet format whitespace . --folder --include src/` | Explicitly apply whitespace formatting to source |

Use a narrower `--include` path for focused manual formatting. Every real Debug or Release build formats `src/` according to `.editorconfig` before compilation. Design-time builds must not rewrite source, untrack files, deploy or package. Dragged ZIPs are formatted in their temporary extraction folder under `.build/Tests/`, not in the original ZIP. After a successful Debug build, the launcher automatically applies the formatted source to the working project, with backups in `.build/SourceBackups/`. Failed builds leave the working source unchanged. A formatting error stops compilation. Never deploy into a live or unrelated profile without authorisation.

### Build ownership

- Keep `build.cmd` project-agnostic. Its responsibilities are terminal output, selecting a project, extracting trusted archives into `.build/Tests/`, running standard .NET commands, applying successfully built source archives with backups and cleaning up temporary input. Preserve the private configuration, Git metadata, generated output and unrelated root files. Replace the source tree from a full-source archive, removing obsolete source files only after backing them up. Pass test context as paths and flags, not parsed mod settings.
- The `.csproj` owns configuration discovery, JSON conversion, validation, Git protection, reference resolution, formatting, metadata generation, deployment, build-only test output and packaging. Manual `dotnet build -c Debug` and `dotnet build -c Release` must use the same targets as launcher-driven builds.
- Load JSON before the actual SDK compilation evaluation. The generated `.build/Config/ModConfig.generated.props` is an intermediate file, not a user-editable configuration. Read the original file on each real build. Accept line and block comments outside quoted strings. Keep the `.jsonc` extension for editor support. Keep the public plain-English JSON labels, internal MSBuild property mapping and exported example consistent. Do not add aliases for superseded JSON keys. Preserve legacy XML configuration support without modifying the original. The IDE may need a real build to refresh its cached configuration.
- Do not add manual `.csproj` references when `DLL references` can resolve the dependency by filename. Keep runtime dependency declarations and package IDs distinct from compiler references unless an explicit, verified mapping is implemented.
- Expose only `Valheim Path` and `Mod profile path`. Derive BepInEx/core and BepInEx/plugins from the profile root, or the game folder for compiler references when the profile is blank. A manual BepInEx installation can use the game folder as the profile. Deploy under BepInEx/plugins/<ModName> only when a profile is set. Save archives in Releases/. Do not reintroduce path overrides. Validate the resolved directory before copying or cleaning generated files.
- Retain existing test deployments until a launcher-driven compilation succeeds. Manual clean retains its documented deployment cleanup behaviour. Use original configuration paths in setup diagnostics, not the generated file or ZIP extraction path.

### Delivery rules

- Inspect the project's build workflow and preserve local deployment and packaging conventions. Do not introduce installers, scripts, global settings or dependencies without need and approval. Do not change the public version unless requested.
- Provide a complete updated source archive when requested, or a focused patch with exact paths and any removed files explicitly listed. Keep stable archive names: `<ProjectName>_FullSource.zip` and `<ProjectName>_Patch.zip`, unless the project uses another established convention. Do not add feature or date suffixes to successive source deliveries.
- Keep generated build files under `.build/` and finished archives in `Releases/`. Preserve the output-path settings before the explicit SDK imports in the `.csproj`. Do not introduce a separate build settings file for these paths. Exclude `.build/`, legacy `bin/`, `obj/`, compiled dependencies, local `ModConfig.jsonc`, legacy `ModConfig.json` and `ModConfig.props`, private logs, saves, credentials, game data and machine-specific paths from source distributions. Include a portable config example. Distinguish installable plugin ZIPs from source ZIPs.
- Maintain release history only where the project uses it. Record actual released versions, not fabricated entries for interim iterations. Preserve release numbering and existing attribution.
- Before delivery, review the changed files, archive contents and documentation for consistency, stale references, accidental omissions and unwanted private files. Validate XML and ZIP integrity where relevant, but do not equate these checks with compilation.
- Report modified and removed files, significant dependency or compatibility changes, what was actually verified, and outstanding tests or blockers. If compilation or in-game execution is unavailable, state that explicitly. Do not claim future work has been completed.


### Definition of done

- Requested functionality is implemented in the current source, with existing behaviour and compatibility contracts preserved.
- Changed files and their direct dependencies have been reviewed, relevant tests have been run where possible, and failures have been investigated or explicitly identified.
- Compilation, formatting checks, deployment, archive integrity and in-game tests are reported separately. No unavailable check is described as passed.
- Relevant documentation and project-specific decisions reflect the implementation, and delivered archives contain the intended files without private configuration or dependencies.
- Outstanding verification, remaining defects and intentional deviations are disclosed. A source-only delivery is not a verified runtime fix.

## 10. Project-specific instructions

Complete only the applicable sections as the project evolves. Record durable decisions and confirmed findings, not transcripts or speculative suggestions. Replace obsolete entries rather than accumulating contradictory rules.

### Architecture

### Design decisions

### Compatibility requirements

### Known limitations

### Verification procedures

### Previous findings
