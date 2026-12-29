using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Shared OnGUI status panel for play-mode harnesses.
    /// </summary>
    public abstract class LotusCoreTestHud : MonoBehaviour
    {
        [SerializeField] private string _title = "Lotus.Core Test";
        [TextArea(2, 8)]
        [SerializeField] private string _instructions = string.Empty;

        protected string Status = "Idle";
        protected string LastError = string.Empty;

        protected void SetTitle(string title) => _title = title;

        protected void SetInstructions(string text) => _instructions = text;

        protected void Ok(string message)
        {
            Status = message;
            Debug.Log($"[Lotus.Core.UnityTests] OK: {message}", this);
        }

        protected void Fail(string message)
        {
            Status = "FAIL";
            LastError = message;
            Debug.LogError($"[Lotus.Core.UnityTests] FAIL: {message}", this);
        }

        protected virtual void OnGUI()
        {
            const float pad = 8f;
            var rect = new Rect(pad, Screen.height - 140f, Mathf.Min(520f, Screen.width - pad * 2f), 130f);
            GUI.Box(rect, GUIContent.none);
            GUILayout.BeginArea(new Rect(rect.x + pad, rect.y + pad, rect.width - pad * 2f, rect.height - pad * 2f));
            GUILayout.Label(_title, EditorLikeBold());
            GUILayout.Label($"Status: {Status}");
            if (!string.IsNullOrEmpty(LastError))
            {
                GUI.color = Color.red;
                GUILayout.Label(LastError);
                GUI.color = Color.white;
            }

            if (!string.IsNullOrEmpty(_instructions))
            {
                GUILayout.Label(_instructions);
            }

            GUILayout.EndArea();
        }

        private static GUIStyle EditorLikeBold()
        {
            return new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
        }
    }
}
