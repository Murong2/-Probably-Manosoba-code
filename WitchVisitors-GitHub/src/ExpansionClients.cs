using System;
using System.Collections.Generic;
using System.Linq;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：两位收购顾客。
    /// - NPCE1 艺术爱好者：电话「普通顾客」次日到访，或每天 10% 自然来访；
    ///   预算 550 + 天数*3（策划文档数值），收任何 special_art 装置，按原价结算。
    /// - NPCE2 艺术鉴赏家：电话「特殊顾客」四天后到访，初始预算 900（SetBudget 内再叠天赋/背书/吸引力等原版增益），
    ///   按三倍价钱结算，且只收满足电话里提出的 1~2 个标签（AND）的装置。
    /// </summary>
    internal static class ExpansionClients
    {
        private const string KeyNaturalDay = "art_natural_day";
        private const int NaturalChance = 10;
        private const int NaturalLockDays = 3;

        private const int NormalBaseBudget = 550;
        private const int NormalBudgetPerDay = 3;
        private const int SpecialBaseBudget = 900;

        // ================================================================ 注册

        /// <summary>OnEnable 调用：把两位顾客的蓝图注册进顾客目录，保证电话召唤时能创建。</summary>
        internal static void Init()
        {
            StoreClientListDict.storeClientDict[ExpansionIds.ClientNormalId] = CreateNormal;
            StoreClientListDict.storeClientDict[ExpansionIds.ClientSpecialId] = CreateSpecial;
        }

        // ================================================================ NPCE1 普通顾客

        private static StoreClient CreateNormal()
        {
            StoreClient client = new StoreClient();
            client.identifier = ExpansionIds.ClientNormalId;
            client.displayName = "艺术爱好者";
            client.spriteName = SpriteDict.GetRandomUpperSpriteName();
            client.clientFaction = StoreClient.FACTION_UPPER;
            client.clientIntent = StoreClient.ClientIntent.BUY;
            client.SetBudget(NormalBaseBudget + StoryProgress.Day * NormalBudgetPerDay);

            Dialogue head = new Dialogue();
            head.SetText(client.displayName, "老板，听说你这里有些......特别的艺术品。");
            head.NextDialogue().SetText(client.displayName, "能不能拿出来让我看一看？");
            client.mainDialogue = head;

            client.clientBuyingTagList.Add(ExpansionIds.SpecialArtType);
            client.AddBasicDialog();
            client.CompleteClientCreation();
            ModHelper.SetClientSource(client, ModEntry.ModId);
            return client;
        }

        // ================================================================ NPCE2 特殊顾客

        private static StoreClient CreateSpecial()
        {
            // 到店时取走最早的那张预约单（玩家点 B 时登记的）；没有预约单再兜底重掷（老存档）。
            ExpansionPhone.Demand demand = ExpansionPhone.TakeDemandForArrival();
            if (demand == null)
            {
                demand = ExpansionPhone.RollDemand();
                StoryKit.Log("[拓展] 鉴赏家到店时没有预约单，兜底重掷：" + demand.Text);
            }

            StoreClient client = new StoreClient();
            client.identifier = ExpansionIds.ClientSpecialId;
            client.displayName = "艺术鉴赏家";
            client.spriteName = SpriteDict.GetRandomUpperSpriteName();
            client.clientFaction = StoreClient.FACTION_UPPER;
            client.clientIntent = StoreClient.ClientIntent.BUY;
            // 初始 900 信用点；SetBudget 内部会叠加天赋/背书/店铺吸引力等原版预算增益。
            client.SetBudget(SpecialBaseBudget);
            client.clientItemFeatureBuying.Add(ExpansionPhone.TriplePayFeatureKey);

            Dialogue head = new Dialogue();
            head.SetText(client.displayName, "老板，听说你这里有些......特别的艺术品。");
            head.NextDialogue().SetText(client.displayName,
                "我的需求在电话里也说清楚了。有「" + demand.Text + "」的货吗？");
            client.mainDialogue = head;

            // 只收带 special_art 类型、且同时具备全部需求标签的装置（AND）。
            // 注意：绝不能把这些标签塞进 clientBuyingTagList —— 原版 IsClientBuyingThisItem
            // 对这张表是「任一命中即收」，会短路掉 willAcceptItem 里的 AND 过滤，
            // 结果就是什么特殊艺术品都收（1.3.28 的 bug）。类型判定也放进 willAcceptItem。
            ExpansionPhone.Demand required = demand;
            client.willAcceptItem = item => required.Matches(item);

            client.AddBasicDialog();
            client.CompleteClientCreation();
            ModHelper.SetClientSource(client, ModEntry.ModId);

            // 到店当天把电话冷却压回 1 天：接待完的第二天才能召唤下一位。
            ExpansionPhone.OnSpecialClientCreated();
            return client;
        }

        /// <summary>今天是否有鉴赏家到访（正在接待 / 在队伍里 / 未来队列里今天到）。</summary>
        private static bool SpecialClientToday()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null)
            {
                return false;
            }
            if (store.currentClientInstance != null
                && store.currentClientInstance.GetClientBlueprint() != null
                && store.currentClientInstance.GetClientBlueprint().identifier == ExpansionIds.ClientSpecialId)
            {
                return true;
            }
            if (store.storeClientManager != null && store.storeClientManager.clientStack != null)
            {
                foreach (StoreClient queued in store.storeClientManager.clientStack)
                {
                    if (queued != null && queued.identifier == ExpansionIds.ClientSpecialId)
                    {
                        return true;
                    }
                }
            }
            List<string> ids = store.futurStoreClientIdQueue;
            List<int> days = store.futurStoreClientDayQueue;
            if (ids != null && days != null)
            {
                for (int i = 0; i < ids.Count && i < days.Count; i++)
                {
                    // 自然来访在 GenerateClient 里判定，此时未来队列还没递减，今天到访记为 1。
                    if (ids[i] == ExpansionIds.ClientSpecialId && days[i] <= 1)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // ================================================================ 自然来访

        /// <summary>每天开店时调用：普通顾客 10% 自然来访，触发后 3 天内不再触发。
        /// 鉴赏家到访当天不触发自然来访（避免同一天两位拓展顾客一起排队）。</summary>
        internal static void TryNaturalVisit()
        {
            if (PlayerStore.Instance == null || !ExpansionContent.ServiceBought)
            {
                return;
            }
            if (SpecialClientToday())
            {
                StoryKit.Log("[拓展] 今天有艺术鉴赏家到访，跳过普通顾客的自然来访。");
                return;
            }
            int day = StoryProgress.Day;
            int lastDay = ModHelper.GetModDataInt(ModEntry.ModId, KeyNaturalDay, 0);
            if (lastDay > 0 && day - lastDay < NaturalLockDays)
            {
                return;
            }
            if (UnityEngine.Random.Range(0, 100) >= NaturalChance)
            {
                return;
            }
            ModHelper.SetModDataInt(ModEntry.ModId, KeyNaturalDay, day);

            StoreClient client = CreateNormal();
            StoreClientManager manager = PlayerStore.Instance.storeClientManager;
            int count = manager.clientStack.Count;
            int index = count <= 1 ? count : UnityEngine.Random.Range(1, count);
            manager.clientStack.Insert(index, client);
            manager.TrackClient(client);
            StoryKit.Log("[拓展] 艺术爱好者自然来访（第 " + day + " 天）。");
        }
    }
}
