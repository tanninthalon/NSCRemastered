using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace NSC.UI.Dialogue
{
    public enum DialogueFormatTokenType
    {
        Text,
        Pause,
        Clear,
        Close,
        NewLine,
        SetAnimationMode,
        SetSpeed
    }

    public sealed class DialogueFormatToken
    {
        public DialogueFormatTokenType Type { get; private set; }
        public string Text { get; private set; }
        public float FloatValue { get; private set; }
        public DialogueAnimationMode AnimationMode { get; private set; }

        private DialogueFormatToken() { }

        public static DialogueFormatToken TextToken(string text)
        {
            return new DialogueFormatToken { Type = DialogueFormatTokenType.Text, Text = text };
        }

        public static DialogueFormatToken PauseToken(float duration)
        {
            return new DialogueFormatToken { Type = DialogueFormatTokenType.Pause, FloatValue = duration };
        }

        public static DialogueFormatToken ClearToken()
        {
            return new DialogueFormatToken { Type = DialogueFormatTokenType.Clear };
        }

        public static DialogueFormatToken NewLineToken()
        {
            return new DialogueFormatToken { Type = DialogueFormatTokenType.NewLine };
        }

        public static DialogueFormatToken CloseToken()
        {
            return new DialogueFormatToken { Type = DialogueFormatTokenType.Close };
        }

        public static DialogueFormatToken AnimationModeToken(DialogueAnimationMode mode)
        {
            return new DialogueFormatToken
            {
                Type = DialogueFormatTokenType.SetAnimationMode,
                AnimationMode = mode
            };
        }

        public static DialogueFormatToken SpeedToken(float speed)
        {
            return new DialogueFormatToken { Type = DialogueFormatTokenType.SetSpeed, FloatValue = speed };
        }
    }

    public static class DialogueFormatParser
    {
        public static List<DialogueFormatToken> Parse(string formattedText)
        {
            var tokens = new List<DialogueFormatToken>();
            if (string.IsNullOrEmpty(formattedText))
                return tokens;

            var builder = new StringBuilder();
            bool isEscaped = false;

            for (int i = 0; i < formattedText.Length; i++)
            {
                char c = formattedText[i];

                if (isEscaped)
                {
                    builder.Append(c);
                    isEscaped = false;
                    continue;
                }

                if (c == '\\')
                {
                    isEscaped = true;
                    continue;
                }

                if (TryParseCommand(formattedText, ref i, c, tokens, builder))
                    continue;

                builder.Append(c);
            }

            FlushText(tokens, builder);
            return tokens;
        }

        private static bool TryParseCommand(
            string formattedText,
            ref int index,
            char currentChar,
            List<DialogueFormatToken> tokens,
            StringBuilder builder)
        {
            switch (currentChar)
            {
                case '#':
                    FlushText(tokens, builder);
                    if (TryParseFloatCommand(formattedText, ref index, out float pauseSeconds))
                    {
                        tokens.Add(DialogueFormatToken.PauseToken(Mathf.Max(0f, pauseSeconds)));
                    }
                    else
                    {
                        builder.Append(currentChar);
                    }
                    return true;

                case '$':
                    FlushText(tokens, builder);
                    tokens.Add(DialogueFormatToken.ClearToken());
                    return true;

                case '%':
                    FlushText(tokens, builder);
                    tokens.Add(DialogueFormatToken.NewLineToken());
                    return true;

                case '*':
                    FlushText(tokens, builder);
                    tokens.Add(DialogueFormatToken.CloseToken());
                    return true;

                case '@':
                    FlushText(tokens, builder);
                    tokens.Add(DialogueFormatToken.AnimationModeToken(DialogueAnimationMode.LetterByLetter));
                    return true;

                case '!':
                    FlushText(tokens, builder);
                    tokens.Add(DialogueFormatToken.AnimationModeToken(DialogueAnimationMode.WordByWord));
                    return true;

                case '>':
                    FlushText(tokens, builder);
                    tokens.Add(DialogueFormatToken.AnimationModeToken(DialogueAnimationMode.Instant));
                    return true;

                case '^':
                    FlushText(tokens, builder);
                    if (TryParseFloatCommand(formattedText, ref index, out float speed))
                    {
                        tokens.Add(DialogueFormatToken.SpeedToken(speed));
                    }
                    else
                    {
                        builder.Append(currentChar);
                    }
                    return true;
            }

            return false;
        }

        private static bool TryParseFloatCommand(string formattedText, ref int index, out float value)
        {
            value = 0f;

            if (index + 1 >= formattedText.Length || formattedText[index + 1] != '(')
                return false;

            int start = index + 2;
            int end = formattedText.IndexOf(')', start);
            if (end < 0)
                return false;

            string rawValue = formattedText.Substring(start, end - start);
            if (!float.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return false;

            index = end;
            return true;
        }

        private static void FlushText(List<DialogueFormatToken> tokens, StringBuilder builder)
        {
            if (builder.Length == 0)
                return;

            tokens.Add(DialogueFormatToken.TextToken(builder.ToString()));
            builder.Clear();
        }
    }
}
