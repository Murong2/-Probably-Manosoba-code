using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace WitchVisitors
{
    /// <summary>
    /// 议价反应自定义：原版 <c>BargainUIManager</c> 把反应台词写死在十几个私有静态
    /// <c>List&lt;string&gt;</c> 里（acceptGratefulLines / rejectLines / leaveLines ...），
    /// 最后统一从 <c>CreateClientDialog(List&lt;string&gt;)</c> 和
    /// <c>AppendClientLine(Dialogue, List&lt;string&gt;)</c> 里随机取一句。
    /// 这里在取词前把列表换成 <see cref="BargainLines"/> 里对应的那一份；只对写了自定义
    /// 台词的顾客（14 位魔女）生效，原版顾客和没写的类别照旧。
    /// </summary>
    internal static class BargainReaction
    {
        private static FieldInfo trackedClientField;
        private static FieldInfo[] lineFields;

        /// <summary>把原版台词表换成我们的台词表（不是模组顾客就原样返回）。</summary>
        internal static void Substitute(ref List<string> lines)
        {
            if (lines == null)
            {
                return;
            }
            try
            {
                BargainUIManager ui = BargainUIManager.Instance;
                if (ui == null)
                {
                    return;
                }
                StoreClient client = GetTrackedClient(ui);
                if (client == null)
                {
                    return;
                }
                string key = KeyOf(client);
                if (key == null || !BargainLines.HasClient(key))
                {
                    return;
                }
                string category = FindCategory(lines);
                if (category == null)
                {
                    return;
                }
                string[] custom = BargainLines.Get(key, category);
                if (custom == null || custom.Length == 0)
                {
                    return;
                }
                lines = new List<string>(custom);
            }
            catch (Exception e)
            {
                StoryKit.Log("[拓展] 议价台词替换失败：" + e.Message);
            }
        }

        /// <summary>
        /// 把一次到访归一成人物 id（<c>witch_&lt;角色&gt;</c>），台词表就按这个键存。
        /// 剧情节点是 <c>witch_story_7_yuki</c>、第二阶段是 <c>witch_story_310_yuki</c>、
        /// 随机顾客是 <c>witch_random_yuki</c>、支线是 <c>witch_side_S5.1</c>（id 里不含角色），
        /// 所以先按显示名反查人物，查不到再用 id 最后一段兜底。
        /// </summary>
        private static string KeyOf(StoreClient client)
        {
            string name = client.displayName;
            if (!string.IsNullOrEmpty(name))
            {
                WitchCharacter[] all = WitchRoster.All;
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i].DisplayName == name)
                    {
                        return "witch_" + all[i].Id;
                    }
                }
            }
            string identifier = client.identifier;
            if (string.IsNullOrEmpty(identifier))
            {
                return null;
            }
            int cut = identifier.LastIndexOf('_');
            if (cut < 0 || cut + 1 >= identifier.Length)
            {
                return null;
            }
            return "witch_" + identifier.Substring(cut + 1);
        }

        private static StoreClient GetTrackedClient(BargainUIManager ui)
        {
            if (trackedClientField == null)
            {
                trackedClientField = typeof(BargainUIManager)
                    .GetField("trackedClient", BindingFlags.Instance | BindingFlags.NonPublic);
            }
            if (trackedClientField == null)
            {
                return null;
            }
            return trackedClientField.GetValue(ui) as StoreClient;
        }

        /// <summary>原版列表是静态字段，Awake 时重建过一次，所以每次现取引用比对，不缓存映射。</summary>
        private static string FindCategory(List<string> lines)
        {
            if (lineFields == null)
            {
                List<FieldInfo> found = new List<FieldInfo>();
                foreach (FieldInfo field in typeof(BargainUIManager)
                    .GetFields(BindingFlags.Static | BindingFlags.NonPublic))
                {
                    if (field.FieldType == typeof(List<string>)
                        && field.Name.EndsWith("Lines", StringComparison.Ordinal))
                    {
                        found.Add(field);
                    }
                }
                lineFields = found.ToArray();
            }
            for (int i = 0; i < lineFields.Length; i++)
            {
                if (ReferenceEquals(lineFields[i].GetValue(null), lines))
                {
                    string name = lineFields[i].Name;
                    return name.Substring(0, name.Length - "Lines".Length);
                }
            }
            return null;
        }
    }

    [HarmonyPatch(typeof(BargainUIManager), "CreateClientDialog")]
    internal static class BargainCreateClientDialogPatch
    {
        private static void Prefix(ref List<string> lines)
        {
            BargainReaction.Substitute(ref lines);
        }
    }

    [HarmonyPatch(typeof(BargainUIManager), "AppendClientLine")]
    internal static class BargainAppendClientLinePatch
    {
        private static void Prefix(ref List<string> lines)
        {
            BargainReaction.Substitute(ref lines);
        }
    }
}
