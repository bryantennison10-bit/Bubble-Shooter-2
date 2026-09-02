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
using BubbleShooterGameToolkit.Scripts.System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BubbleShooterGameToolkit.Scripts.CommonUI.Popups
{
    public class LifeShop : PopupWithCurrencyLabel
    {
        public Button buyLifeButton;
        [SerializeField] private Button watchAdButton;
        [SerializeField] private GameObject adNotLoadedPanel;
        private const float adPanelAutoHideDelay = 1.05f;
        private Coroutine _autoHideCoroutine;

        [SerializeField] private Transform iconPos;

        private void OnEnable()
        {
            buyLifeButton.onClick.AddListener(BuyLife);
            buyLifeButton.GetComponentInChildren<TextMeshProUGUI>().text = GameManager.instance.GameSettings.refillLifeCost.ToString();

            if (watchAdButton != null)
                watchAdButton.onClick.AddListener(WatchAdForLife);
        }

        private void OnDisable()
        {
            if (_autoHideCoroutine != null) { StopCoroutine(_autoHideCoroutine); _autoHideCoroutine = null; }
        }

        private void WatchAdForLife()
        {
            if (GoogleAdsManager.instance != null && GoogleAdsManager.instance.IsRewardedAdLoaded())
            {
                GoogleAdsManager.instance.ShowRewardedAd(() => { GetLife(); });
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

            Vector2 originalPos = rect.anchoredPosition;
            rect.anchoredPosition = originalPos + new Vector2(0, -40f);
            cg.alpha = 0f;

            rect.DOAnchorPos(originalPos, 0.25f).SetEase(Ease.OutBack);
            cg.DOFade(1f, 0.2f);
        }

        private IEnumerator AutoHidePanel()
        {
            yield return new WaitForSeconds(adPanelAutoHideDelay);
            if (adNotLoadedPanel != null) adNotLoadedPanel.SetActive(false);
            _autoHideCoroutine = null;
        }

        private void BuyLife()
        {
            if(GameManager.instance.coins.Consume(GameManager.instance.GameSettings.refillLifeCost))
            {
                ShowCoinsSpendFX(buyLifeButton.transform.position);
                GetLife();
            }
        }

        public void GetLife()
        {
            var lifeDefaultValue = GameManager.instance.life.GetResource();
            DOVirtual.DelayedCall(0.5f, () => AnimLife(lifeDefaultValue));
            GameManager.instance.life.RestoreLifes();
            result = EPopupResult.Continue;
        }

        private void AnimLife(int value)
        {
            topPanel.AnimateLife(iconPos.position, "", () => base.Close());
        }
    }
}