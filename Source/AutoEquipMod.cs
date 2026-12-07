using HarmonyLib;
using UnityEngine;
using Verse;

namespace AnimalApparelAutoEquip
{
    public class AutoEquipSettings : ModSettings
    {
        /// <summary>Only animals that have learned Obedience dress themselves.</summary>
        public bool requireObedience = true;

        /// <summary>Animals don't pick apparel that the framework would draw invisible on them.</summary>
        public bool onlyVisible = true;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref requireObedience, "requireObedience", true);
            Scribe_Values.Look(ref onlyVisible, "onlyVisible", true);
        }
    }

    public class AutoEquipMod : Mod
    {
        public static AutoEquipSettings Settings;

        public AutoEquipMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<AutoEquipSettings>();
            new Harmony("tk421storm.AnimalApparelAutoEquip").PatchAll();
        }

        public override string SettingsCategory() => "Animal Apparel - Auto Equip";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var list = new Listing_Standard();
            list.Begin(inRect);
            list.CheckboxLabeled("AAAE_RequireObedience".Translate(), ref Settings.requireObedience);
            list.CheckboxLabeled("AAAE_OnlyVisible".Translate(), ref Settings.onlyVisible, "AAAE_OnlyVisibleDesc".Translate());
            list.End();
        }
    }
}
