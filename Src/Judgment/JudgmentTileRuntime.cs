using DG.Tweening;
using JudgmentTileColor.Settings;
using JudgmentTileColor.Src.Types;
using System.Collections.Generic;
using UnityEngine;

namespace JudgmentTileColor.Judgment
{
    internal static class JudgmentTileRuntime
    {
        private sealed class JudgedTile
        {
            internal Color Color;
            internal readonly Color OriginalColor;
            internal readonly float OriginalOpacity;
            private readonly Renderer neonRenderer;
            private readonly MaterialPropertyBlock originalProperties;
            private readonly SpriteRenderer glow;
            private readonly Color originalGlowColor;
            private readonly bool originalGlowActive;

            internal JudgedTile(scrFloor floor)
            {
                OriginalColor = floor.floorRenderer != null
                    ? floor.floorRenderer.color
                    : floor.legacyFloorSpriteRenderer.color;
                OriginalOpacity = floor.opacity;

                if (floor.floorRenderer is FloorMeshRenderer mesh && mesh != null
                    && mesh.floorMesh != null && !mesh.floorMesh._isSprite
                    && mesh.renderer != null && mesh.material != null
                    && mesh.material.HasProperty(MainTexture) && mesh.material.HasProperty(ShadowColor))
                {
                    RDConstants assets = ADOBase.gc;
                    if (assets != null && assets.tex_floorEdgeNeonLight != null)
                    {
                        neonRenderer = mesh.renderer;
                        originalProperties = new MaterialPropertyBlock();
                        neonRenderer.GetPropertyBlock(originalProperties);

                        // Use the game's Neon Light textures without rebuilding the floor mesh.
                        var neonProperties = new MaterialPropertyBlock();
                        neonRenderer.GetPropertyBlock(neonProperties);
                        neonProperties.SetTexture(MainTexture, assets.tex_floorEdgeNeonLight);
                        neonProperties.SetColor(ShadowColor, new Color(1f, 1f, 1f, 0.35f));
                        if (assets.tex_floorTileNone != null && mesh.material.HasProperty(TileTexture))
                            neonProperties.SetTexture(TileTexture, assets.tex_floorTileNone);
                        if (assets.tex_perlinNone != null && mesh.material.HasProperty(PerlinTexture))
                            neonProperties.SetTexture(PerlinTexture, assets.tex_perlinNone);
                        neonRenderer.SetPropertyBlock(neonProperties);
                    }
                }

                glow = floor.topGlow;
                if (glow != null)
                {
                    originalGlowColor = glow.color;
                    originalGlowActive = glow.gameObject.activeSelf;
                }
            }

            internal void ApplyGlow()
            {
                if (glow == null)
                    return;

                Color tint = Color;
                tint.a = 0.8f;
                if (glow.color != tint)
                    glow.color = tint;
                if (!glow.gameObject.activeSelf)
                    glow.gameObject.SetActive(true);
            }

            internal void RestoreGlow()
            {
                if (neonRenderer != null)
                    neonRenderer.SetPropertyBlock(originalProperties.isEmpty ? null : originalProperties);
                if (glow != null)
                {
                    glow.color = originalGlowColor;
                    glow.gameObject.SetActive(originalGlowActive);
                }
            }
        }

        private static readonly int MainTexture = Shader.PropertyToID("_MainTex");
        private static readonly int TileTexture = Shader.PropertyToID("_TileTex");
        private static readonly int PerlinTexture = Shader.PropertyToID("_PerlinTex");
        private static readonly int ShadowColor = Shader.PropertyToID("_ShadowColor");

        private static readonly Dictionary<scrFloor, JudgedTile> JudgedTiles =
            new Dictionary<scrFloor, JudgedTile>();

        private static readonly TweenType[] TrackAnimationTweens =
        {
            TweenType.Position, TweenType.PositionX, TweenType.PositionY,
            TweenType.Rotation, TweenType.Scale, TweenType.ScaleX, TweenType.ScaleY,
            TweenType.Opacity
        };

        internal static void RecordJudgment(scrFloor floor)
        {
            if (floor == null || floor.isFake || !floor.isLandable
                || (floor.floorRenderer == null && floor.legacyFloorSpriteRenderer == null))
            {
                return;
            }

            Color color;
            if (!TryGetJudgmentColor(floor.grade, out color))
            {
                return;
            }

            if (!JudgedTiles.TryGetValue(floor, out JudgedTile tile))
            {
                tile = new JudgedTile(floor);
                JudgedTiles.Add(floor, tile);
                StopTrackAnimation(floor);
            }

            tile.Color = color;
            SetOpacity(floor, 1f);
            ApplyColor(floor, color);
            tile.ApplyGlow();
        }

        internal static bool HasJudgmentColor(scrFloor floor)
        {
            return floor != null && JudgedTiles.ContainsKey(floor);
        }

        internal static void Reapply(scrFloor floor)
        {
            if (floor == null)
            {
                return;
            }

            if (JudgedTiles.TryGetValue(floor, out JudgedTile tile))
            {
                if (floor.opacity != 1f)
                {
                    SetOpacity(floor, 1f);
                }

                ApplyColor(floor, tile.Color);
                tile.ApplyGlow();
            }
        }

        internal static void ClearState()
        {
            foreach (var tile in JudgedTiles.Values)
                tile.RestoreGlow();

            JudgedTiles.Clear();
        }

        internal static void ClearAndRestoreTrackColors()
        {
            foreach (var entry in JudgedTiles)
            {
                if (entry.Key != null)
                {
                    SetOpacity(entry.Key, entry.Value.OriginalOpacity);
                    ApplyColor(entry.Key, entry.Value.OriginalColor);
                }
            }

            ClearState();
        }

        private static void StopTrackAnimation(scrFloor floor)
        {
            foreach (TweenType type in TrackAnimationTweens)
            {
                if (floor.moveTweens != null && floor.moveTweens.TryGetValue(type, out Tween tween))
                {
                    tween?.Kill(complete: false);
                    floor.moveTweens.Remove(type);
                }
            }

            // A track animation can reach zero scale before the player lands.
            Vector3 scale = floor.transform.localScale;
            if (Mathf.Approximately(scale.x, 0f) || Mathf.Approximately(scale.y, 0f))
            {
                floor.transform.localScale = floor.startScale;
            }
        }

        private static void SetOpacity(scrFloor floor, float opacity)
        {
            floor.opacity = opacity;
            if (floor.floorRenderer != null && floor.floorRenderer.material != null)
            {
                floor.floorRenderer.material.SetFloat(scrFloor.ShaderProperty_Alpha, opacity);
            }
        }

        private static void ApplyColor(scrFloor floor, Color color)
        {
            if (floor.floorRenderer != null)
            {
                floor.SetTileColor(color);
            }
            else if (floor.legacyFloorSpriteRenderer != null)
            {
                floor.legacyFloorSpriteRenderer.color = color;
            }
        }

        private static bool TryGetJudgmentColor(HitMargin margin, out Color color)
        {
            HitMarginOption? option = margin switch
            {
                HitMargin.TooEarly => HitMarginOption.TooEarly,
                HitMargin.VeryEarly => HitMarginOption.VeryEarly,
                HitMargin.EarlyPerfect => HitMarginOption.EarlyPerfect,
                HitMargin.PerfectMinus => HitMarginOption.PerfectMinus,
                HitMargin.XPerfect => HitMarginOption.XPerfect,
                HitMargin.PerfectPlus => HitMarginOption.PerfectPlus,
                HitMargin.LatePerfect => HitMarginOption.LatePerfect,
                HitMargin.VeryLate => HitMarginOption.VeryLate,
                HitMargin.TooLate => HitMarginOption.TooLate,
                _ => null
            };

            if (option.HasValue)
            {
                foreach (var rule in SettingsController.Settings.JudgmentRules)
                {
                    if (rule.Option == option.Value && SettingsController.TryParseHex(rule.Hex, out color))
                        return true;
                }
            }

            color = default;
            return false;
        }
    }
}
