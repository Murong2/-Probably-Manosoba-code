using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 主线第二部分（魔裁剧本part2.txt，第 40 天之后）。
    /// 节点编号沿用剧本；带小数的节点用三位数：
    ///   21.1 = 211, 20.1 = 201, 20.2 = 202, 21.2 = 212
    ///   23.1 = 231, 23.2 = 232, 23.3 = 233
    ///   25.1 = 251, 25.2 = 252, BE2 = 253
    ///   29.1 = 291, 30.1 = 301, 30.2 = 302
    ///   HE1 = 311, HE2 = 312, 循环奖励 = 310
    /// </summary>
    internal static class StoryPart2
    {
        internal const int N17 = 17, N18 = 18, N19 = 19, N20 = 20, N21 = 21;
        internal const int N21A = 211, N20A = 201, N20B = 202, N21B = 212;
        internal const int N23 = 23, N23A = 231, N23B = 232, N23C = 233;
        internal const int N24 = 24, N25 = 25, N25A = 251, N25B = 252, NBE2 = 253;
        internal const int N26 = 26, N27 = 27, N28 = 28, N29 = 29, N29A = 291;
        internal const int N30 = 30, N30A = 301, N30B = 302;
        internal const int NHE1 = 311, NHE2 = 312, NReward = 310;

        private static readonly Dictionary<int, string> Owners = new Dictionary<int, string>
        {
            { N17, "alisa" }, { N18, "anan" }, { N19, "hanna" }, { N20, "coco" }, { N21, "nano" },
            { N21A, "nano" }, { N20A, "coco" }, { N20B, "hiro" }, { N21B, "emma" },
            { N23, "shelly" }, { N23A, "shelly" }, { N23B, "shelly" }, { N23C, "shelly" },
            { N24, "yuki" }, { N25, "emma" }, { N25A, "emma" }, { N25B, "emma" }, { NBE2, "yuki" },
            { N26, "melulu" }, { N27, "nano" }, { N28, "milia" }, { N29, "hiro" }, { N29A, "hiro" },
            { N30, "yuki" }, { N30A, "yuki" }, { N30B, "yuki" },
            { NHE1, "emma" }, { NHE2, "emma" }, { NReward, "emma" },
        };

        /// <summary>“最快天数”。0 表示相对下一天（按完成日+间隔）。</summary>
        private static readonly Dictionary<int, int> Earliest = new Dictionary<int, int>
        {
            { N17, 37 }, { N18, 39 }, { N19, 42 }, { N20, 44 }, { N21, 45 },
            { N21A, 48 }, { N20A, 49 }, { N20B, 51 }, { N21B, 51 },
            { N23, 53 }, { N24, 55 },
            { NBE2, 59 }, { N26, 60 }, { N27, 61 }, { N28, 62 }, { N29, 63 },
        };

        internal static bool Owns(int node)
        {
            return Owners.ContainsKey(node);
        }

        internal static string OwnerOf(int node)
        {
            return Owners.TryGetValue(node, out string owner) ? owner : null;
        }

        internal static int EarliestDay(int node)
        {
            return Earliest.TryGetValue(node, out int day) ? day : 0;
        }

        internal static StoreClient Create(int node)
        {
            switch (node)
            {
                case N17: return Node17();
                case N18: return Node18();
                case N19: return Node19();
                case N20: return Node20();
                case N21: return Node21();
                case N21A: return Node21A();
                case N20A: return Node20A();
                case N20B: return Node20B();
                case N21B: return Node21B();
                case N23: return Node23();
                case N23A: return Node23A();
                case N23B: return Node23B();
                case N23C: return Node23C();
                case N24: return Node24();
                case N25: return Node25();
                case N25A: return Node25A();
                case N25B: return Node25B();
                case NBE2: return NodeBe2();
                case N26: return Node26();
                case N27: return Node27();
                case N28: return Node28();
                case N29: return Node29();
                case N29A: return Node29A();
                case N30: return Node30();
                case N30A: return Node30A();
                case N30B: return Node30B();
                case NHE1: return NodeHe1();
                case NHE2: return NodeHe2();
                case NReward: return NodeReward();
                default: return null;
            }
        }

        // ================================================================ 17–21

        private static StoreClient Node17()
        {
            StoreClient c = StoryNodes.NewClient(N17, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "喂，店长，我们好像是第一次见面吧。");
            d = StoryKit.ClientLine(d, "所以，能不能卖我点麻醉品？烟酒也行。");
            d = StoryKit.ClientLine(d, "......干什么啊，那样看着我。我又不是自己用。");

            Requirement req = Requirement.Sell(N17, "drugs")
                .TagsAny("NARCOTIC", "ALCOHOL")
                .Amount(1)
                .Lines(null, "什么啊，没有吗。那我去别的店看看好了。", "看起来没问题。");
            req.RevisitDays = 3;
            req.AdvanceAnyway = true;
            return StoryKit.FinishRequirement(c, w, d, req, budget: 300);
        }

        internal const string NoteText =
            "亚里沙真有办法，那位科学家“来上一口”之后，瞬间精神焕发。他告诉我们，那扇门是父亲留下的。\n" +
            "父亲研究到一半，就被治安部不由分说的带走，留下一堆图纸。他决心继承父亲的意志，暗中努力了十几年。\n" +
            "如今框架已经完成，唯独开启的办法，他始终没有头绪。最后他情绪激动，表示父亲一定有办法，只要能再次见他一面。\n" +
            "我们先问问治安部的同伴，再做下一步打算。";

        private static StoreClient Node18()
        {
            StoreClient c = StoryNodes.NewClient(N18, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "（写在纸上）吾辈要买食物，还有水。");
            d = StoryKit.ClientLine(d, "（她不动声色留下了一张字条）");
            // 安安开口的瞬间把字条放到柜台上（只给一次）。
            d.SetStartAction(() => StoryProgress.GiveNode18NoteOnce());
            StoreClient done = StoryKit.FinishBuy(c, w, d, 250, "FOOD", "WATER");
            c.allDoneDialogue = StoryKit.ClientLine(null, "（她把字条留在柜台上，转身离开）").SetEndAction(StoryKit.Dismiss);
            return done;
        }

        private static StoreClient Node19()
        {
            StoreClient c = StoryNodes.NewClient(N19, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "本小姐来帮忙传话了。");
            d = StoryKit.ClientLine(d, "我们四处查询了一番，确实找到了一个和科学家一致的姓氏。");
            d = StoryKit.ClientLine(d, "但是......他早就死在监狱里了。");
            d = StoryKit.ClientLine(d, "雪莉说，或许当初进行问询的时候，应该有留下语音记录desuwa。");
            d = StoryKit.ClientLine(d, "如果有的话，利用玛格的能力模仿声音，隔着墙应该发现不了。");
            d = StoryKit.ClientLine(d, "但是，这些记录都是以录音带的形式保存，只有在档案室才能发现。");
            d = StoryKit.ClientLine(d, "为了防止泄密，我们这些普通警员没有进入档案室的资格，甚至连位置都不太清楚。");
            d = StoryKit.ClientLine(d, "看来，还得一步步想办法啊。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node20()
        {
            StoreClient c = StoryNodes.NewClient(N20, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "呦，我是可可碳~");
            d = StoryKit.ClientLine(d, "这次没有在直播喔，关于定位档案室，我有个好主意~");
            d = StoryKit.ClientLine(d, "不过嘛，还是挺危险的说。");
            d = StoryKit.ClientLine(d, "如果店长也觉得可以的话，麻烦准备一些违禁品。");
            d = StoryKit.ClientLine(d, "我五天后来拿喔~");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node21()
        {
            StoreClient c = StoryNodes.NewClient(N21, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "可可的计划，我听说了。");
            d = StoryKit.ClientLine(d, "那家伙想把自己变成通缉犯。然后借由治安部的通缉令，使用千里眼。");
            d = StoryKit.ClientLine(d, "太危险了，如果我使用幻视，同样有机会找到档案室。");
            d = StoryKit.ClientLine(d, "......虽然也要承担一些风险。");
            d = StoryKit.ClientLine(d, "我需要来自治安部的东西，钥匙卡或者物证箱，三天后来取。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node21A()
        {
            StoreClient c = StoryNodes.NewClient(N21A, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长，我要的东西备好了吗。");
            Requirement req = Requirement.Sell(N21A, "sec")
                .Ids("evidence_box", "sec_keycard", "sec_box", "loot_crate_security")
                .Amount(1)
                .Lines(null, "在你帮助可可之前，我还会再来的。", "我会努力的。");
            return StoryKit.FinishRequirement(c, w, d, req, budget: 400);
        }

        private static StoreClient Node20A()
        {
            StoreClient c = StoryNodes.NewClient(N20A, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长，我要的东西备齐了吗~");
            Requirement req = Requirement.Sell(N20A, "contraband")
                .TagsAny("CONTRABAND")
                .Amount(1)
                .Lines(null, "那我下次再来~", "没问题，可可碳会全力以赴的！");
            return StoryKit.FinishRequirement(c, w, d, req, budget: 350);
        }

        private static StoreClient Node20B()
        {
            StoreClient c = StoryNodes.NewClient(N20B, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "可可直播展示违禁品，变成了通缉犯。");
            d = StoryKit.ClientLine(d, "不过她用千里眼看到了，档案室的具体位置。");
            d = StoryKit.ClientLine(d, "接下来，该开始潜入了。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node21B()
        {
            StoreClient c = StoryNodes.NewClient(N21B, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "奈叶香用幻视，看到了档案室的具体位置。");
            d = StoryKit.ClientLine(d, "接下来，该开始潜入了呢。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        // ================================================================ 23（潜入方式）

        private static StoreClient Node23()
        {
            string branch = StoryProgress.Branch23;
            if (!string.IsNullOrEmpty(branch))
            {
                // 已经选过分支：再来时直接进入收货状态（身份仍是节点 23）。
                StoreClient again = StoryNodes.NewClient(N23, StoreClient.ClientIntent.BUY, out WitchCharacter witchAgain);
                return StoryKit.FinishRequirement(again, witchAgain, Branch23Lines(branch),
                    Branch23Requirement(branch), budget: branch == "c" ? 450 : 150);
            }

            StoreClient c = StoryNodes.NewClient(N23, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长店长，好久不见！");
            d = StoryKit.ClientLine(d, "治安部的巡逻人员虽然不多，但是警报系统非常完善。");
            d = StoryKit.ClientLine(d, "关于潜入的方法，我们商讨了很久......");
            d = StoryKit.ClientLine(d, "最后还是决定，问问店长的意见呢！");

            Dialogue a = Branch23Lines("a");
            StoryKit.End(a, () => StoryProgress.ArmBranch23("a"));
            Dialogue b = Branch23Lines("b");
            StoryKit.End(b, () => StoryProgress.ArmBranch23("b"));
            Dialogue cc = Branch23Lines("c");
            StoryKit.End(cc, () => StoryProgress.ArmBranch23("c"));

            StoryKit.AddChoice(d, "亚里沙的魔法（需要纸巾，文档）", "", a);
            StoryKit.AddChoice(d, "蕾雅的魔法（需要电子元件）", "", b);
            StoryKit.AddChoice(d, "月代雪的魔法（需要电池和武器）", "", cc);

            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        internal static Requirement Branch23Requirement(string branch)
        {
            if (branch == "a")
            {
                return Requirement.Sell(N23, "fire")
                    .Ids("paper_towel", "toilet_paper")
                    .TagsAny("DOCUMENT")
                    .Value(120)
                    .Lines("这些可能不太够，我总计需要120信用点的！",
                        "那我三天后再来取~",
                        "已经够了，我们会加油的！A！A！O！")
                    .Revisit("店长，需要120信用点的引火物！纸巾，厕纸或者文档。");
            }
            if (branch == "b")
            {
                return Requirement.Sell(N23, "parts")
                    .Ids("common_electronic")
                    .Amount(3)
                    .Lines("这些还不够！我至少要三件！", "我三天后再来哦！", "足够了，我们会加油的！A！A！O！")
                    .Revisit("店长，需要总计三件电子元件！");
            }
            return Requirement.Sell(N23, "magic")
                .TagsAny("power_source_item", "MELEE_WEAPON")
                .Value(300)
                .Lines("这些还不够，至少要300信用点才足够！",
                    "那我三天后再来一次！",
                    "好了，我们来吧！A！A！O!")
                .Revisit("店长，总计需要300信用点的电池和近战武器！");
        }

        private static Dialogue Branch23Lines(string branch)
        {
            Dialogue d;
            if (branch == "a")
            {
                d = StoryKit.ClientLine(null, "亚里沙吗，的确，要是放一把火的话......");
                d = StoryKit.ClientLine(d, "警报肯定会响起来，其他人的注意力也能被引走！");
                d = StoryKit.ClientLine(d, "那样的话，拜托店长给我们一些引火物吧！");
                d = StoryKit.ClientLine(d, "纸巾和厕纸肯定可以，文档的话，烧起来可能有点浪费......");
                return d;
            }
            if (branch == "b")
            {
                d = StoryKit.ClientLine(null, "你是指视线诱导吗？把巡逻人员的视线吸走......");
                d = StoryKit.ClientLine(d, "这样的话，还是要想办法搞定警报才行。");
                d = StoryKit.ClientLine(d, "拜托店长卖我们些电子元件吧！用来组装干扰器。");
                return d;
            }
            d = StoryKit.ClientLine(null, "拜托大魔女吗......");
            d = StoryKit.ClientLine(d, "月代雪什么魔法都会，骇入电子设备说不定也能做到呢！");
            d = StoryKit.ClientLine(d, "但是巡逻人员还没有搞定，也不能都麻烦月代雪呢。");
            d = StoryKit.ClientLine(d, "店长能给我们电池和近战武器吗？");
            return d;
        }

        private static StoreClient Node23A()
        {
            StoreClient c = StoryNodes.NewClient(N23A, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            return StoryKit.FinishRequirement(c, w, Branch23Lines("a"), Branch23Requirement("a"), budget: 150);
        }

        private static StoreClient Node23B()
        {
            StoreClient c = StoryNodes.NewClient(N23B, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            return StoryKit.FinishRequirement(c, w, Branch23Lines("b"), Branch23Requirement("b"), budget: 150);
        }

        private static StoreClient Node23C()
        {
            StoreClient c = StoryNodes.NewClient(N23C, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            return StoryKit.FinishRequirement(c, w, Branch23Lines("c"), Branch23Requirement("c"), budget: 450);
        }

        // ================================================================ 24–25

        private static StoreClient Node24()
        {
            StoreClient c = StoryNodes.NewClient(N24, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "录音带搞到了，玛格骗过了那个天真的科学家。");
            d = StoryKit.ClientLine(d, "她随便说了几句鼓励的话，那家伙就立马势在必得了。");
            d = StoryKit.ClientLine(d, "他整日埋头苦干，看来要等待几日了。");
            d = StoryKit.ClientLine(d, "有关可可和奈叶香的风波，治安部似乎也不再追查。");
            d = StoryKit.ClientLine(d, "......这里没有魔女与人类的仇恨，我甚至渐渐有些习惯了。");
            d = StoryKit.ClientLine(d, "我仿佛又回到了，和艾玛和希罗一起度过的时光......");
            d = StoryKit.ClientLine(d, "收下这个吧。", () => StoryKit.GiveGift("system_uncapped_neural_core", "神经核心模组（无限制）"));
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node25()
        {
            StoreClient c = StoryNodes.NewClient(N25, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长。");
            d = StoryKit.ClientLine(d, "那个科学家说，自己已经找到办法了。");
            d = StoryKit.ClientLine(d, "但是，他列的计划书上，哪一步都不简单。");
            d = StoryKit.ClientLine(d, "看来......还要，不断麻烦店长才行呢。");
            d = StoryKit.PlayerLine(d, "（她看上去有些动摇，接下来需要慎重发言）");

            Dialogue a = StoryKit.PlayerLine(null, "继续坚持下去吧，我们都走到这一步了，没有放弃的理由。");
            a = StoryKit.ClientLine(a, "店长......或许您是对的。");
            a = StoryKit.ClientLine(a, "那就，继续拜托店长了。");
            StoryKit.End(a, () => { StoryProgress.ChooseBranch25("a"); StoryKit.Dismiss(); });
            Dialogue b = StoryKit.PlayerLine(null, "门的功效本身就是个传言，继续无止境地投入，只怕会一场空。");
            b = StoryKit.ClientLine(b, "店长......您说的有道理，其实我也正在纠结。");
            b = StoryKit.ClientLine(b, "我会回去和同伴商议的，谢谢您的提醒。");
            StoryKit.End(b, () => { StoryProgress.ChooseBranch25("b"); StoryKit.Dismiss(); });

            StoryKit.AddChoice(d, "帮助到底", "", a);
            StoryKit.AddChoice(d, "劝导放弃", "", b);

            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        private static StoreClient Node25A()
        {
            StoreClient c = StoryNodes.NewClient(N25A, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.PlayerLine(null, "继续坚持下去吧，我们都走到这一步了，没有放弃的理由。");
            d = StoryKit.ClientLine(d, "店长......或许您是对的。");
            d = StoryKit.ClientLine(d, "那就，继续拜托店长了。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node25B()
        {
            StoreClient c = StoryNodes.NewClient(N25B, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.PlayerLine(null, "门的功效本身就是个传言，继续无止境地投入，只怕会一场空。");
            d = StoryKit.ClientLine(d, "店长......您说的有道理，其实我也正在纠结。");
            d = StoryKit.ClientLine(d, "我会回去和同伴商议的，谢谢您的提醒。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient NodeBe2()
        {
            StoreClient c = StoryNodes.NewClient(NBE2, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "魔女们达成了共识，决定不在虚无缥缈的门上浪费精力了。");
            d = StoryKit.ClientLine(d, "这意味着，我们会留在这里......很长时间了。");
            d = StoryKit.ClientLine(d, "......不知道为什么，我竟然觉得有些开心呢。");
            d = StoryKit.ClientLine(d, "感谢你一路以来的帮助，我们会常来拜访的。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        // ================================================================ 26–28（建造门）

        private static StoreClient Node26()
        {
            StoreClient c = StoryNodes.NewClient(N26, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "第一步，科学家要了大量的材料.......");
            d = StoryKit.ClientLine(d, "能量电池，和模组，也都可以。");
            d = StoryKit.ClientLine(d, "需，需要至少1200信用点的货物！");
            Requirement req = Requirement.Sell(N26, "build")
                .Check(IsBuildMaterial)
                .Value(1200)
                .Lines("谢谢您，一点点总会攒够的。", "那，那我下次再来......", "太好了，这，这些就足够了！")
                .Revisit("店长，1200信用点的材料，电池或者模组，不知道还要多少......");
            StoreClient finished = StoryKit.FinishRequirement(c, w, d, req, budget: 1500);
            // 柜台高亮 Also 要认工具；Check 优先级最高，会接管 willAcceptItem，这里把工具补进购买标签列表。
            finished.clientBuyingTagList.Add("TOOL");
            return finished;
        }

        private static StoreClient Node27()
        {
            StoreClient c = StoryNodes.NewClient(N27, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "第二步，大量的水。");
            d = StoryKit.ClientLine(d, "1800信用点，要基础水，或者更好的水。");
            Requirement req = Requirement.Sell(N27, "water")
                .Check(IsGoodWater)
                .Value(1800)
                .Lines("嗯，慢慢来吧。", "下次我再来。", "已经足够了。")
                .Revisit("1800信用点的基础水，或者更好的水。");
            StoreClient c2 = StoryKit.FinishRequirement(c, w, d, req, budget: 2000);
            // 每次到店（包括“再度来访”那次）都重新摆出一只空桶装水。
            // 不能挂在原来的第一句上：再度来访时 FinishRequirement 会把整段对话换成 RevisitLine，
            // 原第一句（及其 SetStartAction）会被丢掉。
            c2.mainDialogue.SetStartAction(() => StockWater());
            // 她既要收水、又要卖水：SELLNBUY 才能让玩家在议价界面里买走她摆出来的空瓶子。
            c2.clientIntent = StoreClient.ClientIntent.SELLNBUY;
            return c2;
        }

        /// <summary>
        /// 27 号到店时像原版屯水者那样摆出「空」的桶装水和大瓶装水：
        /// 玩家买回去装水，再把装好的水按水质卖给她。不是白送。
        /// 注意：柜台上购买走的是「后柜台」（backInvinvElement，未拥有的物品才会出现在议价界面），
        /// 所以要摆在 back counter 上，而不是 front counter。
        /// </summary>
        private static void StockWater()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null)
            {
                return;
            }
            // 只卖桶装水这一种空容器。
            store.AddDirectSellingItemToTable("water_jug");
        }

        /// <summary>
        /// 26 号收建造材料：材料 / 能量电池 / 模组，以及工具（按物品类型 TOOL 判断，
        /// 游戏里没有独立的 TOOL_TAG 标签）。与旧标签判断相比只多了工具一类。
        /// </summary>
        internal static bool IsBuildMaterial(GameItem item)
        {
            if (item == null)
            {
                return false;
            }
            return item.IsTag("MATERIAL") || item.IsTag("power_source_item") || item.IsTag("MODULE_TAG")
                   || item.IsGameItemType("TOOL");
        }

        /// <summary>
        /// 27 号只看水质：基础水 / 优质水 / 纯水（桶装水、大瓶装水也按同一套水质判断，不另开口子）。
        /// </summary>
        internal static bool IsGoodWater(GameItem item)
        {
            if (item == null)
            {
                return false;
            }
            return WaterHelper.WillAcceptWater(item, new List<string>
            {
                WaterFeatureHelper.BASE_WATER_DISPLAY,
                WaterFeatureHelper.HIGH_QUALITY_WATER_DISPLAY,
                WaterFeatureHelper.PURE_WATER_DISPLAY,
            });
        }

        private static StoreClient Node28()
        {
            StoreClient c = StoryNodes.NewClient(N28, StoreClient.ClientIntent.BUY, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "第三步，大叔我被拜托了一项高难度任务呢，啊哈哈......");
            d = StoryKit.ClientLine(d, "请问店长听说过“超科技”吗？那名科学家想要这类东西呢。");
            d = StoryKit.ClientLine(d, "只要一件就够了。");
            Requirement req = Requirement.Donate(N28, "hyper")
                .IdName("超科技")
                .Amount(1)
                .Lines(null, "毕竟是听起来就很难弄到的东西......那大叔我过一阵子再来。", "太好了，店长真的能弄到啊，好厉害。")
                .Revisit("店长，您弄到了吗......超科技的道具。");
            return StoryKit.FinishRequirement(c, w, d, req, budget: 0);
        }

        // ================================================================ 29–30（最后一步）

        private static StoreClient Node29()
        {
            StoreClient c = StoryNodes.NewClient(N29, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d;
            if (StoryProgress.Branch29 == "later")
            {
                d = StoryKit.ClientLine(null, "店长......有头绪了吗。");
            }
            else
            {
                d = StoryKit.ClientLine(null, "第四步，那个科学家根本是有意刁难......");
                d = StoryKit.ClientLine(d, "他说他需要某个派系的鼎力相助。");
                d = StoryKit.ClientLine(d, "店长有什么想法吗。");
            }

            Dialogue lower = StoryKit.ClientLine(null, "......店长，真的是手眼通天呢。");
            lower.SetStartAction(() => StoryProgress.ChooseBranch29("lower"));
            StoryKit.End(lower, StoryKit.Dismiss);

            Dialogue upper = StoryKit.ClientLine(null, "......店长，真的是手眼通天呢。");
            upper.SetStartAction(() => StoryProgress.ChooseBranch29("upper"));
            StoryKit.End(upper, StoryKit.Dismiss);

            Dialogue revolution = StoryKit.ClientLine(null, "......店长，真的是手眼通天呢。");
            revolution.SetStartAction(() => StoryProgress.ChooseBranch29("revolution"));
            StoryKit.End(revolution, StoryKit.Dismiss);

            Dialogue later = StoryKit.ClientLine(null, "那我过几天再来。");
            StoryKit.End(later, () => { StoryProgress.DeferBranch29(); StoryKit.Dismiss(); });

            StoryKit.AddChoice(d, "下层区（下层区声望≥90）", "", lower,
                enabled: () => StoryProgress.MeetsReputation("lower", 90));
            StoryKit.AddChoice(d, "上层区（上层区声望≥90）", "", upper,
                enabled: () => StoryProgress.MeetsReputation("upper", 90));
            StoryKit.AddChoice(d, "革命军（革命军声望≥90）", "", revolution,
                enabled: () => StoryProgress.MeetsReputation("revolution", 90));
            StoryKit.AddChoice(d, "暂时做不到", "", later);

            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        private static StoreClient Node29A()
        {
            StoreClient c = StoryNodes.NewClient(N29A, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "......店长，真的是手眼通天呢。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node30()
        {
            StoreClient c = StoryNodes.NewClient(N30, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "那扇门开始泛起光泽了。");
            d = StoryKit.ClientLine(d, "但是，人还是无法穿过去。");
            d = StoryKit.ClientLine(d, "科学家深思一阵后，看向我们。");
            d = StoryKit.ClientLine(d, "他说，想打开通往其他世界的门，需要的是来自其他世界的力量。");
            d = StoryKit.ClientLine(d, "提供力量的人会献出生命，越强大的人，效果肯定越好。");
            d = StoryKit.ClientLine(d, "......如果确实如此，那么最好的人选，毫无疑问是我。");
            d = StoryKit.ClientLine(d, "大家都一言不发，就这样默默解散了。");
            d = StoryKit.ClientLine(d, "我并不害怕死亡。");
            d = StoryKit.ClientLine(d, "但是，如果能和艾玛，希罗就这样留在这里......");
            d = StoryKit.ClientLine(d, "并且，还有梅露露一起.......");
            d = StoryKit.ClientLine(d, ".......我真是自私呢。");
            d = StoryKit.ClientLine(d, "店长，请你告诉我吧，我应该怎么做？");
            d = StoryKit.ClientLine(d, "无论你怎么选，我都会欣然接受。");
            d = StoryKit.PlayerLine(d, "（这个问题一定要慎重回答。）");

            Dialogue a = StoryKit.ClientLine(null, "（离开）");
            StoryKit.End(a, () => { StoryProgress.ChooseBranch30("a"); StoryKit.Dismiss(); });
            Dialogue b = StoryKit.ClientLine(null, "（离开）");
            StoryKit.End(b, () => { StoryProgress.ChooseBranch30("b"); StoryKit.Dismiss(); });

            StoryKit.AddChoice(d, "献身", "", a);
            StoryKit.AddChoice(d, "放弃", "", b);

            c.mainDialogue = d;
            StoryKit.ApplyReactionsAndSource(c, w);
            c.CompleteClientCreation();
            return c;
        }

        private static StoreClient Node30A()
        {
            StoreClient c = StoryNodes.NewClient(N30A, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "（离开）");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient Node30B()
        {
            StoreClient c = StoryNodes.NewClient(N30B, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "（离开）");
            return StoryKit.FinishDialogue(c, w, d);
        }

        // ================================================================ HE1 / HE2

        private static StoreClient NodeHe1()
        {
            StoreClient c = StoryNodes.NewClient(NHE1, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长，今天是我们最后一次拜访这里了。");
            d = StoryKit.ClientLine(d, "门被打开了。同时小雪也不见了。");
            d = StoryKit.ClientLine(d, "我们都猜到，发生了什么了.......");
            d = StoryKit.ClientLine(d, "小雪这样做，是为了送我们回家，就像当初那样......");
            d = StoryKit.ClientLine(d, "所以，我们尊重小雪的选择。");
            d = StoryKit.ClientLine(d, "是时候回家了。");
            d = StoryKit.ClientLine(d, "谢谢你一直以来的帮助。收下这个吧。以及这些信用点，我们再也用不上了。",
                () =>
                {
                    StoryKit.GiveGift(WitchItems.PhotoBrokenId, "魔女的合影（残破）");
                    StoryProgress.AddCash(2000);
                });
            d = StoryKit.ClientLine(d, "店长，愿你珍重。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        private static StoreClient NodeHe2()
        {
            StoreClient c = StoryNodes.NewClient(NHE2, StoreClient.ClientIntent.DIALOGUE, out WitchCharacter w);
            Dialogue d = StoryKit.ClientLine(null, "店长，我们已经决定好了。");
            d = StoryKit.ClientLine(d, "谁也不想牺牲别人，小雪当然也不例外。");
            d = StoryKit.ClientLine(d, "所以，我们会继续留在这里的。");
            d = StoryKit.ClientLine(d, "虽然那扇门不能穿过，但是却持续地从另一头飞出些东西。");
            d = StoryKit.ClientLine(d, "科学家看到这个效果后，很满意地离开了。");
            d = StoryKit.ClientLine(d, "以后我们会经常过来，把那些东西送给你。");
            d = StoryKit.ClientLine(d, "谢谢你一直以来的帮助，这个送给你。还有这些信用点，是那位科学家留下的。",
                () =>
                {
                    StoryKit.GiveGift(WitchItems.PhotoCompleteId, "魔女的合影（完整）");
                    StoryProgress.AddCash(2000);
                });
            d = StoryKit.ClientLine(d, "店长，还请多多关照。");
            return StoryKit.FinishDialogue(c, w, d);
        }

        // ================================================================ 循环奖励（31）

        private static StoreClient NodeReward()
        {
            WitchCharacter witch = StoryProgress.PickRewardWitch(out string owner);
            StoreClient c = new StoreClient();
            c.identifier = "witch_story_310_" + (owner ?? "emma");
            c.displayName = witch != null ? witch.DisplayName : "魔女";
            c.spriteName = witch != null ? CharacterSprites.KeyOf(witch) : "default";
            c.clientFaction = witch != null ? witch.Faction : WitchRoster.LowerLevel;
            c.clientIntent = StoreClient.ClientIntent.DIALOGUE;
            c.dismissable = true;
            c.bubbleColor = "DEFAULT";

            Dialogue d = StoryKit.ClientLine(null, "店长，您的东西，收好了。");
            d.SetStartAction(() => StoryProgress.GrantRewardItems());
            StoryKit.End(d, StoryKit.Dismiss);
            c.mainDialogue = d;
            if (witch != null)
            {
                Reactions.Apply(c, witch);
            }
            ModHelper.SetClientSource(c, ModEntry.ModId);
            c.CompleteClientCreation();
            return c;
        }
    }
}
