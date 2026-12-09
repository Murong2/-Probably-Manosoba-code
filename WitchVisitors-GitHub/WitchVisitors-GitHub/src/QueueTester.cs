using System.Collections.Generic;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 调试快捷键：
    /// F3 —— 把全部 14 位角色插到今日排队队列最前（看立绘）；
    /// F4 —— 剧情推进一个节点（忽略天数，仍按顺序）；
    /// F5 —— 把所有随机支线的顾客加入队列（忽略开关与冷却）；
    /// F6 —— 把所有随机顾客加入队列（忽略开关与冷却）。
    /// </summary>
    internal static class QueueTester
    {
        internal static void Tick()
        {
            HintBanner.Tick();

            if (StoreUIManager.Instance == null || StoreUIManager.IsAnyTyping())
            {
                return;
            }
            RandomContent.Pump();
            StoryProgress.TickPendingPartial();
if (!DebugTools.Enabled)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.F3))
            {
                InsertAllCharacters();
            }
            if (Input.GetKeyDown(KeyCode.F4))
            {
                StoryProgress.DebugAdvance();
            }
            if (Input.GetKeyDown(KeyCode.F5))
            {
                RandomContent.DebugAllQuests();
            }
            if (Input.GetKeyDown(KeyCode.F6))
            {
                RandomContent.DebugAllCustomers();
            }
            if (Input.GetKeyDown(KeyCode.F7))
            {
                StoryProgress.ShowStatus();
            }

        }

        private static void InsertAllCharacters()
        {
            PlayerStore store = PlayerStore.Instance;
            if (store == null || store.storeClientManager == null)
            {
                return;
            }

            List<StoreClient> stack = store.storeClientManager.clientStack;
            if (stack == null)
            {
                return;
            }

            CharacterSprites.EnsureInjected();

            // 重复按 F3 不叠加：先清掉上一次由本模组插入的普通条目（保留剧情与支线顾客）。
            int removed = stack.RemoveAll(c => c != null
                && c.sourceModId == ModEntry.ModId
                && !(c.identifier != null && c.identifier.StartsWith("witch_story_")));

            List<StoreClient> created = new List<StoreClient>(WitchRoster.All.Length);
            for (int i = 0; i < WitchRoster.All.Length; i++)
            {
                created.Add(ClientFactory.Create(WitchRoster.All[i]));
            }
            stack.InsertRange(0, created);

            StoreUIManager.Instance.Notify("已把 " + created.Count + " 位角色加入今日排队队列（队首）", "default");
            ModEntry.Log.Log("F3 测试：插入 " + created.Count + " 位角色到队首（清理旧条目 " + removed + "），当前队列 " + stack.Count + " 人。");
        }
    }
}
