using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 剧情进度状态机。
    ///
    /// 存档字段（PlayerStore.modData）：
    ///   story_next   下一个要触发的节点（0 = 主线结束）
    ///   story_due    该节点最早可出现的绝对天数
    ///   branch6      节点 6 的选择：1 = 走主线，2 = 只开随机内容，3 = 全部关闭
    ///   branch13     节点 13 的选择："weapons" / "magic" / "night" / "later"
    ///   branch15     节点 15 的选择："ok" / "d"
    ///   night_payoff 夜间打点：1 = 已付过钱，等待第二天完成
    ///   main_done    主线是否已结束
    ///   req_*        索要/捐赠进度
    /// </summary>
    internal static class StoryProgress
    {
        private const string KeyNext = "story_next";
        private const string KeyDue = "story_due";
        private const string KeyBranch6 = "branch6";
        private const string KeyBranch13 = "branch13";
        private const string KeyBranch15 = "branch15";
        private const string KeyNightPayoff = "night_payoff";
        private const string KeyNightDay = "night_payoff_day";
        private const string KeyMainDone = "main_done";

        private static readonly Dictionary<int, Requirement> ActiveRequirements = new Dictionary<int, Requirement>();

        /// <summary>F4 调试跳节点时置位，避免遣散旧顾客又触发一次推进。</summary>
        private static bool _debugJumping;

        /// <summary>正在播「未完成」的告别台词时，别让遣散流程再进一次。</summary>
        private static int _farewellNode;
        private static int _farewellFrame;

        /// <summary>关店自动遣散时不播告别台词（玩家没在店里）。</summary>
        internal static bool SuppressFarewell;

        internal static void RegisterRequirement(Requirement requirement)
        {
            if (requirement != null)
            {
                ActiveRequirements[requirement.Node] = requirement;
            }
        }

        internal static int Day
        {
            get { return StoreStation.GetDayCounter(); }
        }

        private static int GetInt(string key, int fallback)
        {
            if (PlayerStore.Instance == null)
            {
                return fallback;
            }
            return ModHelper.GetModDataInt(ModEntry.ModId, key, fallback);
        }

        private static void SetInt(string key, int value)
        {
            if (PlayerStore.Instance != null)
            {
                ModHelper.SetModDataInt(ModEntry.ModId, key, value);
            }
        }

        private static string GetString(string key)
        {
            if (PlayerStore.Instance == null)
            {
                return null;
            }
            return ModHelper.GetModData(ModEntry.ModId, key, null);
        }

        private static void SetString(string key, string value)
        {
            if (PlayerStore.Instance != null)
            {
                ModHelper.SetModData(ModEntry.ModId, key, value);
            }
        }

        internal static int NextNode
        {
            get
            {
                int value = GetInt(KeyNext, 0);
                return value;
            }
        }

        internal static int DueDay
        {
            get { return GetInt(KeyDue, 0); }
        }

        private static void Schedule(int node, int dueDay)
        {
            int previous = NextNode;
            SetInt(KeyNext, node);
            SetInt(KeyDue, dueDay);
            if (previous != node)
            {
                StoryKit.Log("[剧情] 节点推进 " + previous + " -> " + node
                    + "（" + StoryNodes.TitleOf(node) + "），最早第 " + dueDay + " 天");
            }
        }

        /// <summary>存档里根本没有剧情状态时，从第 1 个节点开始。</summary>
        internal static void EnsureInitialized()
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            // 注意：modData 的键会被 ModHelper 加上 "witch_visitors:" 前缀，
            // 所以这里不能用 modData.ContainsKey("story_next") 判断（永远为 false，
            // 会导致每次开店都把进度重置回节点 1，表现就是同一个人天天来访）。
            if (GetInt(KeyNext, -1) < 0)
            {
                Schedule(1, StoryNodes.Days[0]);
                SetInt(KeyMainDone, 0);
            }
        }

        internal static bool IsMainDone
        {
            get { return GetInt(KeyMainDone, 0) == 1; }
        }

        // ================================================================ 每日检查

        /// <summary>每次开店时调用：判断当前节点是否该入队。</summary>
        internal static void CheckScheduledVisit()
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            EnsureInitialized();
            OnDayStarted();

            TryPromoteAlt();
            CheckReward();

            int next = NextNode;
            if (next <= 0)
            {
                return;
            }
            if (Day < DueDay)
            {
                return;
            }
            TryTriggerNode(next);
        }

        internal static void TryTriggerNode(int node)
        {
            if (node <= 0)
            {
                return;
            }
            if (IsQueued(node))
            {
                StoryKit.Log("[剧情] 节点 " + node + " 已在队列中，跳过入队。");
                return;
            }
            if (node == StoryPart2.N29)
            {
                RandomContent.SkipOwnerToday = "hiro";
            }
            StoreClient client = StoryNodes.Create(node);
            if (client == null)
            {
                return;
            }
            StoreClientManager manager = PlayerStore.Instance.storeClientManager;
            manager.clientStack.Insert(0, client);
            manager.TrackClient(client);
            if (node != StoryPart2.NReward)
            {
                RandomContent.OccupyOwner(StoryNodes.OwnerOf(node));
            }
            StoryKit.Log("[剧情] 节点 " + node + "（" + StoryNodes.TitleOf(node) + "）已入队，第 " + Day + " 天，最早第 " + DueDay + " 天");
        }

        /// <summary>F7：把当前剧情状态显示在字幕上，便于排查。</summary>
internal static void ShowStatus()
        {
            StoreClientManager manager = PlayerStore.Instance != null ? PlayerStore.Instance.storeClientManager : null;
            int queued = 0;
            if (manager != null && manager.clientStack != null)
            {
                queued = manager.clientStack.Count(c => c != null && c.identifier != null
                    && c.identifier.StartsWith("witch_story_", StringComparison.Ordinal));
            }
            string counter = "无";
            if (PlayerStore.Instance != null && PlayerStore.Instance.currentClientInstance != null)
            {
                StoreClient current = PlayerStore.Instance.currentClientInstance.GetClientBlueprint();
                if (current != null)
                {
                    counter = current.identifier + " / " + current.displayName;
                }
            }
            int next = NextNode;
            string text = "剧情状态：第 " + Day + " 天，下一节点 " + next
                + (next > 0 ? "（" + StoryNodes.TitleOf(next) + "）" : "（已结束）")
                + "，最早第 " + DueDay + " 天，队列中剧情顾客 " + queued + " 人，柜台 " + counter;
            StoryKit.Notify(text);
            StoryKit.Log("[剧情] " + text);
        }

        private static bool IsQueued(int node)
        {
            StoreClientManager manager = PlayerStore.Instance != null ? PlayerStore.Instance.storeClientManager : null;
            if (manager == null || manager.clientStack == null)
            {
                return false;
            }
            string id = StoryNodes.IdentifierOf(node);
            return manager.clientStack.Any(c => c != null && c.identifier == id);
        }

        internal static bool IsRequirementClient(StoreClient client)
        {
            return client != null && ActiveRequirements.ContainsKey(NodeOfClient(client));
        }

        internal static Requirement ActiveRequirementFor(StoreClient client)
        {
            if (client == null)
            {
                return null;
            }
            ActiveRequirements.TryGetValue(NodeOfClient(client), out Requirement requirement);
            return requirement;
        }

        internal static int NodeOfClient(StoreClient client)
        {
            if (client == null || client.identifier == null || !client.identifier.StartsWith("witch_story_"))
            {
                return 0;
            }
            string[] parts = client.identifier.Split('_');
            if (parts.Length < 4)
            {
                return 0;
            }
            int.TryParse(parts[2], out int node);
            return node;
        }

        /// <summary>当前接待中的顾客对应的剧情节点（没有则 0）。</summary>
        internal static int CurrentClientNode()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null || store.currentClientInstance == null)
            {
                return 0;
            }
            StoreClient blueprint = store.currentClientInstance.GetClientBlueprint();
            return NodeOfClient(blueprint);
        }

        /// <summary>顾客被叫到柜台时调用（只负责“要求已满足但还挂着”的兜底推进）。</summary>
        internal static void OnClientVisited(StoreClient client)
        {
            int node = NodeOfClient(client);
            if (node <= 0 || node != NextNode)
            {
                return;
            }
            if (node == StoryPart2.N21A && GetInt("block_211", 0) == 1)
            {
                StoryKit.Log("[剧情] 20.1 已先完成，21.1 作废。");
                return;
            }
            // 注意：这里要看“件数 + 金额”两个条件，不能只看件数。
            // 只看件数会让【27】这种“只要一件、但要 1800 信用点”的节点在第二次到访时
            // 直接判完成（第一次留下的 1 件计数会一直存在）。
            if (ActiveRequirements.TryGetValue(node, out Requirement requirement)
                && (requirement.Completed || IsRequirementSatisfied(requirement)))
            {
                CompleteRequirement(requirement);
            }
        }

        /// <summary>
        /// 顾客离店时推进剧情。普通节点（收购/对话）离店即完成；
        /// 索要/捐赠节点未满足则记下“几天后再来”；选项节点没选完则次日重来。
        /// 这样不会再出现“卡在同一个没有要求的节点”的死循环。
        /// </summary>
        internal static void OnClientDismissed(StoreClient client)
        {
            if (_debugJumping)
            {
                return;
            }
            int node = NodeOfClient(client);
            if (node == StoryPart2.NReward)
            {
                CompleteRewardCycle();
                return;
            }
            if (node <= 0 || node != NextNode)
            {
                return;
            }
            if (ActiveRequirements.TryGetValue(node, out Requirement requirement))
            {
                if (requirement.Completed || IsRequirementSatisfied(requirement))
                {
                    CompleteRequirement(requirement);
                    return;
                }
                if (requirement.AdvanceAnyway)
                {
                    // 剧本 17 这类“没凑够也算过”的节点：直接往下走。
                    AdvanceNode(node);
                    return;
                }
                if (node == StoryNodes.NodeBleed)
                {
                    // 15.1 没完成捐赠 → 第二天进 BE1，不再循环。
                    Schedule(StoryNodes.NodeBadEnd, Day + 1);
                    return;
                }
                SetInt(requirement.KeyOf("count"), GetRequirementCount(requirement));
                ScheduleRevisit(node, requirement.RevisitDays);
                return;
            }
            if (node == 6 || node == 13 || node == 15)
            {
                // 选项节点：没做出选择就离开，第二天再来。
                ScheduleRevisit(node, 1);
                return;
            }
            AdvanceNode(node);
        }

        private static void AdvanceNode(int node)
        {
            switch (node)
            {
                case 1: ScheduleNext(node, 2); break;
                case 2: ScheduleNext(node, 3); break;
                case 3: ScheduleNext(node, 4); break;
                case 4: ScheduleNext(node, 5); break;
                case 5: ScheduleNext(node, 6); break;
                case 7: ScheduleNext(node, 8); break;
                case 8: ScheduleNext(node, 9); break;
                case 9: ScheduleNext(node, 10); break;
                case 10:
                    // 剧本【10】备注：完成后开启随机顾客（诺亚/安安/汉娜/梅露露/奈叶香）
                    // 以及 7 条随机支线（S5 S6 S7 S8 S9 S10 S12）。与对话里的回调共用同一实现。
                    RandomContent.OnNode10Done();
                    MysteryScavenger.ScheduleFirst();
                    ScheduleNext(node, 11);
                    break;
                case 11: ScheduleNext(node, 12); break;
                case 12: ScheduleNext(node, 13); break;
                case 14:
                    // 剧本【14】备注：该节点完成后关闭随机顾客与随机支线。与对话里的回调共用同一实现。
                    RandomContent.OnNode14Done();
                    ScheduleNext(node, 15);
                    break;
                case 16:
                    // 第一部分结尾：接着进入第二部分的第 17 节点（剧本里“第 40 天”）。
                    ScheduleIn(StoryPart2.N17, 2);
                    break;
                case StoryNodes.NodeBadEnd:
                    RandomContent.SetCustomersByStory(false);
                    RandomContent.SetQuestsByStory(false);
                    EndMain(keepSide: false);
                    break;
                default:
                    if (StoryPart2.Owns(node))
                    {
                        Part2Advance(node);
                    }
                    break;
            }
        }

        // ================================================================ part2（17–31）推进

        private static void ScheduleIn(int next, int days)
        {
            int due = Mathf.Max(Day + Mathf.Max(1, days), StoryNodes.EarliestDay(next));
            Schedule(next, due);
        }

        private const string KeyAltNext = "alt_next";
        private const string KeyAltDue = "alt_due";
        private const string KeyRewardNext = "reward_next";
        private const string KeyRewardOwner = "reward_owner";

        private static void ScheduleAlt(int node, int due)
        {
            SetInt(KeyAltNext, node);
            SetInt(KeyAltDue, due);
            StoryKit.Log("[剧情] 备选节点 " + node + "（" + StoryNodes.TitleOf(node) + "）排在最早第 " + due + " 天");
        }

        private static void ClearAlt()
        {
            SetInt(KeyAltNext, 0);
            SetInt(KeyAltDue, 0);
        }

        /// <summary>备选节点到点、而主线还停在它的“对方”节点时，切换到备选支路。</summary>
        private static void TryPromoteAlt()
        {
            int alt = GetInt(KeyAltNext, 0);
            if (alt <= 0)
            {
                return;
            }
            int due = GetInt(KeyAltDue, 0);
            if (Day < due)
            {
                return;
            }
            int next = NextNode;
            if (alt == StoryPart2.N20A && (next == StoryPart2.N21A || next == StoryPart2.N21B))
            {
                StoryKit.Log("[剧情] 备选节点 20.1 到期（第 " + due + " 天），追加到今日队列。");
                ClearAlt();
                TryTriggerNode(alt);
            }
        }

        private static void Part2Advance(int node)
        {
            switch (node)
            {
                case StoryPart2.N17:
                    RandomContent.SetCustomerSet(RandomContent.CustomerSet.Node17Five);
                    RandomContent.SetQuestFilter(RandomContent.QuestFilter.Node10Seven);
                    RandomContent.SetCustomersByStory(true);
                    RandomContent.SetQuestsByStory(true);
                    ScheduleIn(StoryPart2.N18, 2);
                    break;
                case StoryPart2.N18: ScheduleIn(StoryPart2.N19, 3); break;
                case StoryPart2.N19: ScheduleIn(StoryPart2.N20, 2); break;
                case StoryPart2.N20:
                    ScheduleIn(StoryPart2.N21, 1);
                    ScheduleAlt(StoryPart2.N20A, Mathf.Max(Day + 5, StoryNodes.EarliestDay(StoryPart2.N20A)));
                    break;
                case StoryPart2.N21:
                    ScheduleIn(StoryPart2.N21A, 3);
                    break;
                case StoryPart2.N21A:
                    ClearAlt();
                    ScheduleIn(StoryPart2.N21B, 2);
                    break;
                case StoryPart2.N20A:
                    // 20.1 完成：20.2，同时让 21.1 作废
                    ClearAlt();
                    SetInt("block_211", 1);
                    Schedule(StoryPart2.N20B, Mathf.Max(Day + 2, StoryNodes.EarliestDay(StoryPart2.N20B)));
                    break;
                case StoryPart2.N21B:
                    SetInt("block_211", 0);
                    ScheduleIn(StoryPart2.N23, 2);
                    break;
                case StoryPart2.N20B: ScheduleIn(StoryPart2.N23, 2); break;
                case StoryPart2.N23:
                case StoryPart2.N23A:
                case StoryPart2.N23B:
                case StoryPart2.N23C:
                    ScheduleIn(StoryPart2.N24, 2);
                    break;
                case StoryPart2.N24:
                    RandomContent.SetCustomerSet(RandomContent.CustomerSet.Node24Four);
                    RandomContent.SetQuestFilter(RandomContent.QuestFilter.Part2Seven);
                    RandomContent.SetCustomersByStory(true);
                    RandomContent.SetQuestsByStory(true);
                    ScheduleIn(StoryPart2.N25, 3);
                    break;
                case StoryPart2.N25:
                    if (string.IsNullOrEmpty(GetString("branch25")))
                    {
                        ScheduleRevisit(StoryPart2.N25, 1);
                    }
                    break;
                case StoryPart2.N25A: ScheduleIn(StoryPart2.N26, 1); break;
                case StoryPart2.N25B: ScheduleIn(StoryPart2.NBE2, 1); break;
                case StoryPart2.NBE2:
                    // BE2：留在这一侧，开放全部随机顾客与支线。
                    RandomContent.SetCustomerSet(RandomContent.CustomerSet.Global14);
                    RandomContent.SetQuestFilter(RandomContent.QuestFilter.All);
                    RandomContent.SetCustomersByStory(true);
                    RandomContent.SetQuestsByStory(true);
                    EndMain(keepSide: true);
                    break;
                case StoryPart2.N26: ScheduleIn(StoryPart2.N27, 1); break;
                case StoryPart2.N27: ScheduleIn(StoryPart2.N28, 1); break;
                case StoryPart2.N28: ScheduleIn(StoryPart2.N29, 1); break;
                case StoryPart2.N29:
                    if (Branch29 == "later")
                    {
                        Schedule(StoryPart2.N29, Mathf.Max(Day + 7, StoryNodes.EarliestDay(StoryPart2.N29)));
                    }
                    break;
                case StoryPart2.N29A:
                    RandomContent.SetCustomersByStory(false);
                    RandomContent.SetQuestsByStory(false);
                    ScheduleIn(StoryPart2.N30, 3);
                    break;
                case StoryPart2.N30:
                    if (string.IsNullOrEmpty(Branch30))
                    {
                        ScheduleRevisit(StoryPart2.N30, 1);
                    }
                    break;
                case StoryPart2.N30A: ScheduleIn(StoryPart2.NHE1, 1); break;
                case StoryPart2.N30B: ScheduleIn(StoryPart2.NHE2, 1); break;
                case StoryPart2.NHE1:
                    MysteryScavenger.Close();
                    EndMain(keepSide: true);
                    StartRewardLoop();
                    break;
                case StoryPart2.NHE2:
                    RandomContent.SetCustomerSet(RandomContent.CustomerSet.Global14);
                    RandomContent.SetQuestFilter(RandomContent.QuestFilter.All);
                    RandomContent.SetCustomersByStory(true);
                    RandomContent.SetQuestsByStory(true);
                    EndMain(keepSide: true);
                    StartRewardLoop();
                    break;
                case StoryPart2.NReward:
                    CompleteRewardCycle();
                    break;
            }
        }

        /// <summary>节点完成后按“原天数间隔”顺延：完成得晚，后续节点也整体后移。</summary>
        private static void ScheduleNext(int node, int next)
        {
            int due;
            if (node == StoryNodes.NodeBleed && next == 16)
            {
                due = Day + 2;
            }
            else if (node >= 17 || next >= 17)
            {
                int baseDay = StoryNodes.EarliestDay(next);
                int gap = Mathf.Max(1, baseDay - StoryNodes.EarliestDay(node));
                due = Mathf.Max(Day + gap, baseDay);
            }
            else
            {
                int baseDay = StoryNodes.Days[next - 1];
                int gap = Mathf.Max(1, baseDay - StoryNodes.Days[node - 1]);
                due = Mathf.Max(Day + gap, baseDay);
            }
            Schedule(next, due);
        }

        private static int DueFromDays(int node)
        {
            int day = Day + 1;
            if (node >= 1 && node <= StoryNodes.NodeCount)
            {
                return Mathf.Max(day, StoryNodes.Days[node - 1]);
            }
            if (StoryPart2.Owns(node))
            {
                return Mathf.Max(day, StoryNodes.EarliestDay(node));
            }
            return day;
        }

        private static void EndMain(bool keepSide = true)
        {
            SetInt(KeyNext, 0);
            SetInt(KeyMainDone, 1);
            StoryKit.Notify(keepSide ? "主线故事告一段落。" : "故事到此结束。");
        }

        // ================================================================ 玩家击杀 / 逮捕模组角色

        private static string _playerRemovedId;
        private static int _playerRemovedFrame;

        /// <summary>
        /// 玩家真的开火打死，或逮捕了模组添加的角色（神秘的拾荒客除外）：
        /// 主线立刻结束，随机顾客与随机支线全部关闭（之后仍可在设置里重新打开）。
        /// </summary>
        internal static void OnPlayerRemovedOurClient(StoreClient client)
        {
            if (client == null || !ModEntry.IsOurClient(client))
            {
                return;
            }
            if (!string.IsNullOrEmpty(client.identifier) && client.identifier.Contains(MysteryScavenger.Id))
            {
                return;
            }
            _playerRemovedId = client.identifier;
            _playerRemovedFrame = Time.frameCount;
            SetInt(KeyNext, 0);
            SetInt(KeyMainDone, 1);
            RandomContent.SetCustomersByPlayer(false);
            RandomContent.SetQuestsByPlayer(false);
            HintBanner.ShowStoryEnded();
            StoryKit.Log("[剧情] 玩家击杀/逮捕了模组角色 " + client.identifier + "，主线与随机内容已关闭。");
        }

        /// <summary>这次遣散是不是「玩家刚把她打死/抓走」造成的（消费一次）。</summary>
        internal static bool ConsumePlayerRemovedClient(StoreClient client)
        {
            if (client == null || string.IsNullOrEmpty(_playerRemovedId))
            {
                return false;
            }
            if (client.identifier != _playerRemovedId)
            {
                return false;
            }
            bool fresh = Time.frameCount - _playerRemovedFrame <= 1800;
            _playerRemovedId = null;
            return fresh;
        }

        // ================================================================ 节点 6 分支

        internal static void ChooseBranch6A()
        {
            SetInt(KeyBranch6, 1);
            ScheduleNext(6, 7);
        }

        internal static void ChooseBranch6B()
        {
            SetInt(KeyBranch6, 2);
            RandomContent.SetCustomersByStory(true);
            RandomContent.SetQuestsByStory(true);
            SetInt(KeyNext, 0);
            SetInt(KeyMainDone, 1);
            StoryKit.Notify("主线已关闭。");
        }

        internal static void ChooseBranch6C()
        {
            SetInt(KeyBranch6, 3);
            RandomContent.SetCustomersByStory(false);
            RandomContent.SetQuestsByStory(false);
            SetInt(KeyNext, 0);
            SetInt(KeyMainDone, 1);
            StoryKit.Notify("本模组的剧情内容已全部关闭。");
        }

        // ================================================================ 索要 / 捐赠

        /// <summary>该节点第几次到访（第一次返回 0）。</summary>
        internal static int BumpVisit(int node)
        {
            string key = "req_" + node + "_visits";
            int visits = GetInt(key, 0);
            SetInt(key, visits + 1);
            return visits;
        }

        internal static int GetRequirementCount(Requirement requirement)
        {
            if (requirement == null)
            {
                return 0;
            }
            return GetInt(requirement.KeyOf("count"), 0);
        }

        private static long GetRequirementValue(Requirement requirement)
        {
            if (requirement == null)
            {
                return 0;
            }
            return GetInt(requirement.KeyOf("value"), 0);
        }

        /// <summary>要求是否已满足：件数达标，并且（若设了金额门槛）金额也达标。</summary>
        internal static bool IsRequirementSatisfied(Requirement requirement)
        {
            if (requirement == null)
            {
                return false;
            }
            if (GetRequirementCount(requirement) < requirement.AmountCount)
            {
                return false;
            }
            if (requirement.ValueNeed > 0 && GetRequirementValue(requirement) < requirement.ValueNeed)
            {
                return false;
            }
            return true;
        }

        /// <summary>玩家卖掉一件物品时调用（在 SellItem 之后）。</summary>
        internal static void OnItemSold(GameItem item, long paid)
        {
            if (item == null || PlayerStore.Instance == null)
            {
                return;
            }
            int node = CurrentClientNode();
            if (!ActiveRequirements.TryGetValue(node, out Requirement requirement))
            {
                return;
            }
            if (!requirement.Accepts(item))
            {
                return;
            }
            if (requirement.Completed)
            {
                return;
            }
            SetInt(requirement.KeyOf("count"), GetRequirementCount(requirement) + 1);
            if (!requirement.Donation)
            {
                SetInt(requirement.KeyOf("value"), (int)(GetRequirementValue(requirement) + paid));
            }
            if (!IsRequirementSatisfied(requirement))
            {
                // 一次交付可能是多件连续结算，等这一批结算完再判断。
                _partialNode = requirement.Node;
                _partialAt = UnityEngine.Time.unscaledTime + 0.6f;
            }
            else
            {
                _partialNode = 0;
                CompleteRequirement(requirement);
            }
        }

        private static int _partialNode;
        private static float _partialAt;

        /// <summary>每帧调用：一批交付结算完后再判断要不要说「还差一点」。</summary>
        internal static void TickPendingPartial()
        {
            if (_partialNode == 0 || UnityEngine.Time.unscaledTime < _partialAt)
            {
                return;
            }
            int node = _partialNode;
            _partialNode = 0;
            if (!ActiveRequirements.TryGetValue(node, out Requirement requirement) || requirement == null || requirement.Completed)
            {
                return;
            }
            if (IsRequirementSatisfied(requirement))
            {
                return;
            }
            // 用户要求：只要这一批交完还没凑够，就播「提供一部分」。
            SayLine(requirement.PartialLine);
        }

        /// <summary>播一句顾客台词。</summary>
        private static void SayLine(string line)
        {
            if (string.IsNullOrEmpty(line) || DialogUIManager.Instance == null)
            {
                return;
            }
            Dialogue said = StoryKit.ClientLine(null, line);
            DialogUIManager.Instance.StartDialogue(said);
        }

        /// <summary>当前柜台的剧情顾客是不是“索要/捐赠”类节点（这类节点不该有任何成交反应）。</summary>
        internal static bool CurrentClientHasRequirement()
        {
            int node = CurrentClientNode();
            return node != 0 && ActiveRequirements.ContainsKey(node);
        }

        internal static void CompleteRequirement(Requirement requirement)
        {
            if (requirement == null || requirement.Completed)
            {
                return;
            }
            requirement.Completed = true;
            _partialNode = 0;
            StoryKit.Log("[剧情] 节点 " + requirement.Node + " 要求完成（件数 " + GetRequirementCount(requirement) + "/" + requirement.AmountCount
                + "，金额 " + GetRequirementValue(requirement) + "/" + requirement.ValueNeed + "）。");
            requirement.OnCompleted?.Invoke();
            switch (requirement.Node)
            {
                case 11: ScheduleNext(11, 12); break;
                case 13: ScheduleNext(13, 14); break;
                default:
                    if (StoryPart2.Owns(requirement.Node))
                    {
                        Part2Advance(requirement.Node);
                    }
                    break;
            }
        }

        /// <summary>
        /// 索要/捐赠顾客没满足要求就被遣散时：先播「未完成（或只提供一部分）」那句，再让她离店。
        /// 返回 true 表示本帧已经接管了这次遣散（调用方应跳过原版遣散）。
        /// </summary>
        internal static bool TryBeginRequirementFarewell(StoreClient client)
        {
            if (client == null || SuppressFarewell)
            {
                return false;
            }
            if (_farewellNode > 0)
            {
                // 上一次告别对话如果因为被打断而没有收尾，超过 15 秒就强制复位，避免“按铃没反应”。
                if (UnityEngine.Time.frameCount - _farewellFrame > 900)
                {
                    StoryKit.Log("[剧情] 告别对话未正常结束，已复位节点 " + _farewellNode);
                    _farewellNode = 0;
                }
                else
                {
                    return false;
                }
            }
            int node = NodeOfClient(client);
            if (node <= 0 || !ActiveRequirements.TryGetValue(node, out Requirement requirement))
            {
                return false;
            }
            bool satisfied = requirement.Completed || IsRequirementSatisfied(requirement);
            StoryKit.Log("[剧情] 按铃结算节点 " + node + "：件数 " + GetRequirementCount(requirement) + "/" + requirement.AmountCount
                + "，金额 " + GetRequirementValue(requirement) + "/" + requirement.ValueNeed
                + "，已完成=" + requirement.Completed + "，判定完成=" + satisfied);
            if (satisfied)
            {
                // 已经交够货：按铃时播完成台词再离店（当场收货用）。
                if (string.IsNullOrEmpty(requirement.DoneLine))
                {
                    StoryKit.Log("[剧情] 节点 " + node + " 没有配置完成台词，直接遣散。");
                    return false;
                }
                _farewellNode = node;
                _farewellFrame = UnityEngine.Time.frameCount;
                StoryKit.Log("[剧情] 节点 " + node + " 要求已满足，播完成台词后遣散。");
                Dialogue doneLine = StoryKit.ClientLine(null, requirement.DoneLine);
                doneLine.SetEndAction(() =>
                {
                    try
                    {
                        CompleteRequirement(requirement);
                        PlayerStore store = PlayerStore.Instance;
                        if (store != null)
                        {
                            store.DismissCurrentClient(callNextWhenPossible: false);
                        }
                    }
                    finally
                    {
                        _farewellNode = 0;
                    }
                });
                if (!DialogUIManager.Instance.StartDialogue(doneLine, forcedStart: true))
                {
                    StoryKit.Log("[剧情] 节点 " + node + " 完成台词没能开始播放，交给原版直接遣散。");
                    _farewellNode = 0;
                    return false;
                }
                return true;
            }

            // 离开时只说「还没凑够」这类收尾台词（「提供一部分」的台词在交货那一刻已经说过）。
            string line = !string.IsNullOrEmpty(requirement.NoneLine)
                ? requirement.NoneLine
                : requirement.PartialLine;
            if (string.IsNullOrEmpty(line))
            {
                return false;
            }

            _farewellNode = node;
            _farewellFrame = UnityEngine.Time.frameCount;
            StoryKit.Log("[剧情] 节点 " + node + " 要求未完成，播告别台词后再遣散。");
            Dialogue farewell = StoryKit.ClientLine(null, line);
            farewell.SetEndAction(() =>
            {
                try
                {
                    PlayerStore store = PlayerStore.Instance;
                    if (store != null)
                    {
                        store.DismissCurrentClient(callNextWhenPossible: false);
                    }
                }
                finally
                {
                    _farewellNode = 0;
                }
            });
            if (!DialogUIManager.Instance.StartDialogue(farewell, forcedStart: true))
            {
                StoryKit.Log("[剧情] 节点 " + node + " 告别台词没能开始播放，交给原版直接遣散。");
                _farewellNode = 0;
                return false;
            }
            return true;
        }

        /// <summary>节点 18 的字条：顾客进店时立刻放到柜台上，只给一次。</summary>
        internal static void GiveNode18NoteOnce()
        {
            if (GetInt("gift_handnote3", 0) != 0)
            {
                return;
            }
            SetInt("gift_handnote3", 1);
            GameItem note = StoryKit.GiveGiftItem("handnote", "手写便签", StoryPart2.NoteText);
            if (note != null)
            {
                // 便签只作为剧情道具/线索，点击不再弹出阅读界面。
                note.canActivateSlotItemFunc = null;
                note.mayActivateSlotItemFunc = null;
                note.onActivateSlotItemFunc = null;
                note.DisableTag("DOCUMENT");
                note.DisableTag("GUIDE_PAPER_TAG");
            }
        }

        internal static bool GetFlag(string key, bool fallback)
        {
            return GetInt("flag_" + key, fallback ? 1 : 0) == 1;
        }

        internal static void SetFlag(string key, bool value)
        {
            SetInt("flag_" + key, value ? 1 : 0);
        }

        private static bool _bellPlaying;

        /// <summary>节点 4（梅露露）按铃时要说的那句，放在真正遣散之前播。</summary>
        internal static bool TryBeginBellFarewell(StoreClient client)
        {
            if (_bellPlaying || client == null)
            {
                return false;
            }
            if (NodeOfClient(client) != 4 || GetInt("bell_4_played", 0) != 0)
            {
                return false;
            }
            // 货已经卖完时，原版成交流程会播这句，这里不重复。
            if (PlayerStore.Instance != null && PlayerStore.Instance.currentClientInstance != null
                && StoreClientInstance.IsClientBusinessDone(PlayerStore.Instance.currentClientInstance))
            {
                return false;
            }
            Dialogue done = client.allDoneDialogue;
            if (done == null)
            {
                return false;
            }
            SetInt("bell_4_played", 1);
            _bellPlaying = true;
            done.SetEndAction(() =>
            {
                try
                {
                    PlayerStore store = PlayerStore.Instance;
                    if (store != null)
                    {
                        store.DismissCurrentClient(callNextWhenPossible: false);
                    }
                }
                finally
                {
                    _bellPlaying = false;
                }
            });
            DialogUIManager.Instance.StartDialogue(done);
            return true;
        }

        private static void ScheduleRevisit(int node, int days)
        {
            Schedule(node, Day + Mathf.Max(1, days));
        }

        // ================================================================ 节点 13 分支

        internal static void ChooseBranch13D()
        {
            SetString(KeyBranch13, "later");
            ScheduleRevisit(13, 3);
        }

        /// <summary>已选过的节点 13 分支（"weapons" / "magic" / "night" / "later" / 空）。</summary>
        internal static string Branch13
        {
            get { return GetString(KeyBranch13); }
        }

        /// <summary>选完 A/C 分支后，把当前顾客切成收购态，让她当场收货。</summary>
        internal static void ArmBranch13(StoreClient client, Requirement requirement, string branch)
        {
            if (client == null || requirement == null)
            {
                return;
            }
            StoryKit.ArmRequirement(client, requirement);
            SetString(KeyBranch13, branch);
            StoryKit.Log("[剧情] 节点 13 分支已选：" + branch + "，顾客留在柜台收" + requirement.Key + "。");
        }

        internal static void StartNightPayoff()
        {
            SetString(KeyBranch13, "night");
            EnsureNightService();
            ScheduleRevisit(13, 3);
            StoryKit.Notify("已加入夜间服务「打发黑市打手」：勾选后扣 200 信用点，第二天完成。");
        }

        internal static void EnsureNightService()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null || store.storeService == null)
            {
                return;
            }
            if (store.storeService.Any(s => s != null && s.id == NightServiceId))
            {
                return;
            }
            store.storeService.Add(new StoreService
            {
                id = NightServiceId,
                displayName = "打发黑市打手",
                description = "花 200 信用点请人把守在门外的打手引开，今晚勾选，明早生效。",
                cost = 200,
                unlocked = true,
                introduced = true,
                isUsing = false,
                totalCooldown = 0,
                currentCooldown = 0,
                isMandatory = false,
            });
        }

        internal const string NightServiceId = "WITCH_NIGHT_PAYOFF";

        /// <summary>夜里（玩家睡觉前）检查是否勾选了我们的服务。</summary>
        internal static void OnNightlyServices()
        {
            try
            {
                PlayerStore store = PlayerStore.Instance;
                if (store == null || store.storeService == null || store.GetCash() < 200)
                {
                    return;
                }
                StoreService service = store.storeService.FirstOrDefault(s => s != null && s.id == NightServiceId);
                if (service != null && service.isUsing)
                {
                    service.isUsing = false;
                    service.unlocked = false;
                    SetInt(KeyNightPayoff, 1);
                    SetInt(KeyNightDay, Day);
                    // 此刻在睡觉过场里，UI 可能已关闭，只写日志不弹字幕。
                    StoryKit.Log("[剧情] 夜间方案已生效，明早结算。");
                }
            }
            catch (System.Exception ex)
            {
                StoryKit.Log("[剧情] 夜间服务处理异常（已忽略）：" + ex);
            }
        }

        /// <summary>天亮时结算夜间方案。</summary>
        internal static void OnDayStarted()
        {
            if (GetInt(KeyNightPayoff, 0) == 1 && Day > GetInt(KeyNightDay, 0))
            {
                SetInt(KeyNightPayoff, 0);
                if (NextNode == 13)
                {
                    ScheduleNext(13, 14);
                    StoryKit.Notify("夜间方案成功。");
                }
            }
        }

        // ================================================================ 节点 15 / 15.1 / 16

        internal static void ChooseBranch15Success()
        {
            SetString(KeyBranch15, "ok");
            Schedule(16, Day + 1);
        }

        internal static void ChooseBranch15D()
        {
            SetString(KeyBranch15, "d");
            Schedule(StoryNodes.NodeBleed, Day + 2);
        }

        internal static void ChooseBleedDonated()
        {
            Schedule(16, Day + 2);
        }

        internal static void ChooseBleedRefused()
        {
            Schedule(StoryNodes.NodeBadEnd, Day + 1);
        }

        internal static void ChooseBadEnd()
        {
            RandomContent.SetCustomersByStory(false);
            RandomContent.SetQuestsByStory(false);
            EndMain(keepSide: false);
        }

        internal static void FinishMainStory()
        {
            EndMain();
        }

        /// <summary>调试：推进到下一个节点（忽略天数）。</summary>
internal static void DebugAdvance()
        {
            EnsureInitialized();
            int node = NextNode;
            if (node <= 0)
            {
                StoryKit.Notify("主线已经结束。");
                return;
            }

            _debugJumping = true;
            try
            {
                // 清掉还没结束的模组顾客（剧情/随机顾客/支线，队列 + 柜台），否则按 F4 只会重复同一人。
                StoryKit.Log("[剧情] 调试推进：当前节点 " + node + "，第 " + Day + " 天");
                int removed = RemoveStoryClients();
                StoryKit.Log("[剧情] 调试推进：清掉 " + removed + " 位模组顾客");
                ActiveRequirements.Remove(node);

                // 当前节点直接算完成，跳到下一个节点。
                SkipNode(node);
            }
            finally
            {
                _debugJumping = false;
            }

            int next = NextNode;
            if (next <= 0)
            {
                StoryKit.Notify("主线已经结束。");
                return;
            }
            Schedule(next, 0);
            TryTriggerNode(next);
            StoryKit.Log("[剧情] 调试推进：入队节点 " + next + "，队列前三位 "
                + QueueHeadText());
            StoryKit.Notify("调试：已跳到剧情节点 " + next + "（" + StoryNodes.TitleOf(next) + "）");
        }

private static string QueueHeadText()
        {
            StoreClientManager manager = PlayerStore.Instance != null ? PlayerStore.Instance.storeClientManager : null;
            if (manager == null || manager.clientStack == null)
            {
                return "（空）";
            }
            return string.Join(", ", manager.clientStack
                .Where(c => c != null)
                .Take(3)
                .Select(c => c.identifier + "/" + c.displayName)
                .ToArray());
        }

private static void SkipNode(int node)
        {
            switch (node)
            {
                case 6: ScheduleNext(6, 7); break;
                case 13: ScheduleNext(13, 14); break;
                case 15: Schedule(16, Day + 1); break;
                case StoryNodes.NodeBleed: Schedule(16, Day + 1); break;
                case StoryNodes.NodeBadEnd:
                    MysteryScavenger.Close();
                    EndMain(keepSide: false);
                    break;
                case StoryPart2.N23: ScheduleIn(StoryPart2.N24, 1); break;
                case StoryPart2.N25: ScheduleIn(StoryPart2.N26, 1); break;
                case StoryPart2.N29: ScheduleIn(StoryPart2.N29A, 1); break;
                case StoryPart2.N30: ScheduleIn(StoryPart2.N30A, 1); break;
                default: AdvanceNode(node); break;
            }
        }


        // ================================================================ part2：分支 / 奖励 / 通用

        internal static void AddCash(int amount)
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null)
            {
                return;
            }
            store.playerCash += amount;
            StoryKit.Notify("获得 " + amount + " 信用点。");
        }

        internal static bool MeetsReputation(string zone, int min)
        {
            int value;
            switch (zone)
            {
                case "lower": value = StoreReputation.GetLLReputation(); break;
                case "upper": value = StoreReputation.GetULReputation(); break;
                case "security": value = StoreReputation.GetSecReputation(); break;
                case "blackmarket": value = StoreReputation.GetBMReputation(); break;
                case "revolution": value = StoreReputation.GetRevReputation(); break;
                default: value = 0; break;
            }
            return value >= min;
        }

        internal static void RevisitAfter(int node, int days)
        {
            ScheduleRevisit(node, days);
        }

        internal static string Branch23 { get { return GetString("branch23") ?? ""; } }

        internal static string Branch29 { get { return GetString("branch29") ?? ""; } }

        internal static string Branch30 { get { return GetString("branch30") ?? ""; } }

        /// <summary>节点 23 选完分支：记下分支，并让当前这位雪莉当场进入收货状态。</summary>
        internal static void ArmBranch23(string branch)
        {
            SetString("branch23", branch);
            if (PlayerStore.Instance == null || PlayerStore.Instance.currentClientInstance == null)
            {
                return;
            }
            StoreClient current = PlayerStore.Instance.currentClientInstance.GetClientBlueprint();
            if (current == null || NodeOfClient(current) != StoryPart2.N23)
            {
                return;
            }
            StoryKit.ArmRequirement(current, StoryPart2.Branch23Requirement(branch));
            // 选择分支的这一趟也算一次到访：之后再见到雪莉就应该说「再度来访」那句。
            BumpVisit(StoryPart2.N23);
        }

        internal static void ChooseBranch25(string branch)
        {
            SetString("branch25", branch);
            ScheduleIn(branch == "a" ? StoryPart2.N26 : StoryPart2.NBE2, 1);
        }

        internal static void ChooseBranch29(string zone)
        {
            SetString("branch29", zone);
            // 29.1 已完成：关闭全部随机顾客与支线，三天后进 30。
            RandomContent.SetCustomersByStory(false);
            RandomContent.SetQuestsByStory(false);
            ScheduleIn(StoryPart2.N30, 3);
        }

        /// <summary>节点 29 选 D：七天后带着“有头绪了吗”再来。</summary>
        internal static void DeferBranch29()
        {
            SetString("branch29", "later");
            Schedule(StoryPart2.N29, Mathf.Max(Day + 7, StoryNodes.EarliestDay(StoryPart2.N29)));
        }

        internal static void ChooseBranch30(string branch)
        {
            SetString("branch30", branch);
            // 30.1 / 30.2 只有一句“（离开）”，当场播；下一天直接进 HE1 / HE2。
            ScheduleIn(branch == "a" ? StoryPart2.NHE1 : StoryPart2.NHE2, 1);
        }

        // ---- 31 号：循环奖励（HE2 之后每 7 天）----

        private const string KeyRewardPending = "reward_pending";

        private static void StartRewardLoop()
        {
            SetInt(KeyRewardNext, Day + 7);
            SetInt(KeyRewardPending, 0);
            SetString(KeyRewardOwner, "");
        }

        private static void CheckReward()
        {
            if (!IsMainDone)
            {
                return;
            }
            int due = GetInt(KeyRewardNext, 0);
            if (due <= 0 || Day < due)
            {
                return;
            }
            if (GetInt(KeyRewardPending, 0) == 1)
            {
                return;
            }
            SetInt(KeyRewardPending, 1);
            SetInt(KeyRewardNext, Day + 7);
            TryTriggerNode(StoryPart2.NReward);
        }

        private static void CompleteRewardCycle()
        {
            SetInt(KeyRewardPending, 0);
            SetInt(KeyRewardNext, Day + 7);
            SetString(KeyRewardOwner, "");
            RandomContent.SkipOwnerToday = null;
        }

        internal static WitchCharacter PickRewardWitch(out string owner)
        {
            WitchCharacter[] all = WitchRoster.All;
            WitchCharacter picked = all[UnityEngine.Random.Range(0, all.Length)];
            owner = picked.Id;
            RandomContent.SkipOwnerToday = owner;
            RandomContent.OccupyOwner(owner);
            SetString(KeyRewardOwner, owner);
            return picked;
        }

        internal static void GrantRewardItems()
        {
            string[] ids = RandomContent.PickRewardItemIds(4);
            int count = 0;
            foreach (string id in ids)
            {
                GameItem item = DirectoryMaster.Item(id, true);
                if (item == null)
                {
                    continue;
                }
                PlayerStore.Instance.AddDirectSellingItemToTableMiddle(item, isOwend: true);
                count++;
            }
            StoryKit.Notify("神秘顾客留下了 " + count + " 件谢礼。");
            StoryKit.Log("[剧情] 31 号奖励发放 " + count + " 件。");
        }

private static int RemoveStoryClients()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null)
            {
                return 0;
            }
            int removed = 0;
            StoreClientManager manager = store.storeClientManager;
            if (manager != null && manager.clientStack != null)
            {
                removed += manager.clientStack.RemoveAll(c => c != null && c.identifier != null
                    && c.identifier.StartsWith("witch_", StringComparison.Ordinal));
            }
            if (store.currentClientInstance != null)
            {
                StoreClient current = store.currentClientInstance.GetClientBlueprint();
                if (current != null && current.identifier != null
                    && current.identifier.StartsWith("witch_", StringComparison.Ordinal))
                {
                    removed++;
                    store.DismissCurrentClient(callNextWhenPossible: false);
                }
            }
            return removed;
        }
    }
}
