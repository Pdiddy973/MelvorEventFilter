Event Filter 0.2.0  -  a mod for Melvor Idle 2
==============================================

Keeps "(Skill) Stopped - Lack of resources available." out of Recent Events, for every skill,
and "Hunting stopped due to no (trap) left in Bank." with them. Those entries are taken out of the
game's event log as they come in, so they are not listed and do not count as unread.

REQUIRES
--------
Melvor Mod Loader 0.1.3 or newer (install it first).

INSTALL
-------
Extract the zip into the game folder (Steam > right-click Melvor Idle 2 > Manage > Browse local
files). The mod ends up in mods\EventFilter\EventFilter.dll. Start the game.

HOW TO USE
----------
Open Recent Events and press its filter button: under the game's own tick boxes there is one more,
"Lack of Resources". Unticked (the default), those entries never reach the list. Tick it to let new ones
through again; the ones already taken out do not come back. The choice is kept in settings.json next to
the DLL.

The small pop-up the game shows when an action stops is a setting of the game itself (Settings,
notifications); this mod only changes the Recent Events list.

UNINSTALL
---------
Delete the folder mods\EventFilter.

LANGUAGES
---------
The mod's texts follow the game's language when the lang folder has a file for it, and are in
English otherwise. To pick another language, put its code (de, fr, pt-BR...) in a file
language.txt in mods\EventFilter. To add a language, copy lang\en.json, translate the text on
the right of each line and send it in: https://github.com/Pdiddy973/MelvorEventFilter/issues

TESTED WITH
-----------
Melvor Idle 2 0.11.7-alpha and Melvor Mod Loader 0.2.0 and 0.3.0.

This mod was written with the help of Claude, Anthropic's AI assistant, and tested in game by
Pdiddy973.

Nexus Mods: https://www.nexusmods.com/melvoridle2/mods/73
Source and license (MIT): https://github.com/Pdiddy973/MelvorEventFilter
