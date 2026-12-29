using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Exercises <see cref="LotusLocalizationDispatcher"/> language switch.
    /// </summary>
    public sealed class LocalizationTestHarness : LotusCoreTestHud
    {
        private string _sample = string.Empty;

        private void Start()
        {
            SetTitle("03_Localization");
            SetInstructions("1 = English, 2 = Russian. Requires language TextAssets on dispatcher.");

            var dispatcher = FindFirstObjectByType<LotusLocalizationDispatcher>();
            if (dispatcher == null)
            {
                Fail("LotusLocalizationDispatcher missing");
                return;
            }

            RefreshSample();
            Ok($"Localization ready. Sample='{_sample}'");
        }

        private void Update()
        {
            if (XInputDispatcher.GetKeyDown(KeyCode.Alpha1) || XInputDispatcher.GetKeyDown(KeyCode.Keypad1))
            {
                TryChange("English");
            }

            if (XInputDispatcher.GetKeyDown(KeyCode.Alpha2) || XInputDispatcher.GetKeyDown(KeyCode.Keypad2))
            {
                TryChange("Russian");
            }
        }

        private void TryChange(string language)
        {
            try
            {
                LotusLocalizationDispatcher.ChangedLanguage(language);
                RefreshSample();
                Ok($"Language -> {language}; sample='{_sample}'");
            }
            catch (System.Exception ex)
            {
                Fail(ex.Message);
            }
        }

        private void RefreshSample()
        {
            _sample = LotusLocalizationDispatcher.GetTextCurrentFromID(1001);
            if (string.IsNullOrEmpty(_sample))
            {
                _sample = LotusLocalizationDispatcher.GetTextDefaultFromID(1001);
            }
        }

        protected override void OnGUI()
        {
            base.OnGUI();
            GUI.Label(new Rect(12f, 12f, 480f, 24f), $"Localized [1001]: {_sample}");
        }
    }
}
