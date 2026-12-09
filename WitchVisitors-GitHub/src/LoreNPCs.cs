using System.Collections.Generic;

namespace WitchVisitors
{
    /// <summary>
    /// 世界观一次性 NPC（文本/一次性NPC.txt）：
    ///  1) 黑市打手：【14】后第二天必定触发，套用游戏内犯罪雇佣兵（CreateCriminelMerc）收购逻辑。
    ///  2) 狂热粉丝：【12】后入池，收购奢侈品，预算 350+天数*3。
    ///  3) 多嘴的小偷：【11】后入池，套用游戏内小偷（pettyThief）售卖逻辑。
    ///  4) 八卦的居民：【11】后入池，收购日用品，预算 100+天数*3。
    ///  5) 革命军战士：【11】后入池，套用革命军收购者（revolutionaryBuyer）逻辑。
    ///  6) 上层区公民：【11】后入池，售卖 2 件模组模组（排除两种神经核心）。
    /// 必触发 NPC 到日子直接插入队伍中间；其余在完成节点后加入 NPC 池，
    /// 每天 10% 概率、且距上次触发至少 5 天时从池中抽一个插入队伍中间，
    /// 被拜访过（离店）即从池中移除，绝不重复拜访。
    /// </summary>
    internal static class LoreNPCs
    {
        private const string MercId = "lore_black_market_merc";
        private const string FanId = "lore_obsessed_fan";
        private const string ThiefId = "lore_gossip_thief";
        private const string GossipId = "lore_gossip_neighbor";
        private const string RevId = "lore_revolution_fighter";
        private const string UpperId = "lore_upper_citizen";

        // 池中只放非必触发的五个角色；黑市打手由 merc_due 独立排期。
        private static readonly string[] PoolIds =
        {
            FanId, ThiefId, GossipId, RevId, UpperId
        };

        private const string VisitedPrefix = "lore_npc_visited_";
        private const string PoolKey = "lore_npc_pool";
        private const string MercDueKey = "lore_npc_merc_due";
        private const string LastRollKey = "lore_npc_last_roll_day";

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

        private static string GetString(string key, string fallback)
        {
            if (PlayerStore.Instance == null)
            {
                return fallback;
            }
            return ModHelper.GetModData(ModEntry.ModId, key, fallback);
        }

        private static void SetString(string key, string value)
        {
            if (PlayerStore.Instance != null)
            {
                ModHelper.SetModData(ModEntry.ModId, key, value ?? "");
            }
        }

        private static bool Visited(string id)
        {
            return GetInt(VisitedPrefix + id, 0) == 1;
        }

        private static void MarkVisited(string id)
        {
            SetInt(VisitedPrefix + id, 1);
        }

        /// <summary>节点完成通知：11/12 入池，14 排期黑市打手次日必触发。</summary>
        internal static void OnNodeCompleted(int node)
        {
            if (node == 11)
            {
                AddToPool(ThiefId);
                AddToPool(GossipId);
                AddToPool(RevId);
                AddToPool(UpperId);
            }
            else if (node == 12)
            {
                AddToPool(FanId);
            }
            else if (node == 14)
            {
                int due = GetInt(MercDueKey, 0);
                if (due == 0 && !Visited(MercId))
                {
                    SetInt(MercDueKey, StoryProgress.Day + 1);
                    StoryKit.Log("[世界观NPC] 黑市打手安排在明天（第 " + (StoryProgress.Day + 1) + " 天）必定来访。");
                }
            }
        }

        private static void AddToPool(string id)
        {
            if (Visited(id))
            {
                return;
            }
            string raw = GetString(PoolKey, "");
            var ids = new List<string>();
            if (!string.IsNullOrEmpty(raw))
            {
                string[] parts = raw.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    string part = parts[i].Trim();
                    if (part.Length > 0 && part != id && !ids.Contains(part))
                    {
                        ids.Add(part);
                    }
                }
            }
            if (!ids.Contains(id))
            {
                ids.Add(id);
                SetString(PoolKey, string.Join(",", ids.ToArray()));
                StoryKit.Log("[世界观NPC] " + id + " 已加入随机池。");
            }
        }

        /// <summary>开店时调用：必触发优先；池按 10% / 5 天冷却触发。</summary>
        internal static void CheckDaily()
        {
            if (PlayerStore.Instance == null
                || PlayerStore.Instance.storeClientManager == null)
            {
                return;
            }

            int day = StoryProgress.Day;

            // 1) 黑市打手：到日子且尚未拜访 → 必定插入队伍中间。
            int due = GetInt(MercDueKey, 0);
            if (due > 0 && !Visited(MercId) && day >= due)
            {
                if (InsertMiddle(CreateMerc()))
                {
                    SetInt(MercDueKey, 0);
                }
                else
                {
                    // 队列为空（当天没有其他顾客）时顺延，不让他占掉唯一顾客名额。
                    SetInt(MercDueKey, day + 1);
                    StoryKit.Log("[世界观NPC] 黑市打手今日无队伍可插，顺延到明天。");
                }
                return; // 每天最多安排一个世界观 NPC。
            }

            // 2) 随机池：距上次触发 >=5 天，且掷出 10%。
            if (day - GetInt(LastRollKey, -5) < 5)
            {
                return;
            }
            if (UnityEngine.Random.value >= 0.1f)
            {
                return;
            }

            string raw = GetString(PoolKey, "");
            if (string.IsNullOrEmpty(raw))
            {
                return;
            }
            string[] parts = raw.Split(',');
            var candidates = new List<string>();
            for (int i = 0; i < parts.Length; i++)
            {
                string id = parts[i].Trim();
                if (id.Length > 0 && !Visited(id))
                {
                    candidates.Add(id);
                }
            }
            if (candidates.Count == 0)
            {
                SetString(PoolKey, "");
                return;
            }

            string chosen = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            if (!InsertMiddle(Create(chosen)))
            {
                return; // 没插入成功就不算触发，明天再掷。
            }
            SetInt(LastRollKey, day);
            RemoveFromPool(chosen);
            StoryKit.Log("[世界观NPC] " + chosen + " 触发，已加入今日队伍中间。");
        }

        private static void RemoveFromPool(string id)
        {
            string raw = GetString(PoolKey, "");
            if (string.IsNullOrEmpty(raw))
            {
                return;
            }
            string[] parts = raw.Split(',');
            var ids = new List<string>();
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                if (part.Length > 0 && part != id)
                {
                    ids.Add(part);
                }
            }
            SetString(PoolKey, ids.Count == 0 ? "" : string.Join(",", ids.ToArray()));
        }

        /// <summary>顾客离店时标记已拜访（从池中永久移除）。</summary>
        internal static void OnClientDismissed(StoreClient client)
        {
            string id = IdOfClient(client);
            if (id != null)
            {
                MarkVisited(id);
                if (id == MercId)
                {
                    SetInt(MercDueKey, 0);
                }
                RemoveFromPool(id);
                StoryKit.Log("[世界观NPC] " + id + " 已拜访过店铺，不再来访。");
            }
        }

        internal static string IdOfClient(StoreClient client)
        {
            if (client == null || string.IsNullOrEmpty(client.identifier))
            {
                return null;
            }
            string id = client.identifier;
            if (id == MercId || id == FanId || id == ThiefId
                || id == GossipId || id == RevId || id == UpperId)
            {
                return id;
            }
            return null;
        }

        /// <summary>把顾客插入当前队伍的中间位置（队首之后随机一个位置）。返回是否成功。</summary>
        private static bool InsertMiddle(StoreClient client)
        {
            if (client == null || PlayerStore.Instance == null)
            {
                return false;
            }
            StoreClientManager manager = PlayerStore.Instance.storeClientManager;
            if (manager == null || manager.clientStack == null)
            {
                return false;
            }
            int count = manager.clientStack.Count;
            if (count < 1)
            {
                // 空队不插入：世界观 NPC 是“加塞”，不能占掉当天唯一顾客名额。
                return false;
            }
            int index = count == 1 ? count : UnityEngine.Random.Range(1, count);
            manager.clientStack.Insert(index, client);
            manager.TrackClient(client);
            StoryKit.Log("[世界观NPC] " + client.identifier + " 已加入今日队伍，位置 " + index + "/" + count + "。");
            return true;
        }

        private static StoreClient Create(string id)
        {
            switch (id)
            {
                case MercId: return CreateMerc();
                case FanId: return CreateFan();
                case ThiefId: return CreateThief();
                case GossipId: return CreateGossip();
                case RevId: return CreateRev();
                case UpperId: return CreateUpper();
                default: return null;
            }
        }

        private static StoreClient Base(string id, string name, string sprite, string faction,
            StoreClient.ClientIntent intent)
        {
            var client = new StoreClient();
            client.identifier = id;
            client.displayName = name;
            client.spriteName = sprite;
            client.clientFaction = faction;
            client.clientIntent = intent;
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";
            return client;
        }

        private static void Finish(StoreClient client, Dialogue head)
        {
            client.mainDialogue = head;
            client.AddBasicDialog();
            StoryKit.ApplyReactionsAndSource(client, null);
            client.CompleteClientCreation();
        }

        // ---------------------------------------------------------------- 1) 黑市打手

        private static StoreClient CreateMerc()
        {
            StoreClient c = Base(MercId, "黑市打手", SpriteDict.GetRandomMercSpriteName(),
                WitchRoster.BlackMarket, StoreClient.ClientIntent.BUY);
            // 与 CreateCriminelMerc 一致：黑市阵营、预算 600~650、五类收购标签。
            StoreClientFactionSetup.InitBlackMarket(c);
            c.SetBudget(RNG.GetRandomInt(600, 650));
            c.onItemAddedToWeighted = (GameItem item) => { };

            Dialogue head = StoryKit.ClientLine(null, "有没有武器，弹药，医疗品？是不是违禁品都没关系。");
            head = StoryKit.ClientLine(head, "......切，竟然被几个小姑娘耍得团团转。");
            head = StoryKit.ClientLine(head, "啊？没什么，不要打听和你无关的事。");
            AddBuyTags(c, "ARMOR", "MEDICAL", "WEAPON", "MUNITION", "AMMUNITION");
            Finish(c, head);
            return c;
        }

        private static void AddBuyTags(StoreClient c, params string[] tags)
        {
            for (int i = 0; i < tags.Length; i++)
            {
                c.clientBuyingTagList.Add(tags[i]);
            }
        }

        // ---------------------------------------------------------------- 2) 狂热粉丝

        private static StoreClient CreateFan()
        {
            StoreClient c = Base(FanId, "狂热粉丝", SpriteDict.GetRandomUpperSpriteName(),
                WitchRoster.UpperLevel, StoreClient.ClientIntent.BUY);
            StoreClientFactionSetup.InitUpperLevelCitizen(c);
            c.SetBudget(350 + StoryProgress.Day * 3);
            AddBuyTags(c, "LUXURY_ITEM");

            Dialogue head = StoryKit.ClientLine(null, "蕾雅探店了，真的假的？");
            head = StoryKit.ClientLine(head, "我靠真探店了！好像......就是这家店吧。");
            head = StoryKit.ClientLine(head, "你好，请问蕾雅买过什么？我要买同款！");
            head = StoryKit.ClientLine(head, "我好喜欢蕾雅......每次看表演都移不开目光！");
            Finish(c, head);
            return c;
        }

        // ---------------------------------------------------------------- 3) 多嘴的小偷

        private static StoreClient CreateThief()
        {
            StoreClient c = Base(ThiefId, "多嘴的小偷", SpriteDict.GetRandomShadySpriteName(),
                WitchRoster.BlackMarket, StoreClient.ClientIntent.SELL);
            c.SetWholesale(-10);

            Dialogue head = StoryKit.ClientLine(null, "老板，我又带了些东西来卖。");
            head = StoryKit.ClientLine(head, "自己掌掌眼，别问这么多。");
            head = StoryKit.ClientLine(head, "说起来，最近黑市里有个小姑娘，干活比之前麻利了很多。");
            head = StoryKit.ClientLine(head, "性格也截然不同了，语气里总带点挑逗的意思。");
            head = StoryKit.ClientLine(head, "就像是换了个人一样，你说奇不奇怪？", StockPettyThiefGoods);
            Finish(c, head);
            return c;
        }

        /// <summary>与游戏内 pettyThief 的摆货逻辑一致（25% × 黑市声望倍率，另加保底一件）。</summary>
        private static void StockPettyThiefGoods()
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            float mult = StoreClientList.GetBMRepStockMult();
            for (int i = 0; i < 4; i++)
            {
                if (RNG.Roll(25f * mult))
                {
                    PlayerStore.Instance.AddDirectSellingItemToTable(
                        ItemSpawner.SpawnFromTable("packedFoodTable"), isOwend: false, isStolen: true);
                }
            }
            for (int i = 0; i < 4; i++)
            {
                if (RNG.Roll(25f * mult))
                {
                    PlayerStore.Instance.AddDirectSellingItemToTable(
                        ItemSpawner.SpawnFromTable("householdTable"), isOwend: false, isStolen: true);
                }
            }
            for (int i = 0; i < 2; i++)
            {
                if (RNG.Roll(25f * mult))
                {
                    PlayerStore.Instance.AddDirectSellingItemToTable(
                        ItemSpawner.SpawnFromTable("medicalTable"), isOwend: false, isStolen: true);
                }
            }
            if (NetworkUpgrade.IsWinemakerUnlocked())
            {
                for (int i = 0; i < 3; i++)
                {
                    if (RNG.Roll(25f * mult))
                    {
                        PlayerStore.Instance.AddDirectSellingItemToTable(
                            "wine_yeast_red", isOwend: false, isStolen: true);
                    }
                }
            }
            PlayerStore.Instance.AddDirectSellingItemToTable(
                ItemSpawner.SpawnFromTable("packedFoodTable"), isOwend: false, isStolen: true);
        }

        // ---------------------------------------------------------------- 4) 八卦的居民

        private static StoreClient CreateGossip()
        {
            StoreClient c = Base(GossipId, "八卦的居民", SpriteDict.GetRandomLowerLevelSpriteName(),
                WitchRoster.LowerLevel, StoreClient.ClientIntent.BUY);
            StoreClientFactionSetup.InitLowerLevelCitizen(c);
            c.SetBudget(100 + StoryProgress.Day * 3);
            AddBuyTags(c, "HOUSEHOLD_GOOD");

            Dialogue head = StoryKit.ClientLine(null, "老板，店里有没有多余的日用品？");
            head = StoryKit.ClientLine(head, "说起来，下层区最近有几个小姑娘经常一起拾荒，这组合可不多见。");
            head = StoryKit.ClientLine(head, "有时候也会分开，粉色头发和红色头发的一起，或者两个银色头发的一起。");
            head = StoryKit.ClientLine(head, "难道是被父母抛弃了吗......令人想不通啊。");
            head = StoryKit.ClientLine(head, "老板，你觉得这是咋回事？");
            head = StoryKit.PlayerLine(head, "岔开话题");
            Finish(c, head);
            return c;
        }

        // ---------------------------------------------------------------- 5) 革命军战士

        private static StoreClient CreateRev()
        {
            StoreClient c = Base(RevId, "革命军战士", SpriteDict.GetRandomRevSpriteName(),
                WitchRoster.Revolution, StoreClient.ClientIntent.BUY);
            StoreClientFactionSetup.InitRev(c);
            // 与 revolutionaryBuyer 预算一致：RNG.GetRandomInt(150,200) + 天数*2。
            c.SetBudget(RNG.GetRandomInt(150, 200) + StoreStation.Instance.dayCounter * 2);
            AddBuyTags(c, "WEAPON", "MUNITION", "AMMUNITION", "MEDICAL");

            Dialogue head = StoryKit.ClientLine(null, "老板，我们马上会有大动作，所以来采购一番。");
            head = StoryKit.ClientLine(head, "最近管理仓库的那个女孩，总是想拿把枪回宿舍。");
            head = StoryKit.ClientLine(head, "明明她以前从来不会这么做......真是奇怪啊。");
            head = StoryKit.ClientLine(head, "希望她不是为了把枪偷走才这么做的。");
            Finish(c, head);
            return c;
        }

        // ---------------------------------------------------------------- 6) 上层区公民

        private static StoreClient CreateUpper()
        {
            StoreClient c = Base(UpperId, "上层区公民", SpriteDict.GetRandomUpperSpriteName(),
                WitchRoster.UpperLevel, StoreClient.ClientIntent.SELL);
            StoreClientFactionSetup.InitUpperLevelCitizen(c);

            Dialogue head = StoryKit.ClientLine(null, "一个朋友给了我些模组，我可用不上这些。", StockModules);
            head = StoryKit.ClientLine(head, "所以，老板你感兴趣吗？");
            head = StoryKit.ClientLine(head, "对了，你知道上层区有种职业叫网络主播吗？这些人在摄像头前，什么都能做出来！");
            head = StoryKit.ClientLine(head, "最近我也在关注一个主播，戴着标志性的猫耳耳机。");
            head = StoryKit.ClientLine(head, "还是挺可爱的，不得不承认。");
            Finish(c, head);
            return c;
        }

        /// <summary>随机摆出 2 件玩家的 MODULE_TAG 模组，排除两种神经核心。</summary>
        private static void StockModules()
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            var ids = new List<string>();
            foreach (string id in DirectoryMaster.GetIdentifierList<GameItem>())
            {
                if (id == "system_uncapped_neural_core" || id == "system_capped_neural_core")
                {
                    continue;
                }
                GameItem item = DirectoryMaster.Item(id, false);
                if (item != null && item.IsTag(ModuleHelper.MODULE_TAG))
                {
                    ids.Add(id);
                }
            }
            for (int i = ids.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                string tmp = ids[i];
                ids[i] = ids[j];
                ids[j] = tmp;
            }
            int count = ids.Count < 2 ? ids.Count : 2;
            for (int i = 0; i < count; i++)
            {
                PlayerStore.Instance.AddDirectSellingItemToTable(ids[i]);
            }
        }
    }
}
