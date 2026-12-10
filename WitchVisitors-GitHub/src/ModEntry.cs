using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 可能是魔法少女：把 MOD图像 里的 14 位角色接入游戏。
    /// 功能：主线剧情（16 节点 + 15.1 + BE1）、随机顾客、随机支线、调试快捷键。
    /// </summary>
    public class ModEntry : IMod
    {
        public const string ModId = "witch_visitors";

        public static ModManifest Manifest { get; private set; }
        public static ModLog Log { get; private set; }

        public void Init(ModManifest manifest)
        {
            Manifest = manifest;
            Log = new ModLog(manifest);
            ModOptions.Register(manifest);
            DebugTools.RegisterToggle(manifest);
        }

        public void OnEnable()
        {
            ModHook.OnGenerateCustomerVeryEarly += OnGenerateCustomerVeryEarly;
            ModHook.OnGenerateCustomerVeryLate += OnGenerateCustomerVeryLate;
            ModHook.OnModItemDirectoryInit += OnModItemDirectoryInit;
            ModHook.OnHandlingNightlyServicesLate += StoryProgress.OnNightlyServices;

            ExpansionHydro.Init();
            ExpansionLoot.InitLoot();
            ExpansionTooltip.Init();
            // 电话/物品特性这两张静态表与本地化无关，必须在读档后就能用：
            // 否则读档直接拨 1208 会拿到原版的 BugDialog。
            ExpansionPhone.RegisterDialogs();
            if (DebugTools.Enabled)
            {
                Log.Log("已启用（调试快捷键开启）。F3 = 全部角色入队，F4 = 剧情推进，F5 = 全部支线顾客，F6 = 全部随机顾客，F7 = 剧情进度。");
            }
            else
            {
                Log.Log("已启用。剧情顾客没接待会顺延，索要/捐赠没满足会三天后再来，" +
                        "随机内容由剧情控制（也可在游戏内设置里手动开关，仅对当前存档生效）。");
            }
        }

        /// <summary>判断一个顾客是不是本模组生成的（含剧情/支线顾客）。</summary>
        internal static bool IsOurClient(StoreClient client)
        {
            if (client == null)
            {
                return false;
            }
            if (client.sourceModId == ModId)
            {
                return true;
            }
            return !string.IsNullOrEmpty(client.identifier)
                && client.identifier.StartsWith("witch_", System.StringComparison.Ordinal);
        }

        public void OnDisable()
        {
            ModHook.OnGenerateCustomerVeryEarly -= OnGenerateCustomerVeryEarly;
            ModHook.OnGenerateCustomerVeryLate -= OnGenerateCustomerVeryLate;
            ModHook.OnModItemDirectoryInit -= OnModItemDirectoryInit;
            ModHook.OnHandlingNightlyServicesLate -= StoryProgress.OnNightlyServices;
            ExpansionTooltip.Shutdown();
        }

        /// <summary>开店生成顾客时最先调用：安排剧情顾客 + 随机内容。</summary>
        private static void OnGenerateCustomerVeryEarly(StoreClientManager manager)
        {
            EnsureExpansionReady();
            StoryProgress.CheckScheduledVisit();
        }

        /// <summary>
        /// 处刑装置拓展里要触碰游戏静态表（服务、电话、物品特性）的注册，
        /// 统一推迟到本地化加载之后执行，避免提前初始化把中文名固化成键名。
        /// </summary>
        private static bool expansionReady;

        private static void EnsureExpansionReady()
        {
            if (expansionReady)
            {
                return;
            }
            expansionReady = true;
            ExpansionClients.Init();
            ExpansionPhone.Init();
            ExpansionContent.RegisterService();
        }

        /// <summary>开店生成顾客的最后一步：随机顾客/支线插到队伍中间。</summary>
        private static void OnGenerateCustomerVeryLate(StoreClientManager manager)
        {
            MysteryScavenger.CheckDaily();
            ExpansionContent.EnsureServiceGifts();
            RandomContent.DailyRoll();
            LoreNPCs.CheckDaily();
            ExpansionContent.CheckDaily();
            ExpansionClients.TryNaturalVisit();
        }

        /// <summary>模组物品目录初始化：礼赠/保险箱/合影/便签 + 监牢之物 + 处刑装置拓展。</summary>
        private static void OnModItemDirectoryInit(ModItemDirectory dir)
        {
            WitchItems.Register(dir);
            JailItems.Register(dir);
            ExpansionHydro.Init();
            ExpansionItems.Register(dir);
        }
    }
}
