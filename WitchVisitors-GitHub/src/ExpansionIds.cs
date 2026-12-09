namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展玩法的全部 ID 常量。
    /// 内部统一用 art_ 前缀，避免和原版 / 其它模组冲突。
    /// </summary>
    internal static class ExpansionIds
    {
        // ===== 自创物品类型 / 标签 =====
        internal const string SpecialArtType = "special_art";
        internal const string SpecialArtTypeLabel = "特殊艺术品";

        // 装置特征标签（顾客需求用；内部英文 ID）
        internal const string TagSlow = "ART_SLOW";          // 缓慢进行
        internal const string TagFast = "ART_FAST";          // 快速进行
        internal const string TagElectric = "ART_ELECTRIC";  // 电气化
        internal const string TagAim = "ART_AIM";            // 请瞄准
        internal const string TagBrute = "ART_BRUTE";        // 原始力量
        internal const string TagArtistic = "ART_ARTISTIC";  // 艺术化
        internal const string TagPractical = "ART_PRACTICAL";// 实用性
        internal const string TagTailored = "ART_TAILORED";  // 量身定做

        // 顾客需求标签的中文显示（电话里用）
        internal static readonly string[] DemandTags =
        {
            TagSlow, TagFast, TagElectric, TagAim, TagBrute, TagArtistic, TagPractical, TagTailored
        };

        internal static string DemandName(string tag)
        {
            switch (tag)
            {
                case TagSlow: return "缓慢进行";
                case TagFast: return "快速进行";
                case TagElectric: return "电气化";
                case TagAim: return "请瞄准";
                case TagBrute: return "原始力量";
                case TagArtistic: return "艺术化";
                case TagPractical: return "实用性";
                case TagTailored: return "量身定做";
                default: return tag;
            }
        }

        /// <summary>把装置特征标签翻译成玩家可见的中文名；不是特征标签时返回 null。</summary>
        internal static string TryDemandName(string tag)
        {
            if (string.IsNullOrEmpty(tag))
            {
                return null;
            }
            for (int i = 0; i < DemandTags.Length; i++)
            {
                if (DemandTags[i] == tag)
                {
                    return DemandName(tag);
                }
            }
            return null;
        }

        // ===== 机器 =====
        internal const string ForgeId = "art_forge";        // 锻造器
        internal const string AssemblerId = "art_assembler";// 组装器

        // ===== 通用配件（MATERIAL，2×2，价值 50） =====
        internal const string PartBlade = "art_blade";          // 锋利刀具
        internal const string PartRestraint = "art_restraint";  // 拘束配件
        internal const string PartRope = "art_rope";            // 绳索
        internal const string PartWood = "art_wood_part";       // 木制配件
        internal const string PartMetal = "art_metal_part";     // 金属配件
        internal const string PartSmart = "art_smart_module";   // 智能模块
        internal const string PartUniversal = "art_universal_part"; // 万用配件

        // ===== 装置（special_art） =====
        internal const string DevGuillotine = "art_guillotine";
        internal const string DevGallows = "art_gallows";
        internal const string DevIronMaiden = "art_iron_maiden";
        internal const string DevStageDoll = "art_stage_doll";
        internal const string DevPyre = "art_pyre";
        internal const string DevElectricChair = "art_electric_chair";
        internal const string DevCross = "art_cross";
        internal const string DevTarget = "art_target";
        internal const string DevMg = "art_mg";
        internal const string DevVat = "art_vat";
        internal const string DevHourglass = "art_hourglass";

        // ===== 资源 / 书籍 / 纸条 =====
        internal const string WoodId = "art_wood";           // 木材（2×1，MATERIAL，10）
        internal const string SeedId = "art_small_tree";     // 小型树种（1×1，SEED，30）
        internal const string ManualId = "art_manual";       // 处刑装置组装手册（2×3，DOCUMENT，50）
        internal const string PhoneNoteId = "art_phone_note";// 电话纸条（DOCUMENT）

        // ===== 顾客 =====
        internal const string ClientNormalId = "witch_art_normal";  // NPCE1 艺术爱好者（电话「普通顾客」）
        internal const string ClientSpecialId = "witch_art_special";// NPCE2 艺术鉴赏家（电话「特殊顾客」）

        // ===== 电话 / 服务 =====
        internal const string PhoneNumber = "1208";
        internal const string PhoneName = "艺术品顾客";
        internal const string ServiceId = "execution_art";   // 王尔德服务里的解锁项

        // NPCE2 特殊顾客的需求标签与对应装置（同一标签下任选，多标签必须同时满足 = AND）
        internal static readonly System.Collections.Generic.Dictionary<string, string[]> DemandPools =
            new System.Collections.Generic.Dictionary<string, string[]>
            {
                { TagSlow,      new[] { DevGallows, DevIronMaiden, DevPyre, DevVat, DevHourglass } },
                { TagFast,      new[] { DevGuillotine, DevElectricChair, DevStageDoll, DevMg } },
                { TagElectric,  new[] { DevStageDoll, DevElectricChair } },
                { TagAim,       new[] { DevCross, DevTarget, DevMg } },
                { TagBrute,     new[] { DevGuillotine, DevGallows, DevPyre, DevHourglass } },
                { TagArtistic,  new[] { DevIronMaiden, DevStageDoll, DevCross, DevTarget, DevVat, DevHourglass } },
                { TagPractical, new[] { DevGuillotine, DevGallows, DevPyre, DevElectricChair, DevMg } },
                { TagTailored,  new[] { DevIronMaiden, DevStageDoll, DevTarget, DevVat } },
            };
    }
}
