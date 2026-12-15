using DG.Tweening;
using JudgmentTileColor.Settings;
using JudgmentTileColor.Src.Types;
using System.Collections.Generic;
using UnityEngine;

namespace JudgmentTileColor.Judgment
{
    internal static class JudgmentTileRuntime
    {
        private readonly struct JudgedTile
        {
            internal readonly Color Color;
            internal readonly Color OriginalColor;
            internal readonly float OriginalOpacity;

            internal JudgedTile(Color color, Color originalColor, float originalOpacity)
            {
                Color = color;
                OriginalColor = originalColor;
                OriginalOpacity = originalOpacity;
            }
        }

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

            if (!JudgedTiles.TryGetValue(floor, out JudgedTile previous))
            {
                Color originalColor = floor.floorRenderer != null
                    ? floor.floorRenderer.color
                    : floor.legacyFloorSpriteRenderer.color;
                previous = new JudgedTile(color, originalColor, floor.opacity);
                StopTrackAnimation(floor);
            }

            JudgedTiles[floor] = new JudgedTile(color, previous.OriginalColor, previous.OriginalOpacity);
            SetOpacity(floor, 1f);
            ApplyColor(floor, color);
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
            }
        }

        internal static void ClearState()
        {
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
