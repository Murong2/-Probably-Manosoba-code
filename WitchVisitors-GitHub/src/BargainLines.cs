using System.Collections.Generic;

namespace WitchVisitors
{
    /// <summary>
    /// 魔女顾客的议价反应台词（自动生成，不要手改：改「文本/议价台词模板.txt」后跑
    /// tools/convert_bargain_lines.sh 重新生成）。
    /// 键是「顾客 id|类别」，类别名对应 BargainUIManager 的私有静态台词表字段（去掉 Lines）。
    /// 没写或写空的类别继续用原版台词。
    /// </summary>
    internal static class BargainLines
    {
        private static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            {
                "witch_hiro|acceptGrateful", new[]
                {
                    "谢谢店长，那我就不客气了。"
                }
            },
            {
                "witch_hiro|acceptVeryGrateful", new[]
                {
                    "店长......这样做生意真的正确吗。"
                }
            },
            {
                "witch_hiro|acceptReluctant", new[]
                {
                    "......好的，我接受了。"
                }
            },
            {
                "witch_hiro|acceptVeryReluctant", new[]
                {
                    "......这样是不是有点太过分了？"
                }
            },
            {
                "witch_hiro|reject", new[]
                {
                    "抱歉，我不能接受这个价格。"
                }
            },
            {
                "witch_hiro|hardReject", new[]
                {
                    "店长是在开玩笑吧......?"
                }
            },
            {
                "witch_hiro|leave", new[]
                {
                    "......这是不正确的。"
                }
            },
            {
                "witch_hiro|budgetIncrease", new[]
                {
                    "这样的话，我可以多用掉一些信用点。"
                }
            },
            {
                "witch_hiro|budgetDecrease", new[]
                {
                    "我只能买更少的东西了。"
                }
            },
            {
                "witch_hiro|talkBad", new[]
                {
                    "难道，我们对店长的信任是错的吗。"
                }
            },
            {
                "witch_emma|acceptGrateful", new[]
                {
                    "哎？可以啊，谢谢店长！"
                }
            },
            {
                "witch_emma|acceptVeryGrateful", new[]
                {
                    "店长，这样真的不会亏本吗，太感谢您了......"
                }
            },
            {
                "witch_emma|acceptReluctant", new[]
                {
                    "好吧，店长应该也有自己的难处......"
                }
            },
            {
                "witch_emma|acceptVeryReluctant", new[]
                {
                    "......店长真是为难人啊，这次我可以答应。"
                }
            },
            {
                "witch_emma|reject", new[]
                {
                    "店长，抱歉，我不能答应。"
                }
            },
            {
                "witch_emma|hardReject", new[]
                {
                    "店长，这样做，未免也太过分了......"
                }
            },
            {
                "witch_emma|leave", new[]
                {
                    "店长，我下次再来吧......"
                }
            },
            {
                "witch_emma|budgetIncrease", new[]
                {
                    "这样手头就更宽松了，可以多买一点。"
                }
            },
            {
                "witch_emma|budgetDecrease", new[]
                {
                    "这样子，只能少买一点了呢。"
                }
            },
            {
                "witch_emma|talkBad", new[]
                {
                    "店长，下次不要再这样做了......"
                }
            },
            {
                "witch_anan|acceptGrateful", new[]
                {
                    "......谢谢。"
                }
            },
            {
                "witch_anan|acceptVeryGrateful", new[]
                {
                    "竟然为了吾辈做到这份上......"
                }
            },
            {
                "witch_anan|acceptReluctant", new[]
                {
                    "（纸上）好吧。"
                }
            },
            {
                "witch_anan|acceptVeryReluctant", new[]
                {
                    "（纸上）真是强人所难。"
                }
            },
            {
                "witch_anan|reject", new[]
                {
                    "......不要。"
                }
            },
            {
                "witch_anan|hardReject", new[]
                {
                    "（纸上）别逼我用魔法。"
                }
            },
            {
                "witch_anan|leave", new[]
                {
                    "（不悦的离开）"
                }
            },
            {
                "witch_anan|budgetIncrease", new[]
                {
                    "（纸上）这样艾玛给吾辈的信用点，可以多花一点。"
                }
            },
            {
                "witch_anan|budgetDecrease", new[]
                {
                    "（纸上）只能少买点货了。"
                }
            },
            {
                "witch_anan|talkBad", new[]
                {
                    "（纸上）吾辈回去之后，会告诉艾玛和希罗的。"
                }
            },
            {
                "witch_noa|acceptGrateful", new[]
                {
                    "谢谢店长~诺亚不客气咯。"
                }
            },
            {
                "witch_noa|acceptVeryGrateful", new[]
                {
                    "诺亚觉得，店长是不是最近遇到什么好事了呢~"
                }
            },
            {
                "witch_noa|acceptReluctant", new[]
                {
                    "诺亚答应了，但是诺亚不高兴。"
                }
            },
            {
                "witch_noa|acceptVeryReluctant", new[]
                {
                    "诺亚不喜欢这样，但是......接受。"
                }
            },
            {
                "witch_noa|reject", new[]
                {
                    "诺亚不答应~"
                }
            },
            {
                "witch_noa|hardReject", new[]
                {
                    "店长是不是拿诺亚开玩笑啊~不行。"
                }
            },
            {
                "witch_noa|leave", new[]
                {
                    "唔，小气鬼，诺亚不买了。"
                }
            },
            {
                "witch_noa|budgetIncrease", new[]
                {
                    "这样诺亚可以多买些东西~"
                }
            },
            {
                "witch_noa|budgetDecrease", new[]
                {
                    "诺亚，只能少花点信用点了。"
                }
            },
            {
                "witch_noa|talkBad", new[]
                {
                    "店长有点像生气的希罗呢~"
                }
            },
            {
                "witch_yuki|acceptGrateful", new[]
                {
                    "......可以。"
                }
            },
            {
                "witch_yuki|acceptVeryGrateful", new[]
                {
                    "为什么要做到这份上？我可不会感激的。"
                }
            },
            {
                "witch_yuki|acceptReluctant", new[]
                {
                    "......好吧。"
                }
            },
            {
                "witch_yuki|acceptVeryReluctant", new[]
                {
                    "人类真是贪得无厌呢，我接受了。"
                }
            },
            {
                "witch_yuki|reject", new[]
                {
                    "驳回。"
                }
            },
            {
                "witch_yuki|hardReject", new[]
                {
                    "果然人类还是灭绝算了。"
                }
            },
            {
                "witch_yuki|leave", new[]
                {
                    "（直接离开）"
                }
            },
            {
                "witch_yuki|budgetIncrease", new[]
                {
                    "可以多给我几份。"
                }
            },
            {
                "witch_yuki|budgetDecrease", new[]
                {
                    "少给我几份，你自找的，不是吗。"
                }
            },
            {
                "witch_yuki|talkBad", new[]
                {
                    "......艾玛和希罗，是不是看走眼了？"
                }
            },
            {
                "witch_leia|acceptGrateful", new[]
                {
                    "谢谢店长，这样的话当然更好。"
                }
            },
            {
                "witch_leia|acceptVeryGrateful", new[]
                {
                    "哎？这么便宜！您的慷慨我铭记于心。"
                }
            },
            {
                "witch_leia|acceptReluctant", new[]
                {
                    "好吧，也不是不能接受。"
                }
            },
            {
                "witch_leia|acceptVeryReluctant", new[]
                {
                    "有点太贵了......店长应该是有理由的吧？"
                }
            },
            {
                "witch_leia|reject", new[]
                {
                    "这个价格，恕我拒绝。"
                }
            },
            {
                "witch_leia|hardReject", new[]
                {
                    "店长，你的眼神......我拒绝。"
                }
            },
            {
                "witch_leia|leave", new[]
                {
                    "哎，看来这次交易不太顺利。"
                }
            },
            {
                "witch_leia|budgetIncrease", new[]
                {
                    "那样的话，多买几件也没问题。"
                }
            },
            {
                "witch_leia|budgetDecrease", new[]
                {
                    "只能少花一点了。"
                }
            },
            {
                "witch_leia|talkBad", new[]
                {
                    "希望您不要这样对待艾玛她们。"
                }
            },
            {
                "witch_coco|acceptGrateful", new[]
                {
                    "哎~当然可以啊，我没有拒绝的理由。"
                }
            },
            {
                "witch_coco|acceptVeryGrateful", new[]
                {
                    "这么便宜~我向家人们多多推荐你的店。"
                }
            },
            {
                "witch_coco|acceptReluctant", new[]
                {
                    "和我讲价吗......可以。"
                }
            },
            {
                "witch_coco|acceptVeryReluctant", new[]
                {
                    "呃，可可碳觉得，这个价格不太对呢。"
                }
            },
            {
                "witch_coco|reject", new[]
                {
                    "不行不行，绝对不行！"
                }
            },
            {
                "witch_coco|hardReject", new[]
                {
                    "我才知道店长原来这么抠门~不行。"
                }
            },
            {
                "witch_coco|leave", new[]
                {
                    "可可碳下次再来~"
                }
            },
            {
                "witch_coco|budgetIncrease", new[]
                {
                    "太好了，给家人们多挑几件~"
                }
            },
            {
                "witch_coco|budgetDecrease", new[]
                {
                    "只能少买一点了呢。"
                }
            },
            {
                "witch_coco|talkBad", new[]
                {
                    "我要投诉这家店~啊，不是开玩笑哦。"
                }
            },
            {
                "witch_shelly|acceptGrateful", new[]
                {
                    "可以吗？谢谢店长！"
                }
            },
            {
                "witch_shelly|acceptVeryGrateful", new[]
                {
                    "这种时候，我是不是应该表现的很开心？"
                }
            },
            {
                "witch_shelly|acceptReluctant", new[]
                {
                    "有点贵，但是能接受。"
                }
            },
            {
                "witch_shelly|acceptVeryReluctant", new[]
                {
                    "店长店长，虽然能接受。可是这样好吗？"
                }
            },
            {
                "witch_shelly|reject", new[]
                {
                    "这次我只能拒绝店长了。"
                }
            },
            {
                "witch_shelly|hardReject", new[]
                {
                    "店长的出价，完全推理不出来呢。作为名侦探，不能接受！"
                }
            },
            {
                "witch_shelly|leave", new[]
                {
                    "下次再聊吧，店长。"
                }
            },
            {
                "witch_shelly|budgetIncrease", new[]
                {
                    "多买几件，好像也没问题！"
                }
            },
            {
                "witch_shelly|budgetDecrease", new[]
                {
                    "少买几件，好像也没问题！"
                }
            },
            {
                "witch_shelly|talkBad", new[]
                {
                    "今天的店长很像汉娜，某种程度上非常“勤俭”呢。"
                }
            },
            {
                "witch_hanna|acceptGrateful", new[]
                {
                    "主动让利，本小姐当然接受！"
                }
            },
            {
                "witch_hanna|acceptVeryGrateful", new[]
                {
                    "这么便宜......咳咳，本小姐会记住你的desuwa！"
                }
            },
            {
                "witch_hanna|acceptReluctant", new[]
                {
                    "唔唔唔，这个价格，只能咬牙接受了。"
                }
            },
            {
                "witch_hanna|acceptVeryReluctant", new[]
                {
                    "这样子，回去怎么交代啊desuwa......"
                }
            },
            {
                "witch_hanna|reject", new[]
                {
                    "不行！本小姐不能接受！"
                }
            },
            {
                "witch_hanna|hardReject", new[]
                {
                    "这是什么意思？太贪得无厌了吧！"
                }
            },
            {
                "witch_hanna|leave", new[]
                {
                    "本小姐不能接受，希望店长下次再考虑一下吧。"
                }
            },
            {
                "witch_hanna|budgetIncrease", new[]
                {
                    "多出来的信用点，可以花在这里desuwa"
                }
            },
            {
                "witch_hanna|budgetDecrease", new[]
                {
                    "少买一点吧......"
                }
            },
            {
                "witch_hanna|talkBad", new[]
                {
                    "今天的店长有点像雪莉，说话偶尔很恼人啊......"
                }
            },
            {
                "witch_milia|acceptGrateful", new[]
                {
                    "给大叔的优待吗？那我就不客气了。"
                }
            },
            {
                "witch_milia|acceptVeryGrateful", new[]
                {
                    "店长，不用对大叔这么好的......啊哈哈。"
                }
            },
            {
                "witch_milia|acceptReluctant", new[]
                {
                    "嗯，也可以，我还能接受。"
                }
            },
            {
                "witch_milia|acceptVeryReluctant", new[]
                {
                    "这个价格......好吧。大叔接受了。"
                }
            },
            {
                "witch_milia|reject", new[]
                {
                    "抱歉，这次大叔不能让步。"
                }
            },
            {
                "witch_milia|hardReject", new[]
                {
                    "店长太过分了......大叔这次不能妥协。"
                }
            },
            {
                "witch_milia|leave", new[]
                {
                    "看来达成不了共识了，大叔下次再来吧。"
                }
            },
            {
                "witch_milia|budgetIncrease", new[]
                {
                    "大叔我可以多买几件了，拿上来看看吧。"
                }
            },
            {
                "witch_milia|budgetDecrease", new[]
                {
                    "这次，大叔只能少买几件了。"
                }
            },
            {
                "witch_milia|talkBad", new[]
                {
                    "大叔回去之后，实在不能对小莉和小娜说好话了呢......"
                }
            },
            {
                "witch_melulu|acceptGrateful", new[]
                {
                    "呜哇？真的可以吗......"
                }
            },
            {
                "witch_melulu|acceptVeryGrateful", new[]
                {
                    "这，这，这会不会对我太好了点......"
                }
            },
            {
                "witch_melulu|acceptReluctant", new[]
                {
                    "这个......也能接受。"
                }
            },
            {
                "witch_melulu|acceptVeryReluctant", new[]
                {
                    "好，好的，虽然我不太理解......"
                }
            },
            {
                "witch_melulu|reject", new[]
                {
                    "抱歉啊店长，这次的价格，没有商量的余地......"
                }
            },
            {
                "witch_melulu|hardReject", new[]
                {
                    "店，店长是在捉弄我吗，我搞不懂......"
                }
            },
            {
                "witch_melulu|leave", new[]
                {
                    "我，我找别家的店，下次再来吧。"
                }
            },
            {
                "witch_melulu|budgetIncrease", new[]
                {
                    "这样的话，能多买一点了。"
                }
            },
            {
                "witch_melulu|budgetDecrease", new[]
                {
                    "只能少选几样了......"
                }
            },
            {
                "witch_melulu|talkBad", new[]
                {
                    "店长，今天的事，我有点生气......"
                }
            },
            {
                "witch_margo|acceptGrateful", new[]
                {
                    "哎呀，可以吗？那我不客气了。"
                }
            },
            {
                "witch_margo|acceptVeryGrateful", new[]
                {
                    "啊啦，店长，该不会是有什么事需要我帮忙吧~"
                }
            },
            {
                "witch_margo|acceptReluctant", new[]
                {
                    "只是这样的话，还在合理范围之内。"
                }
            },
            {
                "witch_margo|acceptVeryReluctant", new[]
                {
                    "......店长真过分呢，不过我接受了。"
                }
            },
            {
                "witch_margo|reject", new[]
                {
                    "抱歉店长，这次我只能拒绝了。"
                }
            },
            {
                "witch_margo|hardReject", new[]
                {
                    "......看不出来店长在开玩笑呢。"
                }
            },
            {
                "witch_margo|leave", new[]
                {
                    "我下次再来吧，希望您好好考虑。"
                }
            },
            {
                "witch_margo|budgetIncrease", new[]
                {
                    "这样的话，多接受一点货物也可以♡"
                }
            },
            {
                "witch_margo|budgetDecrease", new[]
                {
                    "得好好精打细算了呢......"
                }
            },
            {
                "witch_margo|talkBad", new[]
                {
                    "店长，最好别这样对待梅露露呢。"
                }
            },
            {
                "witch_nano|acceptGrateful", new[]
                {
                    "谢谢。"
                }
            },
            {
                "witch_nano|acceptVeryGrateful", new[]
                {
                    "......想吃我做的甜点吗？或许下次我能带着给你。"
                }
            },
            {
                "witch_nano|acceptReluctant", new[]
                {
                    "......好的。"
                }
            },
            {
                "witch_nano|acceptVeryReluctant", new[]
                {
                    "......这个价格并不合适，但我还是接受了。"
                }
            },
            {
                "witch_nano|reject", new[]
                {
                    "不行。"
                }
            },
            {
                "witch_nano|hardReject", new[]
                {
                    "......（生气地看着你）"
                }
            },
            {
                "witch_nano|leave", new[]
                {
                    "下次我再来吧。"
                }
            },
            {
                "witch_nano|budgetIncrease", new[]
                {
                    "多拿几件也行。"
                }
            },
            {
                "witch_nano|budgetDecrease", new[]
                {
                    "放下那个吧，我买不起。"
                }
            },
            {
                "witch_nano|talkBad", new[]
                {
                    "......我认为我们这次的合作不算愉快。"
                }
            },
            {
                "witch_alisa|acceptGrateful", new[]
                {
                    "这样吗......可以。"
                }
            },
            {
                "witch_alisa|acceptVeryGrateful", new[]
                {
                    "切......不要对我这么好啊。不过，还是谢谢了。"
                }
            },
            {
                "witch_alisa|acceptReluctant", new[]
                {
                    "啊？好吧。"
                }
            },
            {
                "witch_alisa|acceptVeryReluctant", new[]
                {
                    "......下次再这样，我真的会动手的。"
                }
            },
            {
                "witch_alisa|reject", new[]
                {
                    "这可不行。"
                }
            },
            {
                "witch_alisa|hardReject", new[]
                {
                    "......想打架吗。"
                }
            },
            {
                "witch_alisa|leave", new[]
                {
                    "切，我换家店看看。"
                }
            },
            {
                "witch_alisa|budgetIncrease", new[]
                {
                    "这样的话，多拿几件也可以。"
                }
            },
            {
                "witch_alisa|budgetDecrease", new[]
                {
                    "少拿两件吧，我花不起了。"
                }
            },
            {
                "witch_alisa|talkBad", new[]
                {
                    "难道找你是个错误吗......"
                }
            },
        };

        internal static string[] Get(string clientId, string category)
        {
            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(category))
            {
                return null;
            }
            string[] lines;
            return Table.TryGetValue(clientId + "|" + category, out lines) ? lines : null;
        }

        /// <summary>这位顾客有没有写过任何一句自定义台词。</summary>
        internal static bool HasClient(string clientId)
        {
            if (string.IsNullOrEmpty(clientId))
            {
                return false;
            }
            string prefix = clientId + "|";
            foreach (string key in Table.Keys)
            {
                if (key.StartsWith(prefix, System.StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
