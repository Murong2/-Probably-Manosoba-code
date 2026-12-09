using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>索要 / 捐赠类节点的验收条件（按件数累计，跨天保存）。</summary>
    internal sealed class Requirement
    {
        internal int Node;
        internal string Key;
        internal bool Donation;
        internal int AmountCount = 1;
        internal long ValueNeed;
        internal string[] AnyTags;
        internal string[] AllTags;
        internal string[] AnyIds;
        internal string IdContains;
        internal string[] ExcludedIds;
        internal string[] DistinctTags;
        internal string PartialLine;
        internal string NoneLine;
        internal string DoneLine;

        /// <summary>再次到访时的开场白（第一次到访不用）。</summary>
        internal string RevisitLine;
        internal Action OnCompleted;
        internal Action RefusedAction;
        internal int RevisitDays = 3;

        /// <summary>不论是否满足，遣散后都算节点完成（剧本 17 号节点）。</summary>
        internal bool AdvanceAnyway;

        /// <summary>是否已经结算过（避免出售瞬间与遣散时重复推进节点）。</summary>
        internal bool Completed;

        /// <summary>自定义验收（例如按水质判断的水类收购），优先于标签/清单判断。</summary>
        internal Func<GameItem, bool> AcceptCheck;

        internal Requirement Check(Func<GameItem, bool> check)
        {
            AcceptCheck = check;
            return this;
        }

        internal static Requirement Sell(int node, string key)
        {
            return new Requirement { Node = node, Key = key, Donation = false };
        }

        internal static Requirement Donate(int node, string key)
        {
            return new Requirement { Node = node, Key = key, Donation = true };
        }

        internal Requirement Tags(params string[] tags)
        {
            AllTags = tags;
            return this;
        }

        internal Requirement TagsAny(params string[] tags)
        {
            AnyTags = tags;
            return this;
        }

        internal Requirement Amount(int amount)
        {
            AmountCount = Mathf.Max(1, amount);
            return this;
        }

        internal Requirement NeedDistinctTags(params string[] tags)
        {
            DistinctTags = tags;
            return this;
        }

        internal Requirement ExcludeIds(params string[] ids)
        {
            ExcludedIds = ids;
            return this;
        }

        /// <summary>指定物品清单（与 TagsAny 取并集：清单里的 id 或任意标签匹配即可）。</summary>
        internal Requirement Ids(params string[] ids)
        {
            AnyIds = ids;
            return this;
        }

        /// <summary>id 里包含某段文字（例如“名字里带超科技的道具”）。</summary>
        internal Requirement IdName(string keyword)
        {
            IdContains = keyword;
            return this;
        }

        /// <summary>按成交金额验收（例如“卖出 ≥120 信用点”）。</summary>
        internal Requirement Value(long value)
        {
            ValueNeed = value;
            return this;
        }

        /// <summary>交一部分就给一句提示（在交货那一刻播）。</summary>
        internal Requirement Partial(string line)
        {
            PartialLine = line;
            return this;
        }

        internal Requirement Lines(string partial, string none, string done)
        {
            PartialLine = partial;
            NoneLine = none;
            DoneLine = done;
            return this;
        }

        /// <summary>再次到访时的开场白。</summary>
        internal Requirement Revisit(string line)
        {
            RevisitLine = line;
            return this;
        }

        internal Requirement OnDone(Action action)
        {
            OnCompleted = action;
            return this;
        }

        internal Requirement OnRefused(Action action)
        {
            RefusedAction = action;
            return this;
        }

        internal bool Accepts(GameItem item)
        {
            if (item == null || item.identifier == null)
            {
                return false;
            }
            if (AcceptCheck != null)
            {
                return AcceptCheck(item);
            }
            if (ExcludedIds != null && ExcludedIds.Any(id => item.identifier == id || item.identifier.StartsWith(id)))
            {
                return false;
            }
            bool hasList = (AnyIds != null && AnyIds.Length > 0)
                || !string.IsNullOrEmpty(IdContains)
                || (AnyTags != null && AnyTags.Length > 0);
            if (hasList)
            {
                bool matched = false;
                if (AnyIds != null && AnyIds.Any(id => item.identifier == id || item.identifier.StartsWith(id)))
                {
                    matched = true;
                }
                if (!matched && !string.IsNullOrEmpty(IdContains)
                    && (item.identifier.IndexOf(IdContains, StringComparison.OrdinalIgnoreCase) >= 0
                        || (item.GetDisplayName(false) ?? "").IndexOf(IdContains, StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    matched = true;
                }
                if (!matched && AnyTags != null && AnyTags.Any(tag => item.IsTag(tag)))
                {
                    matched = true;
                }
                if (!matched)
                {
                    return false;
                }
            }
            if (AllTags != null && AllTags.Length > 0 && !AllTags.All(tag => item.IsTag(tag)))
            {
                return false;
            }
            return true;
        }

        internal string KeyOf(string suffix)
        {
            return "req_" + Node + "_" + Key + "_" + suffix;
        }
    }

    /// <summary>剧情组装工具：台词链、选项、收购顾客、索要顾客、赠送。</summary>
    internal static class StoryKit
    {
        internal static readonly Action Dismiss = () =>
        {
            if (PlayerStore.Instance != null)
            {
                PlayerStore.Instance.DismissCurrentClient(callNextWhenPossible: false);
            }
        };

        internal static void DismissDialog()
        {
            if (DialogUIManager.Instance != null)
            {
                DialogUIManager.Instance.CurrentClientLeave();
            }
        }

        // 台词链：调用方一直拿着“链头”，后续台词会自动接到链尾。
        // （原来直接返回新节点，导致 mainDialogue 只指向最后一句，顾客只会说最后一句。）
        private static readonly Dictionary<Dialogue, Dialogue> ChainHeads = new Dictionary<Dialogue, Dialogue>();
        private static readonly Dictionary<Dialogue, Dialogue> ChainTails = new Dictionary<Dialogue, Dialogue>();

        internal static Dialogue Tail(Dialogue node)
        {
            if (node == null)
            {
                return null;
            }
            Dialogue root = ChainHeads.TryGetValue(node, out Dialogue head) ? head : node;
            return ChainTails.TryGetValue(root, out Dialogue tail) ? tail : root;
        }

        internal static void AttachTail(Dialogue head, Dialogue continuation)
        {
            if (head == null || continuation == null)
            {
                return;
            }
            Dialogue tail = Tail(head);
            tail.SetNextDialogue(continuation);
            Dialogue root = ChainHeads.TryGetValue(head, out Dialogue rootOfHead) ? rootOfHead : head;
            ChainHeads[continuation] = root;
            ChainTails[root] = continuation;
            ChainTails[continuation] = continuation;
        }

        /// <summary>把“结束动作”挂到整段对话的最后一句（挂在第一句会导致读完一句就触发）。</summary>
        internal static void End(Dialogue chain, Action action)
        {
            Dialogue tail = Tail(chain) ?? chain;
            if (tail != null)
            {
                tail.SetEndAction(action);
            }
        }

        private static Dialogue Append(Dialogue previous, string speaker, string text, Action onStart)
        {
            Dialogue node = new Dialogue();
            node.SetText(speaker, text);
            if (onStart != null)
            {
                node.SetStartAction(onStart);
            }
            if (previous == null)
            {
                ChainHeads[node] = node;
                ChainTails[node] = node;
                return node;
            }
            Dialogue root = ChainHeads.TryGetValue(previous, out Dialogue foundRoot) ? foundRoot : previous;
            Dialogue tail = ChainTails.TryGetValue(root, out Dialogue foundTail) ? foundTail : previous;
            tail.SetNextDialogue(node);
            ChainHeads[node] = root;
            ChainTails[root] = node;
            ChainTails[node] = node;
            return root;
        }

        internal static Dialogue ClientLine(Dialogue previous, string text, Action onStart = null)
        {
            return Append(previous, "CLIENT", text, onStart);
        }

        internal static Dialogue PlayerLine(Dialogue previous, string text)
        {
            return Append(previous, "PLAYER", text, null);
        }

        internal static void Notify(string message)
        {
            if (StoreUIManager.Instance != null)
            {
                StoreUIManager.Instance.Notify(message, "default");
            }
        }

        internal static void Log(string message)
        {
            if (ModEntry.Log != null)
            {
                ModEntry.Log.Log(message);
            }
        }

        internal static StoreClient FinishBuy(StoreClient client, WitchCharacter witch, Dialogue head,
            int budget, params string[] tags)
        {
            client.SetBudget(budget);
            if (tags != null)
            {
                foreach (string tag in tags)
                {
                    if (!string.IsNullOrEmpty(tag))
                    {
                        client.clientBuyingTagList.Add(tag);
                    }
                }
            }
            client.mainDialogue = head;
            ApplyReactionsAndSource(client, witch);
            // 索要/捐赠节点：完全不触发“成交后的反应 / 结束语”，台词只由我们按进度控制。
            SilenceDealDialogue(client);
            client.CompleteClientCreation();
            return client;
        }

        /// <summary>纯对话顾客：绑好台词/反应/来源后返回。</summary>
        internal static StoreClient FinishDialogue(StoreClient client, WitchCharacter witch, Dialogue head)
        {
            // 纯对话节点：说完最后一句就自己离开，不需要玩家再点遣散。
            End(head, () =>
            {
                if (DialogUIManager.Instance != null)
                {
                    DialogUIManager.Instance.CurrentClientLeave(0.25f);
                }
            });
            client.mainDialogue = head;
            ApplyReactionsAndSource(client, witch);
            client.CompleteClientCreation();
            return client;
        }

        internal static StoreClient FinishRequirement(StoreClient client, WitchCharacter witch, Dialogue head,
            Requirement requirement, int budget)
        {
            if (!requirement.Donation && requirement.ValueNeed > 0 && budget < requirement.ValueNeed + 100)
            {
                budget = (int)requirement.ValueNeed + 100;
            }
            // 第二次及以后到访，用剧本里的“再度来访”开场白替换整段对话。
            if (StoryProgress.BumpVisit(requirement.Node) > 0 && !string.IsNullOrEmpty(requirement.RevisitLine))
            {
                head = ClientLine(null, requirement.RevisitLine);
            }
            client.SetBudget(budget);
            client.willAcceptItem = requirement.Accepts;
            if (requirement.Donation)
            {
                // 捐赠类：交完/交一部分都不要自动离店，也不要弹成交反应，等玩家按铃。
                client.clientIntent = StoreClient.ClientIntent.SELLNBUY;
                client.acceptDealDialogue = null;
                client.allDoneDialogue = null;
                client.repeatDialogue = null;
            }
            if (requirement.AnyTags != null)
            {
                foreach (string tag in requirement.AnyTags)
                {
                    client.clientBuyingTagList.Add(tag);
                }
            }
            if (requirement.AllTags != null)
            {
                foreach (string tag in requirement.AllTags)
                {
                    if (!client.clientBuyingTagList.Contains(tag))
                    {
                        client.clientBuyingTagList.Add(tag);
                    }
                }
            }
            StoryProgress.RegisterRequirement(requirement);
            AddRequirementToDialogue(head, requirement);
            // head 始终是整段对话的第一句（ClientLine 现在返回链头）。
            client.mainDialogue = head;
            ApplyReactionsAndSource(client, witch);
            client.CompleteClientCreation();
            return client;
        }

        /// <summary>彻底去掉这位顾客的成交反应、结束语与重复对话。</summary>
        internal static void SilenceDealDialogue(StoreClient client)
        {
            if (client == null)
            {
                return;
            }
            client.acceptDealDialogue = null;
            client.allDoneDialogue = null;
            client.repeatDialogue = null;
            client.acceptDealDialoguePlayed = false;
        }

        /// <summary>
        /// 把柜台前的顾客切换成「当场收货」：意图改收购、预算 0、只收要求范围内的物品。
        /// 用于节点 13 选完分支后，玩家直接把货摆上柜台交给她。
        /// </summary>
        internal static void ArmRequirement(StoreClient client, Requirement requirement)
        {
            if (client == null || requirement == null)
            {
                return;
            }
            // 用 SELLNBUY：原版 IsClientBusinessDone 对这种意图恒为 false，
            // 所以交了一件（预算还是 0）也不会像普通收购顾客那样自动离店，必须等玩家按铃。
            client.clientIntent = StoreClient.ClientIntent.SELLNBUY;
            client.dismissable = true;
            client.SetBudget(requirement.Donation ? 0 : (int)requirement.ValueNeed + 100);
            // 不要「成交反应 / 结束语」：否则交一件就先播成交台词再自动离店。
            SilenceDealDialogue(client);
            client.willAcceptItem = requirement.Accepts;
            if (requirement.AnyTags != null)
            {
                foreach (string tag in requirement.AnyTags)
                {
                    if (!string.IsNullOrEmpty(tag) && !client.clientBuyingTagList.Contains(tag))
                    {
                        client.clientBuyingTagList.Add(tag);
                    }
                }
            }
            if (requirement.AllTags != null)
            {
                foreach (string tag in requirement.AllTags)
                {
                    if (!string.IsNullOrEmpty(tag) && !client.clientBuyingTagList.Contains(tag))
                    {
                        client.clientBuyingTagList.Add(tag);
                    }
                }
            }
            StoryProgress.RegisterRequirement(requirement);
            Log("[剧情] 节点 " + requirement.Node + " 已切换为当场交货（" + requirement.Key + "）。");
        }

        internal static Dialogue AddRequirementToDialogue(Dialogue head, Requirement requirement)
        {
            if (StoryProgress.IsRequirementSatisfied(requirement))
            {
                Dialogue done = ClientLine(head, requirement.DoneLine ?? "这些正好。");
                done.SetEndAction(() => StoryProgress.CompleteRequirement(requirement));
                return done;
            }
            // 未完成 / 只提供一部分的台词不在到访时播放：
            // 等到玩家没满足要求就遣散顾客时，由 StoryProgress.TryBeginRequirementFarewell 播完再走。
            return head;
        }

        internal static void AddChoice(Dialogue line, string name, string description, Dialogue next,
            Action action = null, Func<bool> enabled = null)
        {
            if (line == null)
            {
                return;
            }
            // 选项要挂在整段对话的最后一句上，玩家读完前面的台词才看到选项。
            Dialogue tail = Tail(line) ?? line;
            // 原版选项气泡显示的是「选择后那段对话的第一句」，
            // 所以这里先垫一句玩家台词作为选项文字，再接上原本的反应对话。
            Dialogue option = Append(null, "PLAYER", name, null);
            if (next != null)
            {
                AttachTail(option, next);
            }
            GameItem icon = DirectoryMaster.Item("$");
            tail.AddChoice(icon, name, description, option, action, enabled);
        }

        internal static void GiveGift(string identifier, string displayName, string description = null)
        {
            GiveGiftItem(identifier, displayName, description);
        }

        /// <summary>赠送并返回生成的物品（失败返回 null）。</summary>
        internal static GameItem GiveGiftItem(string identifier, string displayName, string description = null)
        {
            GameItem item = DirectoryMaster.Item(identifier, false);
            if (item == null)
            {
                ModEntry.Log.Warning("赠送物品不存在: " + identifier);
                return null;
            }
            return GiveExistingItem(item, displayName, description);
        }

        /// <summary>赠送一个已经构造/改好状态的物品（例如巨型营养果、特定熟度的荧光莓）。</summary>
        internal static GameItem GiveExistingItem(GameItem item, string displayName, string description = null)
        {
            if (item == null || PlayerStore.Instance == null)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(description))
            {
                item.shortDescription = description;
            }
            PlayerStore.Instance.AddDirectSellingItemToTableMiddle(item, isOwend: true);
            Notify("收到赠送：" + (string.IsNullOrEmpty(displayName) ? item.identifier : displayName));
            return item;
        }

        internal static void ApplyReactionsAndSource(StoreClient client, WitchCharacter witch)
        {
            if (witch != null)
            {
                Reactions.Apply(client, witch);
            }
            ModHelper.SetClientSource(client, ModEntry.ModId);
            // 模组顾客不参与原版“化学反馈/回头客”：卖掉麻醉品等不会让她们第二天以反馈顾客身份再回来。
            client.CanReturn = false;
            client.CanReturnAsBuyer = false;
            HookPlayerRemoval(client);
        }

        /// <summary>
        /// 给模组顾客挂上「被玩家开火打死 / 被逮捕」的回调（保留原本已有的回调）。
        /// </summary>
        internal static void HookPlayerRemoval(StoreClient client)
        {
            if (client == null)
            {
                return;
            }
            Action prevShot = client.onShotDead;
            client.onShotDead = () =>
            {
                if (prevShot != null)
                {
                    prevShot();
                }
                StoryProgress.OnPlayerRemovedOurClient(client);
            };
            Action prevCapture = client.onCaptureAction;
            client.onCaptureAction = () =>
            {
                if (prevCapture != null)
                {
                    prevCapture();
                }
                StoryProgress.OnPlayerRemovedOurClient(client);
            };
        }

        internal static bool HasAnyItemOfTag(string tag)
        {
            EmporiumEntry entry = EmporiumEntry.Instance;
            if (entry == null)
            {
                return false;
            }
            return entry.GetAllOwnedItems().Any(item => item != null && item.IsTag(tag));
        }

        internal static bool IsGiftItemOfTag(GameItem item, string tag)
        {
            return item != null && item.IsTag(tag);
        }
    }
}
