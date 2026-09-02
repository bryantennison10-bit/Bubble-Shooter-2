// // ©2015 - 2025 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.

using System.Collections;
using BubbleShooterGameToolkit.Scripts.Enums;
using BubbleShooterGameToolkit.Scripts.Gameplay.Managers;
using BubbleShooterGameToolkit.Scripts.System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BubbleShooterGameToolkit.Scripts.CommonUI.Popups
{
    public class PreFail : PopupWithCurrencyLabel
    {
        [SerializeField]
        public Button continueButton;
        [SerializeField] private TextMeshProUGUI amountMovesText;
        [SerializeField] private TextMeshProUGUI[] amoutMoves;
        [SerializeField] private Button watchAdButton; // optional - assign in Inspector
        [SerializeField] private GameObject adNotLoadedPanel; // Panel shown when ad is not ready
        private const float adPanelAutoHideDelay = 1.05f;
        private Coroutine _autoHideCoroutine;

        private void OnEnable()
        {
            int moves = LevelManager.instance?.Level?.levelMode == ELevelMode.Moves? GameManager.instance.GameSettings.movesContinue : GameManager.instance.GameSettings.timeContinue;
            amountMovesText.text = LevelManager.instance?.Level?.levelMode == ELevelMode.Moves?  $"Continue with <color=#FFFF70>+{moves}</color> bubbles?" : $"Continue with <color=#FFFF70>+{moves}</color> seconds extra?";
            amoutMoves[0].text = "+" + moves;
            amoutMoves[1].text = "+" + moves;
            continueButton.GetComponentInChildren<TextMeshProUGUI>().text = GameManager.instance.GameSettings.continuePrice.ToString();
            continueButton.onClick.AddListener(KeepPlaying);
            closeButton.onClick.AddListener(RefuseToContinue);

            // Watch Ad button for free continue (if assigned in Inspector)
            if (watchAdButton != null)
            {
                watchAdButton.onClick.AddListener(WatchAdForFree);
                UpdateWatchAdButtonVisibility();
                // Har 2 second mein check karo ki ad load ho gayi hai
                InvokeRepeating(nameof(UpdateWatchAdButtonVisibility), 0f, 2f);
            }
        }

        private void OnDisable()
        {
            if (watchAdButton != null)
                CancelInvoke(nameof(UpdateWatchAdButtonVisibility));
        }

        private void UpdateWatchAdButtonVisibility()
        {
            if (watchAdButton == null) return;
            // Button hamesha visible rahega - ad ready na ho toh panel dikhega
            watchAdButton.gameObject.SetActive(true);
        }

        void KeepPlaying()
        {
            if (GameManager.instance.coins.Consume(GameManager.instance.GameSettings.continuePrice) )
            {
                Continue();
            }
        }

        void WatchAdForFree()
        {
            if (GoogleAdsManager.instance != null && GoogleAdsManager.instance.IsRewardedAdLoaded())
            {
                GoogleAdsManager.instance.ShowRewardedAd(() => { Continue(); }, FirebaseAnalyticsManager.AD_PLACEMENT_PLAY_POPUP);
            }
            else
            {
                if (adNotLoadedPanel != null)
                {
                    if (_autoHideCoroutine != null) StopCoroutine(_autoHideCoroutine);
                    adNotLoadedPanel.SetActive(false);
                    adNotLoadedPanel.SetActive(true);
                    AnimatePanelIn(adNotLoadedPanel);
                    _autoHideCoroutine = StartCoroutine(AutoHidePanel());
                }
            }
        }

        private void AnimatePanelIn(GameObject panel)
        {
            RectTransform rect = panel.GetComponent<RectTransform>();
            CanvasGroup cg = panel.GetComponent<CanvasGroup>();
            if (cg == null) cg = panel.AddComponent<CanvasGroup>();

            // Starting state: thoda neeche, transparent
            Vector2 originalPos = rect.anchoredPosition;
            rect.anchoredPosition = originalPos + new Vector2(0, -40f);
            cg.alpha = 0f;

            // Slide up + fade in
            rect.DOAnchorPos(originalPos, 0.25f).SetEase(Ease.OutBack);
            cg.DOFade(1f, 0.2f);
        }

        private IEnumerator AutoHidePanel()
        {
            yield return new WaitForSeconds(adPanelAutoHideDelay);
            if (adNotLoadedPanel != null) adNotLoadedPanel.SetActive(false);
            _autoHideCoroutine = null;
        }

        public void CloseAdNotLoadedPanel()
        {
            if (_autoHideCoroutine != null) { StopCoroutine(_autoHideCoroutine); _autoHideCoroutine = null; }
            if (adNotLoadedPanel != null) adNotLoadedPanel.SetActive(false);
        }

        public void Continue()
        {
            ShowCoinsSpendFX(continueButton.transform.position);
            result = EPopupResult.Continue;
            Close();
        }

        void RefuseToContinue()
        {
            result = EPopupResult.Cancel;
            Close();
        }
    }
}