using System;
using System.Collections.Generic;
using System.Linq;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：两位收购顾客。
    /// - NPCE1 艺术爱好者：电话「普通顾客」次日到访，或每天 10% 自然来访；
    ///   预算 550 + 天数*3（策划文档数值），收任何 special_art 装置，按原价结算。
    /// - NPCE2 艺术鉴赏家：电话「特殊顾客」三天后到访，初始预算 900（SetBudget 内再叠天赋/背书/吸引力等原版增益），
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
            string[] demandTags = ExpansionPhone.GetDemandTags();
            string demandText = ExpansionPhone.GetDemandText();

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
                "我的需求在电话里也说清楚了。有「" + demandText + "」的货吗？");
            client.mainDialogue = head;

            // 只收带 special_art 类型、且同时具备全部需求标签的装置（AND）。
            client.clientBuyingTagList.Add(ExpansionIds.SpecialArtType);
            foreach (string tag in demandTags)
            {
                client.clientBuyingTagList.Add(tag);
            }
            string[] required = demandTags;
            client.willAcceptItem = item =>
            {
                if (item == null || !item.IsTag(ExpansionIds.SpecialArtType))
                {
                    return false;
                }
                return required.All(item.IsTag);
            };

            client.AddBasicDialog();
            client.CompleteClientCreation();
            ModHelper.SetClientSource(client, ModEntry.ModId);
            return client;
        }

        // ================================================================ 自然来访

        /// <summary>每天开店时调用：普通顾客 10% 自然来访，触发后 3 天内不再触发。</summary>
        internal static void TryNaturalVisit()
        {
            if (PlayerStore.Instance == null || !ExpansionContent.ServiceBought)
            {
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
