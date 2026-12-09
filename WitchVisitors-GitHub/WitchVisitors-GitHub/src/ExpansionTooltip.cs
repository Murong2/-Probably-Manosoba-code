using System.Collections.Generic;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：把装置的「特征标签」写进物品提示框。
    /// 游戏本身不显示自定义标签，只在类型行显示类型名；
    /// 这里挂 ModHook.OnCreateTooltipEarly，在装置提示里补一行「特征标签：快速进行 / 艺术化」。
    /// </summary>
    internal static class ExpansionTooltip
    {
        internal static void Init()
        {
            RegisterDisplayTypes();
            ModHook.OnCreateTooltipEarly += OnCreateTooltipEarly;
        }

        /// <summary>
        /// 谈判界面「顾客感兴趣」/「顾客不接受」两行只显示
        /// <see cref="TypeHelper.ALL_TYPES_LIST"/> 里的条目，而且走 GetTypeDisplayName。
        /// 把我们的类型和特征标签补进这张显示用清单，标签芯片才会以中文出现。
        /// </summary>
        private static void RegisterDisplayTypes()
        {
            AddType(ExpansionIds.SpecialArtType);
            string[] tags = ExpansionIds.DemandTags;
            for (int i = 0; i < tags.Length; i++)
            {
                AddType(tags[i]);
            }
        }

        private static void AddType(string type)
        {
            if (!TypeHelper.ALL_TYPES_LIST.Contains(type))
            {
                TypeHelper.ALL_TYPES_LIST.Add(type);
            }
        }

        internal static void Shutdown()
        {
            ModHook.OnCreateTooltipEarly -= OnCreateTooltipEarly;
        }

        private static void OnCreateTooltipEarly(RichTextBuilder builder, GameItem item)
        {
            if (builder == null || item == null)
            {
                return;
            }
            string line = BuildFeatureLine(item);
            if (line != null)
            {
                builder.AddLine(line, true, RenderHandler.ColorPalette.LightCyan);
            }
        }

        /// <summary>拼出「特征标签：…」；没有任何特征标签时返回 null。</summary>
        internal static string BuildFeatureLine(GameItem item)
        {
            List<string> names = null;
            string[] tags = ExpansionIds.DemandTags;
            for (int i = 0; i < tags.Length; i++)
            {
                if (!item.IsTag(tags[i]))
                {
                    continue;
                }
                if (names == null)
                {
                    names = new List<string>();
                }
                names.Add(ExpansionIds.DemandName(tags[i]));
            }
            if (names == null)
            {
                return null;
            }
            return "特征标签：" + string.Join(" / ", names);
        }
    }
}
