using System.Collections.Generic;

namespace WitchVisitors
{
    /// <summary>
    /// 监牢之物：10 件剧情收藏道具（价格 11–25），全部加 IMPORTANT_TAG，不会被偷。
    /// 由神秘的拾荒客按未拥有的清单摆到前台出售。
    /// </summary>
    internal static class JailItems
    {
        internal const string JailType = "JAIL_ITEM";
        internal const string JailTag = "JAIL_ITEM_TAG";
        internal const string TypeLabel = "监牢之物";

        /// <summary>按描述文件顺序排列，售货时也按这个顺序挑。</summary>
        internal static readonly string[] AllIds =
        {
            "jail_spear",
            "jail_key",
            "jail_statue",
            "jail_sleeping_pill",
            "jail_transparent_liquid",
            "jail_ceremonial_sword",
            "jail_pistol",
            "jail_iron_bars",
            "jail_crown",
            "jail_red_butterfly",
        };

        internal static void Register(ModItemDirectory dir)
        {
            Add(dir, "jail_spear", "简易长矛", "不要戳破气球。", 11, 4, 1, AudioHelper.InitTinyItem);
            Add(dir, "jail_key", "小钥匙", "这和案件有什么关系？", 12, 1, 1, AudioHelper.InitTinyMetal);
            Add(dir, "jail_statue", "典狱长雕像", "头本来就是歪的。", 13, 1, 1, AudioHelper.InitTinyMetal);
            Add(dir, "jail_sleeping_pill", "安眠药", "“药瓶烤一烤，会变成......”", 14, 1, 2, AudioHelper.InitPlasticContainer);
            Add(dir, "jail_transparent_liquid", "透明液体", "上面是B还是13？", 15, 1, 2, AudioHelper.InitGlass);
            Add(dir, "jail_ceremonial_sword", "仪礼剑", "一穿十二。", 21, 1, 3, AudioHelper.InitTinyMetal);
            Add(dir, "jail_pistol", "手枪", "对唔住，我系主播。", 22, 2, 2, AudioHelper.InitTinyMetal, shape: "1101");
            Add(dir, "jail_iron_bars", "铁栅栏", "背后硬硬的......", 23, 1, 2, AudioHelper.InitMetalMachine);
            Add(dir, "jail_crown", "王冠", "不要和冰块放在一起。", 24, 2, 2, AudioHelper.InitTinyMetal);
            Add(dir, "jail_red_butterfly", "红色蝴蝶", "聚在一起会召唤魔女。", 25, 1, 1, AudioHelper.InitTextile);
        }

        private static void Add(ModItemDirectory dir, string id, string name, string description,
            long value, int sizeX, int sizeY, System.Action<GameItem> sound, string shape = null)
        {
            dir.Add(id, () => Create(id, name, description, value, sizeX, sizeY, sound, shape));
        }

        private static GameItem Create(string id, string name, string description,
            long value, int sizeX, int sizeY, System.Action<GameItem> sound, string shape)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(id);
            item.name = name;
            item.shortDescription = description;
            item.SetValue(value);
            item.SetSpriteAndShapeFromMod(ModEntry.ModId, id);

            // 贴图按 1/4 缩放到 16px 网格；形状按描述里的占格数强制补齐，
            // 手枪是 L 形（左下角空）：第一行"11"，第二行"01"。
            if (!string.IsNullOrEmpty(shape))
            {
                item.SetShape(new GridShapeBuilder().SetData(shape, sizeX));
            }
            else
            {
                item.SetShape(new GridShapeBuilder().SetDataFill(sizeX, sizeY));
            }

            sound?.Invoke(item);
            item.SetGameItemType(JailType);
            item.EnableTag(JailTag);
            item.EnableTag("IMPORTANT_TAG");
            return item;
        }

        /// <summary>玩家还没拥有的监牢之物（按 AllIds 顺序）。</summary>
        internal static List<string> PendingIds()
        {
            var owned = new HashSet<string>();
            var items = EmporiumEntry.Instance != null ? EmporiumEntry.Instance.GetAllOwnedItems() : null;
            if (items != null)
            {
                foreach (GameItem item in items)
                {
                    if (item != null && !string.IsNullOrEmpty(item.identifier))
                    {
                        owned.Add(item.identifier);
                    }
                }
            }

            var pending = new List<string>();
            foreach (string id in AllIds)
            {
                if (!owned.Contains(id))
                {
                    pending.Add(id);
                }
            }
            return pending;
        }
    }
}
