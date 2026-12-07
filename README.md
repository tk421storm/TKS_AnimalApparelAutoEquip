# Animal Apparel - Auto Equip

Tame animals put on and swap their own apparel, following apparel policies like colonists do. Add-on for
[Animal Apparel: Framework](https://steamcommunity.com/sharedfiles/filedetails/?id=3513825850), which gives tame animals
apparel and outfit trackers but leaves dressing them to colonists ("force equip").

## How it works

- **Think tree** (`Defs/ThinkTreeDefs/AnimalAutoEquip.xml`): at the vanilla `Animal_PreWander` hook, tame animals run
  vanilla `JobGiver_OptimizeApparel`. It follows the animal's apparel policy, including its hit point range: worn items
  the policy no longer allows are taken off, and only allowed items in storage are picked. It runs every 6000-9000 ticks
  per animal, like for colonists.
- **Gate** (`ThinkNode_ConditionalCanAutoEquip`): tame animal with apparel trackers, not in a mental state, not roped,
  not in a lord (caravan forming, rituals), and trained in Obedience when the setting is on.
- **Per-animal policy** (`Patches/AnimalsTable.xml`): the vanilla apparel policy column on the Animals tab.
- **Default policies** (`AnimalPolicies`): once per game, "Animal gear" (every apparel tagged `AnimalApparel` or
  `AnimalOnly`, hit points 50-100%) and "Animal: nothing". Animals without a policy yet start on "Animal gear"; animals
  that already had one (older saves) keep theirs.
- **Only visible** (`VisibleApparel`, setting): apparel the framework would draw invisible on that animal (no sprite, tag
  `AnimalFallbackInvisible`, e.g. with Animal Armor: Universal) scores -10, so the animal never picks it itself.

Settings: *Only animals trained in Obedience dress themselves* (on), *Skip apparel that would be invisible on the
animal* (on).

## Build

`..\BuildForTesting.ps1 -Mods AnimalApparelAutoEquip` (RimWorld 1.6, MSBuild "1.6" configuration; Harmony from
Workshop item 2009463077).

Not compatible with Dylan's Animal Gear, which does the same job its own way.
