namespace WitchVisitors
{
    /// <summary>一位可来访的角色。</summary>
    public sealed class WitchCharacter
    {
        /// <summary>内部 id（用于 identifier / 贴图 key）。</summary>
        public readonly string Id;

        /// <summary>游戏内显示的名字。</summary>
        public readonly string DisplayName;

        /// <summary>立绘贴图文件名（不含扩展名，位于模组 Textures 目录）。</summary>
        public readonly string TextureKey;

        /// <summary>所属阵营（FACTION_* 常量）。</summary>
        public readonly string Faction;

        /// <summary>第一阶段的来访台词。</summary>
        public readonly string Greeting;

        /// <summary>放上错误类型商品时的反应；null/空 = 不说话。</summary>
        public readonly string WrongLine;

        /// <summary>一笔交易成交后的反应；null/空 = 不说话。</summary>
        public readonly string AcceptLine;

        /// <summary>交易全部结束、离店前的台词；null/空 = 不说话。</summary>
        public readonly string DoneLine;

        public WitchCharacter(
            string id,
            string displayName,
            string textureKey,
            string faction,
            string greeting,
            string wrongLine = null,
            string acceptLine = null,
            string doneLine = null)
        {
            Id = id;
            DisplayName = displayName;
            TextureKey = textureKey;
            Faction = faction;
            Greeting = greeting;
            WrongLine = wrongLine;
            AcceptLine = acceptLine;
            DoneLine = doneLine;
        }
    }

    public static class WitchRoster
    {
        public const string LowerLevel = "FACTION_LOWER_LEVEL";
        public const string UpperLevel = "FACTION_UPPER_LEVEL";
        public const string Security = "FACTION_SECURITY";
        public const string BlackMarket = "FACTION_BLACK_MARKET";
        public const string Revolution = "FACTION_REVOLUTION";

        public static readonly WitchCharacter[] All =
        {
            // 下层区
            new WitchCharacter("hiro", "二阶堂希罗", "femaleUpperHiro4x", LowerLevel,
                "……我只是顺路过来看看。别误会。",
                "这些是不正确的。",
                "很好，很顺利。",
                "再会。"),
            new WitchCharacter("emma", "樱羽艾玛", "femaleUpperEmma4x", LowerLevel,
                "初次见面！我听说这家店什么都有，就来看看啦。",
                "这个......应该不需要吧。",
                "谢谢店长，这些应该可以。",
                "店主再见。"),
            new WitchCharacter("anan", "夏目安安", "femaleUpperAnan4x", LowerLevel,
                "打扰了。请问，这里可以待到打烊吗？",
                "（写在纸上）吾辈不要这些。"),
            new WitchCharacter("noa", "城崎诺亚", "femaleUpperNoa4x", LowerLevel,
                "这份报纸……不，没什么。我只是随便逛逛。",
                "唔，诺亚不用买这些。",
                "谢谢店长~"),

            // 上层区
            new WitchCharacter("yuki", "月代雪", "femaleUpperYuki4x", UpperLevel,
                "雪……不，天气的话题就免了吧。",
                null,
                null),
            new WitchCharacter("leia", "莲见蕾雅", "femaleUpperLeia4x", UpperLevel,
                "以我的眼光来看，这家店还算合格。",
                "这些我可用不上啊。",
                "太好了，就是这样。",
                "冥冥之中，我们还会相逢的。"),
            new WitchCharacter("coco", "泽渡可可", "femaleUpperCoco4x", UpperLevel,
                "喂，老板，今天有什么好货吗？",
                "喂~观众们看看这对吗。",
                "喔，没问题~",
                "店长，下次我还来~"),

            // 治安部
            new WitchCharacter("shelly", "橘雪莉", "femaleUpperShelly4x", Security,
                "来一杯热饮吧，站久了有点冷呢。",
                "我的放大镜告诉我，这不是我要的！",
                "很好，质量能承受我的力气！",
                "拜拜喽！"),
            new WitchCharacter("hanna", "远野汉娜", "femaleUpperHanna4x", Security,
                "那个……我、我只是看看，不会多买的。",
                "本小姐不需要这些！",
                "唔，好像很划算desuwa......",
                "不错，本小姐下次还来。"),
            new WitchCharacter("milia", "佐伯米莉亚", "femaleUpperMilia4x", Security,
                "你好呀～今天店里好像很热闹呢。",
                "大叔我应该不用这些吧......",
                "这些应该用得上。"),

            // 黑市
            new WitchCharacter("melulu", "冰上梅露露", "femaleUpperMelulu4x", BlackMarket,
                "呜……请不要一直盯着我看啦。",
                "店，店长，我不买这个......",
                null,
                "店，店长再见。"),
            new WitchCharacter("margo", "宝生玛格", "femaleUpperMargo4x", BlackMarket,
                "嘻嘻，你这里的东西，看起来都很有趣嘛。",
                "哎呀，我可用不上这些。",
                "很好，很棒♡",
                "这样就都办妥了呢。"),

            // 革命军
            new WitchCharacter("nano", "黑部奈叶香", "femaleUpperNano4x", Revolution,
                "……记录一下。今天也照常营业呢。",
                "......不对。",
                "嗯。",
                "再见。"),
            new WitchCharacter("alisa", "紫藤亚里沙", "femaleUpperAlisa4x", Revolution,
                "……排队的人真多。我就说一句：别插队。",
                "喂！这些我用不上啊。",
                "价格还能接受。"),
        };

        public static WitchCharacter Find(string id)
        {
            for (int i = 0; i < All.Length; i++)
            {
                if (All[i].Id == id)
                {
                    return All[i];
                }
            }
            return null;
        }
    }
}
