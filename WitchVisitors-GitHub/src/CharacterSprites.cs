using System.Collections.Generic;
using UnityEngine;

namespace WitchVisitors
{
    /// <summary>
    /// 把我们自己的立绘塞进 SpriteDict 的公开字典里。
    /// 用自定义 key（witch_xxx），不会和原版任何池子冲突；
    /// SpriteDict.InitializeDictionary 之后会重新注入一次，场景重建也不会丢。
    /// </summary>
    internal static class CharacterSprites
    {
        private const string KeyPrefix = "witch_";

        private static bool modMissingWarned;
        private static readonly HashSet<string> missingTextureWarned = new HashSet<string>();

        // 生成好的立绘缓存：SpriteDict 重建时直接复用，不再 new 新纹理（旧纹理的显存不会自动回收）。
        private static readonly Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();

        internal static string KeyOf(WitchCharacter character)
        {
            return KeyPrefix + character.Id;
        }

        internal static void EnsureInjected()
        {
            SpriteDict spriteDict = SpriteDict.Instance;
            Dictionary<string, Sprite> dict = spriteDict != null ? spriteDict.spriteDictionary : null;
            if (dict == null)
            {
                return;
            }

            LoadedMod mod = FindOurMod();
            if (mod == null)
            {
                if (!modMissingWarned)
                {
                    modMissingWarned = true;
                    ModEntry.Log.Warning("找不到自己的模组数据，立绘无法注入。");
                }
                return;
            }

            Sprite reference = FindReferenceSprite(dict);
            foreach (WitchCharacter character in WitchRoster.All)
            {
                string key = KeyOf(character);
                if (dict.ContainsKey(key))
                {
                    continue;
                }
                Sprite cached;
                if (spriteCache.TryGetValue(character.TextureKey, out cached) && cached != null)
                {
                    dict[key] = cached;
                    continue;
                }

                Texture2D texture;
                if (!mod.Textures.TryGetValue(character.TextureKey, out texture) || texture == null)
                {
                    if (missingTextureWarned.Add(character.TextureKey))
                    {
                        ModEntry.Log.Warning("找不到立绘：Textures/" + character.TextureKey + ".png");
                    }
                    continue;
                }

                Sprite sprite = BuildSprite(texture, reference);
                dict[key] = sprite;
                spriteCache[character.TextureKey] = sprite;
                ModEntry.Log.Log("立绘已载入：" + character.DisplayName + " -> " + key);
            }
        }

        private static LoadedMod FindOurMod()
        {
            List<LoadedMod> mods = ModLoader.Mods;
            if (mods == null)
            {
                return null;
            }
            for (int i = 0; i < mods.Count; i++)
            {
                LoadedMod mod = mods[i];
                if (mod != null && mod.Manifest != null && mod.Manifest.ID == ModEntry.ModId)
                {
                    return mod;
                }
            }
            return null;
        }

        /// <summary>找一张原版上身立绘当尺寸参照，用来推算 PPU 与轴心。</summary>
        private static Sprite FindReferenceSprite(Dictionary<string, Sprite> dict)
        {
            List<string> pool = SpriteDict.GetPool("femaleUpper");
            if (pool != null)
            {
                for (int i = 0; i < pool.Count; i++)
                {
                    Sprite sprite;
                    if (dict.TryGetValue(pool[i], out sprite) && sprite != null)
                    {
                        return sprite;
                    }
                }
            }

            foreach (KeyValuePair<string, Sprite> pair in dict)
            {
                if (pair.Value != null && pair.Value.rect.width > 0f)
                {
                    return pair.Value;
                }
            }
            return null;
        }

        private static Sprite BuildSprite(Texture2D source, Sprite reference)
        {
            // 旧版（0.9.34 之前）处理方式：无 mipmap + Point 过滤。
            // 不生成 mip 链，显存占用更低；清晰度交给素材本身保证。
            Texture2D texture = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, false);
            // 回到 0.9.41 的 CPU 拷贝方式：Graphics.CopyTexture 之后只要再 Apply()，
            // 就会用这张纹理为空的 CPU 数据把 GPU 内容覆盖掉，立绘变成全透明（0.9.42 的空白 bug）。
            bool copied = false;
            try
            {
                texture.SetPixels32(source.GetPixels32());
                copied = true;
            }
            catch (UnityException)
            {
                texture.SetPixels32(new Color32[source.width * source.height]);
                copied = false;
            }
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 1;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply(false, true);

            float pixelsPerUnit = 100f;
            Vector2 pivot = new Vector2(0.5f, 0f);
            if (reference != null && reference.rect.width > 0f && reference.rect.height > 0f)
            {
                // 原版立绘如果也是 4x 资源，这个比值正好是 1；否则会把我们缩放到同样的世界尺寸。
                pixelsPerUnit = reference.pixelsPerUnit * (source.width / reference.rect.width);
                pivot = new Vector2(reference.pivot.x / reference.rect.width, reference.pivot.y / reference.rect.height);
            }

            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                pivot,
                pixelsPerUnit,
                0u,
                SpriteMeshType.FullRect);
            sprite.name = "witch_portrait";
            // 原图已经被复制进 texture，释放掉那份 52MB 的原始纹理。
            if (copied)
            {
                Object.Destroy(source);
            }
            return sprite;
        }
    }
}
