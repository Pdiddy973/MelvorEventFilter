# Event Filter

A mod for Melvor Idle 2 that keeps "*(Skill)* Stopped: Lack of resources available." out of Recent Events, for every skill, and "Hunting stopped due to no *(trap)* left in Bank." with them. It adds a **Lack of Resources** tick box under the game's own ones in the events filter list. The box is unticked by default, which keeps those entries out.

![The events filter list with the new "Lack of Resources" box under the game's own ones](docs/nexus-main.png)

Requires [Melvor Mod Loader](https://github.com/falorfrozen-cmd/MelvorModLoader) 0.1.3 or newer.

## Install

1. Install Melvor Mod Loader.
2. Download `EventFilter-<version>.zip` from [Releases](https://github.com/Pdiddy973/MelvorEventFilter/releases) or [Nexus Mods](https://www.nexusmods.com/melvoridle2/mods/73).
3. Extract it into the game folder (Steam > right-click Melvor Idle 2 > Manage > Browse local files). The mod ends up in `mods\EventFilter\EventFilter.dll`.

To uninstall, delete `mods\EventFilter`.

<details>
<summary>How it works</summary>

Every recipe skill (Smithing, Fletching, Cooking, Herblore and the rest) logs the same "Lack of resources available." text when it runs out of materials. Four times a second the mod removes those entries from the game's event log, the same way the game drops entries past its limit of 100. They are not listed, do not count as unread, and do not push other events off the list. Entries that were removed do not come back when the box is ticked. The choice is kept in `mods\EventFilter\settings.json`.

The match uses the game's own text and its translation, so other languages work too. Hunting names the trap in its text, so those entries are recognised by the action that stopped instead. Everything else Hunting logs (level ups, rare species, bait running out) still shows.

The pop-up the game shows when an action stops has its own switch in the game's notification settings; this mod only changes the Recent Events list.

</details>

<details>
<summary>Translations</summary>

The mod's own texts can be shown in other languages; item and skill names always come from the game. A language is a file in `lang/` next to the mod, named by its code (`de.json`, `pt-BR.json`). The mod uses the game's language when it has a file for it, and English otherwise. To pick another language, put its code in a file `language.txt` next to the mod, for example `mods\EventFilter\language.txt` holding `de`.

To add or fix a language, copy [`lang/en.json`](lang/en.json) and translate the text on the right of each line, keeping `{0}`, `{1}` and the like. A line you leave out shows in English. Then [open a translation issue](https://github.com/Pdiddy973/MelvorEventFilter/issues/new?template=translation.yml) with the file, or a pull request that adds it to `lang/`.

For developers: every text shown in the game goes through `Lang.T("...")`. After adding or changing one, run `python3 .github/check-lang.py --update` to rewrite `lang/en.json`. The Build workflow runs the same check without `--update` and fails when a file is out of date or a translation is broken.

</details>

<details>
<summary>Build from source</summary>

Needs the game, Melvor Mod Loader and the .NET 10 SDK.

```powershell
dotnet build -c Release
```

The DLL goes straight to `<game>\mods\EventFilter\`. If the game is in another Steam library, add `-p:GameDir="D:\SteamLibrary\steamapps\common\Melvor Idle 2"`. Close the game first, because it locks the DLL.

To make a release zip in `dist\`:

```powershell
powershell -File package.ps1
```

Without the game installed (Linux, macOS or GitHub Actions), build against the stand-in assemblies in `refs/`. They hold only the names the mod uses, with no game code, and give the same DLL:

```bash
bash refs/build-refs.sh
dotnet build -c Release -p:GameDir="$PWD/refs/game" -p:OutputPath="$PWD/build/"
```

</details>

<details>
<summary>Making a release</summary>

1. Set `<Version>` in `EventFilter.csproj` and add the changes to `CHANGELOG.md`.
2. Publish a GitHub release with the tag `v<version>`, for example `v1.0.0`. Leave the title and description empty: the title becomes the tag, and the description is filled with the `CHANGELOG.md` lines for that version.

The Build workflow then builds the mod and attaches `EventFilter-<version>.zip` to the release. It stops with an error if the tag and `<Version>` don't match.

It also uploads the zip to Nexus Mods as a new version of the main file, archives the previous version, sets the mod's version and adds the `CHANGELOG.md` lines for that version. That part needs a one-time setup in the repository's Settings > Secrets and variables > Actions:

- Secret `NEXUSMODS_API_KEY`: a key from [Nexus Mods API keys](https://www.nexusmods.com/settings/api-keys).
- Variable `NEXUS_MOD_ID`: the Mod ID shown under "Advanced" in the mod page's Files tab. It is a long number, not the short one in the page's address.
- Variable `NEXUS_FILE_ID`: the main file's ID, shown under "Advanced" in the mod page's Files tab.

Without `NEXUS_FILE_ID` the Nexus upload is skipped.

</details>

<details>
<summary>After a game update</summary>

The mod uses a few private parts of the game's event log. If a game update renames them, the mod writes one line to `MelvorModLoader.log` and does nothing, so the game keeps working. Open an issue if that happens.

</details>

## Made with Claude

This mod was written with the help of Claude, Anthropic's AI assistant, and tested in game by Pdiddy973.

## License

MIT. Not affiliated with Games by Malcs or Jagex; includes none of the game's files.
