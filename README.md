# Event Filter

![Event Filter: choose which messages stay out of Recent Events](docs/nexus-main.png)

Keeps the messages you choose out of Recent Events in Melvor Idle 2. Open Event Filter from the Mods button in the game's top bar (or F1) and tick the ones you do not want to see.

## Features

- Lack of resources: "Stopped: Lack of resources available." for every skill, and Hunting running out of traps. This is the only filter that is on at first.
- Hunting: animal level ups.
- Ranching: animals growing up.
- Ranching: animal deaths.
- Ranching: failed purchases.

![The Event Filter window: a tick box for each kind of message](docs/event-filter-window.png)

## Notes

- Filtered messages are not listed and do not count as unread.
- Messages that were already filtered do not come back when you untick a filter. Only new ones show.
- The pop-up when an action stops is a setting of the game itself. This mod only changes Recent Events.
- Works in every language the game supports.

## Install

1. Install [Melvor Mod Loader](https://github.com/falorfrozen-cmd/MelvorModLoader) 0.2.0 or newer.
2. Download `EventFilter-<version>.zip` from [Releases](https://github.com/Pdiddy973/MelvorEventFilter/releases) or [Nexus Mods](https://www.nexusmods.com/melvoridle2/mods/73).
3. Extract it into the game folder (Steam > right-click Melvor Idle 2 > Manage > Browse local files). The mod ends up in `mods\EventFilter\EventFilter.dll`.
4. Start the game.

To uninstall, delete `mods\EventFilter`.

## Links

- [Nexus Mods](https://www.nexusmods.com/melvoridle2/mods/73)
- [Releases](https://github.com/Pdiddy973/MelvorEventFilter/releases)
- [Report a problem](https://github.com/Pdiddy973/MelvorEventFilter/issues)

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

## More

<details>
<summary>How it works</summary>

| Filter | Messages it keeps out | At first |
|:--|:--|:--|
| Lack of resources | "*(Skill)* Stopped: Lack of resources available." for every skill, and "Hunting stopped due to no *(trap)* left in Bank." | Ticked |
| Hunting: animal level ups | "*(Animal)* is now Level *(n)*" | Unticked |
| Ranching: animals growing up | "*(Animal)* has grown into an adult." | Unticked |
| Ranching: animal deaths | "*(Animal)* has lived their best life and passed away." | Unticked |
| Ranching: failed purchases | "Failed to auto buy *(animal)*. Cannot afford." (the game logs nothing when a purchase succeeds) | Unticked |

Every recipe skill (Smithing, Fletching, Cooking, Herblore and the rest) logs the same "Lack of resources available." text when it runs out of materials. Hunting level ups and Ranching's growing up, deaths and failed purchases each have a kind of entry of their own. Four times a second the mod removes the entries whose filter is ticked from the game's event log, the same way the game drops entries past its limit of 100. They are not listed, do not count as unread, and do not push other events off the list while you play. The mod waits while the game works out offline progress, so until that is done they do count towards the 100. Entries that were removed do not come back when the filter is unticked. The choices are kept in `mods\EventFilter\settings.json`.

The match for a lack of resources uses the game's own text and its translation, and the others do not look at the text, so other languages work too. Everything else Hunting and Ranching log (rare species, bait running out, animals not being fed or falling sick) still shows.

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
<summary>After a game update</summary>

The mod uses a few private parts of the game's event log. If a game update renames them, the mod writes one line to `MelvorModLoader.log` and does nothing, so the game keeps working. Open an issue if that happens.

</details>

## Credits

Made with the help of Claude, Anthropic's AI assistant. Built on Melvor Mod Loader by falorfrozen.

## License

MIT. Not affiliated with Games by Malcs or Jagex; includes none of the game's files.
