using System;
using HarmonyLib;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：组装器的材料升级接线（照冰箱 / RAS / 电流转换器的做法）。
    /// - 拖动电子元件到组装器上：耗电等级 +1（最多 4 级），消耗一份电子元件；
    /// - 锻造器耗电固定 2，不参与升级（它的输入槽本来就能放电子元件）。
    ///
    /// 为什么不用「替换电子元件自己的 canThisTargetItemFunc」那套：
    /// 原版 <see cref="ModuleHelper.CanElectronicPartTarget"/> 对我们的机器返回 false，
    /// 而 <c>GameItem.CanTarget</c> 把各个判定用「AND 归约」合并，
    /// 只要原版那一路给出 false，机器这一侧再加多少 true 都会被否掉。
    /// 所以这里直接在 <c>GameItem</c> 的判定/执行入口上补一条，绕开委托合并的语义。
    /// </summary>
    internal static class ExpansionUpgrades
    {
        private const string ElectronicId = "common_electronic";
        private const int MachineStockChance = 50;

        internal static bool IsElectronic(GameItem item)
        {
            return item != null && item.identifier == ElectronicId;
        }

        /// <summary>「电子元件 → 组装器」这一种组合。</summary>
        internal static bool IsUpgradePair(GameItem source, GameItem target)
        {
            return IsElectronic(source) && ExpansionMachines.CanUpgradePower(target);
        }

        internal static void PerformUpgrade(GameItem source, GameItem target)
        {
            if (!IsUpgradePair(source, target))
            {
                return;
            }
            ExpansionMachines.UpgradePower(target, source);
        }

        /// <summary>博士的货单：只在他来玩家店里时补两台机器，各 50%。</summary>
        internal static void AddMachinesToInventorStock(bool isVisitingPlayerStore)
        {
            if (!isVisitingPlayerStore || !ExpansionContent.ServiceBought)
            {
                return;
            }
            if (RNG.Roll(MachineStockChance))
            {
                PlayerStore.Instance.AddDirectSellingItemToTable(ExpansionIds.ForgeId);
            }
            if (RNG.Roll(MachineStockChance))
            {
                PlayerStore.Instance.AddDirectSellingItemToTable(ExpansionIds.AssemblerId);
            }
        }
    }

    /// <summary>拖拽时先问 MayTarget，决定光标是否变红。</summary>
    [HarmonyPatch(typeof(GameItem), "MayTarget")]
    internal static class ArtMachineMayTargetPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem __instance, GameItem targetItem, ref bool __result)
        {
            if (__result)
            {
                return;
            }
            try
            {
                if (ExpansionUpgrades.IsUpgradePair(__instance, targetItem))
                {
                    __result = true;
                }
            }
            catch (Exception ex)
            {
                StoryKit.Log("[拓展] MayTarget 补判失败：" + ex.Message);
            }
        }
    }

    /// <summary>松手前再问一次 CanTarget。</summary>
    [HarmonyPatch(typeof(GameItem), "CanTarget")]
    internal static class ArtMachineCanTargetPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem __instance, GameItem targetItem, ref bool __result)
        {
            if (__result)
            {
                return;
            }
            try
            {
                if (ExpansionUpgrades.IsUpgradePair(__instance, targetItem))
                {
                    __result = true;
                }
            }
            catch (Exception ex)
            {
                StoryKit.Log("[拓展] CanTarget 补判失败：" + ex.Message);
            }
        }
    }

    /// <summary>真正执行时接管：消耗一份电子元件并升级，跳过原版那套（它只会返回失败）。</summary>
    [HarmonyPatch(typeof(GameItem), "Target")]
    internal static class ArtMachineTargetPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(GameItem __instance, GameItem targetItem)
        {
            try
            {
                if (!ExpansionUpgrades.IsUpgradePair(__instance, targetItem))
                {
                    return true;
                }
                ExpansionUpgrades.PerformUpgrade(__instance, targetItem);
                return false;
            }
            catch (Exception ex)
            {
                StoryKit.Log("[拓展] 组装器升级执行失败：" + ex.Message);
                return true;
            }
        }
    }

    /// <summary>博士来店里时的额外货单（原版方法不暴露回调，这里补一个后置）。</summary>
    [HarmonyPatch(typeof(StoreClientList), "PlaceInventorInventory")]
    internal static class InventorStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(bool isVisitingPlayerStore)
        {
            try
            {
                ExpansionUpgrades.AddMachinesToInventorStock(isVisitingPlayerStore);
            }
            catch (Exception ex)
            {
                StoryKit.Log("[拓展] 博士货单补货失败：" + ex.Message);
            }
        }
    }
}
