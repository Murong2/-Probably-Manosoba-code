using HarmonyLib;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>每帧轮询 F3/F4/F5/F6（开在 StoreUIManager.Update 的最前面）。</summary>
    [HarmonyPatch(typeof(StoreUIManager), "Update")]
    internal static class StoreUIManagerUpdatePatch
    {
        private static void Prefix()
        {
            QueueTester.Tick();
        }
    }

    /// <summary>SpriteDict 重建字典后，重新把我们的立绘塞回去。</summary>
    [HarmonyPatch(typeof(SpriteDict), "InitializeDictionary")]
    internal static class SpriteDictInitializePatch
    {
        private static void Postfix()
        {
            CharacterSprites.EnsureInjected();
        }
    }

    /// <summary>
    /// 【魔女礼赠】是模组自定义的物品类型，游戏的本地化表里没有 type_witch_gift，
    /// 这里给类型名补个中文显示（物品提示框里会显示成 [魔女礼赠]）。
    /// </summary>
    /// <summary>原版逻辑：非游客阵营的顾客会拒收带 LUXURY_ITEM 标签的水。模组顾客照买。</summary>
    [HarmonyPatch(typeof(StoreClient), "IsRefusingLuxuryItem")]
    internal static class IsRefusingLuxuryItemPatch
    {
        private static void Postfix(StoreClient __instance, ref bool __result)
        {
            if (__result && ModEntry.IsOurClient(__instance))
            {
                __result = false;
            }
        }
    }

    [HarmonyPatch(typeof(TypeHelper), "GetTypeDisplayName")]
    internal static class TypeDisplayNamePatch
    {
        private static void Postfix(string typeConst, ref string __result)
        {
            if (typeConst == WitchItems.GiftType)
            {
                __result = WitchItems.GiftTypeLabel;
            }
            else if (typeConst == JailItems.JailType)
            {
                __result = JailItems.TypeLabel;
            }
            else if (typeConst == ExpansionIds.SpecialArtType)
            {
                __result = ExpansionIds.SpecialArtTypeLabel;
            }
            else
            {
                // 装置特征标签（ART_*）：顾客需求、谈判标签芯片都会走这里显示
                string tagName = ExpansionIds.TryDemandName(typeConst);
                if (tagName != null)
                {
                    __result = tagName;
                }
            }
        }
    }

    /// <summary>顾客被叫到柜台时（PlayerStore.GetNextClient 调用 TrackClientVisit）推进剧情节点。</summary>
    [HarmonyPatch(typeof(StoreClientManager), "TrackClientVisit")]
    internal static class TrackClientVisitPatch
    {
        private static void Prefix(StoreClient storeClient)
        {
            StoryProgress.OnClientVisited(storeClient);
        }
    }

    /// <summary>
    /// 交易完成后的收尾台词。原版会播放通用的“还有别的事吗？/就这些吗？”，
    /// 我们自己的顾客改成：不追问，交易全部完成时接该角色自己的结束语。
    /// </summary>
    [HarmonyPatch(typeof(StoreClient), "OnDealAccepted")]
    internal static class OnDealAcceptedPatch
    {
        private static bool Prefix(StoreClient __instance, Dialogue hostLine)
        {
            if (!ModEntry.IsOurClient(__instance))
            {
                return true;
            }

            StoreClientInstance instance =
                PlayerStore.Instance != null ? PlayerStore.Instance.currentClientInstance : null;
            if (instance == null)
            {
                return false;
            }

            // 索要/捐赠节点：无论走到哪条路径，都不允许游戏播成交反应/结束语。
            if (StoryProgress.CurrentClientHasRequirement())
            {
                return false;
            }

            Dialogue completion = RandomContent.TryConsumeCompletion(__instance);
            if (completion != null)
            {
                if (hostLine != null)
                {
                    hostLine.SetNextDialogue(completion);
                }
                else if (DialogUIManager.Instance != null)
                {
                    DialogUIManager.Instance.StartDialogue(completion);
                }
                return false;
            }

            Dialogue done = __instance.allDoneDialogue;
            bool businessDone = StoreClientInstance.IsClientBusinessDone(instance);

            // 收购类：预算用完 = 交易完成 -> 播结束语（有的话）然后离店；
            // 预算还有 -> 什么都不做，顾客留在柜台继续买（用户 m01591 规则 3）。
            if (businessDone)
            {
                if (done != null)
                {
                    if (hostLine != null)
                    {
                        hostLine.SetNextDialogue(done);
                    }
                    else if (DialogUIManager.Instance != null)
                    {
                        DialogUIManager.Instance.StartDialogue(done);
                    }
                }
                else if (PlayerStore.Instance != null)
                {
                    PlayerStore.Instance.DismissCurrentClient(callNextWhenPossible: false);
                }
            }

            return false;
        }
    }

    /// <summary>
    /// 捐赠（0 信用点成交）：预算为 0 时原版 CanSellThisItem 会拒绝任何物品，
    /// 对我们的捐赠顾客直接放行（物品是否合格由 Requirement 自己判断）。
    /// </summary>
    [HarmonyPatch(typeof(PlayerStore), "CanSellThisItem")]
    internal static class CanSellThisItemPatch
    {
        private static bool Prefix(GameItem gameItem, ref bool __result)
        {
            StoreClient client = StoreProgressHelper.CurrentBlueprint();
            if (client == null || !StoryProgress.IsRequirementClient(client))
            {
                return true;
            }
            Requirement requirement = StoryProgress.ActiveRequirementFor(client);
            if (requirement == null || !requirement.Donation)
            {
                return true;
            }
            if (!requirement.Accepts(gameItem))
            {
                return true;
            }
            __result = true;
            return false;
        }
    }

    /// <summary>卖出物品后给索要/捐赠与随机支线累计进度。</summary>
    [HarmonyPatch(typeof(PlayerStore), "SellItem")]
    internal static class SellItemPatch
    {
        private static long _startTicks;

        private static void Prefix(ref long __state)
        {
            _startTicks = System.Diagnostics.Stopwatch.GetTimestamp();
            __state = PlayerStore.Instance != null ? PlayerStore.Instance.GetCash() : 0L;
        }

        private static void Postfix(GameItem item, long __state)
        {
            long ms = (System.Diagnostics.Stopwatch.GetTimestamp() - _startTicks) * 1000L / System.Diagnostics.Stopwatch.Frequency;
            if (ms >= 150L)
            {
                ModEntry.Log.Warning($"[诊断] 出售单件耗时 {ms} ms（{item?.identifier}）");
            }
            if (item == null)
            {
                return;
            }
            // 出售瞬间物品已被标记为非己方所有，GetNegociatedValue 可能已经归零；
            // 用「身上现金的增量」作为这件货真正卖出的价钱，金额类验收才数得准。
            long after = PlayerStore.Instance != null ? PlayerStore.Instance.GetCash() : 0L;
            long paid = after - __state;
            if (paid <= 0L)
            {
                paid = (long)item.GetNegociatedValue();
            }
            RandomContent.OnItemTraded(item, paid, playerSold: true);
        }
    }

    /// <summary>诊断：摆货很慢时记录，便于定位卡顿。</summary>
    // 注意：PlayerStore.AddDirectSellingItemToTable 在游戏里有多个重载，
    // 不写死参数类型时 Harmony 会抛 AmbiguousMatchException 导致整个模组加载失败，
    // 所以这里不做补丁，改用 RandomContent 内的排队与诊断日志。

    /// <summary>
    /// 从顾客那里买入物品后：给“收购类支线”累计进度；
    /// 27 号的奈叶香买走一个空瓶时，照原版屯水者的做法再补一个同款瓶
    /// （合并成一个补丁，少一次 Harmony 调用）。
    /// </summary>
    [HarmonyPatch(typeof(PlayerStore), "BuyItem")]
    internal static class BuyItemPatch
    {
        private static void Postfix(GameItem item)
        {
            if (item == null)
            {
                return;
            }
            PlayerStore store = PlayerStore.Instance;
            if (store == null || store.currentClientInstance == null)
            {
                return;
            }
            StoreClient client = store.currentClientInstance.GetClientBlueprint();
            if (client == null || !ModEntry.IsOurClient(client) || client.isBusinessComplete)
            {
                return;
            }
            string id = item.identifier;
            if (id == "water_jug" || id == "large_bottled_water")
            {
                store.AddDirectSellingItemToTable(id);
            }
        }
    }

    /// <summary>
    /// 玩家买进物品的唯一入口（BuyItem / BuyMultipleItem / 批发 OnWholesaleClick 最终都走这里）。
    /// 支线进度与主线索要都挂在这里，避免「点批发绕过进度」的问题。
    /// </summary>
    [HarmonyPatch(typeof(PlayerStore), "OnItemBought")]
    internal static class OnItemBoughtPatch
    {
        private static void Postfix(GameItem gameItem, int cost)
        {
            if (gameItem == null)
            {
                return;
            }
            RandomContent.OnItemTraded(gameItem, cost, playerSold: false);
        }
    }

    /// <summary>保安把人带走（逮捕/枪击后续）时的兜底触发。</summary>
    [HarmonyPatch(typeof(StoreUIManager), "OnArrestDialoguePlayed")]
    internal static class ArrestDialoguePlayedPatch
    {
        private static void Prefix()
        {
            PlayerStore store = PlayerStore.Instance;
            StoreClient client = store != null && store.currentClientInstance != null
                ? store.currentClientInstance.GetClientBlueprint()
                : null;
            StoryProgress.OnPlayerRemovedOurClient(client);
        }
    }

    /// <summary>通过“检查赃物”直接逮捕时也要触发「剧情终止」。</summary>
    [HarmonyPatch(typeof(PlayerStore), "ArrestCurrentClientForStolenGoods")]
    internal static class ArrestCurrentClientPatch
    {
        private static void Postfix(bool __result)
        {
            if (!__result)
            {
                return;
            }
            PlayerStore store = PlayerStore.Instance;
            StoreClient client = store != null && store.currentClientInstance != null
                ? store.currentClientInstance.GetClientBlueprint()
                : null;
            StoryProgress.OnPlayerRemovedOurClient(client);
        }
    }

    /// <summary>索要/捐赠没满足就想让顾客离店时：先播「未完成」那句，再遣散。</summary>
    [HarmonyPatch(typeof(PlayerStore), "DismissCurrentClient")]
    internal static class DismissCurrentClientPatch
    {
        private static bool Prefix()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null || store.currentClientInstance == null)
            {
                return true;
            }
            StoreClient client = store.currentClientInstance.GetClientBlueprint();
            if (client == null)
            {
                return true;
            }
            // 玩家刚把她打死/抓走：跳过剧情遣散逻辑，按原版流程直接消失。
            if (StoryProgress.ConsumePlayerRemovedClient(client))
            {
                return true;
            }
            if (StoryProgress.TryBeginBellFarewell(client))
            {
                return false;
            }
            if (StoryProgress.TryBeginRequirementFarewell(client))
            {
                return false;
            }
            StoryProgress.OnClientDismissed(client);
            LoreNPCs.OnClientDismissed(client);
            return true;
        }
    }

    /// <summary>
    /// 关店结束时如果柜台还站着剧情顾客，原版只清空队列、不遣散柜台，
    /// 于是同一个人第二天还在，节点永远推进不了。这里在 EndDay 后补一次遣散。
    /// </summary>
    [HarmonyPatch(typeof(PlayerStore), "EndDay")]
    internal static class EndDayPatch
    {
        private static void Postfix(PlayerStore __instance)
        {
            if (__instance == null || __instance.currentClientInstance == null)
            {
                return;
            }
            StoreClient blueprint = __instance.currentClientInstance.GetClientBlueprint();
            bool isStory = blueprint != null && blueprint.identifier != null
                && blueprint.identifier.StartsWith("witch_story_", System.StringComparison.Ordinal);
            bool isLoreNpc = LoreNPCs.IdOfClient(blueprint) != null;
            if (!isStory && !isLoreNpc)
            {
                return;
            }
            StoryKit.Log("[剧情] 关店时柜台仍有 " + blueprint.identifier + "，按离店处理。");
            if (StoreUIManager.Instance != null)
            {
                StoreUIManager.Instance.HideClient();
            }
            StoryProgress.SuppressFarewell = true;
            try
            {
                __instance.DismissCurrentClient(callNextWhenPossible: false);
            }
            finally
            {
                StoryProgress.SuppressFarewell = false;
            }
        }
    }


    /// <summary>
    /// 排查「睡觉后卡在正在保存」用的日志补丁：只在关键节点打日志，不改变任何行为。
    /// </summary>
    [HarmonyPatch(typeof(EndOfDayUIManager), "OnEndDayButtonClick")]
    internal static class SleepDiagnosticsPatch
    {
        private static void Prefix()
        {
            StoryKit.Log("[存档] 点了睡觉（第 " + StoryProgress.Day + " 天）");
        }
    }

    [HarmonyPatch(typeof(PlayerStore), "EndNight")]
    internal static class EndNightDiagnosticsPatch
    {
        private static void Prefix()
        {
            StoryKit.Log("[存档] EndNight 开始");
        }

        private static void Postfix()
        {
            StoryKit.Log("[存档] EndNight 结束");
        }
    }

    [HarmonyPatch(typeof(PlayerStore), "BeginDay")]
    internal static class BeginDayDiagnosticsPatch
    {
        private static void Prefix()
        {
            StoryKit.Log("[存档] BeginDay 开始");
        }

        private static void Postfix()
        {
            StoryKit.Log("[存档] BeginDay 结束");
        }
    }

    [HarmonyPatch(typeof(PlayerStore), "SaveGame")]
    internal static class SaveGameDiagnosticsPatch
    {
        private static void Prefix()
        {
            StoryKit.Log("[存档] SaveGame 开始（第 " + StoryProgress.Day + " 天）");
        }

        private static void Postfix()
        {
            StoryKit.Log("[存档] SaveGame 结束");
        }
    }

    internal static class StoreProgressHelper
    {
        internal static StoreClient CurrentBlueprint()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null || store.currentClientInstance == null)
            {
                return null;
            }
            return store.currentClientInstance.GetClientBlueprint();
        }
    }


    /// <summary>
    /// 水培机用「收获物 id + _p」去原版图集里找生长贴图，模组物品当然找不到。
    /// 这里在取图集贴图的最底层拦截，换成模组自带的 art_wood_p / art_wood_p2。
    /// </summary>
    [HarmonyPatch(typeof(RenderHandler), "LoadFromAtlasRaw")]
    internal static class HydroponicSpritePatch
    {
        private static bool Prefix(string atlasPath, string name, ref Sprite __result)
        {
            if (!string.Equals(atlasPath, "Items/items_hydroponic_plant", System.StringComparison.Ordinal)
                || string.IsNullOrEmpty(name)
                || !name.StartsWith("art_wood", System.StringComparison.Ordinal))
            {
                return true;
            }
            Sprite sprite = ExpansionHydro.GetModSprite(name);
            if (sprite == null)
            {
                return true;
            }
            __result = sprite;
            return false;
        }
    }

    /// <summary>普通拾荒客摆货时，固定 25% 概率多带 1 份木材（要付钱）。</summary>
    [HarmonyPatch(typeof(StoreClientList), "AddScavGeneralStock")]
    internal static class ScavWoodPatch
    {
        private static void Postfix()
        {
            ExpansionLoot.TryAddScavWood();
        }
    }

    /// <summary>被材料吸引的卖家摆货时，按声望加权的概率多带 1 份木材（要付钱）。</summary>
    [HarmonyPatch(typeof(StoreClientListSupplier), "AddScavMaterialStock")]
    internal static class MaterialSellerWoodPatch
    {
        private static void Postfix()
        {
            ExpansionLoot.TryAddMaterialSellerWood();
        }
    }

    /// <summary>退休农夫谈完话后，固定多摆 2 份小型树种。</summary>
    [HarmonyPatch(typeof(StoreClientListSpec), "CreateRetiredFarmer")]
    internal static class FarmerSeedPatch
    {
        private static void Postfix(StoreClient __result)
        {
            if (__result == null || __result.mainDialogue == null)
            {
                return;
            }
            System.Action original = __result.mainDialogue.endAction;
            __result.mainDialogue.endAction = () =>
            {
                if (original != null)
                {
                    original();
                }
                ExpansionLoot.AddFarmerSeeds();
            };
        }
    }

    /// <summary>诊断：打印剧情顾客的每一句对话，定位“成交后仍在说话”的来源。</summary>
    [HarmonyPatch(typeof(DialogUIManager), "StartDialogue")]
    internal static class DialogueTracePatch
    {
        private static void Prefix(Dialogue dialogue)
        {
            try
            {
                PlayerStore store = PlayerStore.Instance;
                StoreClient client = store != null && store.currentClientInstance != null
                    ? store.currentClientInstance.GetClientBlueprint()
                    : null;
                if (client == null || !ModEntry.IsOurClient(client) || dialogue == null)
                {
                    return;
                }
                string text = dialogue.plainText;
                if (string.IsNullOrEmpty(text))
                {
                    return;
                }
                if (text.Length > 80)
                {
                    text = text.Substring(0, 80);
                }
                ModEntry.Log.Log("[对话] " + client.displayName + "：" + text);
            }
            catch
            {
            }
        }
    }

    /// <summary>
    /// 电话簿里「艺术联络人」的名字：游戏用 GetLocalizedDisplayName() 去 ClientName 表查 locID，
    /// 模组表里没有这个键，会显示成 translation error。这里对自家 locID 直接返回字面量。
    /// </summary>
    [HarmonyPatch(typeof(StorePhoneClient), "GetLocalizedDisplayName")]
    internal static class PhoneContactNamePatch
    {
        private static void Postfix(StorePhoneClient __instance, ref string __result)
        {
            if (__instance == null || __instance.locID == null)
            {
                return;
            }
            if (__instance.locID == ExpansionPhone.ContactLocId)
            {
                __result = ExpansionPhone.ContactName;
            }
        }
    }


}
