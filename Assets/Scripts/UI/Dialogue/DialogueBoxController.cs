using System.Collections;
using System.Collections.Generic;
using System.Text;
using System;
using TMPro;
using UnityEngine;
using NSC.UI.Popup;

namespace NSC.UI.Dialogue
{
    public class DialogueBoxController : PopupBase
    {
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI _bodyText;

        [Header("Defaults")]
        [SerializeField] private DialogueAnimationMode _defaultAnimationMode = DialogueAnimationMode.LetterByLetter;
        [SerializeField] private float _defaultAnimationStepSeconds = 0.03f;

        [Header("Typewriter Sound")]
        [Tooltip("Optional single sound played while visible characters type.")]
        [SerializeField] private AudioClip _typewriterSfx;
        [SerializeField] private AudioSource _typewriterAudioSource;
        [SerializeField] private Vector2 _typewriterPitchRange = new Vector2(0.95f, 1.05f);
        [SerializeField, Min(1)] private int _charactersPerSfx = 1;

        private Coroutine _playRoutine;
        private bool _skipRequested;
        private string _formattedText;
        private DialogueAnimationMode _currentAnimationMode;
        private float _currentAnimationStepSeconds;
        private bool _closeWhenPlaybackCompletes = true;
        private int _typedCharactersSinceSfx;

        public bool IsPlaying => _playRoutine != null;
        public event Action<DialogueBoxController> PlaybackCompleted;

        protected override void Awake()
        {
            base.Awake();
            ResetPersistentPlaybackState();
        }

        public void SetDialogue(string formattedText, bool restartIfVisible = true)
        {
            _formattedText = formattedText ?? string.Empty;

            if (IsVisible && restartIfVisible)
                BeginPlayback();
        }

        public void StopPlayback()
        {
            if (_playRoutine != null)
            {
                StopCoroutine(_playRoutine);
                _playRoutine = null;
            }

            _skipRequested = false;
        }

        public void SkipCurrentAnimation()
        {
            _skipRequested = true;
        }

        protected override void OnPopupShown()
        {
            BeginPlayback();
        }

        private void BeginPlayback()
        {
            StopPlayback();
            _playRoutine = StartCoroutine(PlayRoutine(_formattedText));
        }

        private IEnumerator PlayRoutine(string formattedText)
        {
            yield return StartCoroutine(PlayFormattedTextRoutine(formattedText));

            _playRoutine = null;
            PlaybackCompleted?.Invoke(this);

            if (_closeWhenPlaybackCompletes)
                RequestClose();
        }

        private IEnumerator PlayFormattedTextRoutine(string formattedText)
        {
            _skipRequested = false;
            _typedCharactersSinceSfx = 0;

            if (_bodyText != null)
                _bodyText.text = string.Empty;

            var visibleText = new StringBuilder();
            var tokens = DialogueFormatParser.Parse(formattedText ?? string.Empty);

            foreach (var token in tokens)
            {
                switch (token.Type)
                {
                    case DialogueFormatTokenType.Text:
                        yield return StartCoroutine(AnimateTextToken(token.Text, visibleText, _currentAnimationMode, _currentAnimationStepSeconds));
                        break;

                    case DialogueFormatTokenType.Pause:
                        if (!_skipRequested && token.FloatValue > 0f)
                            yield return new WaitForSeconds(token.FloatValue);
                        break;

                    case DialogueFormatTokenType.Clear:
                        visibleText.Clear();
                        UpdateBodyText(visibleText);
                        break;

                    case DialogueFormatTokenType.NewLine:
                        visibleText.AppendLine();
                        UpdateBodyText(visibleText);
                        break;

                    case DialogueFormatTokenType.Close:
                        RequestClose();
                        yield break;

                    case DialogueFormatTokenType.SetAnimationMode:
                        _currentAnimationMode = token.AnimationMode;
                        break;

                    case DialogueFormatTokenType.SetSpeed:
                        _currentAnimationStepSeconds = Mathf.Max(0f, token.FloatValue);
                        break;
                }
            }
        }

        private IEnumerator AnimateTextToken(
            string text,
            StringBuilder visibleText,
            DialogueAnimationMode animationMode,
            float animationStepSeconds)
        {
            if (string.IsNullOrEmpty(text))
                yield break;

            if (_skipRequested || animationMode == DialogueAnimationMode.Instant || animationStepSeconds <= 0f)
            {
                visibleText.Append(text);
                UpdateBodyText(visibleText);
                yield break;
            }

            if (animationMode == DialogueAnimationMode.WordByWord)
            {
                foreach (string wordChunk in SplitIntoWordChunks(text))
                {
                    visibleText.Append(wordChunk);
                    UpdateBodyText(visibleText);
                    TryPlayTypewriterSfx(wordChunk);

                    if (_skipRequested)
                        continue;

                    if (!string.IsNullOrWhiteSpace(wordChunk))
                        yield return new WaitForSeconds(animationStepSeconds);
                }

                yield break;
            }

            for (int i = 0; i < text.Length; i++)
            {
                visibleText.Append(text[i]);
                UpdateBodyText(visibleText);
                TryPlayTypewriterSfx(text[i]);

                if (_skipRequested)
                    continue;

                yield return new WaitForSeconds(animationStepSeconds);
            }
        }

        private IEnumerable<string> SplitIntoWordChunks(string text)
        {
            int index = 0;

            while (index < text.Length)
            {
                if (char.IsWhiteSpace(text[index]))
                {
                    int whitespaceStart = index;
                    while (index < text.Length && char.IsWhiteSpace(text[index]))
                        index++;

                    yield return text.Substring(whitespaceStart, index - whitespaceStart);
                    continue;
                }

                int wordStart = index;
                while (index < text.Length && !char.IsWhiteSpace(text[index]))
                    index++;

                int trailingWhitespaceStart = index;
                while (index < text.Length && char.IsWhiteSpace(text[index]))
                    index++;

                yield return text.Substring(wordStart, index - wordStart);
            }
        }

        private void UpdateBodyText(StringBuilder visibleText)
        {
            if (_bodyText != null)
                _bodyText.text = visibleText.ToString();
        }

        private void TryPlayTypewriterSfx(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            for (int i = 0; i < text.Length; i++)
                TryPlayTypewriterSfx(text[i]);
        }

        private void TryPlayTypewriterSfx(char character)
        {
            if (_typewriterSfx == null || char.IsWhiteSpace(character) || char.IsPunctuation(character))
                return;

            _typedCharactersSinceSfx++;
            if (_typedCharactersSinceSfx < Mathf.Max(1, _charactersPerSfx))
                return;

            _typedCharactersSinceSfx = 0;
            EnsureTypewriterAudioSource();
            if (_typewriterAudioSource == null)
                return;

            float minimumPitch = Mathf.Min(_typewriterPitchRange.x, _typewriterPitchRange.y);
            float maximumPitch = Mathf.Max(_typewriterPitchRange.x, _typewriterPitchRange.y);
            _typewriterAudioSource.pitch = UnityEngine.Random.Range(minimumPitch, maximumPitch);
            _typewriterAudioSource.PlayOneShot(_typewriterSfx);
        }

        private void EnsureTypewriterAudioSource()
        {
            if (_typewriterAudioSource != null)
                return;

            _typewriterAudioSource = GetComponent<AudioSource>();
            if (_typewriterAudioSource == null)
                _typewriterAudioSource = gameObject.AddComponent<AudioSource>();

            _typewriterAudioSource.playOnAwake = false;
            _typewriterAudioSource.spatialBlend = 0f;
        }

        protected override void OnPopupHideRequested(bool immediate)
        {
            StopPlayback();

            if (_bodyText != null)
                _bodyText.text = string.Empty;

            CompleteHide();
        }

        public void ResetPersistentPlaybackState()
        {
            _currentAnimationMode = _defaultAnimationMode;
            _currentAnimationStepSeconds = _defaultAnimationStepSeconds;
        }

        public void SetCloseWhenPlaybackCompletes(bool shouldClose)
        {
            _closeWhenPlaybackCompletes = shouldClose;
        }
    }
}
