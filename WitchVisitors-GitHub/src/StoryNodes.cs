using System;
using System.Collections.Generic;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 剧情节点表（来自 E:\Workplace\文本\魔裁剧本.txt，用户 m02408 确认后的版本）。
    ///
    /// 节点编号：
    ///   1..16  = 主线（第 4/7/9/11/12/14/17/18/20/22/23/25/27/29/31 天 + 后续相对天数）
    ///   101    = 【15.1】（节点 15 选 D 后两天）
    ///   102    = 【BE1】（15.1 未捐赠的第二天）
    ///
    /// 节点类型：
    ///   Buy         = 顾客收购（预算 + 分类标签）
    ///   Sell        = 顾客售卖（节点 4，货单照抄原版黑市惯偷，但台词是梅露露自己的）
    ///   Dialogue    = 纯对话
    ///   Requirement = 索要 / 捐赠（含部分进度、三天后再来）
    ///   Branch      = 对话里出选项
    /// </summary>
    internal static class StoryNodes
    {
        internal const int NodeCount = 16;

        /// <summary>节点 101 = 15.1，102 = BE1。</summary>
        internal const int NodeBleed = 101;
        internal const int NodeBadEnd = 102;
        internal const int NodeFinal = 16;

        /// <summary>“收购”类节点：至少要卖出一件东西，离店时才算完成。</summary>
        internal static bool IsBuyNode(int node)
        {
            return node == 1 || node == 2 || node == 3 || node == 5
                || node == 8 || node == 9 || node == 10;
        }

        /// <summary>节点“最早天数”（1–16 用 Days，17 之后在 StoryPart2 里）。</summary>
        internal static int EarliestDay(int node)
        {
            if (node >= 1 && node <= NodeCount)
            {
                return Days[node - 1];
            }
            return StoryPart2.EarliestDay(node);
        }

        /// <summary>主线的“最快天数”，下标 = 节点号 - 1。</summary>
        internal static readonly int[] Days = { 4, 7, 9, 11, 13, 14, 17, 18, 20, 22, 24, 25, 27, 31, 33, 34 };

        internal static readonly string[] Owners =
        {
            "emma", "hiro", "shelly", "melulu", "anan", "margo",
            "yuki", "emma", "nano", "coco", "leia", "yuki",
            "hiro", "emma", "milia", "hiro",
        };

        internal static string OwnerOf(int node)
        {
            if (node >= 1 && node <= NodeCount)
            {
                return Owners[node - 1];
            }
            if (node == NodeBleed)
            {
                return "noa";
            }
            if (node == NodeBadEnd)
            {
                return "yuki";
            }
            if (StoryPart2.Owns(node))
            {
                return StoryPart2.OwnerOf(node);
            }
            return null;
        }

        internal static string TitleOf(int node)
        {
            if (node == NodeBleed)
            {
                return "诺亚";
            }
            if (node == NodeBadEnd)
            {
                return "月代雪";
            }
            if (node == StoryPart2.NReward)
            {
                return "神秘顾客";
            }
            WitchCharacter witch = WitchRoster.Find(OwnerOf(node));
            return witch != null ? witch.DisplayName : "未知剧情";
        }

        /// <summary>节点需要的活跃剧情顾客 identifier。</summary>
        internal static string IdentifierOf(int node)
        {
            return "witch_story_" + node + "_" + OwnerOf(node);
        }

        internal static StoreClient Create(int node)
        {
            switch (node)
            {
                case 1: return Node01();
                case 2: return Node02();
                case 3: return Node03();
                case 4: return Node04();
                case 5: return Node05();
                case 6: return Node06();
                case 7: return Node07();
                case 8: return Node08();
                case 9: return Node09();
                case 10: return Node10();
                case 11: return Node11();
                case 12: return Node12();
                case 13: return Node13();
                case 14: return Node14();
                case 15: return Node15();
                case 16: return Node16();
                case NodeBleed: return NodeBleedClient();
                case NodeBadEnd: return NodeBadEndClient();
                default: return StoryPart2.Create(node);
            }
        }

        // ================================================================ 主线 1-10

        private static StoreClient Node01()
        {
            StoreClient c = NewClient(1, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "这究竟是哪里？一觉醒来，就到了这个奇怪的地方。");
            d = StoryKit.ClientLine(d, "而且，又被换上了这身衣服......另外几人也和我一起。");
            d = StoryKit.ClientLine(d, "总之，能拜托店长卖我些材料吗？希罗说应该能用的上。");
            return StoryKit.FinishBuy(c, w, d, 150, "MATERIAL");
        }

        private static StoreClient Node02()
        {
            StoreClient c = NewClient(2, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长，我们需要日用品。");
            d = StoryKit.ClientLine(d, "......虽然有些混乱，但也不得不接受现状了。");
            d = StoryKit.ClientLine(d, "就和当初困在监牢一样，先努力活下去吧。");
            return StoryKit.FinishBuy(c, w, d, 100, "HOUSEHOLD_GOOD");
        }

        private static StoreClient Node03()
        {
            StoreClient c = NewClient(3, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "嗨嗨，店长能卖我点零食吗？");
            d = StoryKit.ClientLine(d, "我和汉娜，米莉亚一觉醒来，就在一个到处是警服的人的地方。");
            d = StoryKit.ClientLine(d, "而且他们也不觉得奇怪，安排我们四处巡逻，维护秩序。");
            d = StoryKit.PlayerLine(d, "把艾玛他们的事情告诉她");
            d = StoryKit.ClientLine(d, "哎哎？艾玛她们也被送过来了吗？");
            d = StoryKit.ClientLine(d, "店长能看出来，我们格格不入，但其他人似乎都意识不到。");
            d = StoryKit.ClientLine(d, "这种时候，就需要我名侦探解开真相了！");
            d = StoryKit.ClientLine(d, "总之先来点甜的！");
            return StoryKit.FinishBuy(c, w, d, 90, "TREAT");
        }

        /// <summary>节点 4：梅露露来销毁赃物。货单用原版黑市惯偷那一套，但台词全是她自己的。</summary>
        private static StoreClient Node04()
        {
            StoreClient c = NewClient(4, StoreClient.ClientIntent.SELL, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "呜哇哇......来销毁赃物了......");
            d = StoryKit.ClientLine(d, "虽，虽然不太情愿，请店长看看吧......");
            d = StoryKit.PlayerLine(d, "用艾玛和雪莉试探她");
            d = StoryKit.ClientLine(d, "哎？这样吗......");
            d = StoryKit.ClientLine(d, "我和玛格在某个神秘组织里，每，每天都负责一些偷鸡摸狗的事情。");
            d = StoryKit.ClientLine(d, "这难道也是大魔女大人的计划......");
            // 开场就把赃物摆上柜台（原版小偷是读完台词才摆，这里按用户要求提前）。
            d.SetStartAction(() => RandomContent.StockBlackMarket(5));
            c.mainDialogue = d;

            StoryKit.ApplyReactionsAndSource(c, w);

            // 按铃遣散后的台词（交易结束时触发）
            c.allDoneDialogue = StoryKit.ClientLine(null, "那，那个，玛格似乎正在努力理清现状，或许过几天您就会见到她了。")
                .SetEndAction(StoryKit.Dismiss);
            return c;
        }

        private static StoreClient Node05()
        {
            StoreClient c = NewClient(5, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "（写在纸上）吾辈需要水和食物。");
            d = StoryKit.ClientLine(d, "（纸上）这里的营养果是吾辈吃过第二难吃的东西，第一是监牢里看守做的饭。");
            d = StoryKit.PlayerLine(d, "把雪莉和梅露露的事情告诉她");
            d = StoryKit.ClientLine(d, "（纸上）知晓了，会告诉艾玛和希罗的。");
            return StoryKit.FinishBuy(c, w, d, 160, "WATER", "FOOD");
        }

        // ================================================================ 节点 6（分支）

        private static StoreClient Node06()
        {
            StoreClient c = NewClient(6, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "啊啦，您就是梅露露提到的店长吧♡");
            d = StoryKit.ClientLine(d, "经历魔女裁判之后，我们的生活本应回到正轨。");
            d = StoryKit.ClientLine(d, "一觉醒来，却被送到这个地方。");
            d = StoryKit.ClientLine(d, "感谢您帮我们传信，我们受限于自己被“安排”的工作。");
            d = StoryKit.ClientLine(d, "只有夜晚能短暂聚到一起，其他时候只能靠偶然。");
            d = StoryKit.ClientLine(d, "当然，如果您愿意帮我们一把的话......");

            Dialogue a = StoryKit.ClientLine(null, "那么，就拜托您了。");
            a.SetStartAction(() =>
            {
                StoryKit.GiveGift(WitchItems.SafeId, "保险箱");
                StoryProgress.ChooseBranch6A();
            });
            StoryKit.End(a, StoryKit.Dismiss);

            Dialogue b = StoryKit.ClientLine(null, "那么，我们再会。");
            b.SetStartAction(() =>
            {
                StoryKit.GiveGift(WitchItems.SafeId, "保险箱");
                StoryProgress.ChooseBranch6B();
            });
            StoryKit.End(b, StoryKit.Dismiss);

            Dialogue cc = StoryKit.ClientLine(null, "那么，再见。");
            cc.SetStartAction(StoryProgress.ChooseBranch6C);
            StoryKit.End(cc, StoryKit.Dismiss);

            StoryKit.AddChoice(d, "有需要随时说（进入主线）", "", a);
            StoryKit.AddChoice(d, "偶尔来看看没关系（关闭主线，开放随机支线）", "", b);
            StoryKit.AddChoice(d, "我的店很忙......（关闭所有内容）", "", cc);

            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        // ================================================================ 主线 7-10

        private static StoreClient Node07()
        {
            StoreClient c = NewClient(7, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "......");
            d = StoryKit.PlayerLine(d, "你也和艾玛是朋友吗？");
            d = StoryKit.ClientLine(d, "艾玛......");
            d = StoryKit.ClientLine(d, "......为什么，我明明已经......");
            d = StoryKit.ClientLine(d, "......没什么，能告诉我，艾玛和希罗在哪里吗？");
            d = StoryKit.PlayerLine(d, "我只知道她们都处在下层区。");
            d = StoryKit.ClientLine(d, "这样就够了。");
            d = StoryKit.ClientLine(d, "收下这个吧，我在上层区拿到的。",
                () => StoryKit.GiveGift("skincare_cream", "「永恒」焕活精华液"));
            StoryKit.Tail(d).SetEndAction(StoryKit.Dismiss);
            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        private static StoreClient Node08()
        {
            StoreClient c = NewClient(8, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长！小雪找到我们了！");
            d = StoryKit.ClientLine(d, "虽然发生了这么多怪事......至少能再见到小雪很开心。");
            d = StoryKit.ClientLine(d, "我们正在一起寻找离开这里的办法。");
            d = StoryKit.ClientLine(d, "不过还没有这么快。虽然我们又重新拥有了魔法。");
            d = StoryKit.ClientLine(d, "在这个世界，我们的能力似乎都被削弱了。小雪是最强的，受到的影响也是最大的。");
            d = StoryKit.ClientLine(d, "而且希罗担心随意使用魔法，会导致其他人感到违和。");
            d = StoryKit.ClientLine(d, "总之，请店长卖给我们一些生活用品吧。");
            return StoryKit.FinishBuy(c, w, d, 180, "FOOD", "WATER", "HOUSEHOLD_GOOD");
        }

        private static StoreClient Node09()
        {
            StoreClient c = NewClient(9, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "有武器或者弹药吗。");
            d = StoryKit.PlayerLine(d, "转告艾玛等人的情况");
            d = StoryKit.ClientLine(d, "原来如此。");
            d = StoryKit.ClientLine(d, "我以为，只有我和亚里沙遇到了这种怪事。");
            d = StoryKit.ClientLine(d, "我们被加入了革命军，每天和武器装备打交道，与治安部周旋。");
            d = StoryKit.ClientLine(d, "不过这样也不坏，反正我挺习惯的。");
            StoryKit.FinishBuy(c, w, d, 500, "WEAPON", "AMMUNITION");

            c.allDoneDialogue = StoryKit.ClientLine(null, "（交易完成后）我会再来的。").SetEndAction(StoryKit.Dismiss);
            return c;
        }

        private static StoreClient Node10()
        {
            StoreClient c = NewClient(10, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "大家好啊，我是可可碳~！");
            d = StoryKit.ClientLine(d, "今天来探探下层区的店~上层区的大家很少见到吧。");
            d = StoryKit.ClientLine(d, "那边的店长，能给我点下层区特供的商品吗~");
            d = StoryKit.PlayerLine(d, "提到艾玛的名字");
            d = StoryKit.ClientLine(d, "（愣了一会，关上直播）原来艾玛亲也在啊。");
            d = StoryKit.ClientLine(d, "（听完情况之后）");
            d = StoryKit.ClientLine(d, "我和蕾雅都在上层区，如同穿越一样。我被安排了主播的身份。");
            d = StoryKit.ClientLine(d, "所以，把那些东西给我吧，用来直播展示~");
            StoryKit.FinishBuy(c, w, d, 200, "MAKESHIFT", "JUNK", "MATERIAL");

            c.allDoneDialogue = StoryKit.ClientLine(null, "那么，我先回去直播啦~")
                .SetStartAction(RandomContent.OnNode10Done)
                .SetEndAction(StoryKit.Dismiss);
            return c;
        }

        // ================================================================ 节点 11（索要：奢侈品）

        private static StoreClient Node11()
        {
            StoreClient c = NewClient(11, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长您好，具体情况我都了解了。");
            d = StoryKit.ClientLine(d, "我就开门见山了，关于离开此地的方法，我有些头绪。");
            d = StoryKit.ClientLine(d, "上层区有个传闻，在空间站的某个地方，有一扇门，能前往任何地方，甚至是任何世界。");
            d = StoryKit.ClientLine(d, "我想对此有更多了解，但我需要一件奢侈品......");
            d = StoryKit.ClientLine(d, "嘛，就是这样，请问店长愿意帮个忙吗？");

            Requirement req = Requirement.Sell(11, "luxury")
                .Tags("LUXURY_ITEM")
                .Amount(1)
                .Lines("", "好吧，我三天后再来一次，那时请麻烦您备好。", "收下了，接下来就看我的吧。");
            return StoryKit.FinishRequirement(c, w, d, req, budget: 600);
        }

        // ================================================================ 节点 12

        private static StoreClient Node12()
        {
            StoreClient c = NewClient(12, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "门的大概位置找到了。");
            d = StoryKit.ClientLine(d, "它和一位科学家被关在了某处，黑市的打手时刻不离。");
            d = StoryKit.ClientLine(d, "那群打手的上面，一定有更棘手的人......");
            d = StoryKit.ClientLine(d, "我们需要思考下对策。");
            StoryKit.Tail(d).SetEndAction(StoryKit.Dismiss);
            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        // ================================================================ 节点 13（分支 + 三种要求）

        private static StoreClient Node13()
        {
            string branch = StoryProgress.Branch13;
            if (branch == "weapons")
            {
                return Node13RequirementVisit("weapons");
            }
            if (branch == "magic")
            {
                return Node13RequirementVisit("magic");
            }
            if (branch == "night")
            {
                return Node13NightVisit();
            }

            StoreClient c = NewClient(13, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长，关于黑市打手的问题，我们没什么头绪。");
            d = StoryKit.ClientLine(d, "请问您觉得，我们应该怎么做？");

            Dialogue a = StoryKit.ClientLine(null, "那样的话，我们需要一些武器。");
            a = StoryKit.ClientLine(a, "奈叶香能弄到弹药，但是枪很难。");
            a = StoryKit.ClientLine(a, "我们没有多余的钱......只能拜托店长了。");
            a = StoryKit.ClientLine(a, "至少一把近战武器，和远程武器。您现在有吗，或者我三天后来取。");
            Requirement weapons = Requirement.Donate(13, "weapons")
                .TagsAny("MELEE_WEAPON", "FIREARM")
                .Amount(2)
                .NeedDistinctTags("MELEE_WEAPON", "FIREARM")
                .Lines("", "那么，我三天后再来。", "这些就足够了，等我们消息。");
            StoryKit.AddRequirementToDialogue(a, weapons);

            Dialogue b = StoryKit.ClientLine(null, "您会和黑市的联系人沟通吗？或许可行。");
            b = StoryKit.ClientLine(b, "谢谢您的帮助，我们等着好消息。");
            b.SetStartAction(() =>
            {
                StoryProgress.StartNightPayoff();
                StoryKit.DismissDialog();
            });

            Dialogue cc = StoryKit.ClientLine(null, "关于魔法，我倒是有个计划。");
            cc = StoryKit.ClientLine(cc, "小雪和杰克逊博士交涉过，他发明了能暂时增强魔力的装置。");
            cc = StoryKit.ClientLine(cc, "虽然很天马行空......但是确实有效。");
            cc = StoryKit.ClientLine(cc, "如果让安安洗脑某个打手，问出领头的身份。");
            cc = StoryKit.ClientLine(cc, "再由米莉亚交换身体，暂时遣散他们即可。");
            cc = StoryKit.ClientLine(cc, "所以......我们需要能量电池和模组，用在装置上面。");
            cc = StoryKit.ClientLine(cc, "拜托您了，或者我三天后来取。");
            Requirement magic = Requirement.Donate(13, "magic")
                .TagsAny("power_source_item", "MODULE_TAG")
                .Amount(2)
                .NeedDistinctTags("power_source_item", "MODULE_TAG")
                .Lines("", "那么，我三天后再来。", "这些就足够了，等我们消息。");
            StoryKit.AddRequirementToDialogue(cc, magic);

            Dialogue dd = StoryKit.ClientLine(null, "店主也没有头绪吗......那我过几天再来一趟。");
            dd.SetStartAction(StoryProgress.ChooseBranch13D);
            StoryKit.End(dd, StoryKit.Dismiss);

            StoryKit.AddChoice(d, "暴力突破（需要武器）", "", a,
                () => StoryProgress.ArmBranch13(c, weapons, "weapons"));
            StoryKit.AddChoice(d, "走关系（黑市声望≥20）", "条件：黑市声望≥20", b, null,
                () => StoreReputation.GetBMReputation() >= 20);
            StoryKit.AddChoice(d, "利用“魔法”（需要电池和模组）", "", cc,
                () => StoryProgress.ArmBranch13(c, magic, "magic"));
            StoryKit.AddChoice(d, "暂时搁置", "", dd);

            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        /// <summary>选过分支之后再来：直接是「来收货」的顾客，玩家把货摆上柜台即可。</summary>
        private static StoreClient Node13RequirementVisit(string branch)
        {
            StoreClient c = NewClient(13, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d;
            Requirement requirement;
            if (branch == "magic")
            {
                d = StoryKit.ClientLine(null, "能量电池和模组，就麻烦您了。");
                requirement = Requirement.Donate(13, "magic")
                    .TagsAny("power_source_item", "MODULE_TAG")
                    .Amount(2)
                    .NeedDistinctTags("power_source_item", "MODULE_TAG")
                    .Lines("", "那么，我三天后再来。", "这些就足够了，等我们消息。");
            }
            else
            {
                d = StoryKit.ClientLine(null, "武器的事，就拜托您了。");
                requirement = Requirement.Donate(13, "weapons")
                    .TagsAny("MELEE_WEAPON", "FIREARM")
                    .Amount(2)
                    .NeedDistinctTags("MELEE_WEAPON", "FIREARM")
                    .Lines("", "那么，我三天后再来。", "这些就足够了，等我们消息。");
            }
            return StoryKit.FinishRequirement(c, w, d, requirement, 0);
        }

        /// <summary>选过「走关系」之后再来：提醒玩家去勾选夜间服务。</summary>
        private static StoreClient Node13NightVisit()
        {
            StoreClient c = NewClient(13, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长，黑市联系人那边，还是得麻烦您。");
            d = StoryKit.ClientLine(d, "今晚打点一下，应该就能解决。");
            StoryKit.Tail(d).SetStartAction(() =>
            {
                StoryProgress.StartNightPayoff();
                StoryKit.DismissDialog();
            });
            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        // ================================================================ 节点 14

        private static StoreClient Node14()
        {
            StoreClient c = NewClient(14, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "计划很成功，我们见到门了。");
            d = StoryKit.ClientLine(d, "用可可的话来说，一堆破铜烂铁组成了一个门框。");
            d = StoryKit.ClientLine(d, "那个科学家也疯疯癫癫的，一句完整的话都说不出来。");
            d = StoryKit.ClientLine(d, "但是他一直坚持，这扇门能被打开。");
            d = StoryKit.ClientLine(d, "而且我们找到了一条密道，往后可以绕开打手了。");
            d = StoryKit.ClientLine(d, "不管怎么说，我们需要点时间整理下现状。");
            d = StoryKit.ClientLine(d, "请店长收下这个吧，感谢您的帮助。", () =>
            {
                for (int i = 0; i < 4; i++)
                {
                    StoryKit.GiveGift("common_electronic", "电子元件（普通）");
                }
                RandomContent.OnNode14Done();
            });
            StoryKit.Tail(d).SetEndAction(StoryKit.Dismiss);
            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        // ================================================================ 节点 15（分支）

        private static StoreClient Node15()
        {
            StoreClient c = NewClient(15, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "根据大叔我和小莉找到的线索来看。");
            d = StoryKit.ClientLine(d, "打手背后的人感知到了异常，正在筹划打击报复。");
            d = StoryKit.ClientLine(d, "那样的话，下层区的艾玛等人非常危险。");
            d = StoryKit.ClientLine(d, "虽然我们身处治安部，但是却不知道找谁帮忙。");
            d = StoryKit.ClientLine(d, "店长，您能帮助艾玛她们吗？");

            Dialogue good = StoryKit.ClientLine(null, "有这个人帮助，应该能行。");
            good = StoryKit.ClientLine(good, "谢谢您，我们不会忘记的。");
            good.SetStartAction(() => StoryProgress.ChooseBranch15Success());
            StoryKit.End(good, StoryKit.Dismiss);

            Dialogue bad = StoryKit.ClientLine(null, "店长应该也有自己的苦衷吧。");
            bad = StoryKit.ClientLine(bad, "艾玛她们或许能逃走，但是受伤恐怕在所难免。");
            bad = StoryKit.ClientLine(bad, "店长，如果那样的事真的发生了，希望您做好准备。");
            bad.SetStartAction(StoryProgress.ChooseBranch15D);
            StoryKit.End(bad, StoryKit.Dismiss);

            StoryKit.AddChoice(d, "联系王尔德（下层区声望≥40）", "条件：下层区声望≥40", good, null,
                () => StoreReputation.GetLLReputation() >= 40);
            StoryKit.AddChoice(d, "联系王尔德（花费250信用点）", "条件：花费250信用点", good,
                () => PlayerStore.Instance.ModCash(-250),
                () => PlayerStore.Instance != null && PlayerStore.Instance.GetCash() >= 250);
            StoryKit.AddChoice(d, "向高官递交线索（治安部声望≥50）", "条件：治安部声望≥50", good, null,
                () => StoreReputation.GetSecReputation() >= 50);
            StoryKit.AddChoice(d, "无能为力", "", bad);

            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        // ================================================================ 节点 15.1 / BE1 / 16

        private static StoreClient NodeBleedClient()
        {
            StoreClient c = NewClient(NodeBleed, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "诺亚，和艾玛她们，被人袭击了。");
            d = StoryKit.ClientLine(d, "艾玛和希罗，为了保护我和安安，受了很重的伤。");
            d = StoryKit.ClientLine(d, "我们用完了所有的信用点，还是不够。");
            d = StoryKit.ClientLine(d, "店长，救救艾玛和希罗。");

            Requirement req = Requirement.Donate(NodeBleed, "medical")
                .Tags("MEDICAL")
                .Amount(1)
                .Lines("", "......诺亚，去别的地方看看。", "谢谢你，艾玛和希罗会坚持下去的。")
                .OnDone(StoryProgress.ChooseBleedDonated)
                .OnRefused(StoryProgress.ChooseBleedRefused);
            StoreClient result = StoryKit.FinishRequirement(c, w, d, req, budget: 0);
            result.acceptDealDialogue = null;
            return result;
        }

        private static StoreClient NodeBadEndClient()
        {
            StoreClient c = NewClient(NodeBadEnd, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "......");
            d = StoryKit.ClientLine(d, "艾玛和希罗，永远的消失了。");
            d = StoryKit.ClientLine(d, "永远，永远。");
            d = StoryKit.ClientLine(d, "一切，都结束了。");
            StoryKit.Tail(d).SetStartAction(StoryProgress.ChooseBadEnd);
            StoryKit.Tail(d).SetEndAction(StoryKit.Dismiss);
            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        private static StoreClient Node16()
        {
            StoreClient c = NewClient(16, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "......您救了我们的命，谢意无以言表。");
            d = StoryKit.ClientLine(d, "这个送给您。一直以来的照顾，我们会铭记于心。",
                () => StoryKit.GiveGift("witch_gift_pen", "希罗的钢笔"));
            StoryKit.Tail(d).SetEndAction(StoryKit.Dismiss);
            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        // ================================================================ 工具

        internal static StoreClient NewClient(int node, StoreClient.ClientIntent intent, out WitchCharacter witch)
        {
            witch = WitchRoster.Find(OwnerOf(node));
            StoreClient client = new StoreClient();
            client.identifier = IdentifierOf(node);
            client.displayName = witch != null ? witch.DisplayName : "魔女";
            client.spriteName = witch != null ? CharacterSprites.KeyOf(witch) : "default";
            client.clientFaction = witch != null ? witch.Faction : WitchRoster.LowerLevel;
            client.clientIntent = intent;
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";
            return client;
        }
    }
}
