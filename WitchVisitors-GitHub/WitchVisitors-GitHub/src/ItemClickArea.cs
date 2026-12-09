using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace WitchVisitors
{
    /// <summary>
    /// 原版物品底图开了 alpha 命中测试（<c>GameItemElement.background.image.alphaHitTestMinimumThreshold = 1e-5</c>，
    /// 见 <c>GameItemElement.cs:106</c>），贴图里完全透明的像素不响应点击。
    /// 组装器中间是镂空的，点中间就选不中它，也拖不起来、拖不进材料
    /// （原版取物、拖拽、放下都走 <c>RenderHandler.RaycastElement&lt;GameItemElement&gt;</c> → <c>EventSystem.RaycastAll</c>
    /// → <c>Image.IsRaycastLocationValid</c>，同一处 alpha 判定）。
    ///
    /// 这里在每次 <c>ValidateSelect</c> 之后校正阈值：把 alpha 测试关掉（0 = 不测 alpha），整块占格区域都能点中。
    /// 只对「贴图不超出占格」的物品这么做——否则可点区域会溢到相邻格子、把别人的点击抢走。
    /// 另外本拓展自己的道具（art_ 前缀）一律放开，哪怕轮廓判定因为贴图中心透明而算成镂空。
    /// 轮廓本身镂空的原版物品（监牢之物那种自定义 shape）保持原版的 1e-5。
    /// </summary>
    [HarmonyPatch(typeof(GameItemElement), "ValidateSelect")]
    internal static class ItemSolidClickAreaPatch
    {
        private const float VanillaThreshold = 1E-05f;

        /// <summary>已经打过诊断日志的 identifier，避免每秒重刷。</summary>
        private static readonly HashSet<string> Logged = new HashSet<string>();

        [HarmonyPostfix]
        private static void Postfix(GameItemElement __instance)
        {
            try
            {
                Image image = __instance.background?.image;
                if (image == null)
                {
                    return;
                }
                float wanted = IsWholeAreaClickable(__instance) ? 0f : VanillaThreshold;
                if (!Mathf.Approximately(image.alphaHitTestMinimumThreshold, wanted))
                {
                    image.alphaHitTestMinimumThreshold = wanted;
                }
                LogOnce(__instance, image, wanted);
            }
            catch (Exception ex)
            {
                StoryKit.Log("[拓展] 物品点击区域补丁失败：" + ex.Message);
            }
        }

        private static void LogOnce(GameItemElement element, Image image, float wanted)
        {
            string id = element.identifier;
            if (id == null || !IsExpansionItem(id) || Logged.Contains(id))
            {
                return;
            }
            Logged.Add(id);
            Sprite sprite = image.sprite;
            string spriteInfo = sprite == null ? "null" : ((int)sprite.rect.width + "x" + (int)sprite.rect.height);
            StoryKit.Log("[拓展] 点击区域 " + id + "：阈值=" + wanted + "，贴图=" + spriteInfo
                + "，形状=" + ShapeSize(element.modifiedShape));
        }

        private static string ShapeSize(GridShape shape)
        {
            if (shape == null)
            {
                return "null";
            }
            int filled = 0;
            for (int y = 0; y < shape.height; y++)
            {
                for (int x = 0; x < shape.width; x++)
                {
                    if (shape.GetLocal(x, y) != 0)
                    {
                        filled++;
                    }
                }
            }
            return shape.width + "x" + shape.height + "(" + filled + "/" + (shape.width * shape.height) + ")";
        }

        private static bool IsWholeAreaClickable(GameItemElement element)
        {
            GridShape shape = element.modifiedShape;
            Sprite sprite = element.background.image.sprite;
            if (shape == null || sprite == null || shape.width <= 0 || shape.height <= 0)
            {
                return false;
            }
            // 贴图不能比占格还大，否则关掉 alpha 测试会让可点区域溢到相邻格子。
            int gridSize = UISettings.current.gridSize;
            Rect rect = sprite.rect;
            if (rect.width > shape.width * gridSize + 1 || rect.height > shape.height * gridSize + 1)
            {
                return false;
            }
            return IsSolidShape(shape) || IsExpansionItem(element.identifier);
        }

        /// <summary>本拓展的道具全部用 art_ 前缀。</summary>
        private static bool IsExpansionItem(string identifier)
        {
            return identifier != null && identifier.StartsWith("art_", StringComparison.Ordinal);
        }

        /// <summary>shape 的每一格都占位（矩形实心）才算实心轮廓。</summary>
        private static bool IsSolidShape(GridShape shape)
        {
            if (shape == null || shape.width <= 0 || shape.height <= 0)
            {
                return false;
            }
            for (int y = 0; y < shape.height; y++)
            {
                for (int x = 0; x < shape.width; x++)
                {
                    if (shape.GetLocal(x, y) == 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
