namespace WitchVisitors
{
    /// <summary>
    /// 把角色台词表里的三种反应装到 StoreClient 上：
    /// 放错类型商品的反应、成交后的反应、交易结束语。
    /// 放对商品的反应与“还有别的事吗”追问一律留空（见 Reactions 里的说明与 OnDealAccepted 补丁）。
    /// </summary>
    internal static class Reactions
    {
        internal static void Apply(StoreClient client, WitchCharacter witch)
        {
            if (client == null || witch == null)
            {
                return;
            }

            // 放错类型商品：由 PlayerStore.PlacedItemForSelling 的 else 分支播放。
            if (!string.IsNullOrEmpty(witch.WrongLine))
            {
                Dialogue wrong = new Dialogue();
                wrong.SetText(witch.DisplayName, witch.WrongLine);
                wrong.priority = 4;
                client.placedWrongItemWhenSellingToDialogue = wrong;
            }

            // 放对类型商品：按要求保持空白，不设置。
            client.placeRightItemWhenSellingToDialogue = null;

            // 成交后的反应：由 PlayerStore / NegociationUIManager 在成交时播放。
            // 原版每个顾客每次来访只播一次（acceptDealDialoguePlayed），这里在播完后复位，
            // 让“每次完成交易”都能听到这句反应。
            if (!string.IsNullOrEmpty(witch.AcceptLine))
            {
                Dialogue accept = new Dialogue();
                accept.SetText(witch.DisplayName, witch.AcceptLine);
                accept.priority = 4;
                accept.SetEndAction(() => client.acceptDealDialoguePlayed = false);
                client.acceptDealDialogue = accept;
            }

            // 结束语：在我们自己的 OnDealAccepted 补丁里，等交易完成时接在成交反应后面播放。
            if (!string.IsNullOrEmpty(witch.DoneLine))
            {
                Dialogue done = new Dialogue();
                done.SetText(witch.DisplayName, witch.DoneLine);
                done.priority = 4;
                done.SetEndAction(DismissClient);
                client.allDoneDialogue = done;
            }
        }

        private static void DismissClient()
        {
            if (PlayerStore.Instance != null)
            {
                PlayerStore.Instance.DismissCurrentClient(callNextWhenPossible: false);
            }
        }
    }
}
