# 可能是魔法少女（witch_visitors）设计备忘

> 这份文件记录已经和用户确认过的设定，后续继续开发时先看这里，避免改错。

## 角色与阵营

| 阵营 | 角色 |
|---|---|
| 下层区 `FACTION_LOWER_LEVEL` | 艾玛、希罗、安安、诺亚 |
| 上层区 `FACTION_UPPER_LEVEL` | 月代雪、蕾雅、可可 |
| 治安部 `FACTION_SECURITY` | 雪莉、汉娜、米莉亚 |
| 黑市 `FACTION_BLACK_MARKET` | 梅露露、玛格 |
| 革命军 `FACTION_REVOLUTION` | 奈叶香、亚里沙 |

立绘：`E:\Workplace\MOD图像\<中文名>_4x立绘\femaleUpper<Name>4x.png`，复制到模组 `Textures\`，
运行时以 `witch_<id>` 为 key 注入 `SpriteDict.spriteDictionary`。

## 剧情节点规则（用户 m01319 确认，对所有节点生效）

1. 每个剧情节点有一个“该来的日子”。
2. 到了那天，剧情顾客在开店生成顾客时加入队列（插在队首），并弹字幕。
3. **没接待就顺延**：顾客今天没被叫到柜台，第二天开店会再次出现，直到玩家真正接待为止。
4. 顾客被叫到柜台（`StoreClientManager.TrackClientVisit`，由 `PlayerStore.GetNextClient` 调用）
   即视为已接待，此时才把 `story_node` 记为完成，之后不再重复出现。
5. `story_node` 存的是“已接待完成的节点号”，不是“已触发的节点号”。
   （存档数据：`ModHelper.SetModDataInt("witch_visitors", "story_node", n)`）

## 节点表（全部实装，代码在 src\StoryNodes.cs）

| 节点 | 日子 | 角色 | 内容 | 预算 |
|---|---|---|---|---|
| 1 | 第 6 天 | 艾玛 | 收购【材料】`MATERIAL` | 150 |
| 2 | 第 8 天 | 希罗 | 收购【日用品】`HOUSEHOLD_GOOD` | 100 |
| 3 | 第 10 天 | 雪莉 | 玩家台词 → 收购【零食】`TREAT` | 90 |
| 4 | 第 11 天 | 梅露露 | 玩家台词 → **售卖**赃物 5 件（-33%，热度 75），交易后追加台词 | 0（她掏钱买） |
| 5 | 第 13 天 | 安安 | 玩家台词 → 收购【水】`WATER`+【食物】`FOOD` | 160 |
| 6 | 第 14 天 | 玛格 | 纯对话，说完离店 | — |
| 7 | 第 16 天 | 月代雪 | 两段玩家台词 → **赠送**「永恒」焕活精华液（`skincare_cream`，放柜台） | — |
| 8 | 第 17 天 | 艾玛 | 收购【食物】`FOOD` | 140 |
| 9 | 第 19 天 | 奈叶香 | 玩家台词 → 收购【武器】`WEAPON`+【弹药】`AMMUNITION`，结束后「我会再来的。」 | 500 |
| 10 | 第 22 天 | 可可 | 玩家台词 → 收购【简易自制】`MAKESHIFT`+【垃圾】`JUNK`+【材料】`MATERIAL` | 200 |

## 剧情效果实现（用户 m01591 确认的五条）

1. **售卖（节点 4）**：5 件，从【食物】/【日用品】里随机抽，`isOfferWholesale=true; wholesaleDiscount=-33`，
   赃物标记 `isStolen:true, forcedHeat:75`（`PlayerStore.AddDirectSellingItemToTable`）；玩家付钱买走。
2. **赠送（节点 7）**：固定放在柜台（`AddDirectSellingItemToTableMiddle(item, isOwend:true)`），
   以后的赠送类事件都用这个位置。
3. **收购完成后**：预算没用完 → 顾客留在柜台继续交易；预算用完 → 播结束语后直接离店
   （`StoreClientInstance.IsClientBusinessDone` 为 true 时处理）。
4. **玩家台词**：没有分支的玩家台词不做成选项，直接用 `SetText("PLAYER", ...)` 的玩家气泡逐句播放；
   以后所有节点沿用。
5. **顺序触发**：只允许触发「下一个」节点（`node == CurrentNode + 1`）；前一个没接待完，
   后面的节点即使到了指定天数也不会出现。


## 顾客反应台词（用户 m01433 的「顾客反应.txt」，已实现）

每位角色三句，斜线顺序 = 放错商品 / 成交后 / 结束语；`null` 表示不写、保持空白：

| 角色 | 放错 | 成交后 | 结束语 |
|---|---|---|---|
| 艾玛 | 这个......应该不需要吧。 | 谢谢店长，这些应该可以。 | 店主再见。 |
| 希罗 | 这些是不正确的。 | 很好，很顺利。 | 再会。 |
| 安安 | （写在纸上）吾辈不要这些。 | — | — |
| 诺亚 | 唔，诺亚不用买这些。 | 谢谢店长~ | — |
| 月代雪 | — | 帮大忙了。 | — |
| 蕾雅 | 这些我可用不上啊。 | 太好了，就是这样。 | 冥冥之中，我们还会相逢的。 |
| 可可 | 喂~观众们看看这对吗。 | 喔，没问题~ | 店长，下次我还来~ |
| 雪莉 | 我的放大镜告诉我，这不是我要的！ | 很好，质量能承受我的力气！ | 拜拜喽！ |
| 汉娜 | 本小姐不需要这些！ | 唔，好像很划算desuwa...... | 不错，本小姐下次还来。 |
| 米莉亚 | 大叔我应该不用这些吧...... | 这些应该用得上。 | — |
| 梅露露 | 店，店长，我不买这个...... | 这些或许就够了...... | 店，店长再见。 |
| 玛格 | 哎呀，我可用不上这些。 | 很好，很棒♡ | — |
| 奈叶香 | ......不对。 | 嗯。 | 再见。 |
| 亚里沙 | 喂！这些我用不上啊。 | 价格还能接受。 | — |

规则（用户明确要求）：
- **放对商品的反应 = 空白**：`placeRightItemWhenSellingToDialogue` 不设置。
- **追加交易的反应 = 空白**：不弹「还有别的事吗？/就这些吗？」。做法是给 `StoreClient.OnDealAccepted` 打 Prefix，
  对 `witch_` 顾客直接 return false；若此刻交易已完成且该角色有结束语，则把结束语接在成交台词后面（`hostLine.SetNextDialogue`）。
- **不再调用 `AddBasicDialog()`**（它会塞随机通用台词），改为台词表设置 `acceptDealDialogue` / `allDoneDialogue`。
- 成交台词**每笔交易都播**：原版 `acceptDealDialoguePlayed` 会让它每次来访只播一次，我们在台词播完的
  `SetEndAction` 里把它复位，所以连续卖多件会连续听到成交反应。
- 结束语的 `SetEndAction` 会 `DismissCurrentClient(false)`，说完自动离店；没写结束语的角色就留在柜台，由玩家点下一位。

已知仍会出现的原版通用台词（属于游戏机制，不在本次范围）：
- 放上的物品带“瑕疵/特性”时，顾客会指出该特性（`ClientExposeFeature`，受阵营 `canClientExposeFeature` 影响）；
- 已经买过同类（`isRequireVariety`）、不买违禁品（`noAcceptingContraband`，治安部角色）、超出预算。

## 道具（用户 m01682：魔女礼赠 + 保险箱）

15 件，代码在 `src\WitchItems.cs`，通过 `ModHook.OnModItemDirectoryInit` 注册；图片在 `Textures\Items\`
（每格 16px，形状由 `SetSpriteAndShapeFromMod` 按 alpha 自动推导）。

| id | 名称 | 价格 | 大小 | 图片 |
|---|---|---|---|---|
| `witch_safe` | 保险箱 | 无价（NOT_FOR_RESALE） | 3×3 | witch_safe（safe_48x48） |
| `witch_gift_beret` | 艾玛的贝雷帽 | 658 | 2×2 | beret 32×32 |
| `witch_gift_pen` | 希罗的钢笔 | 659 | 2×1 | 32×16 |
| `witch_gift_tarot` | 玛格的塔罗牌 | 664 | 2×2 | 32×32 |
| `witch_gift_headphones` | 可可的耳机 | 669 | 2×2 | 32×32 |
| `witch_gift_plush` | 安安的玩偶 | 660 | 2×2 | 32×32 |
| `witch_gift_phone` | 米莉亚的手机 | 663 | 2×3 | 32×48 |
| `witch_gift_brush` | 诺亚的画笔 | 661 | 1×3 | 16×48 |
| `witch_gift_magnifier` | 雪莉的放大镜 | 667 | 2×2 | 32×32 |
| `witch_gift_fan` | 汉娜的羽毛扇 | 668 | 3×2 | 48×32 |
| `witch_gift_photograph` | 蕾雅的签名照 | 662 | 2×2 | 32×32 |
| `witch_gift_strap` | 奈叶香的绑带 | 665 | 1×2 | 16×32 |
| `witch_gift_headband` | 亚里沙的发带 | 666 | 1×1 | 16×16（文件叫 alisa_clip） |
| `witch_gift_earring` | 梅露露的耳坠 | 670 | 1×1 | 16×16 |
| `witch_gift_teaparty_hat` | 月代雪的茶会帽 | 无价（NOT_FOR_RESALE） | 3×2 | 48×32（蕾丝帽） |

规则：

- 14 件礼赠：`SetGameItemType("WITCH_GIFT")` + `EnableTag("WITCH_GIFT_TAG")`，物品提示框靠
  `TypeDisplayNamePatch`（Postfix `TypeHelper.GetTypeDisplayName`）显示成「魔女礼赠」——因为模组 CSV
  无法注入游戏的 Mechanic 本地化表。
- 全部 `IMPORTANT_TAG`（不会被偷）。
- 保险箱：`ContainerHelper.InitContainerItemIncludeContainer(网格, item)`（1.3.24 起**收所有道具**，连其它容器、机器都收，只排除原版 `machine_bay`；仍要求物品已拥有），
  内部 **10×10**（用户 m01682 确认选普通储藏区大小）。
- 保险箱外观 3×3：贴图右下角是透视侧面，格子中心透明，`SetSpriteAndShapeFromMod` 自动推导会缺角，
  所以随后用 `item.SetShape(new GridShapeBuilder().SetDataFill(3, 3))` 强制成完整 3×3 占格。
  描述：「里面的东西很重要，务必妥善保存。」
- **只通过剧情获得**：不加入任何掉落表 / 顾客收购池 / 拾荒随机池；本版也没做调试获取键。
- 跳过「预备魔女的合照」「魔女们的合照」（用户说忽略合照），以及 `像素小人`、`魔女合照` 素材。

### 道具音效（用户 m01899）

模组道具创建时不会经过原版工厂里的 `AudioHelper.Init*` 调用，只吃到 `GameItem` 构造里的兜底值，
拖动/放下听不到明显的声音。所以 `WitchItems` 里每件道具都显式套用了原版材质音效：

| 道具 | AudioHelper | 音效 |
|---|---|---|
| 保险箱 | `InitMetalMachine` | metal_machine_drag/drop + open_machine / close_machine |
| 贝雷帽 / 玩偶 / 羽毛扇 / 发带 / 茶会帽 | `InitTextile` | textile_drag / textile_drop |
| 钢笔 / 耳坠 | `InitTinyMetal` | tiny_metal_drag / tiny_metal_drop |
| 塔罗牌 | `InitCartonCard` | carton_card_drag / carton_card_drop |
| 耳机 / 手机 | `InitPlasticContainer` | plastic_container_drag / plastic_container_drop |
| 画笔 | `InitTinyItem` | tiny_item_drag / tiny_item_drop |
| 放大镜 | `InitGlass` | glass_drag / glass_drop |
| 签名照 | `InitPaperSheet` | paper_sheet_drag / paper_sheet_drop |
| 绑带 | `InitBandage` | cloth_move1 / cloth_move2 |

### 可阅读的合影（用户 m02034）

两张照片，代码仍然是 `src\WitchItems.cs` 的 `CreatePhoto`，手册 JSON 在 `Books\`。

| id | 名称 | 价格 | 大小 | 图标 | 大图 |
|---|---|---|---|---|---|
| `witch_photo_broken` | 魔女的合影（残破） | 无价（NOT_FOR_RESALE） | 2×2 | `Textures\Items\witch_photo_broken.png`（128→32 缩放） | `Textures\Paper\witch_photo_broken_page.png`（1038×522，去白发角色＝少月代雪） |
| `witch_photo_complete` | 魔女的合影（完整） | 无价（NOT_FOR_RESALE） | 2×2 | `Textures\Items\witch_photo_complete.png`（128→32 缩放） | `Textures\Paper\witch_photo_complete_page.png`（1242×522，相纸边） |

规则：

- 同时属于【魔女礼赠】：`WITCH_GIFT` 类型 + `WITCH_GIFT_TAG`，所以能放进保险箱。
- `DOCUMENT` 类型 + `DOCUMENT`/`GUIDE_PAPER_TAG` 标签，`canActivate/mayActivateSlotItemFunc → HealthData.CanRead()`，
  `onActivateSlotItemFunc → ModHelper.OpenPaper(modId, "witch_photo_*")`：在背包里激活（阅读）就打开对应手册。
- 不写手册 JSON 的 `item` 字段——那个字段会让 `PaperBookRegistry` 自动注册一个普通文档物品，
  既没有【魔女礼赠】分类也不能加 NOT_FOR_RESALE；而且 `PaperBookRegistry` 是 ModdingGuide 1475 行
  明令禁止 Harmony/反射的目标，所以物品由我们自己注册。
- 手册 JSON 只有一页、没有元素，`background` 就是大图；`designWidth/designHeight` 取图片像素的一半
  （621×261 / 519×261），显示尺寸 `width/height` 用图片原始像素，于是 scale≈2、纸张按钮按设计单位
  14×15 绘制后在屏幕上约 28×30，和原版纸张按钮比例一致。
- 右上角两个按钮沿用原版布局（`PaperStarters.DefaultChrome`：关闭在 `designW-17`，缩放在它左边
  `designW-40.5`，y 分别为 2.5 / 3.5）。**按钮图标不能用原版精灵名**：这个游戏构建里
  `Resources/PaperUI` 的纸张精灵目录缺失（日志：`No paper asset catalog in Resources/PaperUI`），
  `paper_buttons_close1` / `paper_buttons_screen_0` 解析不到时 `BuildButton` 会把 Image 涂成
  (0.3,0.5,0.8) 的蓝色方块。所以用 UnityPy 从 `Probably Stolen_Data\sharedassets1.assets` 导出这两张
  14×15 的原版图标，放进 `Textures\Paper\`（`witch_ui_close.png` / `witch_ui_zoom.png`），在 JSON 里给
  按钮写 `sprite`，`action` 仍是 `zoom` / `close`（行为照旧）。`zoom` 走 `StoreUI.ToggleZoom()`，
  在原版三档缩放之间循环（并按 `storeUIZoomLevels` 记住每本手册的档位）。
- 渠道：先只注册、靠剧情发放（用户 m02034 确认），本版没有调试获取键。
- 图标源 128×128 是完整插画（不是 4× 像素放大），用 Lanczos 缩到 32×32 作为 2×2 图标。

## 调试键

- **F3**：把全部 14 位角色插入今日队列最前（重复按不会叠加，会先清掉上次插入的测试角色）。
- **F4**：立刻触发下一个未完成的剧情节点（忽略天数，但仍按顺序；没有更多节点时给字幕提示）。
  若目标顾客已经在队列里，只提示不重复添加。

## 已验证的底层 API

- 添加剧情顾客：直接 `PlayerStore.Instance.storeClientManager.clientStack.Insert(0, client)` +
  `TrackClient(client)`（绕开 `AddNextClient` 的拦截，保证剧情顾客一定出现）。
- 字幕：`StoreUIManager.Instance.Notify(message, "default")`（游戏原生通知条，约 3 秒）。
- 每帧轮询：Harmony Prefix 打在 `StoreUIManager.Update`。
- 立绘：`SpriteDict.Instance.spriteDictionary[key] = Sprite`，并用 Postfix 补 `SpriteDict.InitializeDictionary` 以便重建后重注入。
- 剧情顾客 identifier 以 `witch_story_` 开头；F3 清理测试角色时不会误删。

## 打包 / 安装

- 工程：`E:\Workplace\WitchVisitors\WitchVisitors.csproj`（netstandard2.1，`src\**\*.cs`）。
- `dotnet build -c Release` 后自动复制 dll + manifest.xml + Textures 到
  `E:\steam\steamapps\common\Probably Stolen\Mods\WitchVisitors\`。
- 改动 DLL 后游戏需要重启；模组审批按哈希校验，哈希变了通常要在模组菜单重新批准。

## 0.7.3 出售卡死修复（2026-11-28）

- 现象：出售类顾客（往柜台摆货）出现时主线程卡 5 秒以上，StallWatchdog 报 `No frame finished`。
- 根因：`RandomContent.RandomSellItemId` 每次调用都 `DirectoryMaster.GetIdentifierList<GameItem>()`
  遍历全部 1665 个 id，并逐个 `DirectoryMaster.Item(id,false)` **新建真实 GameItem** 再查标签。
  一次摆 5 件 = 8000+ 次实例化，堆内存飙升、GC 停顿。
- 修复：
  1. 建「id → 启用标签」缓存；缓存**分帧**建立（`RandomContent.Pump()` 每帧探 40 个 id），不再一帧内爆量。
  2. 摆货改为排队：`QueuePlacement` + `Pump()` 每帧只摆 1 件，避免一帧重建多次柜台布局。
  3. 去掉 `PlayerStore.AddDirectSellingItemToTable` 的诊断补丁——它有多个重载，不指定参数类型会让
     Harmony 抛 `AmbiguousMatchException`，导致**整个模组 Init failed**（这个坑已踩过）。
- 诊断日志：`[诊断] 出售单件耗时 …ms`（≥150ms 才记）；`出售候选缓存建立完成：N 件。`

## 0.7.4 随机支线按新剧本重写（2026-11-28）

- 数据：`RandomContent.Quests` 改为显式 `new QuestDef{...}`，每条含完整台词（不再只有两句）、
  `NeedValue`（按信用点）或 `NeedCount`（按件数）、`CompletionLines`（完成台词，接在成交台词之后播）、
  可选 `AllTypes` + `BlackTags`（月代雪收任意非礼赠）、`Variety`（蕾雅要求食物种类多样，用原版 `SetVariety()`）、
  `Hidden`（S5.1 只由流程触发，不进随机池/F5）。
- 真实 id：`kotton_fabric`（韧棉织物）、`kotton_fiber`（韧棉纤维）、`wire`（线缆）；灯牌用 `sign_*` 扫描。
- 进度：`sq_count_<id>` 与 `sq_value_<id>` 分开累计（原来按 paid 累加会把 1 件算成多件），
  达到 `NeedValue` 或 `NeedCount` 即完成；完成后 `GiveGift` 发礼赠并清进度。
- 完成台词时机：完成瞬间记进 `PendingCompletions[clientId]`，`OnDealAccepted` 补丁优先取出并
  `hostLine.SetNextDialogue(completion)`，所以先播成交台词再播完成台词；没有成交台词时直接 StartDialogue。
- 预算：`SideQuestBudget` = 要求金额 + 120（按件数的支线 260）。原始「下层区顾客预算」只有 35-50 + 天数×2，
  达不到 100-400 的要求，所以这里放宽。
- 汉娜（S10）：照原版补给商，按 `PermitHelper.IsGunPermitI/II/III` 与 `RESTRICTED_1..3` 过滤上货 5 件，不上违禁品。
- S5.1：S5 完成后写 `s51_due = 当天 + 2`；`DailyRoll` 里 `CheckFollowUps()` 到期插入希罗，
  结束动作随机送一种：营养果×4 / 荧光莓×4 / 韧棉织物×2 / 填料草×8。

## 0.7.5 支线预算按阵营 + S5.1 数量（2026-11-28）

- `SideQuestBudget` 改为按角色阵营：下层区 220、上层区 400、治安部 350、黑市 550、革命军 450，
  再 + 天数×3（上限 2000）；若支线是金额要求，则不低于「要求金额 + 100」。
- S5.1 随机赠礼数量：营养果×6、荧光莓×4、韧棉织物×2、填料草×8（四种里随机一种；不再区分巨型/小型与品质）。

## 0.7.6 反应与赠礼修正（2026-11-28）

- 月代雪：删除成交反应（`AcceptLine = null`），现在只在要求达成时播完成台词。
- 玛格：补结束语 `DoneLine = "这样就都办妥了呢。"`。
- 去掉「支线 Sx 完成」的屏幕上方提示（完成台词与礼赠照旧）。
- 奈叶香/亚里沙赠礼对调：S13 亚里沙 → `witch_gift_headband`（亚里沙的发带），S14 奈叶香 → `witch_gift_strap`（奈叶香的绑带）。

## 0.7.7 去掉到店提示（2026-11-28）

- 删除 `StoryProgress.TryTriggerNode` 里的「X 来到了店门口（剧情节点 N）」提示。
- 删除 `RandomContent.InsertMiddle` 里的「X 来到店里（随机内容）」提示。
- 保留赠礼提示（如「希罗把第一批成果送给了你。」）与主线结束类提示。

## 0.8.0 按新版主线剧本重写（2026-11-28）

- 节点表天数改为：4/7/9/11/13/14/17/18/20/22/24/25/27/31/33/34；15.1、BE1 仍在 101/102。
- 修复「卡在同一个没有要求的节点」：进度改为**顾客离店时推进**（`StoryProgress.OnClientDismissed`，Harmony Prefix 挂 `PlayerStore.DismissCurrentClient`）。
  - 普通节点（收购/对话）：离店即完成，进入下一节点。
  - 索要/捐赠节点：满足则完成；未满足记「几天后再来」；15.1 未完成直接进 BE1。
  - 选项节点（6/13/15）：没选就离开则第二天再来。
- 顺延规则：`ScheduleNext` 用「原天数间隔」计算，完成得晚则后续整体后移。
- 节点 8 改为食物/水/日用品 180；节点 11 预算 600、完成台词「收下了，接下来就看我的吧。」。
- 节点 10 完成时自动开启随机顾客；节点 14 完成时自动关闭随机顾客；BE1/选 C 时随机顾客与支线全关。
- 节点 13 的 A/C 完成台词统一为「这些就足够了，等我们消息。」。
- 节点 15 门槛改为下层区声望≥40 / 250 信用点 / 治安部声望≥50。
- 节点 15.1 去掉「排除避孕药」与自造未完成台词，未完成改说「......诺亚，去别的地方看看。」。

## 0.8.8 索要节点当场交货（用户 m03693「选第一种收货的方法」）

- 节点 13 选「暴力突破（需要武器）」或「利用魔法（需要电池和模组）」后，当前顾客立刻切成收购态：`StoryKit.ArmRequirement` → `clientIntent = BUY`、`SetBudget(0)`、`willAcceptItem = requirement.Accepts`、把要求标签加进 `clientBuyingTagList`、`StoryProgress.RegisterRequirement`，并把分支写进 `branch13`。
- 玩家把货摆上柜台卖给她（0 信用点成交，`CanSellThisItem` 已有放行补丁）；`OnItemSold` 累计到 `AmountCount` 时 `CompleteRequirement`（加了 `Requirement.Completed` 幂等，避免重复 `ScheduleNext`）。
- 交够后按铃遣散：`TryBeginRequirementFarewell` 检测到已达标 → 播 `DoneLine`（「这些就足够了，等我们消息。」）→ 再 `DismissCurrentClient`。
- 没交够就按铃：首次比上次多提供 → `PartialLine`，否则 `NoneLine`；随后 `OnClientDismissed` 排 `RevisitDays`（3 天）后再来。
- 再次到访时 `StoryNodes.Node13()` 看 `branch13`：`weapons`/`magic` → `Node13RequirementVisit`（直接是收货顾客，不再重复选项）；`night` → `Node13NightVisit`（提醒去勾夜间服务）。
- 赠礼台词去掉自造括号（节点 7「收下这个吧，我在上层区拿到的。」、节点 14「请店长收下这个吧，感谢您的帮助。」、节点 16「这个送给您。一直以来的照顾，我们会铭记于心。」），赠礼仍在同一句 `SetStartAction` 触发。
- 节点 14 的电子元件改用原版 id `common_electronic`（原 `electronic_component` 不存在 → 名称乱码）。

## 0.8.10 当场交货的“交一件就自动离店”修复 + 随机顾客改为剧本当次描述

- 根因：验收顾客原来用 `ClientIntent.BUY` + 预算 0，原版 `StoreClientInstance.IsClientBusinessDone` 判定「BUY 且预算≤0」= 生意做完 → 交一件就自动离店（播成交反应 + 结束语）。
- 现在 `StoryKit.ArmRequirement` / `FinishRequirement`（`requirement.Donation` 时）都把意图改成 `SELLNBUY`（原版对它恒返回“没做完”），并清空 `acceptDealDialogue / allDoneDialogue / repeatDialogue`：交一件不会自动走，也不再播成交反应。
- 交货那一刻：若还没凑够，立即播 `PartialLine`（如「谢谢您，但这些还不够。」），然后留在柜台；`SayLineOnce` 按 `partial_at` 去重。
- 按铃时：已凑够 → 播 `DoneLine` 再走；没凑够 → 播 `NoneLine`（如「那么，我三天后再来。」）再走，随后按 `RevisitDays` 排下次。
- 随机顾客改为剧本【10】当次描述的 5 位：安安/诺亚（收购水·食物·日用品，预算 300）、汉娜（出售医疗品）、梅露露（销赃，品类同小偷）、奈叶香（收购武器·弹药，预算 550），第一句话用剧本原文；全局「随机顾客列表.txt」只在剧本明确写“参考随机顾客列表.txt”时才会启用（本版主线没有这种节点）。

## 0.9.0 第二部分（第 17–31 号节点，第 40 天之后）

- 新文件 `src/StoryPart2.cs`：节点 17–31 与分支（21.1/20.1/20.2/21.2/23.1–23.3/25.1/25.2/BE2/29.1/30.1/30.2/HE1/HE2/31）。
- 日期（最早天数）：17=40、18=42、19=44、20=46、21=47、21.1=50、20.1=51、20.2/21.2=53、23=54、24=56、25=24 完成后 3 天、BE2=61、26=62、27=63、28=64、29=65、30=29.1 后 3 天、HE=30.x 次日、31=HE2 后每 7 天。
- 新增验收类型：`Requirement.Ids(...)`（指定 id 清单）、`IdName(...)`（任意名字含该关键词的道具）、`Value(long)`（累计金额，`clientBuyingTagList` + 预算抬到 ValueNeed+100）、`AdvanceAnyway`（节点 17：不论是否满足，遣散即完成）。
- 再度来访：`Requirement.Revisit("...")`，`FinishRequirement` 里按 `req_<node>_visits` 计数，第二次起换成这句开场。
- 备选节点：`ScheduleAlt/ClearAlt/TryPromoteAlt`，21.1 与 20.1 互斥（21 完成则 20.1 取消，20 完成则 21.1 在 51 天后作为备选）。
- 分支：`ChooseBranch23/25/29/30` 写 modData；23 未选次日重来，25/29/30 同理；29.1 关闭随机顾客/支线直到 HE2。
- 结尾：BE2/HE1/HE2 都 `EndMain` 并 `StartRewardLoop()`（`reward_next = Day+7`）；31 号神秘顾客 = 随机一位魔女 + `GrantRewardItems()` 随机 4 件（`RandomContent.PickRewardItemIds`，排除 WITCH_GIFT_TAG）。
- 随机内容分组：`CustomerSet`（Node10Five / Node17Five / Node24Four / Global14）与 `QuestFilter`（All / Part2Seven = S1/S2/S3/S4/S11/S13/S14）；`SkipOwnerToday` 让 31 号当天的同角色随机内容让位。
- 新道具：`witch_note`「手写便签」（2×1、无价、魔女礼赠，节点 18 赠），贴图 `Textures/Items/witch_note.png`。
- 节点 16 结束后 `ScheduleIn(17, 6)` 直接接上第 40 天；F4 调试对 23/25/29/30 会跳到下一条主线分支。

## 0.9.1（BUG 汇集第一轮）
- 选项/结束动作统一挂到台词链尾（StoryKit.End），修掉「只说第一句就走」。
- 纯对话节点（19/20/21/24/HE 等）说完自动离店；23/25/30 选完当场继续对话。
- 23 选完立即进入收货态（当场摆货、按铃结算），未完成三天后再来。
- 25 选完当场播 25.1/25.2，下一天直接 26 / BE2；玩家台词改用 PLAYER 气泡。
- 29 选 D：七天后带「店长......有头绪了吗。」再来；当天跳过希罗的随机内容。
- 30 选项去掉 A/B，选完当场「（离开）」，下一天直接 HE1/HE2。
- 20.1 与 21.1 独立排期，先完成者让对方作废；17 改成 16 完成后两天。
- 18 改用原版 handnote 并覆盖描述；21.1 增加 sec_box / loot_crate_security；28 按显示名匹配「超科技」；27 高级水不再被拒收。
- 随机顾客/支线插入队伍中段；「店长先生」统一改为「店长」；玛格卖化学品改用 CHEMICAL_PRODUCT_TAG。


## 0.9.2（第二次测试反馈修复）

- **15.2 未完成台词**：`TryBeginRequirementFarewell` 原来对节点 101 直接 `return false`，按铃/关店时不播任何话。现已移除该特判，按铃时播「......诺亚，去别的地方看看。」后离店，隔天照旧进 BE1。
- **18 号便签**：赠送原先挂在 `allDoneDialogue` 的开始动作上，只有交易额满 250 才触发。现在改为离店时统一检查 `gift_handnote` 标记并赠送原版 `handnote`（描述用 `StoryPart2.NoteText` 覆盖），无论是否成交都会留下字条。
- **23 号三种台词全失效**：`Branch23Requirement` 当时以 231/232/233 为节点建要求，而顾客身份是 23，`ActiveRequirements[23]` 永远查不到 → 部分/完成/未完成台词与“三天后再来”全部不触发。现统一按节点 23 建要求，再次到访也用 23 号身份 + 对应分支要求；完成即进 24。
- **25 号只有玩家说话**：选项目标链只有玩家台词（25.1/25.2 已不再单独排期）。现把艾玛的反应内联进选项链（同意/劝阻各两句），句末执行 `ChooseBranch25` 并正常离店，次日进 26 或 BE2。
- **29 号选完后 29.1 隔天再来一遍**：原实现把 29A 排到第二天。现把「......店长，真的是手眼通天呢。」内联在选项链里当场播完；`ChooseBranch29` 直接关闭随机顾客/支线并三天后进 30。


## 0.9.3

- 【18】手写便签改为**顾客进店（排进队列）那一刻立即赠送**，只给一次（`gift_handnote` 计数）；不再等交易完成或离店。


## 0.9.4

- 【18】手写便签改为**安安被叫到柜台、开始交易的那一刻**放下（`OnClientVisited` 钩子），不再在进队时给；仍然只给一次。
- 手写便签**去掉阅读功能**：清空 `onActivateSlotItemFunc` / `canActivateSlotItemFunc` / `mayActivateSlotItemFunc`，并移除 `DOCUMENT` 与 `GUIDE_PAPER_TAG`，点击不再弹空白纸；内容仍写在道具描述里。


## 0.9.5（第三次测试）

- 随机顾客/随机支线开关改为**每存档、默认关闭**（`StoryProgress.GetFlag/SetFlag`，键 `flag_random_*`），不再用全局 PlayerPrefs。
- 随机顾客/支线改到 `OnGenerateCustomerVeryLate` 插入，且索引取 `Random.Range(1, count)`，**不会排在第一位**。
- 【4】按铃时补一句「那，那个，玛格似乎正在努力理清现状……」（`TryBeginBellFarewell`，货卖完则走原版成交台词，不重复）。
- 【13】收取过程中不再说「还不够」；按铃时只说完成/未完成那句（13 号 `Lines("", 未完成, 完成)`）。
- 【15】选 A/B/C 后【16】改为次日触发（原来 +3 天）。


## 0.9.6（同步剧本天数与要求数字）

剧本 `E:\Workplace\文本\魔裁剧本.txt` / `魔裁剧本part2.txt` 被作者调整，本版同步：

- **第一部分天数不变**（4/7/9/11/13/14/17/18/20/22/24/25/27/31/33）。【15】A/B/C → 次日进【16】；D → 两天后【15.2】。【13】A/C 各需「近战+远程各一件」/「电池+模组各一件」；【13】B 夜间服务 200 信用点。【11】预算 600、需卖出至少一件。
- **第二部分天数整体前移**：17=37、18=39、19=42、20=44、21=45、21.1=48、20.1=49、20.2/21.2=51、23=53、24=55、25=24 完成三天后、BE2=59、26=60、27=61、28=62、29=63、30=29.1 完成三天后、HE1/HE2=次日、31=HE2 后每 7 天。
- **要求数字更新**：【26】要求 ≥1200 信用点（预算 1500）、【27】要求 ≥1800 信用点（预算 2000）；台词与「再度来访」提示同步改成 1200 / 1800。
- 【23.1】≥120 信用点（预算 150）、【23.2】至少三件（预算 150）、【23.3】≥300 信用点（预算 450）；【17】预算 300；【21.1】预算 400；【20.1】预算 350；【28】捐赠 1 件超科技；【29】声望门槛 90；以上均与剧本一致，未改。


## 0.9.7（反馈修复：23 再度来访、天数间隔、26/27 完成台词、27 水质、雪莉货单）

- 【23】选完分支那一趟也算一次到访（`ArmBranch23` 里补 `BumpVisit(23)`），下次再来时才说「再度来访」台词（120 信用点 / 三件 / 300 信用点）。
- 节点间隔改为按剧本「最早天数之差」顺延：18→19 改为 3 天；21.2/20.2→23 改为 2 天；23（含 23.1/23.2/23.3）→24 改为 2 天。这样 23 若拖到第 56 天完成，24 会在第 58 天来。
- **金额类验收完成判定修复**：出售后 `item.GetNegociatedValue()` 会随「非己方所有」失效，改为在 `SellItemPatch` 里用「玩家现金增量」作为实收金额。此前 26/27（以及 23.1/23.3）永远数不到钱，所以完成后仍播未完成台词。
- 【27】收购逻辑按水质判断：`WaterHelper.WillAcceptWater`（基础水 / 优质水 / 纯水）＋桶装水 `water_jug` 与大瓶装水 `large_bottled_water` 视为合格（`IsGoodWater`，用 `Requirement.Check` 自定义断言，不再给顾客加 WATER 白名单标签）。台词改为「1800信用点，要基础水，或者更好的水。」，再度来访改为「1800信用点的基础水，或者更好的水。」。
- 【24】后随机顾客雪莉出售武器时排除 `c4`（塑性炸药）、`c4_set`（塑性炸药·已激活）、`canister_mbs`（MBS神经毒气）：`CustomerDef.ExcludeIds` + `RandomSellItemId(tags, excludeIds)`。

- 0.9.8：【27】到店时像原版屯水者一样在柜台摆出 1 桶桶装水 + 2 瓶大瓶装水（`PlayerStore.AddDirectSellingItemToTable`，未拥有，玩家要付钱买），不是白送。
- 0.9.9：【27】桶装水/大瓶装水不再单独放行，统一只按水质（基础/优质/纯水）判断；摆货改为 `WaterPremadeHelper.GetRandomWater` 生成带水的桶装水 1 + 大瓶装水 2。
- 0.9.10：【27】摆货改回「空容器」（`water_jug` ×1、`large_bottled_water` ×2），玩家买了自己装水再按水质卖回给她；收购仍只看水质。
- 0.9.11：按作者 2026-11-29 15:31 更新的 part2 剧本，替换【23.1】/【23.2】/【23.3】/【26】/【28】的「再度来访」台词。
- 0.9.14：【27】空瓶改回摆「前台」（`AddDirectSellingItemToTable`），并加两个补丁让前台未拥有商品也能买：
  `NegociationUIManager.GetNonOwnedBackInvItems` 后置把前台未拥有物品并入购买列表；
  `PlayerStore.BuyItemFromTable` 前置：后柜台为空时直接按当前议价的前台物品扣钱买入。
- 0.9.15：【27】整单购买拆成单件：Node27 客户端设 `isMultiBuyDisabled = true`，
  议价界面里的「购买 N 件」变成「购买 1 件」，按当前选中的那一行（瓶子）单独结算，可反复买。
- 0.9.16：【27】两种买法并存 —— 议价列表里「点某一行」= 只买那一件（`OnRowClick` Prefix 直接 `BuyMultipleItem(new List{item})`）；
  底部「购买 N 件」保持原版 = 一口气买光所有未拥有的瓶子。取消 `isMultiBuyDisabled`。
- 0.9.17：【27】照原版屯水者的做法补货 —— 玩家买走一个空瓶（`PlayerStore.BuyItem` Postfix）后，
  用同一个 `AddDirectSellingItemToTable(id)` 再摆一个同款空瓶上前台（仍是未拥有、仍要花钱买）。
  买法不变：点某一行 = 只买这一件；底部大按钮 = 一口气买光。
- 0.9.18：【27】只保留「桶装水（空）」这一种商品，大瓶装水/瓶装水的摆货与补货都删掉；
  开场摆 1 个空桶，买走一个补一个，规则同 0.9.17。
- 0.9.19：梅露露、汉娜替换为 v2 立绘（femaleUpperMelulu4x_v2.png / femaleUpperHanna4x_v2.png，同名覆盖 Textures 里旧图）。
- 0.9.20：随机顾客的 DailyRoll 去掉 `!IsMainDone` 限制（原来主线结束后/Branch6B 关闭主线后，
  即使开关打开也不会来随机顾客）；阶段控制改由当前顾客组 + 两个开关负责。
- 0.9.21：随机支线 —— 触发 50%、同一支线 3 天内不重复；预算打底改为 下层120/上层200/治安250/黑市300/革命300 + 天数×3（上限 2000），
  有金额需求取 max(预算, 需求+50)；没达标不再单独安排“三天后再来”，直接回随机池并受 3 天冷却约束。
  需求数字同步：S2 80、S3 60、S4 250、S8 150、S10 180、S11 150、S14 90（S1 100、S13 3 件、S5/S6/S7/S12 1 件、S9 2 件不变）。
- 0.9.22：当日角色占位（主线 > 支线 > 顾客）。`RandomContent.OccupyOwner/IsOwnerTaken/OwnerOfClient` + 存档键 `day_owners`（值 `day:owner1,owner2`）。
  主线节点入队时登记角色（31 号奖励例外，由 `PickRewardWitch` 登记）；抽支线、抽随机顾客时先查当天已占用角色与当前队列/柜台里的角色，
  再按 支线 → 顾客 的顺序各自登记，保证同一天同一角色只出现一次。
- 0.9.23：随机顾客与随机支线同步新版《随机顾客列表》：14 人全部换成新的到访台词与收购/出售要求
  （希罗改为「买水 + 摆出 2000ml 大瓶水」的屯水顾客，奈叶香仍是 6000ml 桶装水；月代雪只收四种鱼卵）。
  玩家在模组设置里手动打开随机顾客/支线时进入「手动模式」：改用全量 14 人池与全部 14 条支线，
  并覆盖主线里的开启/关闭与分组安排（关掉后交回主线控制）。设置提示改为默认关闭 + 剧情沉浸感说明。
- 0.9.24：F6 调试键改为直接使用全量 14 位随机顾客（原实现只取当前阶段的顾客池，导致只能加主线进度对应的 5/4 位）。
- 0.9.25：删除模组设置里的“随机顾客到访 / 随机支线到访”两个开关（它们只有在存档内才有意义，主界面改不生效，容易误解）。
  随机内容完全由主线控制：10 号后开 5 人、17 号后换 5 人、24 号后换 4 人、BE2/HE2 后全量 14 人与全部 14 条支线、29.1 关闭；
  调试仍用 F5/F6 强制添加（不受开关限制）。
- 0.9.26：① 设置里重新加回「随机顾客到访 / 随机支线到访」，并注明“只在存档内切换时生效”；手动打开仍切全量 14 人 / 14 条支线并覆盖主线安排。
  ② 可可、米莉亚、汉娜的出售货单排除 CONTRABAND（`CustomerDef.NoContraband` → `RandomSellItemId(..., excludeContraband)`）。
  ③ 修复随机顾客多句台词只播第一句：`CreateRandomCustomer` 现在把 `Lines[]` 全部串成链（此前只取 [0]）。
  ④ 诺亚台词改为「这些东西暂时用不上，所以希罗拜托诺亚来卖掉~」。

## 0.9.27（设置文案 + 【10】/【14】随机内容范围）
- 两个开关的提示改为用户给定文案（顾客：主线沉浸感；支线：剧情沉浸感），去掉“手动打开会改用全部14人/14条”的旧说明。
- 【10】完成：开启随机顾客（诺亚/安安/汉娜/梅露露/奈叶香）+ 7 条随机支线（S5 S6 S7 S8 S9 S10 S12），通过新增的 `QuestFilter.Node10Seven` 过滤。
- 【14】完成：同时关闭随机顾客与随机支线（原来只关顾客）。
- 两处逻辑集中在 `RandomContent.OnNode10Done()` / `OnNode14Done()`，对话回调与节点推进共用，提示只播一次。

## 0.9.28（同步 part2 新版随机内容触发）
- 按新版《魔裁剧本part2.txt》：
  - 【17】完成后开启随机顾客（安安改为“出售食物/日用品”，蕾雅收购奢侈品/酒精，米莉亚收购医疗品，梅露露销赃，亚里沙收购材料）与 7 条支线（S5 S6 S7 S8 S9 S10 S12，沿用 `QuestFilter.Node10Seven`）。
  - 【24】完成后关闭随机顾客/支线，再开启 4 人（希罗、可可、雪莉、玛格）与 S1 S2 S3 S4 S11 S13 S14（`QuestFilter.Part2Seven`）。
  - BE2 与 HE2 开启全量 14 人 + 全部支线；29.1 关闭全部；31 号当天同角色随机内容让位（均维持原实现）。

## 0.9.29–0.9.31（称呼统一 + part2 随机内容同步）
- 【17】开启随机顾客（安安改为收购食物/日用品）与 7 条支线（S5 S6 S7 S8 S9 S10 S12）；【24】改为 4 人 + S1 S2 S3 S4 S11 S13 S14。
- 月代雪全部台词统一为「你」（BE2 / 30 号两行 / HE1 两句 / HE2 两句）。

## 0.9.32（10 件【监牢之物】+ 神秘的拾荒客）
- 新文件 `src/JailItems.cs`：注册 10 件【监牢之物】（价格 11–25，大小按描述），全部 `IMPORTANT_TAG`（不会被偷）；
  图片从 `MOD图像\道具参考` 按 1/4 最近邻缩到 16px 网格放进 `Textures\Items`；
  手枪用 `GridShapeBuilder.SetData("1101", 2)` 做 L 形（左下角空），其余强制按描述占格；
  `TypeDisplayNamePatch` 补「监牢之物」显示名；`WitchItems` 的保险箱描述改为「放进去的东西一定不会丢。」。
- 新文件 `src/MysteryScavenger.cs`：NPC「神秘的拾荒客」（identifier `mystery_scavenger`，下层区公民立绘
  `SpriteDict.GetRandomLowerLevelSpriteName()`，SELL + 批发折扣 15–25%）。
  - 开场 `SetStartAction` 里调 `StoreClientList.AddScavGeneralStock()`（原版拾荒客货单）+ 从玩家未拥有的监牢之物里随机 2 件摆前台。
  - 【10】完成后次日首次来访，之后每 7 天一次（存档键 `mystery_day`；老存档用 `NextNode >= 11` 补排期）。
  - 10 件全被玩家拥有（`EmporiumEntry.GetAllOwnedItems` 比对 identifier）→ 永久关闭（`mystery_closed`）。
  - 【BE1】（`StoryNodes.NodeBadEnd`）与【HE1】（`StoryPart2.NHE1`）结束时关闭。

## 0.9.33（恢复原版购买流程）
- 删除 0.9.14–0.9.16 加的三个补丁（`NegociationBuyListPatch` 把前台物品塞进购买列表、`BuyItemFromTablePatch` 前台直买、`RowClickBuySinglePatch` 点行单买），改回原版流程：
  - 售卖顾客用 `PlayerStore.AddDirectSellingItemToTable` 把货摆到**前台**（`frontInvinvElement`；摆不下时由 `StockPageHelper` 进备货页）；
  - 玩家把想要的货**拖到后柜台**（`backInvinvElement`）；
  - 议价面板 Selling 模式只列**后柜台里未拥有**的物品（`GetNonOwnedBackInvItems`）；
  - 左边「购买 N 件」= `OnBuyAllClick` 一次买下列表全部；右边「批发」= `OnWholesaleClick` 用 `GetAllNonOwnedItem` + `wholesaleDiscount` 折扣价买走全部未拥有商品。
- 【27】奈叶香增加 `isOfferWholesale = true; wholesaleDiscount = -20;`，现在也有批发按钮；神秘的拾荒客本来就有（-15%~-25%）。

## 0.9.34（按用户要求移除 27 号批发键）
- 撤销 0.9.33 里给【27】奈叶香加的 `isOfferWholesale` / `wholesaleDiscount`，她只保留「前台摆货 → 拖到后柜台 → 购买」的原版流程，没有批发按钮。
- 规范：除用户明确要求外，不再自行添加额外功能/改动，有想法先确认。

## 0.9.35（立绘 mipmap + 三线性）
- `CharacterSprites.BuildSprite`：`new Texture2D(..., mipChain: true, linear: false)`、`filterMode = FilterMode.Trilinear`、`anisoLevel = 1`、`Apply(updateMipmaps: true, makeNoLongerReadable: true)`。
- 原因：1152×844 立绘在屏幕上只占约 300px 宽，Point 无 mipmap 缩小会跳像素、发毛；改为 mip + 三线性后缩小更干净。
- 旧版本备份：`E:\Workplace\旧版本\魔女访客_0.9.34_Point无mipmap.zip`。

## 0.9.36（诺亚排除便携式X射线扫描仪）
- `RandomContent.Global14` 里 noa（SELL TOOL/MATERIAL）加 `ExcludeIds = new[] { "xray_scanner" }`，她的售卖搜索不再选到便携式X射线扫描仪。

## 0.9.37（梅露露改用黑市惯偷规则，玛格限定货单）
- `RandomContent.CustomerDef` 新增 `BlackMarketThief`；梅露露在 `Node10Five` / `Node17Five` / `Global14` 三处都改为走 `StockBlackMarketThief()`。
- `StockBlackMarketThief()` 复刻原版 `StoreClientList.CreateThief`：`GetBMRepStockMult()` 倍率下的 20 余个概率位（瓶装泉水、精华液、两种香水、涡轮增压器、五种钥匙卡、刮刮乐、六种随机模块、便携净水器、高级滤水器、真品注射器、战利品箱、五种加密模块），全部 `isStolen: true`；战利品箱在有 `BM_RELIABLE` 词条时必出、否则 30%；一件都没摆出时兜底 3 个普通化学品或医疗品。随机模组/战利品箱/注射器用 `QueueSpawn` 惰性生成，避免卡顿。
- S4 玛格改为 `Tags = { "FIREARM", "AMMUNITION", "MUNITION", "POISON" }`，并在 `StockSellClient` 里新增「Stolen 也按 Tags/ExcludeIds 挑」的分支，修掉此前 `Stolen` 短路导致 Tags 失效的问题。

## 0.9.38（保险箱放行【监牢之物】）
- `WitchItems.CreateSafe()` 的 `ContainerHelper.InitContainerItem(inventory, item, new List<string> { GiftTag })` 改为 `{ GiftTag, JailItems.JailTag }`。
- 现在保险箱可放入：14 件魔女礼赠、2 张合影、10 件监牢之物；仍拒绝其它原版物品与普通模组道具。
## 0.9.39（诺亚排除项扩充、月代雪台词精简）
- `RandomContent.NoaExcludeIds`：在原有 `xray_scanner` 基础上排除 `turbo_booster_hypertech`、`mind_reprogrammer`、全部指示牌（sign_water/food/medical/household/material/ruined_machine/out_of_stock/firearm/firearm_heavy/berry）与 `sign_expedition`、`rare_electronic`、`hypertech_electronic`、`rare_ore`。
- 月代雪（Global14 BUY 鱼卵）台词由三句改为两句：「有鱼卵吗。」→「......原因？个人爱好。」。
## 0.9.40（汉娜随机顾客台词人称）
- `RandomContent.Global14` 的汉娜第 2 句「我一个人实在解决不了......店长要买点吗？」改为「本小姐一个人实在解决不了......店长要买点吗？」。
## 0.9.41（立绘回退到无 mipmap / Point 处理）
- `CharacterSprites.BuildSprite`：`new Texture2D(w, h, RGBA32, false, false)`、`filterMode = FilterMode.Point`、`Apply(false, true)`，即 0.9.34 之前的处理方式；不再生成 mip 链（省显存）。
- 清晰度改为由素材本身保证（用户另有让立绘肉眼高清的方案）。
## 0.9.42（性能与内存优化，功能不变）
- **标签索引**：改为反向索引 `_tagIndexReverse`（标签 → id 列表），`RandomSellItemId` 走候选列表取并集后过滤，不再每次遍历 1243 条全表；索引构建从 40 条/帧降到 3 条/帧，且改为进店后自动慢速构建（约十几秒完成），不再开局卡 40 多帧。
- **摆货队列**：`Queue<Action>` 换成 `Queue<Placement>` 结构体（id + stolen + 可选 Spawn 委托），普通摆货不再每件分配闭包。
- **立绘纹理**：`BuildSprite` 改用 `Graphics.CopyTexture`（零托管分配），失败才回退 `SetPixels32`；生成后 `Object.Destroy` 原图，省一份约 52MB 显存。
- **立绘缓存**：新增 `spriteCache`，`SpriteDict.InitializeDictionary` 重建时复用已生成的 Sprite，不再每轮 new 14 张纹理（避免旧纹理显存泄漏）。
- **每日占位集合**：`day_owners` 当天集合缓存在 `HashSet`，`OccupyOwner/IsOwnerTaken` 不再每次读 modData 字符串并 Split。
- **owner 解析缓存**：`OwnerOfClient` 用 `ConditionalWeakTable<StoreClient,string>` 缓存结果，避免重复字符串解析与中文名遍历。
- **补丁合并**：`PlayerStore.BuyItem` 的两个 Postfix（成交记账 + 27 号水瓶补货）合并为一个。
- 版本 0.9.42，DLL 110,592 B，zip 5,725,742 B。

## 1.2.2（S13 要求调整）

- 【S13】亚里沙：要求从「三件韧棉织物/韧棉纤维/线缆」改为「一件，且成交金额累计 ≥10 信用点」（`RandomContent.cs` 里 `NeedValue = 10`、`NeedCount = 1`）。
- 三种材料任意一件的成交价都超过 10 信用点（线缆 16、韧棉织物 65），所以实际效果就是交一件即完成。

## 1.2.3（【27】奈叶香两处 bug）

- 再度到访什么都没给却自动完成：`StoryProgress.OnClientVisited` 原来只看“件数 ≥ AmountCount”，忽略了 `ValueNeed`；【27】是“一件、但 1800 信用点”，第一次到访留下的 1 件计数让第二次一到柜台就判完成。改为 `requirement.Completed || IsRequirementSatisfied(requirement)`（件数 + 金额都要达标）。
- 再度到访不再摆空桶装水：`StockWater()` 原来挂在第一句的 StartAction 上，而 `FinishRequirement` 在再度到访时会把整段对话替换成 RevisitLine，第一句被丢弃。改为 `c2.mainDialogue.SetStartAction(() => StockWater())`，每次到店都会摆一只 `water_jug`。

## 1.2.6（【20】/【21】交替触发）

- 现象：奈叶香（21.1）一直来访；可可（20.1）只在第一次"五天后"出现一次，之后不再来。
- 原因：两者共用 NextNode 槽位，未完成时 `OnClientDismissed` 都按自己的 `RevisitDays=3` 排自己；同时 20.1 只作为 20 的 alt 排一次，`TryPromoteAlt` 又只在 next 已是 21.x 时才触发。两条支路无法轮流。
- 修复：21.1/20.1 未完成时用 `pair_alt_visited` 轮换——第一晚换成另一位（次日），第二晚隔 3 天回到自己；任一支完成即清 `pair_alt_visited`，走 20.2/21.2。

## 1.2.7（20/21 交替修正）

- 1.2.6 的 pair_alt_visited 方案有误：第二晚排的仍是自己，会回到“奈叶香一直来”的问题。
- 1.2.7 改为固定间隔：21.1（奈叶香）未完成 → 1 天后 20.1（可可）；20.1 未完成 → 3 天后 21.1。形成「奈叶香→次日可可→三天后奈叶香」循环，直到任一方完成进入 20.2/21.2。


## 1.2.9（世界观一次性 NPC）

按 E:\Workplace\文本\一次性NPC.txt 加入 6 个一次性 NPC（src/LoreNPCs.cs），均为模组顾客（witch_ 前缀来源、可遣散、不会作为回头客再来）：

- 黑市打手 `lore_black_market_merc`：【14】完成后第二天必定触发，插入队伍中间。套用原版 CreateCriminelMerc 的收购逻辑（黑市阵营、预算 RNG.GetRandomInt(600,650)、ARMOR/MEDICAL/WEAPON/MUNITION/AMMUNITION 五类收购标签、onItemAddedToWeighted 空委托）。
- 狂热粉丝 `lore_obsessed_fan`：12 完成后入池，上层区阵营、奢侈品收购、预算 350+天数*3。
- 多嘴的小偷 `lore_gossip_thief`：11 完成后入池，黑市阵营 SELL、SetWholesale(-10)、开场白末尾按原版 pettyThief 的 25%×黑市声望倍率摆货逻辑（packedFoodTable×4 / householdTable×4 / medicalTable×2 / wine_yeast_red×3，另加保底 1 件 packedFoodTable，均 isOwend:false、isStolen:true）。
- 八卦的居民 `lore_gossip_neighbor`：11 完成后入池，下层区阵营、日用品收购、预算 100+天数*3，最后一句为 PLAYER 台词「岔开话题」。
- 革命军战士 `lore_revolution_fighter`：11 完成后入池，革命军阵营、预算 RNG.GetRandomInt(150,200)+天数*2（与原版 revolutionaryBuyer 一致）、WEAPON/MUNITION/AMMUNITION/MEDICAL 收购标签。
- 上层区公民 `lore_upper_citizen`：11 完成后入池，上层区阵营 SELL，开场白触发随机摆出 2 件 MODULE_TAG 模组（排除 system_uncapped_neural_core / system_capped_neural_core）。

触发规则（txt 第 6 行）：必触发 NPC 到日子直接插入队伍中间；其余完成对应节点后进入 NPC 池（存档键 lore_npc_pool），每天开店 10% 概率、且距上次成功触发至少 5 天时从池中抽一个插入队伍中间，插入成功后该角色即从池中移除，离店后标记 lore_npc_visited_<id>，永不再来。队列中没有任何顾客时不插入（世界观 NPC 是加塞，不占唯一顾客名额），必触发者顺延到次日。

接入点：src/ModEntry.cs OnGenerateCustomerVeryLate 调 LoreNPCs.CheckDaily()；src/StoryProgress.cs AdvanceNode 首行调 LoreNPCs.OnNodeCompleted(node)（覆盖 11/12/14 全部路径）；src/HarmonyPatches.cs DismissCurrentClient 前缀调 LoreNPCs.OnClientDismissed(client)，EndDayPatch 后缀把 lore_npc 顾客按离店结算。

## 1.3.0（处刑装置艺术玩法，`文本/玩法拓展.txt` + `文本/拓展道具细节.txt`）

按策划文档新增一条完整的生产—销售链，全部为模组自包含内容，不改原版数值。

**E1（第 19 天必定触发，插队伍中间）**
- `src/ExpansionContent.cs`：`witch_art_e1` 顾客（杰克逊博士，上层区 DIALOGUE 顾客，9 句台词与文档逐句一致，不会回头）。
- 触发点 `ModEntry.OnGenerateCustomerVeryLate` → `ExpansionContent.CheckDaily()`：`StoryProgress.Day >= 19` 且未记录 `art_e1_done` 时插入 `clientStack` 中间（`count <= 1 ? count : Random.Range(1, count)`）。
- 事件结束后解锁王尔德服务「处刑装置制作」。

**王尔德服务：处刑装置制作（400 信用点）**
- `NetworkUpgrade.RegisterModUpgrade` 注册 `execution_art`，`subtitle = Service`，E1 前 `hidden = true`。
- 购买回调把锻造器、组装器、艺术品顾客电话纸条按 `GeneralHelper.SetItemOwned` + `GraphUtils.EmporiumTryAdd` 送进店里，并 `ExpansionPhone.EnsurePhoneClient()` 把 1208 写进电话簿。

**道具（`src/ExpansionItems.cs`、`src/ExpansionIds.cs`）**
- 木材 `art_wood`（MATERIAL，2×1，10）、小型树种 `art_small_tree`（SEED，1×1，30，`HydroponicHelper.InitSeedItem` 指向同名水培作物）、处刑装置组装手册 `art_manual`（DOCUMENT，2×3，50）、电话纸条 `art_phone_note`（DOCUMENT，点名 1208）。
- 7 种通用配件（MATERIAL，2×2）：锋利刀具 20 / 拘束配件 20 / 绳索 50 / 木制配件 20 / 金属配件 50 / 智能模块 80 / 万用配件 80（1.3.24 按 `文本/补丁.txt` 调价）。
- 11 台装置统一自创类型 `special_art`（中文名「特殊艺术品」），价值与占格照 `文本/补丁.txt`：断头台 120 3×3、绞刑台 150 3×3、铁处女 150 3×3、舞台玩偶装置 250 3×3、火刑柱 120 2×3、电椅 200 3×3、十字架 200 3×3、射靶装置 120 3×3、机枪装置 300 4×2、巨大水缸 150 3×3、落石沙漏 250 2×3；每台带 2–4 个特征标签（ART_SLOW/FAST/ELECTRIC/AIM/BRUTE/ARTISTIC/PRACTICAL/TAILORED）。

**锻造器 / 组装器（`src/ExpansionMachines.cs`）**
- 均为 MACHINE、3×3、价值 300，各带独立电池槽（`MachineHelper.SetupBatterySlot`），只吃放进槽里的电池电量：**锻造器每锻造出一件配件消耗 2 电**（一次执行可连做多件，每件各扣 2 电）；**组装器过夜结算一次消耗 8 电**（材料够做几件就出几件，只扣一次）。
- 耗电升级：把**电子元件**（`common_electronic`）拖到机器上即可升级，每级少耗 1 电、最多 4 级，最少 1 电；用电量记在 `ART_POWER_UPGRADE_INT` 标签里，读档保留（照原版冰箱/水循环系统的升级做法：`mayThisTargetItemFunc` / `canThisTargetItemFunc` / `onThisTargetItemFunc` 链式包裹，不破坏原版电子元件对其他机器的升级）。
- 锻造器：放入多份不同原料时每条配方各自独立结算（1 矿石或 2 废金属→锋利刀具、2 线缆→拘束配件、1 韧棉→绳索、2 木材→木制配件、1 金属锭→金属配件、6 打印材料→万用配件、3 电子元件→智能模块）。控制栏只有「锻造」按钮和一行状态提示；电量不足或没有可做原料时按钮不变色、状态行给出原因。
- 组装器：控制栏「选择装置」按钮就地展开/收起窗口内的「装置列表」面板（`MachineHelper.Panel` 里的 11 个 `MachineryButton`，不再用 CustomUI 弹窗）；目标写进 `ART_SELECTED_DEVICE` 标签，读档保留。状态行显示「过夜可组装 N 件（每夜 X 电）」，跨天时自动结算。
- 两台机器产出槽用 `mayInventoryAddItemFunc` 锁死（与熔炉同做法，`LockOutput`/`AddToOutput`/`CanAcceptOutput`），玩家不能把东西塞进产出区；容量：锻造器输入与产出 9×6，组装器输入与产出 8×4。
- 修掉一个会波及原版的 bug：这些升级/操作委托是**单播**委托，直接 `Delegate.Combine` 后调用只会取最后一个委托的返回值，会让原版「电子元件能否升级冰箱」的判定变成 false。现改为保存原委托再自行组合。
- **镂空贴图的点击区域（`src/ItemClickArea.cs`，1.3.24）**：原版 `GameItemElement` 给底图开了 alpha 命中测试（`background.image.alphaHitTestMinimumThreshold = 1e-5`，`GameItemElement.cs:106`），组装器中间完全透明的部分不响应 `EventSystem.RaycastAll`，点中间选不中、也拖不进去。补丁挂在 `GameItemElement.ValidateSelect` 的 Postfix 上：轮廓是实心矩形且贴图不超出占格时把阈值改成 0（整块区域可点），`art_` 前缀的自有道具一律放开；轮廓本身镂空的原版物品保持 1e-5，避免可点区域溢到相邻格子抢点击。

**水培与木材来源（`src/ExpansionHydro.cs`、`src/ExpansionLoot.cs`、`src/HarmonyPatches.cs`）**
- 作物 `art_small_tree`：工作量 28、收 4 份木材、养分 250/75/30、污染物 1.01、每周期耗水 100、不返种；生长中贴图由 `HydroponicSpritePatch` 用模组内 `art_wood_p` 顶替（游戏水培机只从原版图集取 `{harvestId}_p`）。
- 木材：垃圾场拾荒表 `junkTable` 权重 30；拾荒客摆货 15% 概率多带 1 份（`ScavWoodPatch`）；贩卖材料的顾客摆原材料时 50% 概率多带 1 份（`MaterialSellerWoodPatch`，用 `AddDirectSellingItemToTableMiddle` 防递归）。
- 树种：退休农夫每次来访固定多摆 2 份（`FarmerSeedPatch` 在 `CreateRetiredFarmer` 的对话结束动作后链式追加）。

**电话顾客（1208「艺术品顾客」）（`src/ExpansionPhone.cs`、`src/ExpansionClients.cs`）**
- 购买服务后出现在电话簿（`dialedBefore = true`），二选一互斥：普通顾客次日来访（之后 3 天冷却）、特殊顾客四天后到访（到访当天冷却压成 1 天，接待完第二天就能再召唤，1.3.29 起）。
- NPCE1 艺术爱好者 `witch_art_normal`：上限预算 550 + 天数×3，收所有 `special_art`，原价；另有每日 10% 自然来访、触发后 3 天锁（`art_natural_day`），与电话召唤互不冲突。
- NPCE2 艺术鉴赏家 `witch_art_special`：初始预算 900 信用点（`ExpansionClients.SpecialBaseBudget`，`client.SetBudget` 内部会再叠加天赋/背书/店铺吸引力等原版预算增益，1.3.24 起不再固定 2400）、三倍结算（`ItemFeatureList.SpecialFeature["artTriplePay"]`，`ClientTemporary` + `ValueStage.Market` + `SetPreExposedValueMod(200)`）；拨通电话时先随机挑 1 台装置、再从它的标签里随机取 1–2 个，作为「预约单」写进 ModData `art_offers`（`到访日|装置|标签+标签`），到访时按天取用，`willAcceptItem` 用 AND 校验；**不写 `clientBuyingTagList`** —— 原版 `StoreClient.IsClientBuyingThisItem` 对该表是「任一命中即收」，写了会把 AND 短路成「只要是特殊艺术品就收」。

**手册（`Books/art_manual.json` + `Textures/Paper/art_manual_*.png`）**
- 游戏自带指南页是整张带文字插画，无法只换文字，因此走 PaperUI 纸书：背景取原版 `notebook_manual` 空白活页纸（314×402，从 `sharedassets1.assets` 提取）。
- 三页：第 1 页「配件锻造」（配方 7 条 + 底部示意图 `art_manual_fig1.png`：矿石×1 → 锋利刀具、3D 打印材料×6 → 万用配件）；第 2 页「装置搭建」（配方 11 条 + 示意图 `art_manual_fig2.png`：锋利刀具 + 木制配件 → 断头台）；第 3 页「如何售出」（说明特征标签与特殊顾客三倍价，并逐个解释八个标签）。
- 正文/小节/页眉字号 9 / 10.5 / 13.5；示意图用 3 倍像素放大按 `fit: stretch` 显示。翻页、缩放、关闭按钮显式指向模组内提取的同款按钮图（`art_manual_close/zoom/prev/next.png`，28×30）。

**接入点**：`src/ModEntry.cs` `OnEnable` 只注册不依赖本地化的水培作物与拾荒表；顾客/电话/服务三处要触碰游戏静态表，统一推迟到 `EnsureExpansionReady()`（首次开店生成顾客时）执行，避免提前初始化把中文名固化成键名。


## 1.3.1 — BUG汇集.txt 修复

用户提交 `文本/BUG汇集.txt` 九条，1.3.1 逐条处理（第 1 条按用户要求暂不解决）：

1. 电话拨打没反应：用户明确「暂时不解决」（怀疑是调试直接给号码、当天拨打导致）。未改动。
2. `translation error 'type_speical_art' in mechanic`：`TypeHelper.GetTypeDisplayName` 会拼 `type_<小写类型>` 去 Mechanic 表查，自定义类型没有条目。`HarmonyPatches.cs` 的 `TypeDisplayNamePatch` 增加分支，`special_art` 显示「特殊艺术品」。
3. 七种配件音效未配置：`RegisterPart` 增加音效参数，按材质分别用 `AudioHelper.InitBlade`（锋利刀具）、`InitTextile`（拘束配件、绳索）、`InitCartonBox`（木制配件）、`InitSolidMetal`（金属配件）、`InitModule`（智能模块）、`InitSmallModule`（万用配件）。
4. 电话纸条 1×1 → 2×2。
5. 电池不自动进电池槽而落进产出区：产出槽锁死后，电池只能进电池槽（输入过滤器本来就拒收电池）。
6. 手册按钮显示蓝方块：`art_manual.json` 的 chrome 只写了 `action`，回落到原版图集名 `paper_buttons_*`，模组加载时解析不到。改为显式 `sprite`，并从游戏资源提取同款按钮图（`art_manual_close/zoom/prev/next.png`，原图 14×15 放大 2× 到 28×30）。
7. 字号整体上调：正文 `body` 7.5→9、小节 `section` 9→10.5、页眉 `header` 12.2→13.5、脚注 `caption` 6→7.5（按元素 `fontSize` 写入 JSON，不影响其他纸书）。
8/9. 机器容量与选型：锻造器输入/产出 9×6、组装器 8×4；输出槽禁止主动放入；组装器由「常驻 11 项单选」改为「点按钮弹窗选一台」（用户选定方案）。

## 1.3.2 — 标签可见性与十字架贴图

1. 装置特征标签（`ART_SLOW` / `ART_FAST` / `ART_ELECTRIC` / `ART_AIM` / `ART_BRUTE` / `ART_ARTISTIC` / `ART_PRACTICAL` / `ART_TAILORED`）在游戏里原本只有英文 ID。现分两处让玩家看见：
   - `HarmonyPatches.cs` 的 `TypeDisplayNamePatch`：`ExpansionIds.TryDemandName` 把八个标签译成「缓慢进行 / 快速进行 / 电气化 / 请瞄准 / 原始力量 / 艺术化 / 实用性 / 量身定做」。谈判界面的顾客需求标签芯片走 `TypeHelper.GetTypeDisplayName`，自动显示中文。
   - 新增 `src/ExpansionTooltip.cs`：订阅 `ModHook.OnCreateTooltipEarly`，装置提示框里加一行「特征标签：快速进行 / 艺术化」（`RenderHandler.ColorPalette.LightCyan`），鼠标悬停即可查看。
2. 手册新增第 3 页「特征标签」，逐个解释八个标签并说明可在提示框查看。
3. `art_cross.png` 换成用户调整后更居中的版本（48×48）。
4. 按用户要求，本次不再重算 `FILE_HASHES.sha256` / `AUDIT.md`，改为按需生成。

## 1.3.3 — 按 BUG汇集.txt 第二轮反馈修正

1. 耗电口径纠正（用户指出 1.3.0 文档写反了）：锻造器=生成配件的机器，**执行一次按件扣 5 电**；组装器=生成装置的机器，**过夜结算扣 8 电**。`文本/BUG汇集.txt` 同步改正。
2. 手册第 1、2 页底部加示意图（`art_manual_fig1.png` 732×396、`art_manual_fig2.png` 732×174，3 倍像素放大、最近邻采样），配方以图标+文字两行排布，避免纯文字难以核对。
3. 手册第 3 页从「特征标签说明」重写为「如何售出」：讲清选中装置后鼠标悬停可看标签、普通顾客什么都收、特殊顾客点名标签并出三倍价，再列出八个标签的中文名与含义。
4. 电话纸条改成「艺术品顾客的名片」：贴图换原版卡片 `card_chem`、占格 2×1、删除点击无反应的阅读触发，描述里直接写电话 1208。
5. 机器升级改成「拖电子元件升级」：每级 -1 电、最多 4 级（用户要求像原版水循环系统那样用材料升级，而不是塞进输入栏占位）；升级判定包裹原版委托，避免顶掉原版电子元件的其他用途。
6. 组装器「选择装置」改为窗口内折叠面板：点按钮展开 11 台装置的按钮列表，选中后自动收起（不再弹 CustomUI）。
7. 机器状态文本改为每秒只在文案变化时刷新（缓解鼠标悬停发黏）。
8. 版本号 1.3.3，DLL 163,328 B；构建 0 警告 0 错误。

## 1.3.4 — 手册换行修复与第三页按用户原文

1. 换行 bug 原因：早期元素把换行写成了字符串里的字面 `\n`，并且依赖 TMP 自动换行，导致行距错乱/断行不可控。现改为**每行文字单独一个元素**、逐行给 `y`、关闭 `wrap`，行距 14（9 号字），不再依赖自动换行。
2. 第三页完全替换为用户在 `文本/BUG汇集.txt` 里「第三页开始 / 第三页结束」之间的原文（标题「如何售出：」→ 四段说明 → 11 台装置的标签列表），不再混入我自己的改写。
3. 正文左边距从 30 调到 36，避开活页纸左侧装订环。
4. 版本号 1.3.4。

## 1.3.5

1. 手册第三页「巨大水缸」一行补回「缓慢进行」（用户选 B：以机器标签为准）→「巨大水缸：缓慢进行，艺术化，量身定做」。
2. 组装器物品描述补「过夜时自动运行组装」，与「过夜结算扣 8 电」一致。
3. 版本号 1.3.5。

## 1.3.6

1. 组装器描述改用户原文：「放入配件并选择装置，过夜时自动运行。每次消耗 8 电量，会尝试组装所有可用的材料；把电子元件拖到机器上可以升级，每级减少1 电量消耗，最多 4 级。」
2. 版本号 1.3.6。

## 1.3.7

1. 锻造器描述改用户原文：「放入材料并点击按钮。每次锻造都会消耗 5 电量，会尝试锻造所有可用的材料；把电子元件拖到机器上可以升级，每级减少1 电量消耗，最多 4 级。」
2. 版本号 1.3.7。

## 1.3.8

1. 锻造器：耗电固定 2/件，取消「电子元件升级」；描述改「放入材料并点击按钮。每次锻造都会消耗 2 电量，会尝试锻造所有可用的材料。」
2. 组装器：保留升级，描述不变（8 电/夜，电子元件每级 -1，最多 4 级）。
3. 组装器升级失效修复：原版 `ModuleHelper.CanElectronicPartTarget` 对自制机器返回 false，而 `GameItem.CanTarget` 用 AND 归约合并各判定，机器侧加 true 也会被否掉。改为在 `GameItem.MayTarget / CanTarget / Target` 上加 Harmony 补丁：电子元件（`common_electronic`）指向组装器时直接放行并接管执行，不再依赖委托合并。
4. 提示框「所需能量：1/天（基础：0/天）」：`InitMachinery` 用 `Enable().SetInt(0)` 写 `machinery_drawn_power`，提示会显示成 1/天；改为不带 Enable 的 `SetInt(0)` 覆盖 `machinery_drawn_power` 与 `MACHINERY_DRAWN_POWER_BASE`，整行不再出现。两张机器描述末尾的斜体「可能是魔法少女」是模组来源标注（manifest 的 Name），不是错误。
5. E1 改为「谈完才算完」：`art_e1_done` 不再在入队时置位，而是放在 E1 台词结束回调里；每日检查 `Day>=19 && !E1Done && 队列里没有 E1` 时补插，因此遣散/没轮到/关门过夜后第二天会再来，直到谈完。
6. 手册第一页锻造耗电 5 → 2。
7. 版本号 1.3.8。

## 1.3.9

1. manifest.xml 删除 `<GameVersions>` 声明，版本号 1.3.9。原因：游戏更新到 1.3.45 后，新版校验 `ModUIManager.VersionMatchesGame`（反编译 `Assembly-CSharp.dll`，`ModUIManager.cs:873-887`）只做「声明版本与 `Application.version` 的前缀匹配」，旧声明 `1.0.0` 与 `1.3.45` 不再匹配，模组列表会报「游戏版本不符」。而 `ModUIManager.cs:954` 的判断是 `if (mod.Manifest.GameVersions.Count > 0 && !Any(VersionMatchesGame))`，声明为空时**永不**触发该警告，所以删掉声明即可彻底免除每次游戏更新后的报错；代价是模组详情页「游戏版本」一栏显示 `-`。

## 1.3.10

1. 锻造器 / 组装器的贴图换成了 3×3 的新图（`Textures/Items/art_forge.png`、`art_assembler.png`，均为 48×48，即 16px/格 × 3）。来源：`MOD图像/道具4：材料/锻造机/锻造机_48x48_game.png`、`组装机/组装机_48x48_game.png`。
2. 两台机器的占用格从 2×2 改为 3×3：`ExpansionMachines.cs` 里两处 `machine.SetShape(new GridShapeBuilder().SetDataFill(2, 2))` 改成 `SetDataFill(3, 3)`。
   说明：游戏的 `UISettings.gridSize` 是 16，`SetSpriteAndShapeFromMod` 会按贴图尺寸自动算格数（48/16=3），所以贴图换成 48×48 后自动就是 3×3；保留一行显式 `SetDataFill(3,3)` 是为了让「3×3」在代码里也写明，不依赖贴图尺寸推导。
3. 版本号 1.3.10；DLL、贴图、manifest 已同步到游戏 Mods、GitHub、工坊（四处贴图 MD5 一致：art_forge `cfbe05536d`、art_assembler `56f022f948`）。

## 1.3.11
1. **顾客白送木材**：删掉 `HarmonyPatches.MaterialSellerWoodPatch`（挂在 `PlayerStore.TryAddDirectSellingItemToTable(string,bool,bool,bool,int)` 上的 Postfix）与 `ExpansionLoot.TryAddMaterialSellerWood`。原因是它用 `AddDirectSellingItemToTableMiddle(item, isOwend: true)` 加货，`isOwend: true` 表示「这件货已经是玩家的」，于是木材摆上顾客柜台后不用付钱、顾客走后直接入库；原版顾客自己的货用的是 `isOwend: false`。木材现在的来源只剩：垃圾场拾荒表（权重 30）、普通/神秘拾荒客摆货时 15%、退休农夫每次 2 份小型树种。
2. **杰克逊博士的立绘与阵营**：E1 的 `StoreClient` 原来用 `SpriteDict.GetRandomUpperMaleSpriteName()` + `StoreClient.FACTION_UPPER`。他其实是下层区的夜间地点商人（`DrJacksonLocation`，`AfterhourLocation.Id = "dr_jackson"`），所以改成 `clientFaction = StoreClient.FACTION_LOWER`（`"FACTION_LOWER_LEVEL"`），立绘改用原版同款 `SpriteDict.GetInventorSpriteName()`（返回键 `"inventor"`，即 288×211 的杰克逊专属立绘；`StoreClientList.CreateInventor` / `CreateInventorStorage` 就是这么写的），找不到时依次回退 `jackson`、`dr_jackson`，最后回退下层区男性立绘并写日志；名字也改成原版的 `LocHelper.GetLocalizedClientName("name_dr._jackson")`。
3. **王尔德的服务不出现**：`WildNetworkUI.BuildTabs`（`WildNetworkUI.cs:166`）的过滤条件是 `!d.hidden && PlayerStore.Instance.networkUpgrade.ContainsKey(d.id) && !IsHiddenForRun(d.id)`，其中 `d` 来自 `NetworkUpgrade.GetDefinitionsInOrder()`，而定义表是 `RegisterModUpgrade` 时 `modDefinitions` 的 `CopyForRuntime()` **副本**。`RefreshServiceVisibility()` 以前只改 `PlayerStore.Instance.networkUpgrade` 里的运行时副本，定义副本的 `hidden` 一直是注册时的 `true`（E1 未完成），所以 E1 演完也永远被过滤掉。现在同时保存定义本体 `serviceDefinition` 并改它的 `hidden`，再 `InvalidateDefinitions()` 让界面重建；卡片归到原版的「服务」栏：`subtitle` 必须写成键后缀 `"Service"`（`NetworkUpgrade.GetLocalizedSubtitle` 会拼成 `network_subtitle_Service` → 服务），写成中文「处刑装置」会被当成原始文本另起一张卡。另给 `iconKey = "RUINED_MACHINE1"`（空 iconKey 时原版会回落到 `BUY_REFERAL` 图标）。
4. 版本 1.3.11（DLL 163,328 B）。

## 1.3.12
- 木材贴图换成新绘制的「一段原木」（`MOD图像/道具4：材料/木材/木材_32x16_game.png`，32×16，仍占 2×1 格；`ExpansionItems` 里本来就是 `RegisterSimple(..., 2, 1)`，无需改格数）。版本 1.3.12。

## 1.3.13
- 电话流程按用户新稿重写：首次拨通只播 4 句介绍（不召唤、不进冷却）；之后拨通为 A「普通爱好者」（什么都收，次日到访）/ B「艺术鉴赏家」（有特殊要求，三日后到访，三倍价钱）/ C「再考虑一下」（直接挂断，不进冷却）；A、B 均开始 5 天冷却。
- 冷却期间拨通改成「我还没做好准备，有什么事吗？」+ A 确认顾客需求（回放上一轮登记的需求，A 那一轮就是「顾客什么都要」）/ B 没事。修掉「显示三天后却还能正常召唤」——原来对话不区分冷却状态。
- 电话簿名字改成「艺术联络人」：游戏用 `GetLocalizedDisplayName()` 拿 `locID` 去 ClientName 表查，模组没这个键会显示 `translation error`，新增 `PhoneContactNamePatch` 对自家 locID 返回字面量。

## 1.3.14
- 艺术联络人的冷却从 5 天改成 3 天（`ExpansionPhone.CooldownDays = 3`）。老存档里电话条目已存在时，`EnsurePhoneClient` 会把 `cooldownDuration` 原地改成 3，正在走的 `currentCooldown` 若大于 3 一并夹到 3，不会重置进度。
- 电话纸条维持 2×1（`card_chem` 横卡贴图），不改 2×2。

## 1.3.15
- **名字统一成「可能是魔法少女」**：`manifest.xml` 的 `<Name>`、工坊 vdf 的 `title`、DESIGN.md 标题、`ModEntry.cs` 注释全部改成「可能是魔法少女」；README 早就是这个名字。
- **删掉游戏内描述**：`manifest.xml` 里的 `<Description>` 整段移除。`ModManifest.ParseManifestCore` 用 `root.Element("Description")?.Value?.Trim() ?? ""` 读，缺元素就是空字符串，所以游戏内（模组列表的详情页）不再显示长描述。工坊页面的描述是另一套元数据，在 `WitchVisitors_workshop/witch_visitors.vdf` 的 `description` 字段里，跟这个文件无关。
- **更新上传不再碰工坊描述**：`update_workshop.ps1` 从来只读 vdf 里的版本号、只写 `changenote`，从不读写 `description`/`title`。为避免手滑，新增 0b 步「描述守护」：把 vdf 里的 `description` 取出来算 SHA-256，和 `witch_visitors.description.txt` + `witch_visitors.description.sha256` 快照比对，不一致就中止（确实要改描述时加 `-AllowDescriptionChange` 才会刷新快照），上传前还会再断言一次描述没被流程改动。

## 1.3.34 — 「荐」标记替代 ※

- 组装器列表里符合鉴赏家需求的装置前缀从 `※ ` 改成 `【荐】`（1.3.33 的 ※ 能正常渲染，但太小不显眼）。文字更宽，11 个按钮的排布不变。

## 1.3.33 — 组装器列表显示配方 + 鉴赏家需求 ※

- 选择界面的按钮文字从「断头台」改成「断头台（锋利刀具+木制配件）」：`ExpansionMachines.RecipeLabel()` 把 `AssemblyRecipe.Name` 和 `RecipeParts` 拼起来，同种配件写「木制配件×2」。
- ※ 标记：`RecipeLabel(index, demand)` 在命中需求时加前缀。命中判定 `MatchesDemand(output, tags)` 直接用 `ExpansionIds.DemandPools` 反查——对需求的每个标签，`DemandPools[tag]` 必须包含这台装置的 identifier，等价于顾客 `Demand.Matches` 的 AND 语义。
- 需求来源 `ExpansionMachines.PendingDemandTags()`：优先取最早一张预约单（`ExpansionPhone.AwaitedDemandTags()` 解析 `art_offers` 里到访日最小的那单）；预约单已被取走（顾客已在店/队伍里）时退回「最近一次落档」的 `art_demand_tags`。没有在等的顾客就返回 null，全部按钮不带 ※。
- 刷新时机：按钮在组装器建成时创建，此时可能还没打电话；所以 `togglePicker` 每次展开都调 `refreshPicker()` 重设全部按钮文字，`MachineryButton.SetText` 会自己触发布局重算。

## 1.3.32 — 鉴赏家到访日与电话冷却对齐

- 1.3.29 把到访倒计时写成 4（`SpecialArrivalDays = 4`），但队列在「开卷帘门」时递减、电话冷却在「夜里」递减，两个 4 错开一天：第 5 天开门才到访，而电话第 4 天夜里就归零 → 到访当天早上显示「就绪」，能先打一通新单，随后到访的顾客又把冷却压成 1 天，把新单覆盖掉。
- 现在 `SpecialArrivalDays = 3`（开卷帘门递减一次，等价「第 4 天到访」，与界面「三日后到访」一致）；到访当天早上冷却还剩 1 天，`PhoneState.Cooldown` 让 `CreateRequestDialog` 只走「确认需求 / 挂断」，夜里自然归零，第 5 天可以再拨。
- 删除 `ExpansionPhone.OnSpecialClientCreated()` 整段与 `AfterVisitCooldownDays` 常量、`ExpansionClients.CreateSpecial()` 里的调用 —— 「到店当天把冷却压成 1 天」这个补丁不再需要。

## 1.3.31 — 议价台词按人物匹配

- 1.3.29 的台词表按 `client.identifier` 精确查，但真实到访的 id 是 `witch_story_7_yuki`（剧情节点）、`witch_story_310_yuki`（第二阶段）、`witch_random_yuki`（随机顾客）、`witch_side_S5.1`（支线，id 里不含角色），没有一个是 `witch_yuki`，所以自定义台词一条都不会触发。
- `BargainReaction` 新增 `KeyOf(client)`：先按 `displayName` 在 `WitchRoster.All` 里反查人物（剧情/随机/支线创建 client 时都会写 `witch.DisplayName`），查不到再用 `identifier` 最后一段兜底（`witch_story_7_yuki` → `yuki`）。命中后仍用 `witch_<角色>` 查 `BargainLines`。
- 模板与 `BargainLines.cs` 均未改动，14 位魔女在剧情节点、随机顾客、随机支线、第二阶段剧情里的议价反应都用各自那一份；特殊顾客（`witch_art_normal` / `witch_art_special`）显示名不在名册里，保持原版。

## 1.3.30 — 月代雪随机到访改全收 + 预算随天数

- **台词**：`RandomContent.cs` 的 `Global14` 里月代雪改成三句「店长，别来无恙。」「什么都可以，鱼卵更好。」「原因？个人爱好。」。
- **收购范围**：`Roe = true` 换成 `Tags = new[] { "ALL_TYPE" }` —— 原版 `StoreClient.IsClientBuyingThisItem` 对 `clientBuyingTagList.Contains("ALL_TYPE")` 直接 `true`（但仍受 `IsClientRefusingItem` 的 `NOT_FOR_RESALE`/违禁品/化学品纯度等原版过滤）。鱼卵专用的 `Roe` 字段、`RoeIds`、`FindRoeItems` 已删除（全工程再无引用）。
- **预算**：`CustomerDef` 新增 `BudgetPerDay`（最终预算 = `Budget + 天数 × BudgetPerDay`，0 = 不增长）；月代雪 `Budget = 400, BudgetPerDay = 8`，第 N 天为 `400 + 8N`。其他顾客 `BudgetPerDay` 默认 0，行为不变。

## 1.3.29 — BUG汇集修复（需求快照 + 冷却 4 天 + 议价台词）

1. **要求「串号」**：冷却 3 天正好等于到访间隔，到访当天早上冷却就归零，玩家开店前再拨号会走 `CreateRequestDialog` → `RollDemand()` 把 `art_demand_tags` 重掷一遍，随后 `HandleFutureClientQueue` 建顾客时读到的就是这份新标签。改法：拨号时把需求写成「预约单」（ModData `art_offers`，`到访日|装置|标签+标签`，多条 `;` 分隔），到访时 `TakeDemandForArrival()` 按最早一单取用并删除；预约到访日按 `StoryProgress.Day + 4`（开店时是 MORNING 就再 +1）。
2. **冷却 4 天**：`ExpansionPhone.CooldownDays = 4`、`SpecialArrivalDays = 4`；鉴赏家到店当天 `OnSpecialClientCreated()` 把电话冷却压成 1 天，接待完第二天就能再召唤。（1.3.32 已改：`SpecialArrivalDays = 3`、删掉到店压冷却，见上节。）
3. **无视要求**：原版 `StoreClient.IsClientBuyingThisItem` 对 `clientBuyingTagList` 是「任一命中即返回 true」且早于 `willAcceptItemPreference`，之前把 `special_art` 与需求标签都写进这张表，AND 过滤被短路。现在完全不写该表，只用 `willAcceptItem` 判定「类型是 `special_art` 且所有需求标签都在」。
4. **鉴赏家当天不刷普通自然来访**：`ExpansionClients.SpecialClientToday()` 查当前顾客、`clientStack` 与未来队列（`days <= 1`）里有没有鉴赏家，有就跳过 `TryNaturalVisit()`。
5. **议价台词自定义**：新增 `src/BargainLines.cs`（自动生成）+ `src/BargainReaction.cs`（Prefix `BargainUIManager.CreateClientDialog` / `AppendClientLine`，反射读私有实例字段 `trackedClient`、遍历以 `Lines` 结尾的私有静态台词表现取引用，命中了写过自定义台词的顾客就换成自定义台词）。台词数据来源是 `文本/议价台词模板.txt`（14 位魔女 × 10 类反应，格式见文件头），改完跑 `bash tools/convert_bargain_lines.sh` 重新生成 `src/BargainLines.cs`；空类别继续用原版。

## 1.3.28 — 组装器输入/输出扩为 9×6

1. `CreateAssembler()` 的两个 `GameGridInventory` 从 `(8, 4)` 改成 `(9, 6)`，与锻造器一致；面板宽度随格子数自动变化，不用改布局代码。
2. 配方消耗、过夜结算、电量判定都按格子内容遍历，扩容不影响原有逻辑。

## 1.3.27 — 特殊顾客加价文本改为「特殊需求」

1. 三倍结算特性的显示文本原来传的是本地化键 `art_triple_pay`，但模组没有本地化表，`LocHelper.GetLocalizedDialogue` 找不到这个键，界面上就露出一串英文（键名）。
2. 改成直接写字面量「特殊需求」：`CreateTriplePayFeature` 里的 `SetPublicDisplay` / `SetActualDisplay`（这两者就是原样存字符串，不做本地化）。
3. `feature.identifier` 仍保留 `artTriplePay`（用于结算时按 identifier 判定，属于内部键，不显示）。

## 1.3.26 — 艺术联络人电话 BugDialog 修复

1. **现象**：拨 1208 只显示「当你看到了这个，说明有bug」。
2. **触发路径**：原版 `StorePhoneClient.GetCallDialog()` 在 `PhoneClientList.DialogFuncs` 里查不到 `dialogFuncId` 就返回 `PhoneDialogList.BugDialog()`；我们的 `DialogFuncs["ArtClients"]` 原来只在 `ModEntry.EnsureExpansionReady()`（第一次开店生成顾客）里注册，读档后立刻拨号时表里还没有 → 落到 BugDialog。
3. **修复**：`ExpansionPhone.RegisterDialogs()` 单独拆出（只写 `PhoneClientList.DialogFuncs` 与 `ItemFeatureList.SpecialFeature` 两张静态表，不碰本地化），在 `ModEntry.OnEnable` 就调用一次；`Init()` 里再幂等调用一次。
4. **兜底**：新增 `src/PhoneDialogGuard.cs`（`PhoneDialogGuardPatch`，Prefix on `StorePhoneClient.GetCallDialog`）——只要是我们的号码，拨号前先补注册；老存档里 `dialogFuncId` 为空/写错的条目顺手改回 `"ArtClients"`。`EnsurePhoneClient()` 对已存在条目也做同样的校正。
5. 注册本身幂等，`ModEntry.EnsureExpansionReady()` 里的 `ExpansionPhone.Init()` 保持不变。

## 1.3.25 — 锻造器按钮只按一次

1. **根因**：`RunForge` 成功时调用 `MachineHelper.OnMachineActioned(machine, null)`，原版方法第一行就 `foreach (moduleGrid.childItems)`，模块格传 `null` 直接 `NullReferenceException`。异常发生在 `MachineryButton.OnSelect → SelectableElement.Select` 的回调里，`SelectableElementHandler.OnEventRelease` 后面的 `Deselect()` / `Defocus()` 被跳过 → 按钮停在 `ButtonPressed` 外观；下一次点击因为 `isSelected` 仍为 true 走的是 `Deselect` 分支，只把外观弹回来，不触发回调，于是「第一次弹回、第二次才运行」。
2. **修复**：锻造器与组装器都不再有模块格，去掉这两处 `OnMachineActioned(machine, null)` 调用（本机没有模块可联动，该调用本来就是空转）。
3. **兜底**：新增 `ExpansionMachines.SafeInvoke(what, action)`，锻造按钮、机器 `onActivateSlotItemFunc`、组装器的「选择装置」按钮及其列表项全部包一层 try/catch，今后回调里再抛异常也只会写日志，不会把按钮卡在按下状态。
4. 与原版搅拌机（`MachineBlender`：`MachineryButton` 的 `SetCallback` 直接干活、不改界面布局）保持一致：回调内不再做任何会重建界面的调用。

## 1.3.24 — 价格补丁 + 特殊顾客预算 + 镂空处可点击

1. **特殊顾客初始预算 900**：`ExpansionClients.cs` 的 `SpecialBaseBudget` 从 2400 改成 900，仍用 `client.SetBudget(...)`，所以照样吃原版预算增益（评论家天赋 +25%、可靠供应商 +50%、上级背书每级 +25%、店铺吸引力等）。
2. **价格按 `文本/补丁.txt` 调整**：7 种配件 20/20/50/20/50/80/80；11 台装置 120/150/150/250/120/200/200/120/300/150/250，占格与特征标签与补丁一致（巨大水缸在补丁里只写「艺术化、量身定做」，代码仍保留「缓慢进行」，若要去掉需再确认）。
3. **镂空处可点击**：新增 `src/ItemClickArea.cs`（`ItemSolidClickAreaPatch`），把实心轮廓自家道具的 `alphaHitTestMinimumThreshold` 归零，组装器中间透明区域也能选中、拖起、拖入材料；原版镂空 shape 的物品不受影响。
4. 锻造器单件耗电由 5 降为 2（`ForgePowerPerCraft`），组装器仍每次过夜 8 电。
5. **保险箱收所有道具**：`WitchItems.CreateSafe` 从「只收 `WITCH_GIFT_TAG` / `JAIL_ITEM_TAG`」改成 `ContainerHelper.InitContainerItemIncludeContainer`，普通原版物资、配件、装置、其它容器与机器都能放进去（只排除 `machine_bay`，且仍要求物品已拥有）。老存档里的保险箱读档时按目录工厂重建，委托自动换成新规则，不用迁移。
