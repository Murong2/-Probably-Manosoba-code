using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 处刑装置拓展：锻造器（原料→配件）与组装器（配件→装置）。
    /// - 锻造器：点击按钮，把输入里能锻造的配方反复执行到材料不足为止；
    ///   每锻造一件配件消耗 <see cref="ForgePowerPerCraft"/> 电量，固定值，不提供升级。
    /// - 组装器：放入配件并选择目标装置，过夜自动结算，一次结算只扣
    ///   <see cref="AssemblerPowerPerRun"/> 电量，能组装几件就出几件。
    /// </summary>
    internal static class ExpansionMachines
    {
        private const int ForgePowerPerCraft = 2;
        private const int AssemblerPowerPerRun = 8;
        private const int MaxPowerUpgrade = 4;

        /// <summary>耗电升级等级（存档保留，拖入电子元件提升）。</summary>
        internal const string PowerUpgradeTag = "ART_POWER_UPGRADE_INT";

        private const string SelectedTag = "ART_SELECTED_DEVICE";
        private const string SettleDayTag = "ART_LAST_SETTLE_DAY";

        /// <summary>配料 id → 显示名，状态行直接用，避免为了拿名字去克隆物品。</summary>
        private static readonly Dictionary<string, string> PartNames = new Dictionary<string, string>
        {
            { ExpansionIds.PartBlade, "锋利刀具" },
            { ExpansionIds.PartRestraint, "拘束配件" },
            { ExpansionIds.PartRope, "绳索" },
            { ExpansionIds.PartWood, "木制配件" },
            { ExpansionIds.PartMetal, "金属配件" },
            { ExpansionIds.PartSmart, "智能模块" },
            { ExpansionIds.PartUniversal, "万用配件" }
        };

        // ================================================================ 配方

        private sealed class ForgeRecipe
        {
            internal readonly string Input;
            internal readonly int Count;
            internal readonly string Output;

            internal ForgeRecipe(string input, int count, string output)
            {
                Input = input;
                Count = count;
                Output = output;
            }
        }

        private static readonly ForgeRecipe[] ForgeRecipes =
        {
            new ForgeRecipe("common_ore", 1, ExpansionIds.PartBlade),
            new ForgeRecipe("scrap_metal", 2, ExpansionIds.PartBlade),
            new ForgeRecipe("wire", 2, ExpansionIds.PartRestraint),
            new ForgeRecipe("kotton_fabric", 1, ExpansionIds.PartRope),
            new ForgeRecipe(ExpansionIds.WoodId, 2, ExpansionIds.PartWood),
            new ForgeRecipe("metal_ingot", 1, ExpansionIds.PartMetal),
            new ForgeRecipe("printer_plastic", 6, ExpansionIds.PartUniversal),
            new ForgeRecipe("common_electronic", 3, ExpansionIds.PartSmart)
        };

        private sealed class AssemblyRecipe
        {
            internal readonly string Name;
            internal readonly string A;
            internal readonly string B;
            internal readonly string Output;

            internal AssemblyRecipe(string name, string a, string b, string output)
            {
                Name = name;
                A = a;
                B = b;
                Output = output;
            }
        }

        private static readonly AssemblyRecipe[] AssemblyRecipes =
        {
            new AssemblyRecipe("断头台", ExpansionIds.PartBlade, ExpansionIds.PartWood, ExpansionIds.DevGuillotine),
            new AssemblyRecipe("绞刑台", ExpansionIds.PartRope, ExpansionIds.PartWood, ExpansionIds.DevGallows),
            new AssemblyRecipe("铁处女", ExpansionIds.PartBlade, ExpansionIds.PartMetal, ExpansionIds.DevIronMaiden),
            new AssemblyRecipe("舞台玩偶装置", ExpansionIds.PartRope, ExpansionIds.PartSmart, ExpansionIds.DevStageDoll),
            new AssemblyRecipe("火刑柱", ExpansionIds.PartWood, ExpansionIds.PartWood, ExpansionIds.DevPyre),
            new AssemblyRecipe("电椅", ExpansionIds.PartRestraint, ExpansionIds.PartSmart, ExpansionIds.DevElectricChair),
            new AssemblyRecipe("十字架", ExpansionIds.PartWood, ExpansionIds.PartUniversal, ExpansionIds.DevCross),
            new AssemblyRecipe("射靶装置", ExpansionIds.PartRestraint, ExpansionIds.PartWood, ExpansionIds.DevTarget),
            new AssemblyRecipe("机枪装置", ExpansionIds.PartSmart, ExpansionIds.PartUniversal, ExpansionIds.DevMg),
            new AssemblyRecipe("巨大水缸", ExpansionIds.PartRestraint, ExpansionIds.PartMetal, ExpansionIds.DevVat),
            new AssemblyRecipe("落石沙漏", ExpansionIds.PartMetal, ExpansionIds.PartUniversal, ExpansionIds.DevHourglass)
        };

        // ================================================================ 耗电升级

        internal static int GetPowerUpgrade(GameItem machine)
        {
            if (machine == null)
            {
                return 0;
            }
            return Mathf.Clamp(machine.GetTagReadonly(PowerUpgradeTag).GetInt(), 0, MaxPowerUpgrade);
        }

        /// <summary>只有组装器能靠电子元件降耗；锻造器耗电固定 2，输入槽本来就能放电子元件。</summary>
        internal static bool IsUpgradable(GameItem machine)
        {
            return machine != null && machine.identifier == ExpansionIds.AssemblerId;
        }

        internal static bool CanUpgradePower(GameItem machine)
        {
            return IsUpgradable(machine) && GeneralHelper.IsItemOwned(machine) && GetPowerUpgrade(machine) < MaxPowerUpgrade;
        }

        /// <summary>拖入一份电子元件：耗电等级 +1（最多 4 级），并消耗掉这份材料。</summary>
        internal static void UpgradePower(GameItem machine, GameItem material)
        {
            if (!CanUpgradePower(machine) || material == null || material.unitCount <= 0)
            {
                return;
            }
            int level = GetPowerUpgrade(machine);
            machine.ModifyTag(PowerUpgradeTag, state => state.Enable().SetInt(level + 1));
            machine.unitValue += material.unitValue;
            StartingPerkContent.ConsumeUpgradeMaterial(material);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play("interface_click");
            }
            machine.ModifyTag("machinery_drawn_power", state => state.SetInt(AssemblerCost(machine)));
            StoryKit.Notify("耗电升级：" + (level + 1) + "/" + MaxPowerUpgrade);
            StoryKit.Log("[拓展] 组装器耗电升级到 " + (level + 1) + " 级。");
        }

        /// <summary>纯电池供电：和制瓶机等原版电池机器一样，只认电池槽里的电。</summary>
        private static bool CanUsePower(GameSlotInventory power, int cost)
        {
            return power != null
                   && power.childItem != null
                   && PowerHelper.CanDrawPowerSource(power.childItem, cost);
        }

        private static void ConsumePower(GameSlotInventory power, int cost)
        {
            if (power != null && power.childItem != null && PowerHelper.CanDrawPowerSource(power.childItem, cost))
            {
                PowerHelper.DrawPowerSource(power.childItem, cost);
            }
        }

        private static int AssemblerCost(GameItem machine)
        {
            return Mathf.Max(1, AssemblerPowerPerRun - GetPowerUpgrade(machine));
        }

        // ================================================================ 锻造器

        internal static GameItem CreateForge()
        {
            GameSlotInventory power = new GameSlotInventory();
            GameGridInventory input = new GameGridInventory(9, 6);
            GameGridInventory output = new GameGridInventory(9, 6);
            MachineryButton button = new MachineryButton("锻造");
            MachineryText status = new MachineryText("放入原料后点击锻造", 6, HorizontalAlignmentOptions.Center, false);
            MachineryStack controls = MachineryStack.Vertical(button, status);

            PixelWindow window = MachineHelper.CreateMachineryWindow(true,
                MachineHelper.PowerPanel(power),
                MachineHelper.Panel("原料", input, "input"),
                MachineHelper.Panel("产出", output, "output"),
                MachineHelper.Panel("控制", controls, "control"));

            GameItem machine = ItemDirectory.CreateEmptyItem()
                .SetContentWindow(window)
                .SetSpriteAndShapeFromMod(ModEntry.ModId, "art_forge");
            machine.name = "锻造器";
            machine.shortDescription =
                "放入材料并点击按钮。每次锻造消耗 2 电量，会尝试锻造所有可用的材料。";
            machine.SetValue(300L);
            machine.SetShape(new GridShapeBuilder().SetDataFill(3, 3));
            AudioHelper.InitMetalMachine(machine);
            machine.SetGameItemType("MACHINE");
            MachineHelper.SetupBatterySlot(power, machine); // 纯电池供电
            MachineryHelper.InitMachinery(machine, ForgePowerPerCraft);

            input.mayInventoryAddItemFunc = (GameItem item, GameInventory _) => IsForgeInput(item.identifier);
            LockOutput(output);

            button.SetCallback(() => SafeInvoke("锻造器按钮", () => RunForge(machine, power, input, output)));
            machine.onActivateSlotItemFunc = (GameItem m, GameInventory _, SlotMarker _) =>
                SafeInvoke("锻造器启动", () => RunForge(m, power, input, output));
            machine.mayActivateSlotItemFunc = (GameItem m, GameInventory _, SlotMarker _) => GeneralHelper.IsItemOwned(m);
            string lastStatus = null;
            machine.onOneSecondItemFunc = (GameItem _, GameInventory _, SlotMarker _) =>
                SetStatus(status, ref lastStatus, UpdateForgeStatus(power, input));

            return machine;
        }

        private static string UpdateForgeStatus(GameSlotInventory power, GameGridInventory input)
        {
            int cost = ForgePowerPerCraft;
            if (!CanUsePower(power, cost))
            {
                return "电量不足（每件 " + cost + " 电量）";
            }
            return HasAnyForgeInput(input) ? "可以锻造（每件 " + cost + " 电量）" : "放入原料后点击锻造";
        }

        private static bool IsForgeInput(string identifier)
        {
            for (int i = 0; i < ForgeRecipes.Length; i++)
            {
                if (ForgeRecipes[i].Input == identifier)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool HasAnyForgeInput(GameGridInventory input)
        {
            for (int i = 0; i < ForgeRecipes.Length; i++)
            {
                ForgeRecipe recipe = ForgeRecipes[i];
                for (int j = 0; j < input.childItems.Count; j++)
                {
                    GameItem item = input.childItems[j];
                    if (item != null && item.identifier == recipe.Input && item.unitCount >= recipe.Count)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static int CountUnits(GameGridInventory inventory, string identifier)
        {
            int count = 0;
            for (int i = 0; i < inventory.childItems.Count; i++)
            {
                GameItem item = inventory.childItems[i];
                if (item != null && item.identifier == identifier)
                {
                    count += item.unitCount;
                }
            }
            return count;
        }

        /// <summary>反复执行所有可执行的配方，直到材料不足 / 电量不足 / 产出放不下。</summary>
        private static void RunForge(GameItem machine, GameSlotInventory power, GameGridInventory input, GameGridInventory output)
        {
            int crafted = 0;
            GameItem sample = null;
            string sampleId = null;
            try
            {
                while (true)
                {
                    int cost = ForgePowerPerCraft;
                    if (!CanUsePower(power, cost))
                    {
                        break;
                    }
                    ForgeRecipe ready = null;
                    for (int i = 0; i < ForgeRecipes.Length; i++)
                    {
                        if (CountUnits(input, ForgeRecipes[i].Input) >= ForgeRecipes[i].Count)
                        {
                            ready = ForgeRecipes[i];
                            break;
                        }
                    }
                    if (ready == null)
                    {
                        break;
                    }

                    // 同一批产出复用同一个样品试放，避免每件都克隆一次模板。
                    if (sample == null || sampleId != ready.Output)
                    {
                        if (sample != null)
                        {
                            sample.Destroy();
                        }
                        sample = DirectoryMaster.Item(ready.Output);
                        sampleId = ready.Output;
                    }
                    if (!CanAcceptOutput(output, sample))
                    {
                        break;
                    }

                    ConsumePower(power, cost);
                    TakeUnits(input, ready.Input, ready.Count);
                    AddToOutput(output, DirectoryMaster.Item(ready.Output));
                    crafted++;
                }
            }
            finally
            {
                if (sample != null)
                {
                    sample.Destroy();
                }
            }
            if (crafted > 0)
            {
                // 原版 MachineHelper.OnMachineActioned 要求第二参数（模块格）非空，
                // 本机没有模块格，传 null 会在 foreach (moduleGrid.childItems) 抛
                // NullReferenceException，异常从按钮回调逃出、跳过后面的 Deselect/Defocus，
                // 按钮就卡在「按下」外观。这里没有模块可联动，直接跳过。
                PlayCraftSound();
            }
            StoryKit.Log("[拓展] 锻造器按下一次：产出 " + crafted + " 件。");
        }

        // ================================================================ 组装器

        internal static GameItem CreateAssembler()
        {
            GameSlotInventory power = new GameSlotInventory();
            GameGridInventory input = new GameGridInventory(9, 6);
            GameGridInventory output = new GameGridInventory(9, 6);
            MachineryButton config = new MachineryButton("选择装置");
            MachineryText target = new MachineryText("当前装置：断头台", 6, HorizontalAlignmentOptions.Center, false);
            MachineryText status = new MachineryText("放入配件，过夜自动组装", 6, HorizontalAlignmentOptions.Center, false);
            int[] selected = { 0 };
            MachineryStack controls = MachineryStack.Vertical(config, target, status);

            MachineryStack pickerStack = MachineryStack.Vertical();
            MachineryPanel pickerPanel = MachineHelper.Panel("装置列表", pickerStack, "picker");

            PixelWindow window = MachineHelper.CreateMachineryWindow(true,
                MachineHelper.PowerPanel(power),
                MachineHelper.Panel("配件", input, "input"),
                MachineHelper.Panel("产出", output, "output"),
                MachineHelper.Panel("控制", controls, "control"),
                pickerPanel);

            GameItem machine = ItemDirectory.CreateEmptyItem()
                .SetContentWindow(window)
                .SetSpriteAndShapeFromMod(ModEntry.ModId, "art_assembler");
            machine.name = "组装器";
            machine.shortDescription =
                "放入配件并选择装置，过夜时自动运行。每次消耗 8 电量，会尝试组装所有可用的材料；" +
                "把电子元件拖到机器上可以升级，每级减少 1 点电量消耗，最多 4 级。";
            machine.SetValue(300L);
            machine.SetShape(new GridShapeBuilder().SetDataFill(3, 3));
            AudioHelper.InitMetalMachine(machine);
            machine.SetGameItemType("MACHINE");
            MachineHelper.SetupBatterySlot(power, machine);
            MachineryHelper.InitMachinery(machine, AssemblerPowerPerRun);

            input.mayInventoryAddItemFunc = (GameItem item, GameInventory _) => IsAssemblyPart(item.identifier);
            LockOutput(output);

            Action<int> choose = index =>
            {
                selected[0] = index;
                AssemblyRecipe picked = AssemblyRecipes[index];
                // 存产物 identifier 而不是下标：以后往表里插配方也不会让老存档的「当前装置」错位。
                machine.ModifyTag(SelectedTag, s => s.Enable().SetString(picked.Output));
                target.SetText("当前装置：" + picked.Name);
            };
            choose(ReadSelectedIndex(machine));

            // 面板是否展开要在按钮回调之前声明（闭包捕获）。
            bool pickerOpen = false;
            MachineryButton[] entries = new MachineryButton[AssemblyRecipes.Length];
            for (int i = 0; i < AssemblyRecipes.Length; i++)
            {
                int index = i;
                entries[i] = new MachineryButton(RecipeLabel(index, null), () => SafeInvoke("选择装置", () =>
                {
                    choose(index);
                    pickerOpen = false;
                    pickerPanel.SetHidden(true);
                    window.Validate();
                }));
                pickerStack.Add(entries[i]);
            }

            // 每次展开都重算 ※：需求在拨打 1208 点 B 时才落档，机器造好时可能还是空的。
            Action refreshPicker = () =>
            {
                string[] demand = PendingDemandTags();
                for (int i = 0; i < entries.Length; i++)
                {
                    entries[i].SetText(RecipeLabel(i, demand));
                }
            };

            Action togglePicker = () =>
            {
                pickerOpen = !pickerOpen;
                if (pickerOpen)
                {
                    refreshPicker();
                }
                pickerPanel.SetHidden(!pickerOpen);
                window.Validate();
            };
            config.SetCallback(() => SafeInvoke("装置列表", togglePicker));
            pickerPanel.SetHidden(true);

            machine.mayActivateSlotItemFunc = (GameItem m, GameInventory _, SlotMarker _) => GeneralHelper.IsItemOwned(m);
            string lastStatus = null;
            machine.onOneSecondItemFunc = (GameItem m, GameInventory _, SlotMarker _) =>
            {
                SettleIfNewDay(m, power, input, output, selected[0]);
                SetStatus(status, ref lastStatus, UpdateAssemblerStatus(m, power, input, selected[0]));
            };

            return machine;
        }

        private static string UpdateAssemblerStatus(GameItem machine, GameSlotInventory power, GameGridInventory input, int index)
        {
            AssemblyRecipe recipe = AssemblyRecipes[index];
            string parts = RecipeParts(recipe);
            int max = MaxAssemblable(input, recipe);
            if (max <= 0)
            {
                return "配件不足：需要 " + parts;
            }
            return "过夜可组装 " + max + " 件（每夜 " + AssemblerCost(machine) + " 电量）· 需要 " + parts;
        }

        private static string RecipeParts(AssemblyRecipe recipe)
        {
            PartName(recipe.A, out string a);
            PartName(recipe.B, out string b);
            return recipe.A == recipe.B ? a + " ×2" : a + " + " + b;
        }

        /// <summary>选择界面按钮文字：断头台（锋利刀具+木制配件）；命中鉴赏家需求时前缀【荐】。</summary>
        private static string RecipeLabel(int index, string[] demand)
        {
            AssemblyRecipe recipe = AssemblyRecipes[index];
            PartName(recipe.A, out string a);
            PartName(recipe.B, out string b);
            string parts = recipe.A == recipe.B ? a + "×2" : a + "+" + b;
            string label = recipe.Name + "（" + parts + "）";
            return MatchesDemand(recipe.Output, demand) ? "【荐】" + label : label;
        }

        /// <summary>这台装置的标签是否覆盖需求的全部标签（和 Demand.Matches 的 AND 语义一致）。</summary>
        private static bool MatchesDemand(string output, string[] tags)
        {
            if (tags == null || tags.Length == 0)
            {
                return false;
            }
            for (int i = 0; i < tags.Length; i++)
            {
                string[] devices;
                if (!ExpansionIds.DemandPools.TryGetValue(tags[i], out devices) || Array.IndexOf(devices, output) < 0)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>还没到访的鉴赏家要的那份标签；没有在等的顾客时返回 null。</summary>
        private static string[] PendingDemandTags()
        {
            string[] pending = ExpansionPhone.AwaitedDemandTags();
            if (pending != null)
            {
                return pending;
            }
            // 预约单已被到访的顾客取走：人在店里时仍按他这一份标 ※。
            return ExpansionClients.SpecialClientToday() ? ExpansionPhone.StoredDemandTags() : null;
        }

        private static void PartName(string identifier, out string name)
        {
            if (!PartNames.TryGetValue(identifier, out name))
            {
                name = identifier;
            }
        }

        private static bool IsAssemblyPart(string identifier)
        {
            for (int i = 0; i < AssemblyRecipes.Length; i++)
            {
                if (AssemblyRecipes[i].A == identifier || AssemblyRecipes[i].B == identifier)
                {
                    return true;
                }
            }
            return false;
        }

        private static int RecipeIndexByOutput(string output)
        {
            if (string.IsNullOrEmpty(output))
            {
                return -1;
            }
            for (int i = 0; i < AssemblyRecipes.Length; i++)
            {
                if (AssemblyRecipes[i].Output == output)
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>「当前装置」现在存产物 identifier；老存档存的是下标，读不到就按旧下标解读。</summary>
        private static int ReadSelectedIndex(GameItem machine)
        {
            string saved = machine.GetTagReadonly(SelectedTag).GetString();
            int byId = RecipeIndexByOutput(saved);
            if (byId >= 0)
            {
                return byId;
            }
            int legacy = machine.GetTagReadonly(SelectedTag).GetInt();
            return legacy >= 0 && legacy < AssemblyRecipes.Length ? legacy : 0;
        }

        private static int MaxAssemblable(GameGridInventory input, AssemblyRecipe recipe)
        {
            int countA = 0;
            int countB = 0;
            foreach (GameItem item in input.childItems)
            {
                if (item == null)
                {
                    continue;
                }
                if (item.identifier == recipe.A)
                {
                    countA += item.unitCount;
                }
                if (item.identifier == recipe.B)
                {
                    countB += item.unitCount;
                }
            }
            if (recipe.A == recipe.B)
            {
                // 同一件物品同时命中 A、B 两条分支，countA 和 countB 各自都是「木材总数」，
                // 直接相加再除 2 会把总量算成两倍。
                return countA / 2;
            }
            return Math.Min(countA, countB);
        }

        /// <summary>跨天时结算一次：组装所有能做出来的装置，只扣一次电。</summary>
        private static void SettleIfNewDay(GameItem machine, GameSlotInventory power, GameGridInventory input,
            GameGridInventory output, int index)
        {
            int today = StoryProgress.Day;
            int last = machine.GetTagReadonly(SettleDayTag).GetInt();
            if (last <= 0)
            {
                // 第一次见到这台机器时按「昨天」算，避免放好配件的当晚白等一夜。
                last = today - 1;
            }
            if (today == last)
            {
                return;
            }
            AssemblyRecipe recipe = AssemblyRecipes[index];
            int cost = AssemblerCost(machine);
            int max = MaxAssemblable(input, recipe);
            if (max <= 0)
            {
                machine.ModifyTag(SettleDayTag, s => s.Enable().SetInt(today));
                return;
            }
            if (!CanUsePower(power, cost))
            {
                // 电量不足不写日期：补上电池后当天仍能补结算（只记日志，不弹提示）。
                StoryKit.Log("[拓展] 组装器过夜结算失败：电量不足。");
                return;
            }
            machine.ModifyTag(SettleDayTag, s => s.Enable().SetInt(today));

            int crafted = 0;
            GameItem sample = DirectoryMaster.Item(recipe.Output);
            try
            {
                for (int i = 0; i < max; i++)
                {
                    if (!CanAcceptOutput(output, sample))
                    {
                        break;
                    }
                    if (recipe.A == recipe.B)
                    {
                        TakeUnits(input, recipe.A, 2);
                    }
                    else
                    {
                        TakeUnits(input, recipe.A, 1);
                        TakeUnits(input, recipe.B, 1);
                    }
                    AddToOutput(output, DirectoryMaster.Item(recipe.Output));
                    crafted++;
                }
            }
            finally
            {
                sample.Destroy();
            }
            if (crafted <= 0)
            {
                return;
            }
            ConsumePower(power, cost);
            // 同上：没有模块格，OnMachineActioned(machine, null) 会空引用。
            StoryKit.Log("[拓展] 组装器过夜产出 " + crafted + " 件「" + recipe.Name + "」。");
        }

        // ================================================================ 工具

        private static void SetStatus(MachineryText status, ref string last, string text)
        {
            if (text == last)
            {
                return;
            }
            last = text;
            status.SetText(text);
        }

        /// <summary>产出槽不接受玩家主动放入，只在机器结算时临时放开（与游戏熔炉相同做法）。</summary>
        private static void LockOutput(GameGridInventory output)
        {
            output.mayInventoryAddItemFunc = (GameItem _, GameInventory _) => false;
        }

        /// <summary>产出槽被锁时 CanAccept 会永远返回 false，检查前临时放开。</summary>
        private static bool CanAcceptOutput(GameGridInventory output, GameItem item)
        {
            output.mayInventoryAddItemFunc = (GameItem _, GameInventory _) => true;
            try
            {
                return GraphUtils.CanAccept(output, item);
            }
            finally
            {
                LockOutput(output);
            }
        }

        private static void AddToOutput(GameGridInventory output, GameItem item)
        {
            output.mayInventoryAddItemFunc = (GameItem _, GameInventory _) => true;
            try
            {
                GraphUtils.EmporiumTryAdd(output, item);
            }
            finally
            {
                LockOutput(output);
            }
        }

        private static void TakeUnits(GameGridInventory input, string id, int count)
        {
            // 倒序遍历 + 元素删自己：Destroy 会把物品移出 childItems，正序会跳过下一件。
            for (int i = input.childItems.Count - 1; i >= 0 && count > 0; i--)
            {
                GameItem item = input.childItems[i];
                if (item == null || item.identifier != id)
                {
                    continue;
                }
                int take = Math.Min(count, item.unitCount);
                item.unitCount -= take;
                count -= take;
                if (item.unitCount <= 0)
                {
                    item.Destroy();
                }
            }
        }

        /// <summary>
        /// 按钮/物品回调里任何异常都不能逃出去：SelectableElementHandler 在
        /// OnEventRelease 里调用回调，异常会跳过后面的 Deselect / Defocus，
        /// 按钮就永久卡在「按下」外观，要再点一次才弹回来。
        /// </summary>
        private static void SafeInvoke(string what, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                StoryKit.Log("[拓展] " + what + " 出错（已忽略，界面状态已复位）：" + ex);
            }
        }

        /// <summary>锻造真的出了东西才响一声（没产出、没电、放不下都不响）。</summary>
        private static void PlayCraftSound()
        {
            if (AudioManager.Exists)
            {
                AudioManager.Instance.Play3("WELD");
            }
        }
    }
}
