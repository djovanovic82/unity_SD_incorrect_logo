using System;
using TMPro;
using UnityEngine;

namespace SmartData.FindFake
{
    public class StartView : ScreenView
    {
        [Serializable]
        public class Half
        {
            public PlayerHalf half;
            public TMP_Text playerName;
            public TMP_Text hint;
            public SmartButton button;
            public TMP_Text status;
        }

        public Half player1 = new Half();
        public Half player2 = new Half();

        private Color accent1 = Color.white;
        private Color accent2 = Color.white;
        private Color readyColor = Color.green;

        public Half Get(int player)
        {
            return player == 2 ? player2 : player1;
        }

        public void Bind(Action<int> onPressed)
        {
            if (player1.button != null)
            {
                player1.button.onClick.RemoveAllListeners();
                player1.button.onClick.AddListener(() => onPressed(1));
            }
            if (player2.button != null)
            {
                player2.button.onClick.RemoveAllListeners();
                player2.button.onClick.AddListener(() => onPressed(2));
            }
        }

        public override void ApplyStyle(FindFakeApp app, float fontScale)
        {
            // boja dugmeta svakog igrača (ili zajednička boja dugmeta brenda)
            accent1 = app.visuals.buttonsUsePlayerColor ? app.visuals.player1Accent : app.visuals.buttonColor;
            accent2 = app.visuals.buttonsUsePlayerColor ? app.visuals.player2Accent : app.visuals.buttonColor;
            readyColor = app.visuals.correctColor;
            for (int p = 1; p <= 2; p++)
            {
                Half h = Get(p);
                Color accent = p == 2 ? app.visuals.player2Accent : app.visuals.player1Accent;
                UiStyle.Text(h.playerName, app.typography, app.typography.titleSize * 0.7f, fontScale, accent);
                UiStyle.Text(h.hint, app.typography, app.typography.subtitleSize, fontScale, app.visuals.secondaryTextColor);
                UiStyle.Text(h.status, app.typography, app.typography.subtitleSize, fontScale, app.visuals.secondaryTextColor);
                UiStyle.Button(h.button, app.visuals, p == 2 ? accent2 : accent1, app.typography, fontScale);
                Transform c = h.playerName != null ? h.playerName.transform.parent : null;
                UiStyle.BrandLogo(c, app.visuals.brandLogo, new Vector2(0.25f, 0.82f), new Vector2(0.75f, 0.97f));
                UiStyle.Anchors(h.playerName != null ? h.playerName.rectTransform : null, new Vector2(0.05f, 0.62f), new Vector2(0.95f, 0.80f));
                UiStyle.Anchors(h.hint != null ? h.hint.rectTransform : null, new Vector2(0.05f, 0.50f), new Vector2(0.95f, 0.62f));
                UiStyle.Anchors(h.status != null ? h.status.rectTransform : null, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.20f));
                if (h.button != null)
                {
                    var br = (RectTransform)h.button.transform;
                    br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.34f); br.anchoredPosition = Vector2.zero;
                }
            }
        }

        public override void ApplyTexts(TextSet texts)
        {
            Refresh(texts, StartMode.BothPlayersReady, false, false);
        }

        public void Refresh(TextSet texts, StartMode mode, bool ready1, bool ready2)
        {
            for (int p = 1; p <= 2; p++)
            {
                Half h = Get(p);
                bool me = p == 1 ? ready1 : ready2;
                bool other = p == 1 ? ready2 : ready1;
                UiStyle.SetText(h.playerName, texts.PlayerName(p));
                UiStyle.SetText(h.hint, texts.startHint);
                if (mode == StartMode.AnyPlayerStarts)
                {
                    UiStyle.Label(h.button, texts.startButton);
                    UiStyle.SetText(h.status, "");
                }
                else
                {
                    UiStyle.Label(h.button, me ? texts.readyDone : texts.readyButton);
                    string status = "";
                    if (me && !other) status = texts.waitingOpponent;
                    else if (!me && other) status = texts.opponentReady;
                    UiStyle.SetText(h.status, status);
                }
                if (h.button != null)
                {
                    // Dugme ostaje interaktivno (bez sivog stanja); ponovni pritisak se samo ignoriše.
                    h.button.interactable = true;
                    var img = h.button.targetGraphic as UnityEngine.UI.Image;
                    bool readyOn = me && mode == StartMode.BothPlayersReady;
                    if (img != null) img.color = readyOn ? readyColor : (p == 2 ? accent2 : accent1);
                    MarkConfirmed(h.button.transform, readyOn);
                }
            }
        }

        /// <summary>
        /// SPREMAN ostaje zelen dok i drugi igrač ne potvrdi: oznaka „SD_Border“ (standard: dugme u statusu Confirmed)
        /// govori UI standardu huba da ovo dugme ne prefarbava u boju brenda. Oznaka je nevidljiva.
        /// </summary>
        static void MarkConfirmed(Transform button, bool on)
        {
            if (button == null) return;
            Transform t = button.Find("SD_Border");
            if (t == null)
            {
                if (!on) return;
                var go = new GameObject("SD_Border", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                go.hideFlags = HideFlags.DontSave;
                go.layer = button.gameObject.layer;
                go.transform.SetParent(button, false);
                var rt = (RectTransform)go.transform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                var im = go.GetComponent<UnityEngine.UI.Image>(); im.color = new Color(0f, 0f, 0f, 0f); im.raycastTarget = false;
                t = go.transform;
            }
            t.gameObject.SetActive(on);
        }
    }
}
