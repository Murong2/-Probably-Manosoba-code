using TMPro;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 玩家真的开枪打死 / 逮捕了模组角色之后，在界面上方显示一句剧情终止提示。
    /// 只在事件发生后出现，不再提前常驻。
    /// </summary>
    internal static class HintBanner
    {
        private const string HintText = "你背叛了魔女们，这段故事到此为止了";
        private const float ShowSeconds = 5f;

        private static GameObject _banner;
        private static TextMeshProUGUI _text;
        private static float _hideAt;
        private static bool _wantShow;

        /// <summary>玩家击杀/逮捕模组角色后调用：请求显示终止提示。</summary>
        internal static void ShowStoryEnded()
        {
            _wantShow = true;
            _hideAt = Time.unscaledTime + ShowSeconds;
            Ensure();
            Apply();
        }

        internal static void Tick()
        {
            if (!_wantShow)
            {
                return;
            }
            if (!TryApply())
            {
                return; // 界面还没准备好，下一帧继续尝试。
            }
            if (Time.unscaledTime >= _hideAt)
            {
                _wantShow = false;
                if (_banner != null)
                {
                    _banner.SetActive(false);
                }
            }
        }

        private static bool TryApply()
        {
            Ensure();
            return Apply();
        }

        private static bool Apply()
        {
            if (_banner == null)
            {
                return false;
            }
            if (_text != null && _text.text != HintText)
            {
                _text.text = HintText;
            }
            if (!_banner.activeSelf)
            {
                _banner.SetActive(true);
            }
            return true;
        }

        private static void Ensure()
        {
            if (_banner != null)
            {
                return;
            }
            ReputationUIManager rep = ReputationUIManager.Instance;
            if (rep == null || rep.reputationNotifier == null)
            {
                return;
            }

            _banner = Object.Instantiate(rep.reputationNotifier, rep.reputationNotifier.transform.parent);
            _banner.name = "WitchVisitors.StoryEndedHint";
            _banner.transform.SetAsLastSibling();

            _text = _banner.GetComponentInChildren<TextMeshProUGUI>(true);
            if (_text != null)
            {
                _text.text = HintText;
                _text.color = new Color(1f, 0.78f, 0.55f, 1f);
                _text.fontSize = 18f;
            }

            RectTransform rect = _banner.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(0f, -96f);
            }

            _banner.SetActive(false);
        }
    }
}
