using System;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：E1 事件（第 19 天必定触发）与王尔德服务「处刑装置制作」。
    /// - E1 只播台词，讲杰克逊博士带来处刑装置的新生意；
    /// - 服务售价 400 信用点，购买后赠送锻造器、组装器与电话纸条；
    /// - 服务在 E1 完成前不出现在服务列表里。
    /// </summary>
    internal static class ExpansionContent
    {
        internal const string E1ClientId = "witch_art_e1";

        private const string KeyE1Done = "art_e1_done";
        private const string KeyServiceBought = "art_service";
        private const string KeyManualGifted = "art_manual_gift";

        /// <summary>注册时保存的定义本体，用来同步 hidden（界面过滤读的是它）。</summary>
        private static NetworkUpgrade serviceDefinition;

        // ================================================================ 存档标记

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

        internal static bool E1Done
        {
            get { return GetInt(KeyE1Done, 0) == 1; }
        }

        internal static bool ServiceBought
        {
            get { return GetInt(KeyServiceBought, 0) == 1; }
        }

        // ================================================================ 每日检查

        /// <summary>
        /// 每天开店最后一步调用：第 19 天起安排 E1。
        /// 「谈完才算完」：只有台词真正播完才置 art_e1_done，
        /// 所以玩家遣散、没轮到他、或直接关门过夜，第二天会再来一次。
        /// </summary>
        internal static void CheckDaily()
        {
            if (PlayerStore.Instance == null || StoryProgress.Day < 19)
            {
                return;
            }
            if (E1Done)
            {
                return;
            }
            if (HasE1ClientInQueue())
            {
                return;
            }
            InsertMiddle(CreateE1Client());
            StoryKit.Log("[拓展] E1 已安排进队伍（第 " + StoryProgress.Day + " 天）。");
        }

        private static bool HasE1ClientInQueue()
        {
            StoreClientManager manager = PlayerStore.Instance.storeClientManager;
            if (manager == null || manager.clientStack == null)
            {
                return false;
            }
            foreach (StoreClient client in manager.clientStack)
            {
                if (client != null && client.identifier == E1ClientId)
                {
                    return true;
                }
            }
            return false;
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

        private static StoreClient CreateE1Client()
        {
            StoreClient client = new StoreClient();
            client.identifier = E1ClientId;
            client.displayName = LocHelper.GetLocalizedClientName("name_dr._jackson");
            client.spriteName = ResolveJacksonSprite();
            client.clientFaction = StoreClient.FACTION_LOWER;
            client.clientIntent = StoreClient.ClientIntent.DIALOGUE;
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";

            Dialogue head = null;
            head = StoryKit.ClientLine(head, "我又回来了！不过这次有些别的事情。");
            head = StoryKit.ClientLine(head, "那些自称魔女的小姑娘，你还有印象吗？");
            head = StoryKit.ClientLine(head, "我知道了很多有关魔女的事情。");
            head = StoryKit.ClientLine(head, "几天前有只歪着头的猫头鹰来拜访我的店……细节就不提了，是很奇妙的经历。");
            head = StoryKit.ClientLine(head, "总之，你对制作处刑装置感兴趣吗？");
            head = StoryKit.ClientLine(head, "有需求就有市场。上层区的一些人，为了享乐什么新鲜玩意都感兴趣。");
            head = StoryKit.ClientLine(head, "当然，你可以考虑考虑再做决定。");
            head = StoryKit.ClientLine(head, "最好也别当着那些小姑娘的面拿出来。");
            head = StoryKit.ClientLine(head, "不过，其实也只是微缩模型。更多细节，去看看王尔德的服务吧。");
            StoryKit.End(head, () =>
            {
                SetInt(KeyE1Done, 1);
                RefreshServiceVisibility();
                StoryKit.Log("[拓展] E1 台词播放完毕，王尔德的服务已解锁。");
                if (DialogUIManager.Instance != null)
                {
                    DialogUIManager.Instance.CurrentClientLeave(0.25f);
                }
            });

            client.mainDialogue = head;
            ModHelper.SetClientSource(client, ModEntry.ModId);
            client.CanReturn = false;
            client.CanReturnAsBuyer = false;
            StoryKit.HookPlayerRemoval(client);
            return client;
        }

        // ================================================================ 立绘

        /// <summary>
        /// 杰克逊博士是下层区的夜间地点商人（老板叫「发明家」，原版两个顾客都叫他博士）。
        /// 原版 CreateInventor / CreateInventorStorage 用的是 SpriteDict.GetInventorSpriteName()（键 "inventor"）
        /// 与 FACTION_LOWER_LEVEL，这里照抄；找不到该键时退回下层区通用男性立绘。
        /// </summary>
        private static string ResolveJacksonSprite()
        {
            SpriteDict dict = SpriteDict.Instance;
            if (dict != null && dict.spriteDictionary != null)
            {
                string[] candidates = { SpriteDict.GetInventorSpriteName(), "jackson", "dr_jackson" };
                for (int i = 0; i < candidates.Length; i++)
                {
                    if (dict.spriteDictionary.ContainsKey(candidates[i]))
                    {
                        return candidates[i];
                    }
                }
            }
            StoryKit.Log("[拓展] 找不到杰克逊博士的专属立绘，退回下层区男性立绘。");
            return SpriteDict.GetRandomLowerMaleSpriteName();
        }

        // ================================================================ 王尔德服务

        /// <summary>OnEnable 时调用：注册「处刑装置制作」，并按存档把已购状态补回去。</summary>
        internal static void RegisterService()
        {
            NetworkUpgrade def = new NetworkUpgrade(ExpansionIds.ServiceId)
            {
                subtitle = "Service",
                cost = 400,
                state = 1,
                iconKey = "RUINED_MACHINE1",
                hidden = !E1Done,
                titleProvider = () => "处刑装置制作",
                descriptionProvider = () =>
                    "向王尔德订购一整套处刑装置工具。购买后赠送锻造器、组装器和一张电话纸条。",
                alreadyBoughtProvider = () => "已订购"
            };
            serviceDefinition = def;
            NetworkUpgrade.RegisterModUpgrade(def, OnServiceUnlocked);

            if (ServiceBought && PlayerStore.Instance != null && PlayerStore.Instance.networkUpgrade != null)
            {
                NetworkUpgrade runtime;
                if (PlayerStore.Instance.networkUpgrade.TryGetValue(ExpansionIds.ServiceId, out runtime) && runtime != null)
                {
                    runtime.state = 2;
                    runtime.hidden = false;
                }
            }
        }

        /// <summary>E1 完成/读档时刷新服务条目是否可见。</summary>
        /// <remarks>
        /// 王尔德的网络界面（WildNetworkUI.BuildTabs）过滤的是「定义表」里的 hidden，
        /// 而定义表是 RegisterModUpgrade 时 modDefinitions 的 CopyForRuntime 副本，
        /// 所以必须同时改定义本体，只改 PlayerStore 里的运行时副本不会生效。
        /// </remarks>
        internal static void RefreshServiceVisibility()
        {
            if (serviceDefinition != null)
            {
                serviceDefinition.hidden = !E1Done;
                NetworkUpgrade.InvalidateDefinitions();
            }
            if (PlayerStore.Instance == null || PlayerStore.Instance.networkUpgrade == null)
            {
                return;
            }
            NetworkUpgrade runtime;
            if (PlayerStore.Instance.networkUpgrade.TryGetValue(ExpansionIds.ServiceId, out runtime) && runtime != null)
            {
                runtime.hidden = !E1Done;
            }
        }

        /// <summary>购买成功回调：把整套设备送到店里。</summary>
        private static void OnServiceUnlocked()
        {
            SetInt(KeyServiceBought, 1);
            GiveToStore(ExpansionIds.ForgeId, "锻造器");
            GiveToStore(ExpansionIds.AssemblerId, "组装器");
            GiveToStore(ExpansionIds.PhoneNoteId, "艺术品顾客电话纸条");
            GiveToStore(ExpansionIds.ManualId, "处刑装置组装手册");
            SetInt(KeyManualGifted, 1);
            ExpansionPhone.EnsurePhoneClient();
            StoryKit.Log("[拓展] 已购买处刑装置制作服务，赠送锻造器 / 组装器 / 电话纸条。");
        }

        /// <summary>
        /// 补发：老存档在 1.3.20 之前买过服务时没有拿到手册。每天开店时检查一次，
        /// 已经买过服务、却没有发过手册的就补一本（只补一次，靠存档标记去重）。
        /// </summary>
        internal static void EnsureServiceGifts()
        {
            if (!ServiceBought || GetInt(KeyManualGifted, 0) == 1)
            {
                return;
            }
            GiveToStore(ExpansionIds.ManualId, "处刑装置组装手册");
            SetInt(KeyManualGifted, 1);
            StoryKit.Log("[拓展] 补发：处刑装置组装手册。");
        }

        private static void GiveToStore(string identifier, string displayName)
        {
            GameItem item = DirectoryMaster.Item(identifier, false);
            if (item == null)
            {
                StoryKit.Log("[拓展] 赠送失败，物品不存在：" + identifier);
                return;
            }
            GeneralHelper.SetItemOwned(item, true);
            GraphUtils.EmporiumTryAdd(item);
            StoryKit.Notify("收到赠送：" + displayName);
        }
    }
}
