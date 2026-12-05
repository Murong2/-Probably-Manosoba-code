using System;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 调试快捷键总开关：模组设置里「调试快捷键」打开后才响应 F3–F7，默认关闭。
    /// 开关状态存 PlayerPrefs，对所有存档生效。
    /// </summary>
    internal static class DebugTools
    {
        private const string PrefKey = "witch_visitors.debug_keys";

        private static bool _loaded;
        private static bool _enabled;

        internal static bool Enabled
        {
            get
            {
                if (!_loaded)
                {
                    _enabled = PlayerPrefs.GetInt(PrefKey, 0) == 1;
                    _loaded = true;
                }
                return _enabled;
            }
            set
            {
                _enabled = value;
                _loaded = true;
                PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        internal static void RegisterToggle(ModManifest manifest)
        {
            try
            {
                ModHelper.AddGameOptionSection(manifest.ID, "debug", () => "可能是魔法少女：调试");
                ModHelper.AddGameOptionToggle(
                    manifest.ID,
                    "debug",
                    "debug_keys",
                    () => "调试快捷键",
                    () => Enabled,
                    value =>
                    {
                        Enabled = value;
                        if (ModEntry.Log != null)
                        {
                            ModEntry.Log.Log("调试快捷键已" + (value ? "开启" : "关闭") + "。");
                        }
                    },
                    () => "开启后启用 F3–F7：F3 全部角色入队，F4 剧情推进一个节点，F5 全部支线顾客，F6 全部随机顾客，F7 查看剧情进度。默认关闭，普通游玩请保持关闭。");
            }
            catch (Exception e)
            {
                if (ModEntry.Log != null)
                {
                    ModEntry.Log.Warning("注册调试快捷键开关失败：" + e.Message);
                }
            }
        }
    }
}
