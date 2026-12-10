using System.Collections.Generic;

namespace WitchVisitors
{
    /// <summary>
    /// 「魔女礼赠」系列道具 + 保险箱。
    ///
    /// 规则（用户 m01682 确认）：
    /// - 14 件礼赠都有独立分类【魔女礼赠】（物品类型 WITCH_GIFT，标签 WITCH_GIFT_TAG）；
    /// - 只能通过剧情获得：不加入任何掉落表、顾客收购池、拾荒随机池；
    /// - 保险箱 10×10，只接受带 WITCH_GIFT_TAG 的道具；
    /// - 无价道具（茶会帽、保险箱）加 NOT_FOR_RESALE，顾客不会收购；
    /// - 全部加 IMPORTANT_TAG，不会被偷 / 不会被剧情事件收走。
    /// </summary>
    internal static class WitchItems
    {
        internal const string GiftType = "WITCH_GIFT";
        internal const string GiftTag = "WITCH_GIFT_TAG";
        internal const string GiftTypeLabel = "魔女礼赠";

        internal const string SafeId = "witch_safe";

        // 两张合影：2×2 图标 + 阅读后打开相纸边大图（手册 id 与物品 id 同名）
        internal const string PhotoBrokenId = "witch_photo_broken";
        internal const string PhotoCompleteId = "witch_photo_complete";

        // 手写便签（剧本 18 完成时赠礼，描述里是全文内容）
        internal const string NoteId = "witch_note";

        /// <summary>在 OnModItemDirectoryInit 里注册全部物品。</summary>
        internal static void Register(ModItemDirectory dir)
        {
            dir.Add(SafeId, CreateSafe);

            // 图片全部放在 Textures/Items/ 下，文件名 = 这里的 spriteKey，尺寸按 16px 一格。
            // 每种道具都套用原版对应材质的拖动音效（AudioHelper.Init*），否则模组道具默认是静音。
            RegisterGift(dir, "witch_gift_beret", "艾玛的贝雷帽", "附有漂亮的樱花装饰。", 658L, "witch_gift_beret",
                AudioHelper.InitTextile);
            RegisterGift(dir, "witch_gift_pen", "希罗的钢笔", "华丽贵重，是友谊的象征。", 659L, "witch_gift_pen",
                AudioHelper.InitTinyMetal);
            RegisterGift(dir, "witch_gift_tarot", "玛格的塔罗牌", "正面印着象征魔术师的卡图。", 664L, "witch_gift_tarot",
                AudioHelper.InitCartonCard);
            RegisterGift(dir, "witch_gift_headphones", "可可的耳机", "附带猫耳~", 669L, "witch_gift_headphones",
                AudioHelper.InitPlasticContainer);
            RegisterGift(dir, "witch_gift_plush", "安安的玩偶", "抱着应该能做个软绵绵的梦。", 660L, "witch_gift_plush",
                AudioHelper.InitTextile);
            RegisterGift(dir, "witch_gift_phone", "米莉亚的手机", "只是长得很像的模型机。", 663L, "witch_gift_phone",
                AudioHelper.InitPlasticContainer);
            RegisterGift(dir, "witch_gift_brush", "诺亚的画笔", "似乎喷漆罐更顺手。", 661L, "witch_gift_brush",
                AudioHelper.InitTinyItem);
            RegisterGift(dir, "witch_gift_magnifier", "雪莉的放大镜", "什么都能放大，不包括力气。", 667L, "witch_gift_magnifier",
                AudioHelper.InitGlass);
            RegisterGift(dir, "witch_gift_fan", "汉娜的羽毛扇", "优雅。", 668L, "witch_gift_fan",
                AudioHelper.InitTextile);
            RegisterGift(dir, "witch_gift_photograph", "蕾雅的签名照", "舞台上的耀眼身姿。", 662L, "witch_gift_photograph",
                AudioHelper.InitPaperSheet);
            RegisterGift(dir, "witch_gift_strap", "奈叶香的绑带", "身上太多了，送给你一个。", 665L, "witch_gift_strap",
                AudioHelper.InitBandage);
            RegisterGift(dir, "witch_gift_headband", "亚里沙的发带", "配合口罩效果更佳。", 666L, "witch_gift_headband",
                AudioHelper.InitTextile);
            RegisterGift(dir, "witch_gift_earring", "梅露露的耳坠", "向大魔女祈祷。", 670L, "witch_gift_earring",
                AudioHelper.InitTinyMetal);

            // 无价：不可出售
            // 3×2 贴图的四个角是透明的，自动推导会变成 T 形，这里强制成完整 3×2。
            RegisterGift(dir, "witch_gift_teaparty_hat", "月代雪的茶会帽", "怎么戴都是歪的，翻跟头也不会掉。", 0L,
                "witch_gift_teaparty_hat", AudioHelper.InitTextile, forResale: false, sizeX: 3, sizeY: 2);

            // 两张可阅读的合影（无价、不可出售、属于【魔女礼赠】，能放进保险箱）
            dir.Add(PhotoBrokenId, () => CreatePhoto(PhotoBrokenId, "魔女的合影（残破）",
                "预备魔女们的合照，曾经来过的证明。"));
            dir.Add(PhotoCompleteId, () => CreatePhoto(PhotoCompleteId, "魔女的合影（完整）",
                "预备魔女与大魔女的合照，故事会继续下去。"));

            dir.Add(NoteId, CreateNote);
        }

        /// <summary>
        /// 文档类物品：阅读（激活）后打开 Books/ 里同名的纸质手册，手册背景就是相纸边大图。
        /// 行为对齐原版 PaperBookRegistry.CreateItem，但由我们自己注册，才能同时带上【魔女礼赠】分类、
        /// 不可出售标记和 2×2 占格（原版工厂做不了这些，且 PaperBookRegistry 是禁止补丁的类）。
        /// </summary>
        private static GameItem CreatePhoto(string id, string name, string description)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(id);
            item.name = name;
            item.shortDescription = description;
            item.SetValue(0L);
            item.SetSpriteAndShapeFromMod(ModEntry.ModId, id);
            item.SetShape(new GridShapeBuilder().SetDataFill(2, 2));

            AudioHelper.InitPaperSheet(item);

            item.SetGameItemType(GiftType);
            item.EnableTag(GiftTag);
            item.EnableTag("IMPORTANT_TAG");
            item.SetGameItemType("NOT_FOR_RESALE");

            // 阅读行为：和原版文档一致（识字才能读，激活即打开手册）
            item.EnableTag("DOCUMENT");
            item.SetGameItemType("DOCUMENT");
            item.EnableTag("GUIDE_PAPER_TAG");
            item.canActivateSlotItemFunc = (_, __, ___) => HealthData.CanRead();
            item.mayActivateSlotItemFunc = (_, __, ___) => HealthData.CanRead();
            item.onActivateSlotItemFunc = (_, __, ___) => ModHelper.OpenPaper(ModEntry.ModId, id);
            return item;
        }

        private static GameItem CreateNote()
        {
            GameItem item = ItemDirectory.CreateEmptyItem(NoteId);
            item.name = "手写便签";
            item.shortDescription =
                "亚里沙真有办法，那位科学家“来上一口”之后，瞬间精神焕发。他告诉我们，那扇门是父亲留下的。"
                + "父亲研究到一半，就被治安部不由分说的带走，留下一堆图纸。"
                + "\n他决心继承父亲的意志，暗中努力了十几年。如今框架已经完成，唯独开启的办法，他始终没有头绪。"
                + "最后他情绪激动，表示父亲一定有办法，只要能再次见他一面。"
                + "\n我们先问问治安部的同伴，再做下一步打算。";
            item.SetValue(0L);
            item.SetSpriteAndShapeFromMod(ModEntry.ModId, NoteId);
            item.SetShape(new GridShapeBuilder().SetDataFill(2, 1));
            AudioHelper.InitPaperSheet(item);
            item.SetGameItemType(GiftType);
            item.EnableTag(GiftTag);
            item.EnableTag("IMPORTANT_TAG");
            item.SetGameItemType("NOT_FOR_RESALE");
            return item;
        }

        private static void RegisterGift(ModItemDirectory dir, string id, string name, string description,
            long value, string spriteKey, System.Action<GameItem> sound, bool forResale = true,
            int sizeX = 0, int sizeY = 0)
        {
            dir.Add(id, () => CreateGift(id, name, description, value, spriteKey, sound, forResale, sizeX, sizeY));
        }

        private static GameItem CreateGift(string id, string name, string description, long value,
            string spriteKey, System.Action<GameItem> sound, bool forResale, int sizeX, int sizeY)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(id);
            item.name = name;
            item.shortDescription = description;
            item.SetValue(value);
            item.SetSpriteAndShapeFromMod(ModEntry.ModId, spriteKey);

            // 有些贴图四角透明（帽子、保险箱），自动推形状会缺角；显式指定完整占格。
            if (sizeX > 0 && sizeY > 0)
            {
                item.SetShape(new GridShapeBuilder().SetDataFill(sizeX, sizeY));
            }

            sound?.Invoke(item);
            item.SetGameItemType(GiftType);
            item.EnableTag(GiftTag);
            item.EnableTag("IMPORTANT_TAG");
            if (!forResale)
            {
                item.SetGameItemType("NOT_FOR_RESALE");
            }
            return item;
        }

        private static GameItem CreateSafe()
        {
            var (window, inventory) = DirectoryUtils.CreateInventoryWindow(10, 10);

            GameItem item = ItemDirectory.CreateEmptyItem(SafeId);
            item.name = "保险箱";
            item.shortDescription = "里面的东西很重要，务必妥善保存。";
            item.SetValue(0L);
            item.SetSpriteAndShapeFromMod(ModEntry.ModId, "witch_safe");

            // 金属机器：拖动/放下是金属声，打开/关闭窗口也有原版机器音效。
            AudioHelper.InitMetalMachine(item);

            // 3×3 贴图的右下角是透视出来的侧面（格子中心透明），自动推导会得到缺角形状，
            // 这里强制按完整 3×3 占格，保证容器是规整的方块。
            item.SetShape(new GridShapeBuilder().SetDataFill(3, 3));

            item.SetContentWindow(window);

            // 1.3.24 起保险箱收所有道具：用原版「连容器、机器也收」的变体，
            // 只排除 machine_bay（店铺机器舱，原版自己也禁）。仍要求物品已拥有。
            ContainerHelper.InitContainerItemIncludeContainer(inventory, item);
            item.SetGameItemType("STORAGE");
            item.SetGameItemType("NOT_FOR_RESALE");
            item.EnableTag("IMPORTANT_TAG");
            return item;
        }
    }
}
