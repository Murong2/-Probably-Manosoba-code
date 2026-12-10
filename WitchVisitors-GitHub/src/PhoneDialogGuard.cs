using HarmonyLib;

namespace WitchVisitors
{
    /// <summary>
    /// 兜底补丁：拨号前先把「艺术联络人」的对话注册补上，并校正该条目的 dialogFuncId。
    ///
    /// 原版 <c>StorePhoneClient.GetCallDialog()</c> 在 <c>PhoneClientList.DialogFuncs</c>
    /// 里查不到 <c>dialogFuncId</c> 时会直接返回
    /// <c>PhoneDialogList.BugDialog()</c>（「当你看到了这个，说明有bug」）。
    /// 我们的注册原来推迟到「第一次开店生成顾客」（<c>ModEntry.EnsureExpansionReady</c>），
    /// 读档后立刻拨号就会命中这个坑。这里在每次拨号前幂等地补齐注册，
    /// 老存档里 dialogFuncId 为空/写错的条目也顺手改回 "ArtClients"。
    /// </summary>
    [HarmonyPatch(typeof(StorePhoneClient), "GetCallDialog")]
    internal static class PhoneDialogGuardPatch
    {
        [HarmonyPrefix]
        private static void Prefix(StorePhoneClient __instance)
        {
            if (!ExpansionPhone.IsOurClient(__instance))
            {
                return;
            }
            bool wasRegistered = PhoneClientList.DialogFuncs.ContainsKey(ExpansionPhone.DialogFuncId);
            ExpansionPhone.RegisterDialogs();
            if (!wasRegistered)
            {
                StoryKit.Log("[拓展] 电话：拨号时才发现对话框没注册，已补注册并校正条目（dialogFuncId="
                    + (__instance.dialogFuncId ?? "null") + "）。");
            }
            if (__instance.dialogFuncId != ExpansionPhone.DialogFuncId)
            {
                __instance.dialogFuncId = ExpansionPhone.DialogFuncId;
            }
        }
    }
}
