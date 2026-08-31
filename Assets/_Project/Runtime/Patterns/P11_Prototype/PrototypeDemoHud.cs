using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public sealed class PrototypeDemoHud : MonoBehaviour
    {
        [SerializeField] private PrototypeCloneLab cloneLab;

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle emphasisStyle;
        private GUIStyle boxStyle;

        public void Configure(PrototypeCloneLab configuredCloneLab)
        {
            cloneLab = configuredCloneLab;
        }

        private void Start()
        {
            if (cloneLab != null)
            {
                return;
            }

            Debug.LogError($"[{nameof(PrototypeDemoHud)}] A clone lab is required.", this);
            enabled = false;
        }

        private void OnGUI()
        {
            if (cloneLab == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(new Rect(18f, 18f, 455f, 235f), boxStyle);
            GUILayout.Label("11 — Prototype", titleStyle);
            GUILayout.Space(5f);
            GUILayout.Label("1 Swift clone   2 Bulwark clone   U Upgrade latest   C Clear", bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label($"Active clones: {cloneLab.ActiveCloneCount}", emphasisStyle);

            if (cloneLab.SwiftScoutPrototype != null && cloneLab.BulwarkGuardianPrototype != null)
            {
                GUILayout.Label(
                    $"Sources  •  Swift {cloneLab.SwiftScoutPrototype.Modules[0].Power}   Bulwark {cloneLab.BulwarkGuardianPrototype.Modules[0].Power}",
                    bodyStyle);
            }

            if (cloneLab.LastClone == null)
            {
                GUILayout.Label("Latest clone  •  none", bodyStyle);
            }
            else
            {
                GUILayout.Label($"Latest clone  •  {cloneLab.LastClone.Prototype.ModelName}", bodyStyle);
                GUILayout.Label($"Module power  •  {cloneLab.LastClone.Prototype.Modules[0].Power}", emphasisStyle);
            }

            GUILayout.Space(7f);
            GUILayout.Label(
                "Deep-copy proof: U changes only the latest clone; source values stay unchanged.",
                bodyStyle);
            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (titleStyle != null)
            {
                return;
            }

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 21,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.94f, 0.97f, 1f) }
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true,
                normal = { textColor = new Color(0.82f, 0.88f, 0.95f) }
            };

            emphasisStyle = new GUIStyle(bodyStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.42f, 0.9f, 0.72f) }
            };

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(14, 14, 12, 12)
            };
        }
    }
}
