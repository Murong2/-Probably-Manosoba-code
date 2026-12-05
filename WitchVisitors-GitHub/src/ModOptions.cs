using UnityEngine;

namespace WitchVisitors
{
    /// <summary>模组开关（随机顾客 / 随机支线）。值存在当前存档的 modData 里，只对当前存档生效。</summary>
    internal static class ModOptions
    {
        internal const string SectionId = "story";
        internal const string RandomCustomerId = "random_customers";
        internal const string RandomQuestId = "random_sidequests";

        internal const string HintTail =
            "（默认关闭，主动打开可能破坏剧情沉浸感。如果随着主线进行，随机顾客和支线会以更合理的形式开启或关闭。只在存档内切换时生效）";

        internal static void Register(ModManifest manifest)
        {
            ModHelper.AddGameOptionSection(manifest.ID, SectionId, () => "可能是魔法少女：随机内容");

            ModHelper.AddGameOptionToggle(manifest.ID, SectionId, RandomCustomerId,
                () => "随机顾客到访",
                () => RandomContent.CustomersEnabled,
                value => RandomContent.SetCustomersByPlayer(value),
                () => "每天开店时有一定概率有魔女顺路来访。（默认关闭，主动打开可能破坏主线沉浸感。随着主线进行，随机顾客和支线会以更合理的形式开启或关闭。只在存档内切换时生效）");

            ModHelper.AddGameOptionToggle(manifest.ID, SectionId, RandomQuestId,
                () => "随机支线到访",
                () => RandomContent.QuestsEnabled,
                value => RandomContent.SetQuestsByPlayer(value),
                () => "每天开店时有一定概率有魔女带着支线来访。（默认关闭，主动打开可能破坏剧情沉浸感。随着主线进行，随机顾客和支线会以更合理的形式开启或关闭。只在存档内切换时生效）");
        }
    }
}
