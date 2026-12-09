using System.Collections.Generic;

namespace WitchVisitors
{
    /// <summary>
    /// 神秘的拾荒客：主线【10】完成后第二天第一次来访，之后每 7 天一次。
    /// 售卖原版拾荒客的货单，并额外摆出玩家尚未拥有的【监牢之物】（每次最多 2 件）。
    /// 10 件监牢之物集齐、或主线走到【BE1】/【HE1】结束时永久关闭。
    /// </summary>
    internal static class MysteryScavenger
    {
        internal const string Id = "mystery_scavenger";
        internal const string DisplayName = "神秘的拾荒客";

        private const string DayKey = "mystery_day";
        private const string ClosedKey = "mystery_closed";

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

        internal static bool IsClosed
        {
            get { return GetInt(ClosedKey, 0) == 1; }
        }

        /// <summary>【10】完成：安排第二天首次来访。</summary>
        internal static void ScheduleFirst()
        {
            if (IsClosed || GetInt(DayKey, 0) > 0)
            {
                return;
            }
            SetInt(DayKey, StoryProgress.Day + 1);
            StoryKit.Log("[拾荒客] 已安排首次来访：第 " + (StoryProgress.Day + 1) + " 天。");
        }

        internal static void Close()
        {
            if (IsClosed)
            {
                return;
            }
            SetInt(ClosedKey, 1);
            StoryKit.Log("[拾荒客] 已关闭，不再来访。");
        }

        /// <summary>每天开店时调用。</summary>
        internal static void CheckDaily()
        {
            if (IsClosed || PlayerStore.Instance == null || StoreClientManagerMissing())
            {
                return;
            }

            int scheduled = GetInt(DayKey, 0);
            if (scheduled <= 0)
            {
                // 老存档：更新版本时已经过了【10】，补一次排期（第二天首次来访）。
                if (!StoryProgress.IsMainDone && StoryProgress.NextNode >= 11)
                {
                    ScheduleFirst();
                }
                return;
            }

            int day = StoryProgress.Day;
            if (day < scheduled)
            {
                return;
            }

            List<string> pending = JailItems.PendingIds();
            if (pending.Count == 0)
            {
                // 十件监牢之物都已经被玩家收齐，拾荒客不再来历。
                StoryKit.Log("[拾荒客] 监牢之物已集齐，关闭。");
                Close();
                return;
            }

            SetInt(DayKey, day + 7);
            InsertMiddle(CreateClient(pending));
        }

        private static bool StoreClientManagerMissing()
        {
            return PlayerStore.Instance.storeClientManager == null;
        }

        private static StoreClient CreateClient(List<string> pending)
        {
            StoreClient client = new StoreClient();
            client.identifier = Id;
            client.displayName = DisplayName;
            client.spriteName = SpriteDict.GetRandomLowerLevelSpriteName();
            client.clientFaction = WitchRoster.LowerLevel;
            client.clientIntent = StoreClient.ClientIntent.SELL;
            client.isOfferWholesale = true;
            client.wholesaleDiscount = -UnityEngine.Random.Range(15, 26);
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";

            // 开场就把原版拾荒客的货单铺到前台，再补上这次能卖的两件监牢之物。
            Dialogue head = StoryKit.ClientLine(null, "……这些东西，要看看吗？", () =>
            {
                // 神秘拾荒客复用原版货单，但按需求不带木材。
                ExpansionLoot.SuppressScavWood();
                try
                {
                    StoreClientList.AddScavGeneralStock();
                }
                finally
                {
                    ExpansionLoot.ReleaseScavWood();
                }
                StockJailItems(pending);
            });
            client.mainDialogue = head;
            client.AddBasicDialog();
            client.CompleteClientCreation();
            return client;
        }

        private static void StockJailItems(List<string> pending)
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }

            // 从还没拥有的监牢之物里随机挑 2 件（不足 2 件就全摆）。
            var chosen = new List<string>(pending);
            for (int i = chosen.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                string tmp = chosen[i];
                chosen[i] = chosen[j];
                chosen[j] = tmp;
            }

            int count = chosen.Count < 2 ? chosen.Count : 2;
            for (int i = 0; i < count; i++)
            {
                PlayerStore.Instance.AddDirectSellingItemToTable(chosen[i]);
            }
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
            StoryKit.Log("[拾荒客] 已加入今日队伍，位置 " + index + "/" + count + "。");
        }
    }
}
