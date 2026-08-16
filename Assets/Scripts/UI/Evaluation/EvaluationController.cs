using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NSC.Core;
using NSC.Investigation;
using NSC.UI.Dialogue;
using NSC.UI.Report;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NSC.UI.Evaluation
{
    [Serializable]
    public class EvaluationRankTier
    {
        [Min(0)] public int MinimumScore;
        public string RankName = "Unranked";
    }

    /// <summary>
    /// Reveals the case evaluation in a fixed, cinematic field order.
    /// </summary>
    public class EvaluationController : MonoBehaviour
    {
        [Header("Text Fields")]
        [SerializeField] private TextMeshProUGUI _titleField;
        [SerializeField] private TextMeshProUGUI _rankField;
        [SerializeField] private TextMeshProUGUI _timeField;
        [SerializeField] private TextMeshProUGUI _bodyField;

        [Header("Evaluation Paper Fields")]
        [SerializeField] private TextMeshProUGUI _paperTitleField;
        [SerializeField] private TextMeshProUGUI _paperRankField;
        [SerializeField] private TextMeshProUGUI _paperTimeField;
        [SerializeField] private TextMeshProUGUI _paperBodyField;

        [Header("Completion")]
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private string _mainMenuSceneName = "MainMenu";

        [Header("Timing")]
        [Tooltip("Optional animator that plays the report-paper entrance before any evaluation text appears.")]
        [SerializeField] private Animator _introAnimator;
        [Tooltip("Animator state to wait for, for example 'Base Layer.ReportPaperSlideIn'. Leave empty to start text without waiting for animation.")]
        [SerializeField] private string _introAnimationStateName;
        [SerializeField, Min(0)] private int _introAnimationLayer;
        [Tooltip("Optional delay after the report-paper entrance and before Rank begins.")]
        [SerializeField, Min(0f)] private float _initialDelay = 1f;
        [SerializeField, Min(0.01f)] private float _titleDuration = 1.2f;
        [SerializeField, Min(0.01f)] private float _rankDuration = 1.2f;
        [SerializeField, Min(0.01f)] private float _timeDuration = 1.2f;
        [SerializeField, Min(0.01f)] private float _bodyDuration = 10f;
        [SerializeField, Min(0.05f)] private float _doubleClickWindow = 0.3f;

        [Header("Text Templates")]
        [TextArea(1, 4)] [SerializeField] private string _titleTemplate = "CASE EVALUATION";
        [TextArea(1, 4)] [SerializeField] private string _rankTemplate = "RANK: #(0.35){rank}";
        [TextArea(1, 4)] [SerializeField] private string _timeTemplate = "ELAPSED TIME: {time}";
        [TextArea(3, 10)] [SerializeField] private string _bodyTemplate =
            "CASE FINDINGS%%INJURIES:%{injuries}%%APPROX. TIME OF DEATH: {tod}%%COMMENT:%{comment}";

        [Header("Grades")]
        [Tooltip("Minimum final score percentage required for this grade.")]
        [SerializeField] private List<EvaluationRankTier> _rankTiers = new List<EvaluationRankTier>
        {
            new EvaluationRankTier { MinimumScore = 0, RankName = "F" },
            new EvaluationRankTier { MinimumScore = 20, RankName = "D" },
            new EvaluationRankTier { MinimumScore = 40, RankName = "C" },
            new EvaluationRankTier { MinimumScore = 60, RankName = "B" },
            new EvaluationRankTier { MinimumScore = 80, RankName = "A" },
        };

        [Header("Typewriter Sound")]
        [Tooltip("Optional single sound played while visible characters type.")]
        [SerializeField] private AudioClip _typewriterSfx;
        [SerializeField] private AudioSource _typewriterAudioSource;
        [SerializeField] private Vector2 _typewriterPitchRange = new Vector2(0.95f, 1.05f);
        [SerializeField, Min(1)] private int _charactersPerSfx = 1;

        private Coroutine _sequenceRoutine;
        private bool _skipCurrentField;
        private float _lastClickTime = float.NegativeInfinity;
        private bool _hasCompletedSequence;
        private int _typedCharactersSinceSfx;

        private void Awake()
        {
            ClearAllFields();

            if (_mainMenuButton != null)
            {
                _mainMenuButton.gameObject.SetActive(false);
                _mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
                _mainMenuButton.onClick.AddListener(ReturnToMainMenu);
            }
        }

        private void Start()
        {
            _sequenceRoutine = StartCoroutine(PlaySequence());
        }

        private void Update()
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                RegisterClick();
        }

        public void RegisterClick()
        {
            if (_hasCompletedSequence || _sequenceRoutine == null)
                return;

            float now = Time.unscaledTime;
            if (now - _lastClickTime <= _doubleClickWindow)
                _skipCurrentField = true;

            _lastClickTime = now;
        }

        public void ReturnToMainMenu()
        {
            if (string.IsNullOrWhiteSpace(_mainMenuSceneName))
            {
                Debug.LogWarning("[EvaluationController] Main Menu scene name is empty.");
                return;
            }

            SceneManager.LoadScene(_mainMenuSceneName);
        }

        private IEnumerator PlaySequence()
        {
            EvaluationValues values = CollectValues();
            string title = ReplaceTokens(_titleTemplate, values);
            string rank = ReplaceTokens(_rankTemplate, values);
            string time = ReplaceTokens(_timeTemplate, values);
            string body = ReplaceTokens(_bodyTemplate, values);
            PopulatePaperFields(title, values.Rank, FormatPaperElapsedTime(values.ElapsedSeconds), body);

            yield return StartCoroutine(TypeField(_titleField, title, _titleDuration));
            yield return StartCoroutine(WaitForIntroAnimation());

            if (_initialDelay > 0f)
                yield return new WaitForSecondsRealtime(_initialDelay);

            yield return StartCoroutine(TypeField(_rankField, rank, _rankDuration));
            yield return StartCoroutine(TypeField(_timeField, time, _timeDuration));
            yield return StartCoroutine(TypeField(_bodyField, body, _bodyDuration));

            _hasCompletedSequence = true;
            _sequenceRoutine = null;

            if (_mainMenuButton != null)
                _mainMenuButton.gameObject.SetActive(true);
        }

        private IEnumerator WaitForIntroAnimation()
        {
            if (_introAnimator == null || string.IsNullOrWhiteSpace(_introAnimationStateName))
                yield break;

            if (_introAnimationLayer >= _introAnimator.layerCount)
            {
                Debug.LogWarning($"[EvaluationController] Intro Animation Layer {_introAnimationLayer} does not exist on '{_introAnimator.name}'. Starting evaluation text without waiting.");
                yield break;
            }

            bool stateHasStarted = false;
            while (_introAnimator != null)
            {
                AnimatorStateInfo state = _introAnimator.GetCurrentAnimatorStateInfo(_introAnimationLayer);
                if (state.IsName(_introAnimationStateName))
                {
                    stateHasStarted = true;
                    if (!_introAnimator.IsInTransition(_introAnimationLayer) && state.normalizedTime >= 1f)
                        yield break;
                }

                yield return null;
            }

            if (!stateHasStarted)
                Debug.LogWarning($"[EvaluationController] Intro animation state '{_introAnimationStateName}' was never reached. Evaluation text will not start until the Animator is corrected.");
        }

        private IEnumerator TypeField(TextMeshProUGUI field, string formattedText, float totalDuration)
        {
            if (field == null)
                yield break;

            _skipCurrentField = false;
            _typedCharactersSinceSfx = 0;
            field.text = string.Empty;

            List<DialogueFormatToken> tokens = DialogueFormatParser.Parse(formattedText ?? string.Empty);
            int visibleCharacterCount = CountVisibleCharacters(tokens);
            float secondsPerCharacter = visibleCharacterCount > 0
                ? Mathf.Max(0.001f, totalDuration / visibleCharacterCount)
                : 0f;
            var visibleText = new StringBuilder();

            for (int tokenIndex = 0; tokenIndex < tokens.Count; tokenIndex++)
            {
                if (_skipCurrentField)
                {
                    field.text = ResolveFinalText(tokens);
                    yield break;
                }

                DialogueFormatToken token = tokens[tokenIndex];
                switch (token.Type)
                {
                    case DialogueFormatTokenType.Text:
                        yield return StartCoroutine(TypeTextToken(field, token.Text, visibleText, secondsPerCharacter));
                        break;

                    case DialogueFormatTokenType.Pause:
                        if (!_skipCurrentField && token.FloatValue > 0f)
                            yield return new WaitForSecondsRealtime(token.FloatValue);
                        break;

                    case DialogueFormatTokenType.Clear:
                        visibleText.Clear();
                        field.text = string.Empty;
                        break;

                    case DialogueFormatTokenType.NewLine:
                        visibleText.AppendLine();
                        field.text = visibleText.ToString();
                        break;

                    case DialogueFormatTokenType.Close:
                        _skipCurrentField = true;
                        break;
                }
            }
        }

        private IEnumerator TypeTextToken(TextMeshProUGUI field, string text, StringBuilder visibleText, float secondsPerCharacter)
        {
            if (string.IsNullOrEmpty(text))
                yield break;

            for (int i = 0; i < text.Length; i++)
            {
                if (_skipCurrentField)
                {
                    visibleText.Append(text, i, text.Length - i);
                    field.text = visibleText.ToString();
                    yield break;
                }

                char character = text[i];
                visibleText.Append(character);
                field.text = visibleText.ToString();
                TryPlayTypewriterSfx(character);

                if (secondsPerCharacter > 0f)
                    yield return new WaitForSecondsRealtime(secondsPerCharacter);
            }
        }

        private int CountVisibleCharacters(List<DialogueFormatToken> tokens)
        {
            int count = 0;
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i].Type == DialogueFormatTokenType.Text && tokens[i].Text != null)
                    count += tokens[i].Text.Length;
                else if (tokens[i].Type == DialogueFormatTokenType.NewLine)
                    count++;
            }

            return count;
        }

        private string ResolveFinalText(List<DialogueFormatToken> tokens)
        {
            var result = new StringBuilder();

            for (int i = 0; i < tokens.Count; i++)
            {
                DialogueFormatToken token = tokens[i];
                switch (token.Type)
                {
                    case DialogueFormatTokenType.Text:
                        result.Append(token.Text);
                        break;

                    case DialogueFormatTokenType.Clear:
                        result.Clear();
                        break;

                    case DialogueFormatTokenType.NewLine:
                        result.AppendLine();
                        break;
                }
            }

            return result.ToString();
        }

        private void PopulatePaperFields(string title, string rank, string time, string body)
        {
            SetFieldText(_paperTitleField, ResolveFinalText(DialogueFormatParser.Parse(title)));
            SetFieldText(_paperRankField, rank);
            SetFieldText(_paperTimeField, time);
            SetFieldText(_paperBodyField, ResolveFinalText(DialogueFormatParser.Parse(body)));
        }

        private EvaluationValues CollectValues()
        {
            InvestigationPointsManager scoreManager = InvestigationPointsManager.Instance;
            int preparation = GetScore(scoreManager, InvestigationPointCategory.Preparation);
            int completion = GetScore(scoreManager, InvestigationPointCategory.Completion);
            int correctness = GetScore(scoreManager, InvestigationPointCategory.Correctness);
            int cleanliness = GetScore(scoreManager, InvestigationPointCategory.Cleanliness);
            int restoration = GetScore(scoreManager, InvestigationPointCategory.Restoration);
            int baseScore = scoreManager != null ? scoreManager.GetTotalScore() : 0;
            int maximumScore = scoreManager != null ? scoreManager.GetMaximumScore() : 100;

            ReportManager reportManager = ReportManager.Instance;
            string cause = reportManager != null && reportManager.CurrentReport != null
                ? reportManager.CurrentReport.CauseOfDeath
                : string.Empty;

            string injuries = FormatInterpretationInjuries(reportManager);

            string probableTimeOfDeath = reportManager != null && reportManager.CurrentReport != null
                ? reportManager.CurrentReport.ProbableTimeOfDeath
                : string.Empty;

            string comment = reportManager != null && reportManager.CurrentReport != null
                ? reportManager.CurrentReport.Comment
                : string.Empty;

            if (string.IsNullOrWhiteSpace(cause) && reportManager != null && reportManager.SelectedInterpretation != null)
                cause = reportManager.SelectedInterpretation.GetResolvedTitle();

            InterpretationDefinitionSO interpretation = reportManager != null && reportManager.SelectedInterpretation != null
                ? reportManager.SelectedInterpretation
                : reportManager != null ? reportManager.ConfirmedInterpretation : null;

            int conclusionBonus = interpretation != null && interpretation.IsCorrectForCase
                ? Mathf.Max(0, interpretation.CorrectConclusionBonus)
                : 0;
            int finalScore = Mathf.Clamp(baseScore + conclusionBonus, 0, maximumScore);
            int percentage = Mathf.RoundToInt(finalScore * 100f / maximumScore);
            string explanation = interpretation != null && !string.IsNullOrWhiteSpace(interpretation.EvaluationExplanation)
                ? interpretation.EvaluationExplanation
                : "No interpretation feedback is available for this conclusion.";

            float elapsedSeconds = CaseSessionTimer.Instance != null ? CaseSessionTimer.Instance.ElapsedSeconds : 0f;

            return new EvaluationValues
            {
                Preparation = preparation,
                Completion = completion,
                Correctness = correctness,
                Cleanliness = cleanliness,
                Restoration = restoration,
                BaseScore = baseScore,
                MaximumScore = maximumScore,
                ConclusionBonus = conclusionBonus,
                FinalScore = finalScore,
                Percentage = percentage,
                Rank = ResolveRank(percentage),
                ElapsedSeconds = elapsedSeconds,
                ElapsedTime = FormatElapsedTime(elapsedSeconds),
                CauseOfDeath = string.IsNullOrWhiteSpace(cause) ? "UNRESOLVED" : cause,
                Injuries = injuries,
                ProbableTimeOfDeath = string.IsNullOrWhiteSpace(probableTimeOfDeath) ? "UNRESOLVED" : probableTimeOfDeath,
                Comment = string.IsNullOrWhiteSpace(comment) ? "No final comment recorded." : comment,
                Explanation = explanation,
            };
        }

        private string FormatInterpretationInjuries(ReportManager reportManager)
        {
            if (reportManager == null || reportManager.CurrentReport == null)
                return "No interpretation-required injuries.";

            InterpretationDefinitionSO interpretation = reportManager.SelectedInterpretation != null
                ? reportManager.SelectedInterpretation
                : reportManager.ConfirmedInterpretation;

            if (interpretation == null || interpretation.RequiredClueIDs == null)
                return "No interpretation-required injuries.";

            var requiredWoundDescriptions = new HashSet<string>();
            for (int clueIndex = 0; clueIndex < interpretation.RequiredClueIDs.Count; clueIndex++)
            {
                string clueID = interpretation.RequiredClueIDs[clueIndex];
                if (!reportManager.TryGetCollectedClue(clueID, out ClueData clue) || clue.Updates == null)
                    continue;

                for (int updateIndex = 0; updateIndex < clue.Updates.Count; updateIndex++)
                {
                    ClueFieldUpdate update = clue.Updates[updateIndex];
                    if (update.FieldToUpdate == ReportField.MarkAndWound && !string.IsNullOrWhiteSpace(update.StringValue))
                        requiredWoundDescriptions.Add(update.StringValue);
                }
            }

            return FormatInjuries(reportManager.CurrentReport.MarksAndWounds, requiredWoundDescriptions);
        }

        private string FormatInjuries(List<MarkData> marksAndWounds, HashSet<string> requiredWoundDescriptions)
        {
            if (marksAndWounds == null || marksAndWounds.Count == 0)
                return "No interpretation-required injuries.";

            var builder = new StringBuilder();
            for (int i = 0; i < marksAndWounds.Count; i++)
            {
                MarkData mark = marksAndWounds[i];
                if (string.IsNullOrWhiteSpace(mark.Description) || !requiredWoundDescriptions.Contains(mark.Description))
                    continue;

                if (builder.Length > 0)
                    builder.AppendLine();

                builder.Append("- ");
                builder.Append(mark.Description);
            }

            return builder.Length > 0 ? builder.ToString() : "No interpretation-required injuries.";
        }

        private int GetScore(InvestigationPointsManager manager, InvestigationPointCategory category)
        {
            return manager != null ? manager.GetScore(category) : 0;
        }

        private string ResolveRank(int percentage)
        {
            string result = "UNRANKED";
            int highestMatchedThreshold = int.MinValue;

            for (int i = 0; i < _rankTiers.Count; i++)
            {
                EvaluationRankTier tier = _rankTiers[i];
                if (tier == null || percentage < tier.MinimumScore || tier.MinimumScore < highestMatchedThreshold)
                    continue;

                highestMatchedThreshold = tier.MinimumScore;
                result = string.IsNullOrWhiteSpace(tier.RankName) ? result : tier.RankName;
            }

            return result;
        }

        private string ReplaceTokens(string template, EvaluationValues values)
        {
            return (template ?? string.Empty)
                .Replace("{rank}", values.Rank)
                .Replace("{time}", values.ElapsedTime)
                .Replace("{preparation}", values.Preparation.ToString())
                .Replace("{completion}", values.Completion.ToString())
                .Replace("{correctness}", values.Correctness.ToString())
                .Replace("{cleanliness}", values.Cleanliness.ToString())
                .Replace("{restoration}", values.Restoration.ToString())
                .Replace("{total}", values.FinalScore.ToString())
                .Replace("{baseScore}", values.BaseScore.ToString())
                .Replace("{maximumScore}", values.MaximumScore.ToString())
                .Replace("{bonus}", values.ConclusionBonus.ToString())
                .Replace("{score}", values.FinalScore.ToString())
                .Replace("{percentage}", values.Percentage.ToString())
                .Replace("{cause}", values.CauseOfDeath)
                .Replace("{injuries}", values.Injuries)
                .Replace("{tod}", values.ProbableTimeOfDeath)
                .Replace("{comment}", values.Comment)
                .Replace("{explanation}", values.Explanation);
        }

        private string FormatElapsedTime(float elapsedSeconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(Mathf.Max(0f, elapsedSeconds));
            return string.Format("{0:D2}:{1:D2}:{2:D2}", (int)time.TotalHours, time.Minutes, time.Seconds);
        }

        private string FormatPaperElapsedTime(float elapsedSeconds)
        {
            int totalSeconds = Mathf.FloorToInt(Mathf.Max(0f, elapsedSeconds));
            return string.Format("{0:D2}.{1:D2} mins", totalSeconds / 60, totalSeconds % 60);
        }

        private void ClearAllFields()
        {
            SetFieldText(_titleField, string.Empty);
            SetFieldText(_rankField, string.Empty);
            SetFieldText(_timeField, string.Empty);
            SetFieldText(_bodyField, string.Empty);
        }

        private void SetFieldText(TextMeshProUGUI field, string value)
        {
            if (field != null)
                field.text = value;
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

        private struct EvaluationValues
        {
            public int Preparation;
            public int Completion;
            public int Correctness;
            public int Cleanliness;
            public int Restoration;
            public int BaseScore;
            public int MaximumScore;
            public int ConclusionBonus;
            public int FinalScore;
            public int Percentage;
            public string Rank;
            public float ElapsedSeconds;
            public string ElapsedTime;
            public string CauseOfDeath;
            public string Injuries;
            public string ProbableTimeOfDeath;
            public string Comment;
            public string Explanation;
        }
    }
}
