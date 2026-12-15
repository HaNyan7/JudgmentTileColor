using JudgmentTileColor.Src.Types;
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityModManagerNet;

namespace JudgmentTileColor.Settings
{
    internal static class SettingsController
    {
        private sealed class RuleEditor
        {
            internal string HexInput;
            internal string MinInput;
            internal string MaxInput;
        }

        private static readonly Dictionary<JudgmentRule, RuleEditor> Editors = new();
        private static JudgmentRule expandedRule;
        private const int ChoicesPerRow = 5;

        private static readonly HitMarginOption[] Options =
            (HitMarginOption[])Enum.GetValues(typeof(HitMarginOption));

        internal static ModSettings Settings { get; private set; } = new ModSettings();

        internal static void Load(UnityModManager.ModEntry modEntry)
        {
            Settings = UnityModManager.ModSettings.Load<ModSettings>(modEntry) ?? new ModSettings();
            Settings.JudgmentRules ??= new List<JudgmentRule>();
            Settings.JudgmentRules.RemoveAll(rule => rule == null);
            Editors.Clear();
            expandedRule = null;
        }

        internal static bool Draw()
        {
            bool changed = false;

            var rules = Settings.JudgmentRules;
            int removeIndex = -1;
            JudgmentRule nextExpandedRule = expandedRule;

            GUILayout.BeginHorizontal();

            bool add = GUILayout.Button("Add Option", GUILayout.ExpandWidth(false));
            bool reset = GUILayout.Button("Reset", GUILayout.ExpandWidth(false));

            GUILayout.EndHorizontal();

            for (int i = 0; i < rules.Count; i++)
            {
                var rule = rules[i];
                var editor = GetEditor(rule);
                bool expanded = expandedRule == rule;
                string label = rule.Option.ToLabel() ?? rule.Option.ToString();

                GUILayout.BeginHorizontal();
                GUILayout.Label(i + 1 + " - Judgment: ", GUILayout.ExpandWidth(false));

                if (GUILayout.Button((expanded ? "▲ " : "▼ ") + label, GUILayout.Width(140)))
                    nextExpandedRule = expanded ? null : rule;

                editor.HexInput = GUILayout.TextField(editor.HexInput, GUILayout.Width(100));
                bool isCustom = rule.Option == HitMarginOption.Custom;
                DrawOffsetFields(rule, editor, isCustom);

                if (GUILayout.Button("제거", GUILayout.Width(60)))
                    removeIndex = i;
                GUILayout.EndHorizontal();

                HitMarginOption? selectedOption = expanded ? DrawJudgmentButtons(rule) : null;

                string hex = editor.HexInput.Trim();
                if (!TryParseHex(hex, out _))
                {
                    GUILayout.Label("#RRGGBB 형식으로 입력하세요.");
                }
                else if (!string.Equals(rule.Hex, hex, StringComparison.OrdinalIgnoreCase))
                {
                    rule.Hex = hex;
                    changed = true;
                }

                if (isCustom)
                    changed |= ApplyCustomRange(rule, editor);

                if (selectedOption.HasValue)
                {
                    rule.Option = selectedOption.Value;
                    nextExpandedRule = null;
                    changed = true;
                }
            }

            if (reset)
            {
                ResetSettings();
                return true;
            }

            if (removeIndex >= 0)
            {
                var removedRule = rules[removeIndex];
                Editors.Remove(removedRule);
                rules.RemoveAt(removeIndex);
                if (nextExpandedRule == removedRule)
                    nextExpandedRule = null;
                changed = true;
            }

            if (add)
            {
                rules.Add(new JudgmentRule());
                changed = true;
            }

            expandedRule = nextExpandedRule;
            return changed;
        }

        private static void ResetSettings()
        {
            Settings = new ModSettings();
            Editors.Clear();
            expandedRule = null;
        }

        private static HitMarginOption? DrawJudgmentButtons(JudgmentRule rule)
        {
            HitMarginOption? selected = null;
            bool wasEnabled = GUI.enabled;

            try
            {
                for (int start = 0; start < Options.Length; start += ChoicesPerRow)
                {
                    GUILayout.BeginHorizontal();
                    int end = Math.Min(start + ChoicesPerRow, Options.Length);
                    for (int i = start; i < end; i++)
                    {
                        HitMarginOption option = Options[i];
                        bool isSelected = option == rule.Option;
                        GUI.enabled = wasEnabled && !isSelected && !IsOptionTaken(option, rule);
                        string label = option.ToLabel() ?? option.ToString();
                        if (isSelected)
                            label = "✓ " + label;

                        if (GUILayout.Button(label, GUILayout.Width(100)))
                            selected = option;
                    }
                    GUILayout.EndHorizontal();
                }
            }
            finally
            {
                GUI.enabled = wasEnabled;
            }

            return selected;
        }

        private static bool IsOptionTaken(HitMarginOption option, JudgmentRule currentRule)
        {
            return option != HitMarginOption.Custom
                && Settings.JudgmentRules.Exists(rule => rule != currentRule && rule.Option == option);
        }

        private static RuleEditor GetEditor(JudgmentRule rule)
        {
            if (!Editors.TryGetValue(rule, out RuleEditor editor))
            {
                editor = new RuleEditor
                {
                    HexInput = rule.Hex ?? string.Empty,
                    MinInput = rule.MinOffsetMs.ToString(CultureInfo.InvariantCulture),
                    MaxInput = rule.MaxOffsetMs.ToString(CultureInfo.InvariantCulture)
                };
                Editors.Add(rule, editor);
            }

            return editor;
        }

        private static void DrawOffsetFields(JudgmentRule rule, RuleEditor editor, bool isCustom)
        {
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && isCustom;
            try
            {
                GUILayout.Label("최소 ms", GUILayout.ExpandWidth(false));
                string minInput = GUILayout.TextField(
                    isCustom ? editor.MinInput : rule.MinOffsetMs.ToString(CultureInfo.InvariantCulture),
                    GUILayout.Width(70));
                GUILayout.Label("최대 ms", GUILayout.ExpandWidth(false));
                string maxInput = GUILayout.TextField(
                    isCustom ? editor.MaxInput : rule.MaxOffsetMs.ToString(CultureInfo.InvariantCulture),
                    GUILayout.Width(70));

                if (GUI.enabled)
                {
                    editor.MinInput = minInput;
                    editor.MaxInput = maxInput;
                }
            }
            finally
            {
                GUI.enabled = wasEnabled;
            }
        }

        private static bool ApplyCustomRange(JudgmentRule rule, RuleEditor editor)
        {
            GUILayout.Label("커스텀 범위는 설정에 저장됩니다. 플레이 적용은 준비 중입니다.");

            if (!TryParseOffset(editor.MinInput, out float min)
                || !TryParseOffset(editor.MaxInput, out float max)
                || min >= max)
            {
                GUILayout.Label("최소 오차보다 큰 최대 오차를 입력하세요.");
                return false;
            }

            if (rule.MinOffsetMs == min && rule.MaxOffsetMs == max)
                return false;

            rule.MinOffsetMs = min;
            rule.MaxOffsetMs = max;
            return true;
        }

        internal static bool TryParseHex(string hex, out Color color)
        {
            color = default;
            return hex != null && hex.Length == 7 && hex[0] == '#'
                && ColorUtility.TryParseHtmlString(hex, out color);
        }

        private static bool TryParseOffset(string input, out float offset)
        {
            return float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out offset)
                && !float.IsNaN(offset) && !float.IsInfinity(offset);
        }
    }
}
