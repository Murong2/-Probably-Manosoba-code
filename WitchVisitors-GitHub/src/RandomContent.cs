using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>随机顾客与 14 条随机支线（S1–S14）。</summary>
    internal static class RandomContent
    {
        internal struct CustomerDef
        {
            internal string Owner;
            internal string StockId;
            internal bool WaterBuyer;
            internal StoreClient.ClientIntent Intent;
            internal string[] Tags;
            internal bool BlackMarketThief;
            internal bool Roe;
            internal int Budget;
            internal string[] Lines;
            internal string[] ExcludeIds;
            internal bool NoContraband;
            /// <summary>true = 鉴定玩法（APPRAISAL_SERVICE）：对话结束后摆 1~3 件待鉴定物品。</summary>
            internal bool Appraisal;
        }

        internal sealed class QuestDef
        {
            internal string Id;
            internal string Owner;
            internal StoreClient.ClientIntent Intent;
            internal string[] Tags;
            internal string[] Ids;
            internal string[] BlackTags;
            internal long NeedValue;
            internal int NeedCount;
            internal bool Stolen;
            internal bool AllTypes;
            internal bool Variety;
            internal bool Hidden;
            internal string RewardId;
            internal string RewardName;
            internal string[] Lines;
            internal string[] CompletionLines;
        }

        /// <summary>
        /// 随机顾客 = 剧本【10】完成时“当次描述”的那 5 位，只用这里的台词与收购/出售需求。
        /// 全局的“随机顾客列表.txt”只有在剧本明确写“参考随机顾客列表.txt”时才使用，本版主线没有这种节点。
        /// </summary>
        private static readonly CustomerDef[] Customers =
        {
            new CustomerDef
            {
                Owner = "anan", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "WATER", "FOOD", "HOUSEHOLD_GOOD" }, Budget = 300,
                Lines = new[] { "（纸上）吾辈需要生活用品。" },
            },
            new CustomerDef
            {
                Owner = "noa", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "WATER", "FOOD", "HOUSEHOLD_GOOD" }, Budget = 300,
                Lines = new[] { "诺亚来买生活用品~" },
            },
            new CustomerDef
            {
                Owner = "hanna", Intent = StoreClient.ClientIntent.SELL, NoContraband = true,
                Tags = new[] { "MEDICAL" }, Lines = new[] { "本小姐来处理些多余的医疗品。" },
            },
            new CustomerDef
            {
                Owner = "melulu", Intent = StoreClient.ClientIntent.SELL, BlackMarketThief = true,
                Lines = new[] { "店长，还，还是老样子......" },
            },
            new CustomerDef
            {
                Owner = "nano", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "WEAPON", "AMMUNITION" }, Budget = 550,
                Lines = new[] { "需要武器和弹药。" },
            },
        };


        internal enum CustomerSet
        {
            Node10Five = 0,
            Node17Five = 1,
            Node24Four = 2,
            Global14 = 3,
        }

        internal enum QuestFilter
        {
            All = 0,
            Part2Seven = 1,
            /// <summary>【10】完成后开启的 7 条：S5 / S6 / S7 / S8 / S9 / S10 / S12。</summary>
            Node10Seven = 2,
        }

        /// <summary>31 号循环奖励当天被选中的角色：随机顾客/支线要跳过她。</summary>
        internal static string SkipOwnerToday;

        /// <summary>剧本 17 完成后开启的 5 位随机顾客。</summary>
        private static readonly CustomerDef[] Node17Five =
        {
            new CustomerDef
            {
                Owner = "anan", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "FOOD", "HOUSEHOLD_GOOD" }, Budget = 300,
                Lines = new[] { "（纸上），店长，老样子。你的货我们放心。" },
            },
            new CustomerDef
            {
                Owner = "leia", Intent = StoreClient.ClientIntent.APPRAISAL_SERVICE, Appraisal = true,
                Lines = new[] { "店长，帮我鉴定下这些东西吧。" },
            },
            new CustomerDef
            {
                Owner = "milia", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "MEDICAL" }, Budget = 400,
                Lines = new[] { "大叔我来拜托采购了......啊哈哈。" },
            },
            new CustomerDef
            {
                Owner = "melulu", Intent = StoreClient.ClientIntent.SELL, BlackMarketThief = true,
                Lines = new[] { "店，店长，“请您掌掌眼”......" },
            },
            new CustomerDef
            {
                Owner = "alisa", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "MATERIAL" }, Budget = 450,
                Lines = new[] { "喂，店长，来点我们用得上的材料。" },
            },
        };

        /// <summary>剧本 24 完成后开启的 4 位随机顾客。</summary>
        private static readonly CustomerDef[] Node24Four =
        {
            new CustomerDef
            {
                Owner = "hiro", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "HOUSEHOLD_GOOD", "MEDICAL" }, Budget = 450,
                Lines = new[] { "店长，我来采购了。" },
            },
            new CustomerDef
            {
                Owner = "coco", Intent = StoreClient.ClientIntent.BUY,
                Tags = new[] { "WATER" }, Budget = 200,
                Lines = new[] { "店长，能不能来口水啊~" },
            },
            new CustomerDef
            {
                Owner = "shelly", Intent = StoreClient.ClientIntent.SELL,
                Tags = new[] { "WEAPON", "MELEE_WEAPON", "FIREARM", "AMMUNITION" },
                ExcludeIds = new[] { "c4", "c4_set", "canister_mbs" },
                Lines = new[] { "店长店长！这里有些武器，你感兴趣吗？" },
            },
            new CustomerDef
            {
                Owner = "margo", Intent = StoreClient.ClientIntent.SELL,
                Tags = new[] { "CHEMICAL_PRODUCT_TAG" },
                Lines = new[] { "这些化学用具，不知道您是否用的上？" },
            },
        };

        /// <summary>诺亚出售时排除的道具：X射线扫描仪、超科技涡轮增压器、心智重编程器、全部指示牌/远征牌、稀有与超科技电子元件、稀有矿石。</summary>
        private static readonly string[] NoaExcludeIds =
        {
            "xray_scanner", "turbo_booster_hypertech", "mind_reprogrammer",
            "sign_water", "sign_food", "sign_medical", "sign_household", "sign_material",
            "sign_ruined_machine", "sign_out_of_stock", "sign_firearm", "sign_firearm_heavy",
            "sign_berry", "sign_expedition",
            "rare_electronic", "hypertech_electronic", "rare_ore",
        };

        /// <summary>HE2 之后开放的全局 14 人随机顾客（参考“随机顾客列表.txt”）。</summary>
        private static readonly CustomerDef[] Global14 =
        {
            new CustomerDef { Owner = "emma", Intent = StoreClient.ClientIntent.BUY, Tags = new[] { "FOOD", "TREAT" }, Budget = 350,
                Lines = new[] { "店长，我来买点吃的......如果有零食的话更好。" } },
            new CustomerDef { Owner = "hiro", Intent = StoreClient.ClientIntent.SELLNBUY, Budget = 0, WaterBuyer = true, StockId = "large_bottled_water",
                Lines = new[] { "店长，我来屯水了，至少要基础水才行。" } },
            new CustomerDef { Owner = "anan", Intent = StoreClient.ClientIntent.BUY, Tags = new[] { "HOUSEHOLD_GOOD" }, Budget = 300,
                Lines = new[] { "（纸上）艾玛拜托吾辈来买生活用品。" } },
            new CustomerDef { Owner = "noa", Intent = StoreClient.ClientIntent.SELL, Tags = new[] { "TOOL", "MATERIAL" }, NoContraband = true,
                ExcludeIds = NoaExcludeIds,
                Lines = new[] { "这些东西暂时用不上，所以希罗拜托诺亚来卖掉~" } },
            new CustomerDef { Owner = "yuki", Intent = StoreClient.ClientIntent.BUY, Roe = true, Budget = 400,
                Lines = new[] { "有鱼卵吗。", "......原因？个人爱好。" } },
            new CustomerDef { Owner = "leia", Intent = StoreClient.ClientIntent.APPRAISAL_SERVICE, Appraisal = true,
                Lines = new[] { "店长，看看这些。成色怎么样？" } },
            new CustomerDef { Owner = "coco", Intent = StoreClient.ClientIntent.SELL, Tags = new[] { "MODULE" }, NoContraband = true,
                Lines = new[] { "店长，我的直播设备用不上这些了，你感兴趣吗~" } },
            new CustomerDef { Owner = "shelly", Intent = StoreClient.ClientIntent.BUY, Tags = new[] { "FOOD", "BREVAGE" }, Budget = 300,
                Lines = new[] { "又是下层区巡逻的一天！随便来点能垫肚子的东西吧！" } },
            new CustomerDef { Owner = "hanna", Intent = StoreClient.ClientIntent.SELL, Tags = new[] { "FOOD" }, NoContraband = true,
                Lines = new[] { "治安部的一个人，去配给站换了一堆吃的分给大家。", "本小姐一个人实在解决不了......店长要买点吗？" } },
            new CustomerDef { Owner = "milia", Intent = StoreClient.ClientIntent.SELL, Tags = new[] { "MEDICAL" }, NoContraband = true,
                Lines = new[] { "治安部囤的医疗品太多了，拜托大叔我来解决一些。" } },
            new CustomerDef { Owner = "melulu", Intent = StoreClient.ClientIntent.SELL, BlackMarketThief = true,
                Lines = new[] { "店，店长......看看这些吧。" } },
            new CustomerDef { Owner = "margo", Intent = StoreClient.ClientIntent.BUY, Tags = new[] { "CONTRABAND" }, Budget = 500,
                Lines = new[] { "店长，有没有什么东西出不了手......可以交给我喔。" } },
            new CustomerDef { Owner = "nano", Intent = StoreClient.ClientIntent.BUY, Tags = new[] { "WEAPON", "AMMUNITION", "MUNITION" }, Budget = 700,
                Lines = new[] { "革命军要有大动作了，我来采购。" } },
            new CustomerDef { Owner = "alisa", Intent = StoreClient.ClientIntent.BUY, Tags = new[] { "TOOL", "MEDICAL" }, Budget = 450,
                Lines = new[] { "革命军好像有什么计划......需要这些东西。" } },
        };

        private static readonly QuestDef[] Quests = BuildQuests();

        private const string RcToggle = "random_customers";
        private const string SqToggle = "random_sidequests";

        // ================================================================ 开关

        internal static bool CustomersEnabled
        {
            get { return StoryProgress.GetFlag(RcToggle, false); }
            set { StoryProgress.SetFlag(RcToggle, value); }
        }

        internal static bool QuestsEnabled
        {
            get { return StoryProgress.GetFlag(SqToggle, false); }
            set { StoryProgress.SetFlag(SqToggle, value); }
        }

        private const string ManualCustomersKey = "manual_customers";
        private const string ManualQuestsKey = "manual_quests";

        internal static bool ManualCustomers
        {
            get { return StoryProgress.GetFlag(ManualCustomersKey, false); }
        }

        internal static bool ManualQuests
        {
            get { return StoryProgress.GetFlag(ManualQuestsKey, false); }
        }

        /// <summary>玩家在设置里手动开关（只作用于当前存档）：开启即覆盖主线安排，改用全量 14 人 / 14 条支线。</summary>
        internal static void SetCustomersByPlayer(bool value)
        {
            // 设置面板的「应用」会把每个 Toggle 的当前值原样回调一次。
            // 若值没变（例如主线刚把它开到 true），不应把它误记为玩家手动开启。
            if (CustomersEnabled == value)
            {
                return;
            }
            StoryProgress.SetFlag(ManualCustomersKey, value);
            CustomersEnabled = value;
            if (value)
            {
                SetCustomerSet(CustomerSet.Global14);
            }
            ModEntry.Log.Log("随机顾客：" + (value ? "开启（手动，全量 14 人）" : "关闭（交回主线控制）"));
        }

        internal static void SetQuestsByPlayer(bool value)
        {
            // 同上：值未变化时不记手动标记，避免 Apply 把主线状态写成手动。
            if (QuestsEnabled == value)
            {
                return;
            }
            StoryProgress.SetFlag(ManualQuestsKey, value);
            QuestsEnabled = value;
            if (value)
            {
                SetQuestFilter(QuestFilter.All);
            }
            ModEntry.Log.Log("随机支线：" + (value ? "开启（手动，全量 14 条）" : "关闭（交回主线控制）"));
        }

        /// <summary>主线剧本开/关：玩家手动开过之后不再覆盖。</summary>
        internal static void SetCustomersByStory(bool value)
        {
            if (ManualCustomers)
            {
                return;
            }
            CustomersEnabled = value;
        }

        internal static void SetQuestsByStory(bool value)
        {
            if (ManualQuests)
            {
                return;
            }
            QuestsEnabled = value;
        }

        // ================================================================ 每日调度

        internal static void DailyRoll()
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            int day = StoryProgress.Day;
            CheckFollowUps();
            if (CustomersEnabled && UnityEngine.Random.value < 0.5f)
            {
                CustomerDef def = PickCustomer(day);
                if (def.Owner != null)
                {
                    InsertMiddle(CreateRandomCustomer(def, day));
                }
            }
            if (QuestsEnabled && UnityEngine.Random.value < 0.5f)
            {
                QuestDef quest = PickQuest(day);
                if (quest != null)
                {
                    InsertMiddle(CreateSideQuest(quest));
                }
            }
        }

        private static CustomerDef PickCustomer(int day)
        {
            List<CustomerDef> pool = CustomerPool()
                .Where(def => def.Owner != SkipOwnerToday && !IsOwnerTaken(def.Owner)
                    && day - GetInt("rc_" + def.Owner, 0) >= 5)
                .ToList();
            if (pool.Count == 0)
            {
                return default;
            }
            CustomerDef chosen = pool[UnityEngine.Random.Range(0, pool.Count)];
            SetInt("rc_" + chosen.Owner, day);
            OccupyOwner(chosen.Owner);
            return chosen;
        }

        private static QuestDef PickQuest(int day)
        {
            List<QuestDef> pool = Quests
                .Where(q => !q.Hidden && q.Owner != SkipOwnerToday && !IsOwnerTaken(q.Owner)
                    && GetInt("sq_done_" + q.Id, 0) == 0
                    && day - GetInt("sq_" + q.Id, 0) >= 3 && QuestAllowed(q))
                .ToList();
            if (pool.Count == 0)
            {
                return null;
            }
            QuestDef chosen = pool[UnityEngine.Random.Range(0, pool.Count)];
            SetInt("sq_" + chosen.Id, day);
            OccupyOwner(chosen.Owner);
            return chosen;
        }

        private static void InsertMiddle(StoreClient client)
        {
            if (client == null || PlayerStore.Instance == null)
            {
                return;
            }
            StoreClientManager manager = PlayerStore.Instance.storeClientManager;
            int count = manager.clientStack.Count;
            int index = count <= 1 ? count : UnityEngine.Random.Range(1, count);
            manager.clientStack.Insert(index, client);
            manager.TrackClient(client);
        }


        // ================================================================ 当日角色占位（主线 > 支线 > 顾客）
        // 同一天内同一位魔女只出现一次：主线节点入队时登记；支线抽人时先查；顾客抽人时再查。

        private const string DayOwnersKey = "day_owners";

        // 当天的占位集合缓存在内存里，避免每次判断都读存档字符串再 Split。
        private static int _takenDay = -1;
        private static readonly HashSet<string> _takenToday = new HashSet<string>(StringComparer.Ordinal);

        private static void RefreshTakenToday(int day)
        {
            if (_takenDay == day)
            {
                return;
            }
            _takenDay = day;
            _takenToday.Clear();
            string stored = PlayerStore.Instance == null
                ? ""
                : ModHelper.GetModData(ModEntry.ModId, DayOwnersKey, "") ?? "";
            string prefix = day + ":";
            if (stored.StartsWith(prefix))
            {
                foreach (string token in stored.Substring(prefix.Length).Split(','))
                {
                    if (token.Length > 0)
                    {
                        _takenToday.Add(token);
                    }
                }
            }
        }

        internal static void OccupyOwner(string owner)
        {
            if (string.IsNullOrEmpty(owner) || PlayerStore.Instance == null)
            {
                return;
            }
            int day = StoryProgress.Day;
            RefreshTakenToday(day);
            if (!_takenToday.Add(owner))
            {
                return;
            }
            ModHelper.SetModData(ModEntry.ModId, DayOwnersKey, day + ":" + string.Join(",", _takenToday));
        }

        internal static bool IsOwnerTaken(string owner)
        {
            if (string.IsNullOrEmpty(owner))
            {
                return false;
            }
            RefreshTakenToday(StoryProgress.Day);
            if (_takenToday.Contains(owner))
            {
                return true;
            }
            return IsOwnerInQueue(owner);
        }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<StoreClient, string> _ownerCache =
            new System.Runtime.CompilerServices.ConditionalWeakTable<StoreClient, string>();

        private static bool IsOwnerInQueue(string owner)
        {
            StoreClientManager manager = PlayerStore.Instance == null ? null : PlayerStore.Instance.storeClientManager;
            if (manager == null)
            {
                return false;
            }
            StoreClientInstance current = PlayerStore.Instance.currentClientInstance;
            if (current != null)
            {
                StoreClient blueprint = current.GetClientBlueprint();
                if (blueprint != null && OwnerOfClient(blueprint) == owner)
                {
                    return true;
                }
            }
            foreach (StoreClient client in manager.clientStack)
            {
                if (client != null && OwnerOfClient(client) == owner)
                {
                    return true;
                }
            }
            return false;
        }

        internal static string OwnerOfClient(StoreClient client)
        {
            if (client == null)
            {
                return null;
            }
            string cached;
            if (_ownerCache.TryGetValue(client, out cached))
            {
                return cached;
            }
            string owner = ParseOwnerOfClient(client);
            if (!string.IsNullOrEmpty(owner))
            {
                _ownerCache.AddOrUpdate(client, owner);
            }
            return owner;
        }

        private static string ParseOwnerOfClient(StoreClient client)
        {
            if (client == null)
            {
                return null;
            }
            string id = client.identifier;
            if (!string.IsNullOrEmpty(id))
            {
                if (id.StartsWith("witch_random_"))
                {
                    return id.Substring("witch_random_".Length);
                }
                if (id.StartsWith("witch_side_"))
                {
                    string questId = id.Substring("witch_side_".Length);
                    QuestDef quest = Quests.FirstOrDefault(q => q.Id == questId);
                    return quest.Owner;
                }
                if (id.StartsWith("witch_story_"))
                {
                    int split = id.IndexOf('_', "witch_story_".Length);
                    if (split >= 0)
                    {
                        return id.Substring(split + 1);
                    }
                }
            }
            foreach (WitchCharacter witch in WitchRoster.All)
            {
                if (witch.DisplayName == client.displayName)
                {
                    return witch.Id;
                }
            }
            return null;
        }

        // ================================================================ 随机顾客

        internal static StoreClient CreateRandomCustomer(CustomerDef def, int day = 0)
        {
            WitchCharacter witch = WitchRoster.Find(def.Owner);
            StoreClient client = new StoreClient();
            client.identifier = "witch_random_" + def.Owner;
            client.displayName = witch != null ? witch.DisplayName : "顾客";
            client.spriteName = witch != null ? CharacterSprites.KeyOf(witch) : "default";
            client.clientFaction = witch != null ? witch.Faction : WitchRoster.LowerLevel;
            client.clientIntent = def.Intent;
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";

            // 鉴定玩法：不设预算、不设收购标签，对话结束后摆 1~3 件待鉴定物品（原版 APPRAISAL_SERVICE 流程）。
            if (def.Appraisal)
            {
                client.clientIntent = StoreClient.ClientIntent.APPRAISAL_SERVICE;
                Dialogue appraisalHead = null;
                if (def.Lines != null)
                {
                    foreach (string line in def.Lines)
                    {
                        appraisalHead = StoryKit.ClientLine(appraisalHead, line);
                    }
                }
                if (appraisalHead == null)
                {
                    appraisalHead = StoryKit.ClientLine(null, "帮我看看这些东西吧。");
                }
                StoryKit.Tail(appraisalHead).SetEndAction(StockAppraisalItems);
                client.mainDialogue = appraisalHead;
                StoryKit.ApplyReactionsAndSource(client, witch);
                // 鉴定顾客不收购，放错东西时也不说话。
                client.placedWrongItemWhenSellingToDialogue = null;
                client.placeRightItemWhenSellingToDialogue = null;
                client.CompleteClientCreation();
                return client;
            }

            client.SetBudget(def.Budget > 0 ? def.Budget : UnityEngine.Random.Range(200, 400));

            if (def.WaterBuyer)
            {
                client.willAcceptItem = StoryPart2.IsGoodWater;
            }

            if (def.Roe)
            {
                foreach (string id in FindRoeItems())
                {
                    client.clientBuyingIdList.Add(id);
                }
            }
            else if (def.Tags != null)
            {
                foreach (string tag in def.Tags)
                {
                    client.clientBuyingTagList.Add(tag);
                }
            }

            Dialogue head = null;
            if (def.Lines != null && def.Lines.Length > 0)
            {
                foreach (string line in def.Lines)
                {
                    head = StoryKit.ClientLine(head, line);
                }
            }
            else
            {
                string firstLine = witch != null && !string.IsNullOrEmpty(witch.Greeting) ? witch.Greeting : RandomLine(def.Owner);
                head = StoryKit.ClientLine(null, firstLine);
                head = StoryKit.ClientLine(head, RandomLine(def.Owner));
            }
            if (def.Intent == StoreClient.ClientIntent.SELL)
            {
                head = StoryKit.ClientLine(head, "这些货您收吗？");
                StoryKit.Tail(head).SetEndAction(() => StockSellClient(client, def));
            }
            client.mainDialogue = head;
            StoryKit.ApplyReactionsAndSource(client, witch);
            client.CompleteClientCreation();
            if (!string.IsNullOrEmpty(def.StockId))
            {
                string stockId = def.StockId;
                head.SetStartAction(() => PlayerStore.Instance.AddDirectSellingItemToTable(stockId));
            }
            return client;
        }

        /// <summary>
        /// 摆出原版鉴定道具（机械手 / 三明治 / 燃料匣），按玩家当前的鉴定等级逐级开放，
        /// 与原版 CreateAppraisalRandom 一致：2~4 件，等级不够时退回最低级道具。
        /// </summary>
        private static void StockAppraisalItems()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null)
            {
                return;
            }
            List<AppraisalItemType> pool = AppraisalItemRegistry.GetPool(AppraisalRankHelper.GetRank());
            Func<GameItem> factory;
            if (pool.Count > 0)
            {
                factory = pool[UnityEngine.Random.Range(0, pool.Count)].createRandom;
            }
            else
            {
                AppraisalItemType lowest = AppraisalItemRegistry.GetLowestRankType();
                factory = lowest != null ? lowest.createRandom : new Func<GameItem>(PreBuiltItemHelper.CreateHandRandom);
            }
            int count = UnityEngine.Random.Range(2, 5);
            for (int i = 0; i < count; i++)
            {
                GameItem item = factory();
                if (item != null)
                {
                    store.AddDirectSellingItemToTable(item);
                }
            }
        }

        private static string RandomLine(string owner)
        {
            string[] lines =
            {
                "店长，今天也麻烦您了。",
                "我需要的东西，这里应该有吧。",
                "店长，有空吗？",
                "来看看您的店。",
            };
            return lines[UnityEngine.Random.Range(0, lines.Length)];
        }

        private static readonly string[] RoeIds = { "graft_tilapia_roe", "gutter_tilapia_roe", "tilapia_roe", "sturgeon_roe" };

        private static IEnumerable<string> FindRoeItems()
        {
            return RoeIds;
        }

        /// <summary>
        /// 摆货不要在同一帧里一次摆 5 件（每件都会重建柜台布局、可能触发 GC）。
        /// 先排队，之后由 RandomContent.Pump() 每帧摆 1 件。
        /// 用结构体而不是闭包，避免每件货都分配一个委托。
        /// </summary>
        private struct Placement
        {
            public string Id;
            public bool Stolen;
            public System.Func<GameItem> Spawn;
        }

        private static readonly System.Collections.Generic.Queue<Placement> PendingPlacements =
            new System.Collections.Generic.Queue<Placement>();

        internal static void Pump()
        {
            // 进店后就开始以 3 条/帧的速度慢慢建索引（约 1 秒 3 条，
            // 分散到十几秒里完成），这样既没有一次性卡顿，等真的要用时也已就绪。
            _tagIndexWanted = true;
            PumpTagIndex(3);
            if (PendingPlacements.Count == 0)
            {
                return;
            }
            if (PlayerStore.Instance == null)
            {
                PendingPlacements.Clear();
                return;
            }
            Placement placement = PendingPlacements.Dequeue();
            try
            {
                if (PlayerStore.Instance == null)
                {
                    return;
                }
                if (placement.Spawn != null)
                {
                    GameItem item = placement.Spawn();
                    if (item != null)
                    {
                        PlayerStore.Instance.AddDirectSellingItemToTable(item, isOwend: false, isStolen: placement.Stolen);
                    }
                }
                else
                {
                    PlayerStore.Instance.AddDirectSellingItemToTable(placement.Id, isOwend: false, isStolen: placement.Stolen);
                }
            }
            catch (System.Exception exception)
            {
                ModEntry.Log.Warning("摆货失败：" + exception.Message);
            }
        }

        private static void QueuePlacement(string id, bool stolen, string debugReason)
        {
            if (string.IsNullOrEmpty(id))
            {
                return;
            }
            PendingPlacements.Enqueue(new Placement { Id = id, Stolen = stolen });
        }

        private static void StockSellClient(StoreClient client, CustomerDef def)
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null)
            {
                return;
            }
            client.isOfferWholesale = true;
            client.wholesaleDiscount = -20;
            if (def.BlackMarketThief)
            {
                StockBlackMarketThief();
                return;
            }
            if (def.Tags != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    string id = RandomSellItemId(def.Tags, def.ExcludeIds, def.NoContraband);
                    QueuePlacement(id, stolen: false, debugReason: "出售顾客");
                }
            }
        }

        /// <summary>
        /// 黑市惯偷的整套售卖规则（原版 StoreClientList.CreateThief 的货单与概率），
        /// 梅露露的随机顾客走这套。
        /// </summary>
        internal static void StockBlackMarketThief()
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            float mult = StoreClientList.GetBMRepStockMult();
            int queued = 0;
            queued += AddBm("bottled_water_premium", 5f, mult);
            queued += AddBm("skincare_cream", 5f, mult);
            queued += AddBm("neuroactive_perfume", 6f, mult);
            queued += AddBm("pheromone_perfume", 4f, mult);
            queued += AddBm("turbo_booster_adv", 5f, mult);
            queued += AddBm("cmd_keycard", 5f, mult);
            queued += AddBm("scratcher_stack", 15f, mult);
            queued += AddBm("sec_keycard", 10f, mult);
            queued += AddBm("med_keycard", 15f, mult);
            queued += AddBm("eng_keycard", 15f, mult);
            queued += AddBm("ser_keycard", 20f, mult);
            queued += AddBmSpawn("random_performance_module", 12f, mult);
            queued += AddBmSpawn("random_efficiency_module", 12f, mult);
            queued += AddBmSpawn("random_quality_module", 12f, mult);
            queued += AddBmSpawn("random_overclock_module", 8f, mult);
            queued += AddBmSpawn("random_eco_module", 8f, mult);
            queued += AddBmSpawn("random_fineness_module", 8f, mult);
            queued += AddBm("portable_water_purifier", 12f, mult);
            queued += AddBm("water_filter_adv", 12f, mult);
            if (RNG.Roll(20f * mult))
            {
                QueueSpawn(() => PreBuiltItemHelper.CreateRealGenuineInjector(), stolen: true);
                queued++;
            }

            // 战利品箱：有“可靠货源”词条必出 1 个，否则 30% 概率出 1 个
            if (StoreReputation.IsPerkUnlocked("BM_RELIABLE"))
            {
                QueueLootCrate();
                queued++;
            }
            else if (RNG.Roll(30f * mult))
            {
                QueueLootCrate();
                queued++;
            }

            queued += AddBm("crypto_module_sec", 5f, mult);
            queued += AddBm("crypto_module_cmd", 2f, mult);
            queued += AddBm("crypto_module_med", 7f, mult);
            queued += AddBm("crypto_module_eng", 7f, mult);
            queued += AddBm("crypto_module_ser", 10f, mult);

            // 一件都没摆出来时的兜底
            if (queued == 0)
            {
                string fallback = RNG.Roll(50f) ? "common_chemical" : "common_medical";
                for (int i = 0; i < 3; i++)
                {
                    QueuePlacement(fallback, stolen: true, debugReason: "黑市兜底");
                }
            }
        }

        private static int AddBm(string id, float chance, float mult)
        {
            if (!RNG.Roll(chance * mult))
            {
                return 0;
            }
            QueuePlacement(id, stolen: true, debugReason: "黑市惯偷");
            return 1;
        }

        private static int AddBmSpawn(string id, float chance, float mult)
        {
            if (!RNG.Roll(chance * mult))
            {
                return 0;
            }
            QueueSpawn(() => ItemSpawner.Spawn(id), stolen: true);
            return 1;
        }

        private static void QueueLootCrate()
        {
            int roll = RNG.GetRandomInt(0, 100);
            if (roll <= 20)
            {
                QueueSpawn(() => PreBuiltItemHelper.LootCrateEvidence(), stolen: true);
            }
            else if (roll <= 40)
            {
                QueueSpawn(() => PreBuiltItemHelper.LootCrateMedical(), stolen: true);
            }
            else if (roll <= 60)
            {
                QueueSpawn(() => PreBuiltItemHelper.LootCrateEngineering(), stolen: true);
            }
            else if (roll <= 75)
            {
                QueueSpawn(() => PreBuiltItemHelper.LootCrateSecurity(), stolen: true);
            }
            else
            {
                QueueSpawn(() => PreBuiltItemHelper.LootCrateService(), stolen: true);
            }
        }

        private static void QueueSpawn(System.Func<GameItem> factory, bool stolen)
        {
            if (factory == null)
            {
                return;
            }
            PendingPlacements.Enqueue(new Placement { Stolen = stolen, Spawn = factory });
        }

        /// <summary>往柜台摆最多 count 件赃物（节点 4 与随机出售顾客共用，避免一次摆太多卡死）。</summary>
        internal static void StockStolen(int count)
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            for (int i = 0; i < count; i++)
            {
                string id = RandomSellItemId(null);
                QueuePlacement(id, stolen: true, debugReason: "赃物");
            }
        }

        /// <summary>黑市惯偷的货单（原版 CreateThief 的那一套），随机取 count 件，开场摆出。</summary>
        private static readonly string[] BlackMarketPool =
        {
            "bottled_water_premium", "skincare_cream", "neuroactive_perfume", "pheromone_perfume",
            "turbo_booster_adv", "cmd_keycard", "sec_keycard", "med_keycard", "eng_keycard",
            "ser_keycard", "scratcher_stack", "portable_water_purifier", "water_filter_adv"
        };

        internal static void StockBlackMarket(int count)
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            List<string> pool = new List<string>(BlackMarketPool);
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                string tmp = pool[i];
                pool[i] = pool[j];
                pool[j] = tmp;
            }
            for (int i = 0; i < count && i < pool.Count; i++)
            {
                QueuePlacement(pool[i], stolen: true, debugReason: "黑市惯偷");
            }
        }

        /// <summary>
        /// id → 该物品启用中的全部标签。只建一次，而且分帧建：
        /// 每次 Pump() 只探 40 个 id，避免一帧里 new 上千个 GameItem 把主线程卡死。
        /// </summary>
        private static System.Collections.Generic.Dictionary<string, string[]> _tagIndex;

        // 反向索引：标签 → 拥有该标签的 id 列表，避免每次卖货都全表扫描。
        private static System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>> _tagReverse;
        private static List<string> _tagIndexSource;
        private static int _tagIndexCursor;
        private static bool _tagIndexDone;

        // 只有真的要用（有出售顾客 / 奖励抽奖）才开始建索引，平时不占帧。
        private static bool _tagIndexWanted;

        internal static void RequestTagIndex()
        {
            _tagIndexWanted = true;
        }

        /// <summary>
        /// id → 该物品启用中的全部标签。只建一次，而且分帧建：
        /// 每次 Pump() 只探少量 id，避免一帧里 new 上千个 GameItem 把主线程卡死。
        /// </summary>
        private static void PumpTagIndex(int budget)
        {
            if (_tagIndexDone || !_tagIndexWanted)
            {
                return;
            }
            if (_tagIndex == null)
            {
                _tagIndex = new System.Collections.Generic.Dictionary<string, string[]>(StringComparer.Ordinal);
                _tagReverse = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>(StringComparer.Ordinal);
                _tagIndexSource = DirectoryMaster.GetIdentifierList<GameItem>();
            }
            if (_tagIndexSource == null)
            {
                _tagIndexDone = true;
                return;
            }

            int end = Math.Min(_tagIndexSource.Count, _tagIndexCursor + Math.Max(1, budget));
            for (; _tagIndexCursor < end; _tagIndexCursor++)
            {
                string id = _tagIndexSource[_tagIndexCursor];
                if (id == null || id.StartsWith("witch_", StringComparison.Ordinal) || _tagIndex.ContainsKey(id))
                {
                    continue;
                }

                GameItem probe = DirectoryMaster.Item(id, false);
                if (probe == null || probe.IsTag("NOT_FOR_RESALE") || probe.unitValue <= 0)
                {
                    continue;
                }

                var tags = new List<string>();
                foreach (var pair in probe.state.dict)
                {
                    if (pair.Value != null && pair.Value.IsEnabled())
                    {
                        tags.Add(pair.Key);
                    }
                }
                string[] array = tags.ToArray();
                _tagIndex[id] = array;
                for (int i = 0; i < array.Length; i++)
                {
                    System.Collections.Generic.List<string> bucket;
                    if (!_tagReverse.TryGetValue(array[i], out bucket))
                    {
                        bucket = new System.Collections.Generic.List<string>();
                        _tagReverse[array[i]] = bucket;
                    }
                    bucket.Add(id);
                }
            }

            if (_tagIndexCursor >= _tagIndexSource.Count)
            {
                _tagIndexDone = true;
                ModEntry.Log.Log($"出售候选缓存建立完成：{_tagIndex.Count} 件（{_tagReverse.Count} 个标签）。");
            }
        }

        private static string RandomSellItemId(string[] tags, string[] excludeIds = null, bool excludeContraband = false)
        {
            RequestTagIndex();
            if (!_tagIndexDone)
            {
                PumpTagIndex(4);
            }
            if (_tagIndex == null || _tagIndex.Count == 0)
            {
                return null;
            }

            // 用反向索引取候选：比遍历全部 id 再逐条比对标签快得多。
            List<string> pool = new List<string>(64);
            if (tags == null)
            {
                foreach (var pair in _tagIndex)
                {
                    pool.Add(pair.Key);
                }
            }
            else
            {
                for (int i = 0; i < tags.Length; i++)
                {
                    System.Collections.Generic.List<string> bucket;
                    if (_tagReverse.TryGetValue(tags[i], out bucket))
                    {
                        pool.AddRange(bucket);
                    }
                }
            }
            if (pool.Count == 0)
            {
                return null;
            }

            int write = 0;
            for (int i = 0; i < pool.Count; i++)
            {
                string id = pool[i];
                if (excludeIds != null && Array.IndexOf(excludeIds, id) >= 0)
                {
                    continue;
                }
                if (excludeContraband
                    && _tagIndex.TryGetValue(id, out string[] itemTags)
                    && Array.IndexOf(itemTags, "CONTRABAND") >= 0)
                {
                    continue;
                }
                pool[write++] = id;
            }

            return write == 0 ? null : pool[UnityEngine.Random.Range(0, write)];
        }

        // ================================================================ 随机支线

        private static StoreClient CreateSideQuest(QuestDef quest)
        {
            WitchCharacter witch = WitchRoster.Find(quest.Owner);
            StoreClient client = new StoreClient();
            client.identifier = "witch_side_" + quest.Id;
            client.displayName = witch != null ? witch.DisplayName : "顾客";
            client.spriteName = witch != null ? CharacterSprites.KeyOf(witch) : "default";
            client.clientFaction = witch != null ? witch.Faction : WitchRoster.LowerLevel;
            client.clientIntent = quest.Intent;
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";
            client.SetBudget(SideQuestBudget(quest));

            Dialogue head = null;
            foreach (string line in quest.Lines)
            {
                head = AppendLine(head, line);
            }

            if (quest.AllTypes)
            {
                client.clientBuyingTagList.Add("ALL_TYPE");
            }
            if (quest.BlackTags != null)
            {
                foreach (string tag in quest.BlackTags)
                {
                    client.clientBlackTagList.Add(tag);
                }
            }
            if (quest.Tags != null)
            {
                foreach (string tag in quest.Tags)
                {
                    client.clientBuyingTagList.Add(tag);
                }
            }
            if (quest.Ids != null)
            {
                foreach (string id in quest.Ids)
                {
                    client.clientBuyingIdList.Add(id);
                }
            }
            if (quest.Variety)
            {
                client.SetVariety();
            }
            if (quest.Intent == StoreClient.ClientIntent.SELL)
            {
                StoryKit.Tail(head).SetEndAction(() =>
                {
                    client.isOfferWholesale = true;
                    client.wholesaleDiscount = quest.Id == "S10" ? -15 : -20;
                    if (quest.Id == "S10")
                    {
                        StockSecuritySurplus();
                    }
                    else
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            string id = RandomSellItemId(quest.Tags);
                            QueuePlacement(id, quest.Stolen, "支线出售");
                        }
                    }
                });
            }

            client.mainDialogue = head;
            StoryKit.ApplyReactionsAndSource(client, witch);
            client.CompleteClientCreation();
            ActiveQuestsByClient[client.identifier] = quest;
            return client;
        }

        /// <summary>支线预算按角色阵营区分（额度随天数小幅增长），并保证不低于要求金额。</summary>
        private static int SideQuestBudget(QuestDef quest)
        {
            WitchCharacter witch = WitchRoster.Find(quest.Owner);
            string faction = witch != null ? witch.Faction : WitchRoster.LowerLevel;
            int baseBudget;
            switch (faction)
            {
                case WitchRoster.UpperLevel:
                    baseBudget = 200;
                    break;
                case WitchRoster.Security:
                    baseBudget = 250;
                    break;
                case WitchRoster.BlackMarket:
                    baseBudget = 300;
                    break;
                case WitchRoster.Revolution:
                    baseBudget = 300;
                    break;
                default:
                    baseBudget = 120;
                    break;
            }
            int day = Math.Max(0, StoryProgress.Day);
            int budget = baseBudget + day * 3;
            if (quest.NeedValue > 0)
            {
                budget = Math.Max(budget, (int)Math.Min(2000, quest.NeedValue + 50));
            }
            return Math.Min(2000, budget);
        }

        private static Dialogue AppendLine(Dialogue head, string text)
        {
            if (text == null)
            {
                return head;
            }
            if (text.StartsWith("玩家：", StringComparison.Ordinal))
            {
                return StoryKit.PlayerLine(head, text.Substring(3));
            }
            return StoryKit.ClientLine(head, text);
        }

        private static bool QuestMatches(QuestDef quest, GameItem item)
        {
            if (item == null)
            {
                return false;
            }
            if (quest.BlackTags != null && quest.BlackTags.Any(item.IsTag))
            {
                return false;
            }
            if (quest.AllTypes)
            {
                return true;
            }
            if (quest.Ids != null)
            {
                return quest.Ids.Contains(item.identifier);
            }
            return quest.Tags == null || quest.Tags.Any(item.IsTag);
        }

        /// <summary>汉娜（治安部剩余物资）：照原版补给商，按持枪执照等级上货、不上违禁品。</summary>
        /// <summary>
        /// S10：完全套用原版 StoreClientList.CreateSecSurplusMerchant 的摆货逻辑
        /// （同一批随机判定、同一批物品、同样的许可证/声望分支），只把货物排队逐帧摆出，
        /// 避免在一次对话结尾里连摆十几件卡住主线程。
        /// </summary>
        private static void StockSecuritySurplus()
        {
            if (PermitHelper.IsGunPermitIII())
            {
                if (RNG.Roll(40))
                {
                    QueueSpawn(() => PreBuiltItemHelper.CreatePoliceSMG(ItemFeatureList.EquipmentCondition.Poor), false);
                }
                if (RNG.Roll(40))
                {
                    QueueSpawn(() => PreBuiltItemHelper.CreatePoliceSMG(ItemFeatureList.EquipmentCondition.Fair), false);
                }
                if (RNG.Roll(30))
                {
                    QueueSpawn(() => PreBuiltItemHelper.CreatePoliceShotgun(ItemFeatureList.EquipmentCondition.Poor), false);
                }
                if (RNG.Roll(30))
                {
                    QueueSpawn(() => PreBuiltItemHelper.CreatePoliceShotgun(ItemFeatureList.EquipmentCondition.Fair), false);
                }
                QueuePlacement("stock", false, "治安部剩余物资");
                QueuePlacement("short_stock", false, "治安部剩余物资");
                QueuePlacement("gl", false, "治安部剩余物资");
                QueuePlacement("bipod", false, "治安部剩余物资");
                QueuePlacement("mag_10mm_smg", false, "治安部剩余物资");
                QueuePlacement("mag_10mm_smg", false, "治安部剩余物资");
                QueuePlacement("mag_10mm_smg_high", false, "治安部剩余物资");
                QueuePlacement("mag_10mm_smg_box", false, "治安部剩余物资");
            }
            if (PermitHelper.IsGunPermitII())
            {
                if (RNG.Roll(40))
                {
                    QueueSpawn(() => PreBuiltItemHelper.CreatePoliceHandgun(ItemFeatureList.EquipmentCondition.Poor), false);
                }
                if (RNG.Roll(40))
                {
                    QueueSpawn(() => PreBuiltItemHelper.CreatePoliceHandgun(ItemFeatureList.EquipmentCondition.Fair), false);
                }
                QueuePlacement("heavy_pistol_ammo", false, "治安部剩余物资");
                QueuePlacement("heavy_pistol_ammo", false, "治安部剩余物资");
                QueuePlacement("heavy_pistol_ammo_p", false, "治安部剩余物资");
                QueuePlacement("mag_10mm", false, "治安部剩余物资");
                QueuePlacement("mag_10mm", false, "治安部剩余物资");
                QueuePlacement("mag_10mm_high", false, "治安部剩余物资");
                QueuePlacement("mag_10mm_ext", false, "治安部剩余物资");
                QueuePlacement("grip", false, "治安部剩余物资");
                QueuePlacement("laser2", false, "治安部剩余物资");
                QueuePlacement("silencer2", false, "治安部剩余物资");
            }
            if (PermitHelper.IsGunPermitI())
            {
                QueuePlacement("heavy_pistol_ammo", false, "治安部剩余物资");
                QueuePlacement("heavy_pistol_ammo", false, "治安部剩余物资");
                QueuePlacement("heavy_pistol_ammo_nl", false, "治安部剩余物资");
                QueuePlacement("heavy_pistol_ammo_nl", false, "治安部剩余物资");
                QueuePlacement("rds", false, "治安部剩余物资");
                QueuePlacement("laser", false, "治安部剩余物资");
                QueuePlacement("compensator", false, "治安部剩余物资");
                QueuePlacement("silencer", false, "治安部剩余物资");
            }
            if (StoreReputation.IsPerkUnlocked("SEC_RELIABLE_VENDOR"))
            {
                QueuePlacement("stun_gun", false, "治安部剩余物资");
                QueuePlacement("tazer", false, "治安部剩余物资");
                QueuePlacement("pink_injector", false, "治安部剩余物资");
            }
            else
            {
                if (RNG.Roll(15))
                {
                    QueuePlacement("stun_gun", false, "治安部剩余物资");
                }
                if (RNG.Roll(15))
                {
                    QueuePlacement("tazer", false, "治安部剩余物资");
                }
                if (RNG.Roll(50))
                {
                    QueuePlacement("pink_injector", false, "治安部剩余物资");
                }
            }
            if (PermitHelper.IsNoGunPermit())
            {
                QueuePlacement("heavy_pistol_ammo_nl", false, "治安部剩余物资");
                QueuePlacement("heavy_pistol_ammo_nl", false, "治安部剩余物资");
                QueuePlacement("heavy_pistol_ammo_nl", false, "治安部剩余物资");
                QueuePlacement("pink_injector", false, "治安部剩余物资");
            }
        }

        private static readonly System.Collections.Generic.Dictionary<string, QuestDef> ActiveQuestsByClient =
            new System.Collections.Generic.Dictionary<string, QuestDef>();

        private static readonly System.Collections.Generic.Dictionary<string, Dialogue> PendingCompletions =
            new System.Collections.Generic.Dictionary<string, Dialogue>();

        private static QuestDef QuestOfCurrentClient()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null || store.currentClientInstance == null)
            {
                return null;
            }
            StoreClient blueprint = store.currentClientInstance.GetClientBlueprint();
            if (blueprint == null || blueprint.identifier == null)
            {
                return null;
            }
            QuestDef quest;
            return ActiveQuestsByClient.TryGetValue(blueprint.identifier, out quest) ? quest : null;
        }

        internal static StoreClient CurrentBlueprint()
        {
            PlayerStore store = PlayerStore.Instance;
            return store != null && store.currentClientInstance != null
                ? store.currentClientInstance.GetClientBlueprint()
                : null;
        }

        /// <summary>玩家卖出 / 买进时给支线累计进度。</summary>
        internal static void OnItemTraded(GameItem item, long paid, bool playerSold)
        {
            QuestDef quest = item != null ? QuestOfCurrentClient() : null;
            if (quest != null)
            {
                // 收购类支线要玩家卖出（playerSold），出售类支线要玩家买进（!playerSold）。
                bool directionOk = quest.Intent == StoreClient.ClientIntent.SELL ? !playerSold : playerSold;
                if (directionOk && QuestMatches(quest, item))
                {
                    int count = GetInt("sq_count_" + quest.Id, 0) + 1;
                    long value = (long)GetInt("sq_value_" + quest.Id, 0) + Math.Max(0, paid);
                    SetInt("sq_count_" + quest.Id, count);
                    SetInt("sq_value_" + quest.Id, value > int.MaxValue ? int.MaxValue : (int)value);
                    bool reached = quest.NeedValue > 0
                        ? value >= quest.NeedValue
                        : count >= Math.Max(1, quest.NeedCount);
                    if (reached)
                    {
                        CompleteQuest(quest);
                    }
                }
            }
            StoryProgress.OnItemSold(item, paid);
        }

        private static void CompleteQuest(QuestDef quest)
        {
            SetInt("sq_done_" + quest.Id, 1);
            SetInt("sq_count_" + quest.Id, 0);
            SetInt("sq_value_" + quest.Id, 0);
            string clientId = "witch_side_" + quest.Id;
            ActiveQuestsByClient.Remove(clientId);

            if (!string.IsNullOrEmpty(quest.RewardId))
            {
                StoryKit.GiveGift(quest.RewardId, quest.RewardName);
            }

            if (quest.CompletionLines != null && quest.CompletionLines.Length > 0)
            {
                Dialogue line = null;
                foreach (string text in quest.CompletionLines)
                {
                    line = AppendLine(line, text);
                }
                if (line != null)
                {
                    StoreClient blueprint = CurrentBlueprint();
                    // 有成交台词才能“接在后面播”，否则当场播（例如月代雪没有成交反应）。
                    bool canChain = blueprint != null
                                    && blueprint.identifier == clientId
                                    && blueprint.acceptDealDialogue != null;
                    if (canChain)
                    {
                        PendingCompletions[clientId] = line;
                    }
                    else if (DialogUIManager.Instance != null)
                    {
                        DialogUIManager.Instance.StartDialogue(line);
                    }
                }
            }

            if (quest.Id == "S5")
            {
                SetInt("s51_due", StoryProgress.Day + 2);
            }
        }

        /// <summary>成交台词之后接「支线完成台词」；由 OnDealAccepted 补丁调用。</summary>
        internal static Dialogue TryConsumeCompletion(StoreClient client)
        {
            if (client == null || client.identifier == null)
            {
                return null;
            }
            Dialogue line;
            if (PendingCompletions.TryGetValue(client.identifier, out line))
            {
                PendingCompletions.Remove(client.identifier);
                return line;
            }
            return null;
        }

        internal static void ClearPendingCompletions()
        {
            PendingCompletions.Clear();
        }

        /// <summary>S5 完成后两天，希罗带第一批成果来（随机一种）。</summary>
        private static void CheckFollowUps()
        {
            int due = GetInt("s51_due", 0);
            if (due <= 0 || GetInt("s51_done", 0) != 0 || StoryProgress.Day < due)
            {
                return;
            }
            SetInt("s51_done", 1);
            SetInt("s51_due", 0);
            InsertMiddle(CreateS51());
        }

        private static StoreClient CreateS51()
        {
            WitchCharacter witch = WitchRoster.Find("hiro");
            StoreClient client = new StoreClient();
            client.identifier = "witch_side_S5.1";
            client.displayName = witch != null ? witch.DisplayName : "希罗";
            client.spriteName = witch != null ? CharacterSprites.KeyOf(witch) : "default";
            client.clientFaction = witch != null ? witch.Faction : WitchRoster.LowerLevel;
            client.clientIntent = StoreClient.ClientIntent.DIALOGUE;
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";
            client.SetBudget(0);

            Dialogue head = StoryKit.ClientLine(null, "对我来说，简直轻而易举。");
            head = StoryKit.ClientLine(head, "……给的种子对不上？是您记错了吧。");
            head = StoryKit.PlayerLine(head, "（可能是我记错了，也可能希罗第一批种子没有成功）");
            head = StoryKit.ClientLine(head, "咳咳，收下吧。剩下的，我们留着自己用。");
            StoryKit.Tail(head).SetEndAction(() =>
            {
                // 新剧本：巨型营养果4 / 小型荧光莓4 / 韧棉织物2 / 填料草8，四选一。
                int pick = UnityEngine.Random.Range(0, 4);
                int count = new[] { 4, 4, 2, 8 }[pick];
                string name;
                switch (pick)
                {
                    case 0:
                        name = "巨型营养果";
                        for (int i = 0; i < count; i++)
                        {
                            // 工厂每次必须现造，不能把同一个 GameItem 实例重复挂到柜台。
                            StoryKit.GiveExistingItem(PreBuiltItemHelper.CreateNutrifruitHuge(), name);
                        }
                        break;
                    case 1:
                        name = "小型荧光莓";
                        for (int i = 0; i < count; i++)
                        {
                            GameItem berry = DirectoryMaster.Item("wine_berry", false);
                            if (berry == null)
                            {
                                break;
                            }
                            WineHelper.SetBerryCondition(berry, 2);
                            StoryKit.GiveExistingItem(berry, name);
                        }
                        break;
                    case 2:
                        name = DirectoryMaster.Item("kotton_fabric", false)?.name ?? "韧棉织物";
                        for (int i = 0; i < count; i++)
                        {
                            StoryKit.GiveGift("kotton_fabric", name);
                        }
                        break;
                    default:
                        name = DirectoryMaster.Item("fillerweed", false)?.name ?? "填料草";
                        for (int i = 0; i < count; i++)
                        {
                            StoryKit.GiveGift("fillerweed", name);
                        }
                        break;
                }
                StoryKit.Notify("希罗把第一批成果送给了你。");
            });

            client.mainDialogue = head;
            StoryKit.ApplyReactionsAndSource(client, witch);
            client.CompleteClientCreation();
            return client;
        }

        /// <summary>【10】完成：开启随机顾客（剧本指定的 5 人）与 7 条随机支线。</summary>
        internal static void OnNode10Done()
        {
            SetQuestFilter(QuestFilter.Node10Seven);
            SetCustomersByStory(true);
            SetQuestsByStory(true);
            if (GetInt("content_10_opened", 0) == 0)
            {
                SetInt("content_10_opened", 1);
            }
        }

        /// <summary>【14】完成：关闭随机顾客与随机支线。</summary>
        internal static void OnNode14Done()
        {
            SetCustomersByStory(false);
            SetQuestsByStory(false);
            if (GetInt("content_14_closed", 0) == 0)
            {
                SetInt("content_14_closed", 1);
            }
        }

        // ================================================================ 调试

internal static void DebugAllCustomers()
        {
            int day = StoryProgress.Day;
            foreach (CustomerDef def in Global14)
            {
                InsertMiddle(CreateRandomCustomer(def, day));
            }
        }

internal static void DebugAllQuests()
        {
            foreach (QuestDef quest in Quests)
            {
                if (quest.Hidden)
                {
                    continue;
                }
                InsertMiddle(CreateSideQuest(quest));
            }
        }

        // ================================================================ 数据


        private const string KeyCustomerSet = "cust_set";
        private const string KeyQuestFilter = "quest_filter";

        internal static void SetCustomerSet(CustomerSet set)
        {
            SetInt(KeyCustomerSet, (int)set);
        }

        internal static void SetQuestFilter(QuestFilter filter)
        {
            SetInt(KeyQuestFilter, (int)filter);
        }

        private static CustomerDef[] CustomerPool()
        {
            if (ManualCustomers)
            {
                return Global14;
            }
            switch ((CustomerSet)GetInt(KeyCustomerSet, 0))
            {
                case CustomerSet.Node17Five: return Node17Five;
                case CustomerSet.Node24Four: return Node24Four;
                case CustomerSet.Global14: return Global14;
                default: return Customers;
            }
        }

        private static bool QuestAllowed(QuestDef quest)
        {
            if (ManualQuests)
            {
                return true;
            }
            QuestFilter filter = (QuestFilter)GetInt(KeyQuestFilter, 0);
            if (filter == QuestFilter.Node10Seven)
            {
                switch (quest.Id)
                {
                    case "S5":
                    case "S6":
                    case "S7":
                    case "S8":
                    case "S9":
                    case "S10":
                    case "S12":
                        return true;
                    default:
                        return false;
                }
            }
            if (filter != QuestFilter.Part2Seven)
            {
                return true;
            }
            switch (quest.Id)
            {
                case "S1":
                case "S2":
                case "S3":
                case "S4":
                case "S11":
                case "S13":
                case "S14":
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>31 号奖励用：从标签缓存里随机挑 count 个 id（排除魔女礼赠等）。</summary>
        internal static string[] PickRewardItemIds(int count)
        {
            RequestTagIndex();
            PumpTagIndex(20);
            List<string> result = new List<string>();
            if (_tagIndex == null)
            {
                return result.ToArray();
            }
            foreach (var pair in _tagIndex)
            {
                if (!pair.Value.Contains("WITCH_GIFT_TAG") && pair.Value.Length > 1 && pair.Value.Length <= 8)
                {
                    result.Add(pair.Key);
                }
            }
            for (int i = result.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                string tmp = result[i];
                result[i] = result[j];
                result[j] = tmp;
            }
            return result.Take(count).ToArray();
        }

        private static QuestDef[] BuildQuests()
        {
            return new[]
            {
                new QuestDef
                {
                    Id = "S1", Owner = "noa", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "WATER", "CHEMICAL_SUPPLIES" },
                    NeedValue = 100,
                    RewardId = "witch_gift_brush", RewardName = "诺亚的画笔",
                    Lines = new[]
                    {
                        "店长，诺亚找不到合适的画画用具了。",
                        "能帮帮诺亚吗。",
                    },
                    CompletionLines = new[] { "谢谢店长，这个送给你吧。" },
                },
                new QuestDef
                {
                    Id = "S2", Owner = "emma", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "TREAT" },
                    NeedCount = 1,
                    RewardId = "witch_gift_beret", RewardName = "艾玛的贝雷帽",
                    Lines = new[]
                    {
                        "店长，总觉得肚子有点饿了......",
                        "能给我点甜食吗？",
                    },
                    CompletionLines = new[] { "谢谢店长！这个送给您。" },
                },
                new QuestDef
                {
                    Id = "S3", Owner = "coco", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "JUNK", "MAKESHIFT", "MATERIAL" },
                    NeedValue = 120,
                    RewardId = "witch_gift_headphones", RewardName = "可可的猫耳耳机",
                    Lines = new[]
                    {
                        "店长，我又来了~",
                        "能不能再卖我点下层区特色的东西啊~上层区的家人很喜欢呢。",
                    },
                    CompletionLines = new[] { "谢谢店长~这是可可碳的回礼~" },
                },
                new QuestDef
                {
                    Id = "S4", Owner = "margo", Intent = StoreClient.ClientIntent.SELL,
                    Tags = new[] { "CONTRABAND" }, Stolen = true,
                    NeedValue = 200,
                    RewardId = "witch_gift_tarot", RewardName = "玛格的塔罗牌",
                    Lines = new[]
                    {
                        "啊啦，你好啊店长。",
                        "我这里有些见不得光的货，感兴趣吗~",
                    },
                    CompletionLines = new[] { "店长很努力呢，这个给你，作为奖励♡" },
                },
                new QuestDef
                {
                    Id = "S5", Owner = "hiro", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "SEED" },
                    NeedCount = 1,
                    Lines = new[]
                    {
                        "在这里，水培作物似乎并不困难。",
                        "对什么都会的我来说，园艺自然也不在话下。",
                        "如果店长能卖给我种子，几天后我一定把成果分享给您。",
                    },
                    CompletionLines = new[] { "很好，您就等着看成果吧。" },
                },
                new QuestDef
                {
                    Id = "S5.1", Owner = "hiro", Intent = StoreClient.ClientIntent.DIALOGUE,
                    Hidden = true,
                    Lines = new[]
                    {
                        "对我来说，简直轻而易举。",
                        "……给的种子对不上？是您记错了吧。",
                        "咳咳，收下吧。剩下的，我们留着自己用。",
                    },
                },
                new QuestDef
                {
                    Id = "S6", Owner = "anan", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "ALCOHOL", "NARCOTIC", "LUXURY_ITEM" },
                    NeedCount = 1,
                    RewardId = "witch_gift_plush", RewardName = "安安的玩偶",
                    Lines = new[]
                    {
                        "（纸上）吾辈要写小说，但是没有灵感。",
                        "能不能给吾辈看看，我平常见不到的东西。",
                    },
                    CompletionLines = new[] { "这些应该可以......谢谢店长。" },
                },
                new QuestDef
                {
                    Id = "S7", Owner = "yuki", Intent = StoreClient.ClientIntent.BUY,
                    AllTypes = true, BlackTags = new[] { "WITCH_GIFT_TAG" },
                    NeedCount = 1,
                    RewardId = "witch_gift_teaparty_hat", RewardName = "月代雪的茶会帽",
                    Lines = new[]
                    {
                        "......",
                        "什么都可以。",
                    },
                    CompletionLines = new[]
                    {
                        "......",
                        "玩家：（她只是想找个理由留下礼物吧）",
                    },
                },
                new QuestDef
                {
                    Id = "S8", Owner = "leia", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "FOOD" }, Variety = true,
                    NeedValue = 150,
                    RewardId = "witch_gift_photograph", RewardName = "蕾雅的签名照",
                    Lines = new[]
                    {
                        "即使在上层区，也会有资源短缺的时候。",
                        "店长，我需要食物，种类多样一点吧。",
                    },
                    CompletionLines = new[] { "谢谢店长，这个您一定喜欢。" },
                },
                new QuestDef
                {
                    Id = "S9", Owner = "shelly", Intent = StoreClient.ClientIntent.BUY,
                    Ids = FindLampItems().ToArray(),
                    NeedCount = 1,
                    RewardId = "witch_gift_magnifier", RewardName = "雪莉的放大镜",
                    Lines = new[]
                    {
                        "嗨嗨，雪莉酱又来了！",
                        "唔，这次来访，有些特别的事情......",
                        "我想要研究一下店长的灯牌！可以吗可以吗？",
                    },
                    CompletionLines = new[] { "店长店长，收下这个吧！" },
                },
                new QuestDef
                {
                    Id = "S10", Owner = "hanna", Intent = StoreClient.ClientIntent.SELL,
                    Tags = new[] { "WEAPON", "ARMOR", "GUN_MOD", "AMMUNITION" },
                    NeedValue = 120,
                    RewardId = "witch_gift_fan", RewardName = "汉娜的羽毛扇",
                    Lines = new[]
                    {
                        "本小姐又来了。",
                        "这次是帮忙处理一些剩余的装备，感兴趣吗？",
                    },
                    CompletionLines = new[] { "哼，这还差不多，这个给你吧。" },
                },
                new QuestDef
                {
                    Id = "S11", Owner = "milia", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "GUN_MOD" },
                    NeedCount = 2,
                    RewardId = "witch_gift_phone", RewardName = "米莉亚的手机",
                    Lines = new[]
                    {
                        "大叔我来采购货物了。",
                        "治安部想试试自己改造枪械，不知道店长有没有合适的配件？",
                    },
                    CompletionLines = new[] { "太好了，大叔把这个给你吧。" },
                },
                new QuestDef
                {
                    Id = "S12", Owner = "melulu", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "ART" },
                    NeedCount = 1,
                    RewardId = "witch_gift_earring", RewardName = "梅露露的耳坠",
                    Lines = new[]
                    {
                        "这，这次我是为了一些私事来的。",
                        "我，我很好奇，这里的艺术作品是什么样的......",
                        "店长有什么推荐的吗？",
                    },
                    CompletionLines = new[]
                    {
                        "或，或许不错呢......",
                        "这个，给您吧。",
                    },
                },
                new QuestDef
                {
                    Id = "S13", Owner = "alisa", Intent = StoreClient.ClientIntent.BUY,
                    Ids = new[] { "kotton_fabric", "kotton_fiber", "wire" },
                    NeedCount = 1,
                    RewardId = "witch_gift_headband", RewardName = "亚里沙的发带",
                    Lines = new[]
                    {
                        "忽然想起在监牢里的吊床了。",
                        "我想复现一下，店长有没有能用上的材料啊。",
                    },
                    CompletionLines = new[] { "这些应该能用......这个给你。" },
                },
                new QuestDef
                {
                    Id = "S14", Owner = "nano", Intent = StoreClient.ClientIntent.BUY,
                    Tags = new[] { "HOUSEHOLD_GOOD" },
                    NeedValue = 90,
                    RewardId = "witch_gift_strap", RewardName = "奈叶香的绑带",
                    Lines = new[]
                    {
                        "我要买日用品。",
                        "......我也是需要买自己用的东西的。",
                    },
                    CompletionLines = new[] { "谢谢，给你。" },
                },
            };
        }

        private static List<string> FindLampItems()
        {
            List<string> found = new List<string>();
            foreach (string id in DirectoryMaster.GetIdentifierList<GameItem>())
            {
                if (id.IndexOf("lamp", StringComparison.OrdinalIgnoreCase) >= 0
                    || id.IndexOf("sign", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    found.Add(id);
                }
            }
            return found;
        }

        private static int GetInt(string key, int fallback)
        {
            return PlayerStore.Instance == null ? fallback : ModHelper.GetModDataInt(ModEntry.ModId, key, fallback);
        }

        private static void SetInt(string key, int value)
        {
            if (PlayerStore.Instance != null)
            {
                ModHelper.SetModDataInt(ModEntry.ModId, key, value);
            }
        }
    }
}
