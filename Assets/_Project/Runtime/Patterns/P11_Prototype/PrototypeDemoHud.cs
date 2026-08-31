using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public sealed class PrototypeDemoHud : MonoBehaviour
    {
        [SerializeField]
        private PrototypeCloneLab cloneLab;

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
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

            Debug.LogError(
                $"[{nameof(PrototypeDemoHud)}] A clone lab is required.",
                this);

            enabled = false;
        }

        private void OnGUI()
        {
            if (cloneLab == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(
                new Rect(18f, 18f, 500f, 275f),
                boxStyle);

            GUILayout.Label("11 — Prototype", titleStyle);
            GUILayout.Space(6f);
            GUILayout.Label(
                "1 — clone Swift Scout  |  2 — clone Bulwark Guardian",
                bodyStyle);
            GUILayout.Label(
                "U — upgrade latest clone only  |  C — clear clones",
                bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label(
                $"Active clones: {cloneLab.ActiveCloneCount}",
                bodyStyle);

            if (cloneLab.SwiftScoutPrototype != null &&
                cloneLab.BulwarkGuardianPrototype != null)
            {
                GUILayout.Label(
                    $"Source Swift power: {cloneLab.SwiftScoutPrototype.Modules[0].Power}",
                    bodyStyle);
                GUILayout.Label(
                    $"Source Bulwark power: {cloneLab.BulwarkGuardianPrototype.Modules[0].Power}",
                    bodyStyle);
            }

            if (cloneLab.LastClone != null)
            {
                GUILayout.Label(
                    $"Latest clone power: {cloneLab.LastClone.Prototype.Modules[0].Power}",
                    bodyStyle);
            }

            GUILayout.Space(8f);
            GUILayout.Label(
                "Upgrade changes the latest clone's deep-copied module without changing either source prototype.",
                bodyStyle);
            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (titleStyle != null)
            {
                return;
            }

            titleStyle =
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 21,
                    fontStyle = FontStyle.Bold,
                    normal =
                    {
                        textColor = new Color(0.94f, 0.97f, 1f)
                    }
                };

            bodyStyle =
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true,
                    normal =
                    {
                        textColor = new Color(0.84f, 0.89f, 0.95f)
                    }
                };

            boxStyle =
                new GUIStyle(GUI.skin.box)
                {
                    padding = new RectOffset(14, 14, 12, 12)
                };
        }
    }
}
