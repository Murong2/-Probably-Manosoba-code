using System;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：材料 / 小型树种 / 通用配件 / 11 台装置 / 手册 / 电话纸条 / 两台机器。
    /// 全部物品用 art_ 前缀，图片在 Textures/Items/ 下（16px 一格）。
    /// 机器只由自身电池槽供电，不接店铺总供电。
    /// </summary>
    internal static class ExpansionItems
    {
        internal static void Register(ModItemDirectory dir)
        {
            // ===== 基础资源 =====
            RegisterSimple(dir, ExpansionIds.WoodId, "木材", "在远古时代，这些材料随处可见。", 10L,
                ExpansionIds.WoodId, AudioHelper.InitLeafy, "MATERIAL", 2, 1);

            // 小型树种：种子，水培获得木材（水培机由 ExpansionHydro 注册）
            dir.Add(ExpansionIds.SeedId, () =>
            {
                GameItem item = ItemDirectory.CreateEmptyItem(ExpansionIds.SeedId);
                item.name = "小型树种";
                item.shortDescription = "一种小型的树种，可以收获木材。";
                item.SetValue(30L);
                item.SetSpriteAndShapeFromMod(ModEntry.ModId, ExpansionIds.SeedId);
                item.SetShape(new GridShapeBuilder().SetDataFill(1, 1));
                AudioHelper.InitLeafy(item);
                item.SetGameItemType("SEED");
                HydroponicHelper.InitSeedItem(item, ExpansionIds.SeedId);
                return item;
            });

            // ===== 通用配件（MATERIAL，2×2，价格按策划补丁） =====
            RegisterPart(dir, ExpansionIds.PartBlade, "锋利刀具", "由寒光闪闪的刀具，长针和箭头等组成。", 20L, AudioHelper.InitBlade);
            RegisterPart(dir, ExpansionIds.PartRestraint, "拘束配件", "由拘束带，皮带，金属扣等组成。", 20L, AudioHelper.InitTextile);
            RegisterPart(dir, ExpansionIds.PartRope, "绳索", "它只是绳索而已。", 50L, AudioHelper.InitTextile);
            RegisterPart(dir, ExpansionIds.PartWood, "木制配件", "由木料组成的通用零件。", 20L, AudioHelper.InitCartonBox);
            RegisterPart(dir, ExpansionIds.PartMetal, "金属配件", "由金属组成的通用零件。", 50L, AudioHelper.InitSolidMetal);
            RegisterPart(dir, ExpansionIds.PartSmart, "智能模块", "连处刑装置也要赋能科技。相比别的材料更高级一些。", 80L, AudioHelper.InitModule);
            RegisterPart(dir, ExpansionIds.PartUniversal, "万用配件",
                "一些非常偏门的部位需要它，因为实在没别的可用。相比别的材料更高级一些。", 80L, AudioHelper.InitSmallModule);

            // ===== 11 台处刑装置（类型 special_art，各自带特征标签） =====
            RegisterDevice(dir, ExpansionIds.DevGuillotine, "断头台", "可否感受到一丝恐惧？", 120L, 3, 3,
                ExpansionIds.TagFast, ExpansionIds.TagBrute, ExpansionIds.TagPractical);
            RegisterDevice(dir, ExpansionIds.DevGallows, "绞刑台", "能够封印魔法，所以死亡回溯不会发动了。", 150L, 3, 3,
                ExpansionIds.TagSlow, ExpansionIds.TagBrute, ExpansionIds.TagPractical);
            RegisterDevice(dir, ExpansionIds.DevIronMaiden, "铁处女", "不会自己动起来，不会。", 150L, 3, 3,
                ExpansionIds.TagSlow, ExpansionIds.TagArtistic, ExpansionIds.TagTailored);
            RegisterDevice(dir, ExpansionIds.DevStageDoll, "舞台玩偶装置", "很精致的场景，丝线蠢蠢欲动。", 250L, 3, 3,
                ExpansionIds.TagFast, ExpansionIds.TagElectric, ExpansionIds.TagArtistic, ExpansionIds.TagTailored);
            RegisterDevice(dir, ExpansionIds.DevPyre, "火刑柱", "“当然，非常古典的处理方案。”", 120L, 2, 3,
                ExpansionIds.TagSlow, ExpansionIds.TagBrute, ExpansionIds.TagPractical);
            RegisterDevice(dir, ExpansionIds.DevElectricChair, "电椅", "不淋水就使用会非常痛苦。", 200L, 3, 3,
                ExpansionIds.TagFast, ExpansionIds.TagElectric, ExpansionIds.TagPractical);
            RegisterDevice(dir, ExpansionIds.DevCross, "十字架", "只要把人绑在上面就好了，然后你想怎么做都可以。", 200L, 3, 3,
                ExpansionIds.TagAim, ExpansionIds.TagArtistic);
            RegisterDevice(dir, ExpansionIds.DevTarget, "射靶装置", "箭头是爱心状的，但是它只会让你的心停跳。", 120L, 3, 3,
                ExpansionIds.TagAim, ExpansionIds.TagArtistic, ExpansionIds.TagTailored);
            RegisterDevice(dir, ExpansionIds.DevMg, "机枪装置", "砰砰砰，有人愿意给你挡枪吗？", 300L, 4, 2,
                ExpansionIds.TagFast, ExpansionIds.TagAim, ExpansionIds.TagPractical);
            RegisterDevice(dir, ExpansionIds.DevVat, "巨大水缸", "这里的液体应该没有溶解功能才对......", 150L, 3, 3,
                ExpansionIds.TagSlow, ExpansionIds.TagArtistic, ExpansionIds.TagTailored);
            RegisterDevice(dir, ExpansionIds.DevHourglass, "落石沙漏", "不要两人同时使用。", 250L, 2, 3,
                ExpansionIds.TagSlow, ExpansionIds.TagBrute, ExpansionIds.TagArtistic, ExpansionIds.TagTailored);

            // ===== 手册 / 纸条 / 机器 =====
            dir.Add(ExpansionIds.ManualId, CreateManual);
            dir.Add(ExpansionIds.PhoneNoteId, CreatePhoneNote);
            dir.Add(ExpansionIds.ForgeId, ExpansionMachines.CreateForge);
            dir.Add(ExpansionIds.AssemblerId, ExpansionMachines.CreateAssembler);
        }

        private static void RegisterSimple(ModItemDirectory dir, string id, string name, string description,
            long value, string spriteKey, Action<GameItem> sound, string type, int sizeX, int sizeY)
        {
            dir.Add(id, () =>
            {
                GameItem item = ItemDirectory.CreateEmptyItem(id);
                item.name = name;
                item.shortDescription = description;
                item.SetValue(value);
                item.SetSpriteAndShapeFromMod(ModEntry.ModId, spriteKey);
                item.SetShape(new GridShapeBuilder().SetDataFill(sizeX, sizeY));
                sound?.Invoke(item);
                item.SetGameItemType(type);
                return item;
            });
        }

        private static void RegisterPart(ModItemDirectory dir, string id, string name, string description,
            long value, Action<GameItem> sound)
        {
            // 每种配件套用对应材质的拖拽音效，否则七种配件听起来都是机器金属声。
            RegisterSimple(dir, id, name, description, value, id, sound, "MATERIAL", 2, 2);
        }

        private static void RegisterDevice(ModItemDirectory dir, string id, string name, string description,
            long value, int sizeX, int sizeY, params string[] featureTags)
        {
            dir.Add(id, () =>
            {
                GameItem item = ItemDirectory.CreateEmptyItem(id);
                item.name = name;
                item.shortDescription = description;
                item.SetValue(value);
                item.SetSpriteAndShapeFromMod(ModEntry.ModId, id);
                item.SetShape(new GridShapeBuilder().SetDataFill(sizeX, sizeY));
                AudioHelper.InitMetalMachine(item);
                item.SetGameItemType(ExpansionIds.SpecialArtType);
                foreach (string tag in featureTags)
                {
                    item.EnableTag(tag);
                }
                return item;
            });
        }

        /// <summary>手册：阅读后打开 Books/art_manual.json，背景用游戏自带冶金手册页面。</summary>
        private static GameItem CreateManual()
        {
            GameItem item = ItemDirectory.CreateEmptyItem(ExpansionIds.ManualId);
            item.name = "处刑装置组装手册";
            item.shortDescription = "一本实用手册，收录了组装艺术刑具的基础知识。";
            item.SetValue(50L);
            // 图标用游戏自带的冶金手册贴图（与阅读背景同系列）
            item.SetSpriteAndShape("Items/items_misc", "manual5");
            item.SetShape(new GridShapeBuilder().SetDataFill(2, 3));
            AudioHelper.InitBook(item);
            item.EnableTag("DOCUMENT");
            item.SetGameItemType("DOCUMENT");
            item.EnableTag("GUIDE_PAPER_TAG");
            item.canActivateSlotItemFunc = (_, __, ___) => HealthData.CanRead();
            item.mayActivateSlotItemFunc = (_, __, ___) => HealthData.CanRead();
            item.onActivateSlotItemFunc = (_, __, ___) => ModHelper.OpenPaper(ModEntry.ModId, ExpansionIds.ManualId);
            return item;
        }

        /// <summary>艺术品顾客的名片：只有描述里的电话号码，没有阅读功能。</summary>
        private static GameItem CreatePhoneNote()
        {
            GameItem item = ItemDirectory.CreateEmptyItem(ExpansionIds.PhoneNoteId);
            item.name = "艺术联络人的名片";
            item.shortDescription = "一张名片，上面印着一个电话号码：1208。拨过去可以联系艺术联络人，请他介绍顾客。";
            item.SetValue(0L);
            // 借用游戏里化学家名片的贴图（32x16，正好铺满 2x1）
            item.SetSpriteAndShape("Items/items_misc", "card_chem");
            item.SetShape(new GridShapeBuilder().SetDataFill(2, 1));
            AudioHelper.InitPaperSheet(item);
            item.SetGameItemType("DOCUMENT");
            item.EnableTag("IMPORTANT_TAG");
            item.EnableTag("NOT_FOR_RESALE");
            return item;
        }
    }
}
