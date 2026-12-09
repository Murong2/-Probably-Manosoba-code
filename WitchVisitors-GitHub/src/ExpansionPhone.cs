using System;
using System.Collections.Generic;
using System.Linq;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：艺术联络人电话（号码 1208）。
    /// 流程（1.3.13 按用户新稿重写）：
    /// - 购买王尔德服务后，电话簿里出现「艺术联络人」；
    /// - 第一次拨通只说一段介绍，不召唤任何人，也不进冷却；
    /// - 之后拨通：A 普通爱好者（什么都收，次日到访）/ B 艺术鉴赏家（有特殊要求，三日后到访，付三倍）/
    ///   C 再考虑一下（直接挂断，不进冷却）；
    /// - A、B 都会开始计算 3 天冷却，冷却期间拨通只能「确认顾客需求」或挂断，
    ///   确认时回放上一轮登记的需求（A 就是「什么都要」）。
    /// </summary>
    internal static class ExpansionPhone
    {
        private const string DialogFuncId = "ArtClients";
        internal const string TriplePayFeatureKey = "artTriplePay";

        /// <summary>电话簿里显示的名字。游戏用 locID 查 ClientName 表，模组表里没有这个键，
        /// 所以配一个 Harmony 补丁直接返回这里的字面量。</summary>
        internal const string ContactName = "艺术联络人";
        internal const string ContactLocId = "witch_art_contact";

        // 电话选项节点用 PLAYER 作标题：气泡里只显示选项文案，回答写成它的 nextDialogue。
        private const string OptionTitle = "PLAYER";

        private const string KeyIntroDone = "art_phone_intro";
        private const string KeyLastChoice = "art_last_choice";

        private const int CooldownDays = 3;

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
            PhoneClientList.DialogFuncs[DialogFuncId] = CreateDialog;
            ItemFeatureList.SpecialFeature[TriplePayFeatureKey] = CreateTriplePayFeature;
            EnsurePhoneClient();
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
                // 老存档里存的是旧冷却（5 天），这里原地改成新值，不顺带重置正在走的冷却。
                StorePhoneClient existing = PlayerStore.Instance.PhoneClientDict[Number];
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

        /// <summary>电话里随机生成鉴赏家的需求，返回给玩家看的中文描述。</summary>
        internal static string RollDemand()
        {
            // 先挑一台装置：从全部 11 台里随机，再从它的标签里取 1~2 个。
            string[] allDevices = ExpansionIds.DemandPools
                .SelectMany(pair => pair.Value)
                .Distinct()
                .ToArray();
            string device = allDevices[UnityEngine.Random.Range(0, allDevices.Length)];

            string[] deviceTags = ExpansionIds.DemandPools
                .Where(pair => pair.Value.Contains(device))
                .Select(pair => pair.Key)
                .ToArray();
            if (deviceTags.Length == 0)
            {
                deviceTags = ExpansionIds.DemandTags;
            }

            int tagCount = deviceTags.Length <= 1 ? 1 : UnityEngine.Random.Range(1, 3);
            string[] chosen = deviceTags
                .OrderBy(_ => UnityEngine.Random.value)
                .Take(tagCount)
                .ToArray();

            ModHelper.SetModData(ModEntry.ModId, KeyDemandDevice, device);
            ModHelper.SetModData(ModEntry.ModId, KeyDemandTags, string.Join(",", chosen));

            return string.Join("、", chosen.Select(ExpansionIds.DemandName));
        }

        internal static string GetDemandDevice()
        {
            return ModHelper.GetModData(ModEntry.ModId, KeyDemandDevice, "");
        }

        internal static string[] GetDemandTags()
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
            string[] tags = GetDemandTags();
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
            feature.SetPublicDisplay(LocHelper.GetLocalizedDialogue("art_triple_pay"));
            feature.SetActualDisplay(LocHelper.GetLocalizedDialogue("art_triple_pay"));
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

            // 需求在搭对话时掷定并写进存档，B 的回答和冷却期「确认需求」都要读到同一份，不能重掷。
            string demandText = RollDemand();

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
                    .SetText(ContactName, "他想要特征为「" + demandText + "」的货，价格都好说。")
                    .SetEndAction(() =>
                    {
                        if (phone != null)
                        {
                            phone.UseService();
                        }
                        SetLastChoice("B");
                        PlayerStore.Instance.QueueFuturClient(ExpansionIds.ClientSpecialId, 3);
                        StoryKit.Log("[拓展] 电话：鉴赏家三日后到访，需求 = " + demandText);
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
                bool specialLast = last == "B" || (last != "A" && GetDemandTags().Length > 0);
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
