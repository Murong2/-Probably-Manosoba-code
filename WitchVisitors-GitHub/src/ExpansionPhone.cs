using System;
using System.Collections.Generic;
using System.Linq;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：艺术联络人电话（号码 1208）。
    /// 流程（1.3.29 修订）：
    /// - 购买王尔德服务后，电话簿里出现「艺术联络人」；
    /// - 第一次拨通只说一段介绍，不召唤任何人，也不进冷却；
    /// - 之后拨通：A 普通爱好者（什么都收，次日到访）/ B 艺术鉴赏家（有特殊要求，三日后到访，付三倍）/
    ///   C 再考虑一下（直接挂断，不进冷却）；
    /// - A、B 都会开始计算 4 天冷却；鉴赏家第 4 天到访，当天电话还剩 1 天冷却，
    ///   因此到访日早上无法再召唤，第 5 天冷却归零后可再拨；
    /// - 需求在玩家点 B 的那一刻就落档（art_demand_device/tags），到店时只读这一份快照。
    ///   以前是到店时才读「最后一次掷出来的需求」，玩家若在到店当天早上先打电话，
    ///   电话会重掷需求并覆盖存档，导致顾客报出的要求变成新一轮的标签（1.3.28 的 bug）。
    /// - 冷却期间拨通只能「确认顾客需求」或挂断，确认时回放这一份快照（A 就是「什么都要」）。
    /// </summary>
    internal static class ExpansionPhone
    {
        internal const string DialogFuncId = "ArtClients";
        internal const string TriplePayFeatureKey = "artTriplePay";

        /// <summary>电话簿里显示的名字。游戏用 locID 查 ClientName 表，模组表里没有这个键，
        /// 所以配一个 Harmony 补丁直接返回这里的字面量。</summary>
        internal const string ContactName = "艺术联络人";
        internal const string ContactLocId = "witch_art_contact";

        // 电话选项节点用 PLAYER 作标题：气泡里只显示选项文案，回答写成它的 nextDialogue。
        private const string OptionTitle = "PLAYER";

        private const string KeyIntroDone = "art_phone_intro";
        private const string KeyLastChoice = "art_last_choice";

        /// <summary>召唤顾客后的电话冷却（天）。</summary>
        private const int CooldownDays = 4;

        /// <summary>鉴赏家从点单到到访的天数。开卷帘门时递减一次，故写 3 = 第 4 天到访。</summary>
        private const int SpecialArrivalDays = 3;

        /// <summary>预约单列表：每单形如「到访日|装置|标签+标签」，鉴赏家到店时取走最早的一单。</summary>
        private const string KeyOffers = "art_offers";

        /// <summary>点 B 时落档的需求快照（到店时只认这一份）。</summary>
        private const string KeyDemandDevice = "art_demand_device";
        private const string KeyDemandTags = "art_demand_tags";

        internal static long Number
        {
            get
            {
                long value;
                return long.TryParse(ExpansionIds.PhoneNumber, out value) ? value : 1208L;
            }
        }

        // ================================================================ 注册

        /// <summary>OnEnable 调用：注册电话对话、三倍结算特性，并给老存档补上电话条目。</summary>
        internal static void Init()
        {
            RegisterDialogs();
            EnsurePhoneClient();
        }

        /// <summary>
        /// 只做静态表注册（幂等）。这两张表不涉及本地化，所以可以在 OnEnable 立刻调用；
        /// 以前整块注册被推迟到「第一次开店生成顾客」，导致读档后直接打开电话簿拨 1208 时
        /// <c>PhoneClientList.DialogFuncs</c> 里还没有 "ArtClients"，电话会落到
        /// <c>PhoneDialogList.BugDialog()</c>（「当你看到了这个，说明有bug」）。
        /// </summary>
        internal static void RegisterDialogs()
        {
            PhoneClientList.DialogFuncs[DialogFuncId] = CreateDialog;
            ItemFeatureList.SpecialFeature[TriplePayFeatureKey] = CreateTriplePayFeature;
        }

        /// <summary>判断一个电话条目是不是「艺术联络人」（兼容老存档里 dialogFuncId 没写对/为空的情况）。</summary>
        internal static bool IsOurClient(StorePhoneClient client)
        {
            if (client == null)
            {
                return false;
            }
            if (client.dialogFuncId == DialogFuncId)
            {
                return true;
            }
            if (PlayerStore.Instance == null || PlayerStore.Instance.PhoneClientDict == null)
            {
                return false;
            }
            StorePhoneClient stored;
            return PlayerStore.Instance.PhoneClientDict.TryGetValue(Number, out stored)
                && ReferenceEquals(stored, client);
        }

        /// <summary>保证电话簿里有我们的条目（购买服务后、读档后都调用）。</summary>
        internal static void EnsurePhoneClient()
        {
            if (PlayerStore.Instance == null || PlayerStore.Instance.PhoneClientDict == null)
            {
                return;
            }
            if (PlayerStore.Instance.PhoneClientDict.ContainsKey(Number))
            {
                // 老存档里存的是旧冷却（3 天），这里原地改成新值，不顺带重置正在走的冷却。
                StorePhoneClient existing = PlayerStore.Instance.PhoneClientDict[Number];
                if (existing.dialogFuncId != DialogFuncId)
                {
                    // 旧条目可能带着空/错的功能名，拨号会落到 BugDialog，这里就地修好。
                    existing.dialogFuncId = DialogFuncId;
                }
                if (existing.cooldownDuration != CooldownDays)
                {
                    existing.cooldownDuration = CooldownDays;
                    if (existing.currentCooldown > CooldownDays)
                    {
                        existing.currentCooldown = CooldownDays;
                    }
                }
                return;
            }
            if (!ExpansionContent.ServiceBought)
            {
                return;
            }
            StorePhoneClient client = new StorePhoneClient();
            client.displayName = ContactName;
            client.locID = ContactLocId;
            client.dialogFuncId = DialogFuncId;
            client.cooldownDuration = CooldownDays;
            client.currentCooldown = 0;
            // 号码是跟着纸条一起送来的，所以直接显示在电话簿里。
            client.dialedBefore = true;
            client.phoneState = StorePhoneClient.PhoneState.Regular;
            client.alias = new List<string> { ExpansionIds.ClientNormalId, ExpansionIds.ClientSpecialId };
            PlayerStore.Instance.PhoneClientDict[Number] = client;
        }

        // ================================================================ 需求

        /// <summary>一份鉴赏家需求：从一台装置上掷出来的 1~2 个标签。</summary>
        internal sealed class Demand
        {
            internal string Device = "";
            internal string[] Tags = new string[0];

            internal string Text
            {
                get
                {
                    if (Tags == null || Tags.Length == 0)
                    {
                        return "特别的艺术品";
                    }
                    return string.Join("、", Tags.Select(ExpansionIds.DemandName));
                }
            }

            /// <summary>同时满足「special_art 类型 + 全部需求标签」才算收（AND）。</summary>
            internal bool Matches(GameItem item)
            {
                if (item == null || !item.IsTag(ExpansionIds.SpecialArtType))
                {
                    return false;
                }
                if (Tags == null)
                {
                    return true;
                }
                for (int i = 0; i < Tags.Length; i++)
                {
                    if (!item.IsTag(Tags[i]))
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        /// <summary>
        /// 掷一份需求（只掷，不落档）。落档发生在玩家点 B 的时候，见 <see cref="CommitDemand"/>：
        /// 落档之后再掷需求不会影响已经约好的那一位顾客。
        /// </summary>
        internal static Demand RollDemand()
        {
            // 先挑一台装置：从全部 11 台里随机，再从它的标签里取 1~2 个。
            string[] allDevices = ExpansionIds.DemandPools
                .SelectMany(pair => pair.Value)
                .Distinct()
                .ToArray();
            Demand demand = new Demand();
            demand.Device = allDevices[UnityEngine.Random.Range(0, allDevices.Length)];

            string[] deviceTags = ExpansionIds.DemandPools
                .Where(pair => pair.Value.Contains(demand.Device))
                .Select(pair => pair.Key)
                .ToArray();
            if (deviceTags.Length == 0)
            {
                deviceTags = ExpansionIds.DemandTags;
            }

            int tagCount = deviceTags.Length <= 1 ? 1 : UnityEngine.Random.Range(1, 3);
            demand.Tags = deviceTags
                .OrderBy(_ => UnityEngine.Random.value)
                .Take(tagCount)
                .ToArray();
            return demand;
        }

        /// <summary>玩家点「艺术鉴赏家」时调用：把这份需求连同「预计到访日」登记成一张预约单。
        /// 用预约单而不是单一变量，是因为电话冷却结束到开店之间存在一个空档（到访当天早上），
        /// 玩家这时再点一次 B 会登记第二单，两单各按各的日期回放，不会互相覆盖。</summary>
        internal static void CommitDemand(Demand demand)
        {
            if (demand == null)
            {
                return;
            }
            int day = StoryProgress.Day + SpecialArrivalDays;
            if (PlayerStore.Instance != null && PlayerStore.Instance.storeState == PlayerStore.StoreState.MORNING)
            {
                // 和 PlayerStore.QueueFuturClient 的 MORNING 规则保持一致：早上下单多算一天。
                day += 1;
            }
            string offer = day + "|" + (demand.Device ?? "") + "|" + string.Join("+", demand.Tags ?? new string[0]);
            string raw = ModHelper.GetModData(ModEntry.ModId, KeyOffers, "");
            ModHelper.SetModData(ModEntry.ModId, KeyOffers, string.IsNullOrEmpty(raw) ? offer : raw + ";" + offer);

            // 电话里「确认顾客需求」显示最近登记的这一份。
            ModHelper.SetModData(ModEntry.ModId, KeyDemandDevice, demand.Device ?? "");
            ModHelper.SetModData(ModEntry.ModId, KeyDemandTags, string.Join(",", demand.Tags ?? new string[0]));
        }

        /// <summary>鉴赏家到店时取走最早的那张预约单（同时把它从列表里删掉）。</summary>
        internal static Demand TakeDemandForArrival()
        {
            string raw = ModHelper.GetModData(ModEntry.ModId, KeyOffers, "");
            if (!string.IsNullOrEmpty(raw))
            {
                string[] offers = raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                int bestIndex = -1;
                int bestDay = int.MaxValue;
                for (int i = 0; i < offers.Length; i++)
                {
                    string[] parts = offers[i].Split(new[] { '|' }, StringSplitOptions.None);
                    int day;
                    if (parts.Length < 3 || !int.TryParse(parts[0], out day))
                    {
                        continue;
                    }
                    if (day < bestDay)
                    {
                        bestDay = day;
                        bestIndex = i;
                    }
                }
                if (bestIndex >= 0)
                {
                    string[] parts = offers[bestIndex].Split(new[] { '|' }, StringSplitOptions.None);
                    Demand demand = new Demand();
                    demand.Device = parts[1];
                    demand.Tags = parts[2].Split(new[] { '+' }, StringSplitOptions.RemoveEmptyEntries);

                    List<string> rest = offers.ToList();
                    rest.RemoveAt(bestIndex);
                    ModHelper.SetModData(ModEntry.ModId, KeyOffers, string.Join(";", rest));

                    ModHelper.SetModData(ModEntry.ModId, KeyDemandDevice, demand.Device ?? "");
                    ModHelper.SetModData(ModEntry.ModId, KeyDemandTags, string.Join(",", demand.Tags ?? new string[0]));
                    StoryKit.Log("[拓展] 鉴赏家到店，取用预约单：第 " + bestDay + " 天，需求 = " + demand.Text);
                    return demand;
                }
            }

            // 老存档兜底：没有预约单，只剩旧版那份「最后一次掷出来的需求」。
            string device = ModHelper.GetModData(ModEntry.ModId, KeyDemandDevice, "");
            string rawTags = ModHelper.GetModData(ModEntry.ModId, KeyDemandTags, "");
            string[] tags = string.IsNullOrEmpty(rawTags)
                ? new string[0]
                : rawTags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (string.IsNullOrEmpty(device) && tags.Length == 0)
            {
                return null;
            }
            Demand legacy = new Demand();
            legacy.Device = device ?? "";
            legacy.Tags = tags;
            return legacy;
        }

        /// <summary>最早一张预约单的需求标签（下一位到访的鉴赏家）；没有预约单时返回 null。
        /// 组装器界面的 ※ 用它标记「造出来就能交差」的装置。</summary>
        internal static string[] AwaitedDemandTags()
        {
            string raw = ModHelper.GetModData(ModEntry.ModId, KeyOffers, "");
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }
            string[] offers = raw.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            int bestIndex = -1;
            int bestDay = int.MaxValue;
            for (int i = 0; i < offers.Length; i++)
            {
                string[] parts = offers[i].Split(new[] { '|' }, StringSplitOptions.None);
                int day;
                if (parts.Length < 3 || !int.TryParse(parts[0], out day))
                {
                    continue;
                }
                if (day < bestDay)
                {
                    bestDay = day;
                    bestIndex = i;
                }
            }
            if (bestIndex < 0)
            {
                return null;
            }
            string[] chosen = offers[bestIndex].Split(new[] { '|' }, StringSplitOptions.None);
            return chosen[2].Split(new[] { '+' }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>最近一次落档的需求标签；从没落过档时返回空数组。</summary>
        internal static string[] StoredDemandTags()
        {
            string raw = ModHelper.GetModData(ModEntry.ModId, KeyDemandTags, "");
            if (string.IsNullOrEmpty(raw))
            {
                return new string[0];
            }
            return raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>鉴赏家需求的中文描述（电话里 / 到访时用）。</summary>
        internal static string GetDemandText()
        {
            string rawTags = ModHelper.GetModData(ModEntry.ModId, KeyDemandTags, "");
            if (string.IsNullOrEmpty(rawTags))
            {
                return "特别的艺术品";
            }
            string[] tags = rawTags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (tags.Length == 0)
            {
                return "特别的艺术品";
            }
            return string.Join("、", tags.Select(ExpansionIds.DemandName));
        }

        // ================================================================ 三倍结算特性

        private static ItemFeature CreateTriplePayFeature()
        {
            ItemFeature feature = new ItemFeature(ItemFeature.FeatureType.ClientTemporary);
            feature.identifier = TriplePayFeatureKey;
            feature.category = "ART_TRIPLE_PAY";
            feature.valueStage = ItemFeature.ValueStage.Market;
            feature.SetPublicDisplay("特殊需求");
            feature.SetActualDisplay("特殊需求");
            feature.isFeatureMatch = true;
            feature.SetPreExposedValueMod(200);
            return feature;
        }

        // ================================================================ 电话对话

        private static bool IntroDone
        {
            get { return ModHelper.GetModDataInt(ModEntry.ModId, KeyIntroDone, 0) == 1; }
        }

        private static string LastChoice
        {
            get { return ModHelper.GetModData(ModEntry.ModId, KeyLastChoice, ""); }
        }

        private static void MarkIntroDone()
        {
            ModHelper.SetModDataInt(ModEntry.ModId, KeyIntroDone, 1);
        }

        private static void SetLastChoice(string choice)
        {
            ModHelper.SetModData(ModEntry.ModId, KeyLastChoice, choice);
        }

        private static bool IsCooling(StorePhoneClient phone)
        {
            return phone != null && (phone.phoneState == StorePhoneClient.PhoneState.Cooldown || phone.currentCooldown > 0);
        }

        private static Dialogue CreateDialog(StorePhoneClient phone)
        {
            if (!IntroDone)
            {
                return CreateIntroDialog(phone);
            }
            if (IsCooling(phone))
            {
                return CreateCooldownDialog(phone);
            }
            return CreateRequestDialog(phone);
        }

        /// <summary>第一次拨通：只做介绍，不召唤，也不进冷却。</summary>
        private static Dialogue CreateIntroDialog(StorePhoneClient phone)
        {
            Dialogue line1 = new Dialogue();
            line1.SetText(ContactName, "很好，终于打通了。");
            Dialogue line2 = line1.NextDialogue();
            line2.SetText(ContactName, "听说你正在负责特殊艺术品的制作......");
            Dialogue line3 = line2.NextDialogue();
            line3.SetText(ContactName, "我可以为你介绍顾客，一切都会安全搞定。");
            Dialogue line4 = line3.NextDialogue();
            line4.SetText(ContactName, "这次通话到此为止，需要服务的话，记得打给我。");
            line4.SetEndAction(() =>
            {
                MarkIntroDone();
                StoryKit.Log("[拓展] 电话：艺术联络人首次通话结束，之后可以介绍顾客。");
                PhoneUIManager.Instance.OnPhoneDialogEnd();
            });
            return line1;
        }

        /// <summary>
        /// 正常状态：A 普通爱好者 / B 艺术鉴赏家 / C 再考虑一下。
        /// 原版电话 UI 的规则（DialoguePhoneUIManager.SelectChoice → ContinueConversation）：
        /// 点选项时先跑 Item3 回调，再把 currentDialog 指向 Item2，然后**直接跳到 Item2.nextDialogue 显示**；
        /// Item2 自己永远不会被显示、它的 endAction 也不会执行。气泡文字取 Item2.plainText。
        /// 所以：Item2 只放「选项文案」，回答和效果都写在回调里用 NextDialogue() 拼。
        /// </summary>
        private static Dialogue CreateRequestDialog(StorePhoneClient phone)
        {
            Dialogue head = new Dialogue();
            head.SetText(ContactName, "来看看吧。");

            // 需求在这里掷一次给玩家看；真正落档是玩家点 B 的时候（CommitDemand），
            // 这样之后再打开电话重掷需求，也不会把已经约好的那位顾客的要求改掉。
            Demand demand = RollDemand();

            Dialogue choiceNormal = new Dialogue();
            choiceNormal.SetText(OptionTitle, "普通爱好者，什么都收，次日到访。");

            Dialogue choiceSpecial = new Dialogue();
            choiceSpecial.SetText(OptionTitle, "艺术鉴赏家，有特殊要求，三日后到访。");

            Dialogue choiceThink = new Dialogue();
            choiceThink.SetText(OptionTitle, "再考虑一下");

            head.AddChoice(DirectoryMaster.Item("$"), "", "", choiceNormal, () =>
            {
                choiceNormal.NextDialogue()
                    .SetText(ContactName, "好的，备好货吧。")
                    .SetEndAction(() =>
                    {
                        if (phone != null)
                        {
                            phone.UseService();
                        }
                        SetLastChoice("A");
                        PlayerStore.Instance.QueueFuturClient(ExpansionIds.ClientNormalId, 1);
                        StoryKit.Log("[拓展] 电话：普通爱好者次日到访。");
                        PhoneUIManager.Instance.OnPhoneDialogEnd();
                    });
            });

            head.AddChoice(DirectoryMaster.Item("$"), "", "", choiceSpecial, () =>
            {
                choiceSpecial.NextDialogue()
                    .SetText(ContactName, "他想要特征为「" + demand.Text + "」的货，价格都好说。")
                    .SetEndAction(() =>
                    {
                        if (phone != null)
                        {
                            phone.UseService();
                        }
                        SetLastChoice("B");
                        CommitDemand(demand);
                        PlayerStore.Instance.QueueFuturClient(ExpansionIds.ClientSpecialId, SpecialArrivalDays);
                        StoryKit.Log("[拓展] 电话：鉴赏家 " + SpecialArrivalDays + " 天后到访，需求 = " + demand.Text);
                        PhoneUIManager.Instance.OnPhoneDialogEnd();
                    });
            });

            // C：再考虑一下，直接挂断，不进冷却。
            head.AddChoice(DirectoryMaster.Item("$"), "", "", choiceThink, () =>
            {
                StoryKit.Log("[拓展] 电话：这次先不叫顾客（不进冷却）。");
                PhoneUIManager.Instance.OnPhoneDialogEnd();
            });
            return head;
        }

        /// <summary>冷却期间：A 确认顾客需求 / B 没事，回答同样用 NextDialogue() 拼在回调里。</summary>
        private static Dialogue CreateCooldownDialog(StorePhoneClient phone)
        {
            Dialogue head = new Dialogue();
            head.SetText(ContactName, "我还没做好准备，有什么事吗？");

            Dialogue choiceConfirm = new Dialogue();
            choiceConfirm.SetText(OptionTitle, "确认顾客需求");

            Dialogue choiceNothing = new Dialogue();
            choiceNothing.SetText(OptionTitle, "没事");

            head.AddChoice(DirectoryMaster.Item("$"), "", "", choiceConfirm, () =>
            {
                string last = LastChoice;
                // 老存档可能只留下冷却状态没留下选项，这时按「有没有登记过需求」判断。
                bool specialLast = last == "B" || (last != "A" && GetDemandText() != "特别的艺术品");
                string reply = specialLast
                    ? "他想要特征为「" + GetDemandText() + "」的货，价格都好说。"
                    : "顾客什么都要，就这样吧。";
                choiceConfirm.NextDialogue()
                    .SetText(ContactName, reply)
                    .SetEndAction(() => PhoneUIManager.Instance.OnPhoneDialogEnd());
            });

            head.AddChoice(DirectoryMaster.Item("$"), "", "", choiceNothing, () =>
            {
                choiceNothing.NextDialogue()
                    .SetText(ContactName, "……行，那就这样。")
                    .SetEndAction(() => PhoneUIManager.Instance.OnPhoneDialogEnd());
            });
            return head;
        }
    }
}
