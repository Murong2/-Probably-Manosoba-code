using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：木材 / 树种的来源。
    /// - 木材进垃圾场拾荒表（权重 30）；
    /// - 普通拾荒客摆货时固定 25% 概率多带 1 份木材（神秘拾荒客走同一方法，临时关掉）；
    /// - 被材料吸引的卖家摆货时按「25 + 声望/2」多带 1 份木材；
    /// - 退休农夫每次来访固定带 2 份小型树种。
    /// 木材都是 isOwend=false 的顾客货，玩家必须付钱买。
    /// </summary>
    internal static class ExpansionLoot
    {
        private const float JunkWeight = 30f;
        private const int ScavChance = 25;

        // 材料卖家的木材：独立掷几次（每次按声望公式），一次通话最多出这么多份。
        private const int MaterialSellerWoodRolls = 4;
        private const int FarmerSeedCount = 2;

        private static bool lootRegistered;

        // 神秘拾荒客复用原版 AddScavGeneralStock 摆货，但按需求不给木材，用这个计数器临时关掉。
        private static int suppressDepth;

        /// <summary>注册拾荒表条目（只在游戏列表生效前调用一次）。</summary>
        internal static void InitLoot()
        {
            if (lootRegistered)
            {
                return;
            }
            lootRegistered = true;
            LootRegistry.AddEntry(ModEntry.ModId, "junkTable", ExpansionIds.WoodId, JunkWeight);
            StoryKit.Log("[拓展] 木材已加入垃圾场拾荒表（权重 " + JunkWeight + "）。");
        }

        /// <summary>普通拾荒客摆货时调用：固定 25% 概率多摆 1 份木材（顾客的货，玩家要付钱）。</summary>
        internal static void TryAddScavWood()
        {
            if (suppressDepth > 0 || PlayerStore.Instance == null)
            {
                return;
            }
            if (UnityEngine.Random.Range(0, 100) >= ScavChance)
            {
                return;
            }
            AddWoodToTable();
        }

        /// <summary>
        /// 被材料吸引的卖家（scavGenericMaterialSeller）摆货时调用：木材按原版材料货的「多次独立掷」写法，
        /// 掷 4 次，每次 chance = 25 + max(-15, 下层声望/2)，因此一次通话可能出现 0~4 份，声望越高越多。
        /// 同样是要付钱的货。
        /// </summary>
        internal static void TryAddMaterialSellerWood()
        {
            if (suppressDepth > 0 || PlayerStore.Instance == null)
            {
                return;
            }
            int chance = 25 + System.Math.Max(-15, StoreReputation.GetLLReputation() / 2);
            for (int i = 0; i < MaterialSellerWoodRolls; i++)
            {
                if (UnityEngine.Random.Range(0, 100) < chance)
                {
                    AddWoodToTable();
                }
            }
        }

        /// <summary>摆一份木材。isOwend=false：属于顾客，玩家必须按批发价购买。</summary>
        private static void AddWoodToTable()
        {
            PlayerStore.Instance.AddDirectSellingItemToTable(ExpansionIds.WoodId, isOwend: false);
        }

        /// <summary>临时关闭木材附赠（包住一次 AddScavGeneralStock 调用）。</summary>
        internal static void SuppressScavWood()
        {
            suppressDepth++;
        }

        /// <summary>恢复木材附赠。</summary>
        internal static void ReleaseScavWood()
        {
            if (suppressDepth > 0)
            {
                suppressDepth--;
            }
        }

        /// <summary>退休农夫谈完话时调用：固定多摆 2 份小型树种。</summary>
        internal static void AddFarmerSeeds()
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            for (int i = 0; i < FarmerSeedCount; i++)
            {
                PlayerStore.Instance.AddDirectSellingItemToTable(ExpansionIds.SeedId);
            }
        }
    }
}
