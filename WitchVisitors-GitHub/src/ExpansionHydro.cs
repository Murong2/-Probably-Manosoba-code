using System;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：小型树种（水培作物）。
    /// 数值照抄梦帽，工作量按策划文档改为 28：收获 4 份木材、养分 250/75/30、污染物 1.01、每周期耗水 100；
    /// 不带任何基因特质、不返种。生长中的贴图由 Harmony 补丁从模组贴图里补。
    /// </summary>
    internal static class ExpansionHydro
    {
        private static bool registered;

        internal const string GrowthSpriteName = "art_wood_p";
        internal const string RipeningSpriteName = "art_wood_p2";

        /// <summary>把植物定义注册进游戏（重复调用安全）。</summary>
        internal static void Init()
        {
            if (registered)
            {
                return;
            }
            registered = true;
            PlantDefinition plant = new PlantDefinition(
                ExpansionIds.SeedId,
                "小型树种",
                ExpansionIds.WoodId,
                28,
                4)
                .Nutriment(250, 75, 30)
                .Contaminant(1.01)
                .Water(100);
            PlantRegistry.Add(plant);
            StoryKit.Log("[拓展] 已注册水培作物：小型树种。");
        }

        /// <summary>取模组贴图（生长阶段贴图用）。</summary>
        internal static Sprite GetModSprite(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }
            foreach (LoadedMod mod in ModLoader.Mods)
            {
                if (mod == null || mod.Manifest == null || mod.Sprites == null)
                {
                    continue;
                }
                if (!string.Equals(mod.Manifest.ID, ModEntry.ModId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                Sprite sprite;
                if (mod.Sprites.TryGetValue(name, out sprite) && sprite != null)
                {
                    return sprite;
                }
            }
            return null;
        }
    }
}
