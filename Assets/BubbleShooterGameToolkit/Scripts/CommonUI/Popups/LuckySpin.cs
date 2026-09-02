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
using System.Collections.Generic;
using BubbleShooterGameToolkit.Scripts.Audio;
using BubbleShooterGameToolkit.Scripts.CommonUI.Reward;
using BubbleShooterGameToolkit.Scripts.Settings;
using BubbleShooterGameToolkit.Scripts.System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BubbleShooterGameToolkit.Scripts.CommonUI.Popups
{
    public class LuckySpin : PopupWithCurrencyLabel
    {
        public float velocity;
        public float stoptime;
        
        [SerializeField]
        private GameObject spin;
        [SerializeField]
        List<Image> lights = new();

        public Button freeSpinButton;
        public Button buySpinButton;
        public Button rewardedAdButton;
        [SerializeField] private GameObject adNotLoadedPanel;
        private const float adPanelAutoHideDelay = 1.05f;
        private Coroutine _autoHideCoroutine;
        public RewardSettingSpin[] spinRewards;
        public List<RewardVisual> rewards = new List<RewardVisual>();
        private SpinSettings spinSettings;
        private Rigidbody2D rb;
        private bool isSpinning = false;
        private int previousRotationMarker;

        private void OnEnable()
        {
            rb = spin.GetComponent<Rigidbody2D>();
            freeSpinButton.onClick.AddListener(FreeSpin);
            buySpinButton.onClick.AddListener(BuySpin);
            rewardedAdButton.onClick.AddListener(WatchAdForSpin);
            
            // PlayerPrefs se check karo ki free spin available hai ya nahi
            bool isFirstSpin = PlayerPrefs.GetInt("FreeSpin", 0) == 0;
            freeSpinButton.gameObject.SetActive(isFirstSpin);
            buySpinButton.gameObject.SetActive(!isFirstSpin);
            UpdateRewardedAdButtonVisibility();
            
            spinSettings = Resources.Load<SpinSettings>("Settings/SpinSettings");
            DefineRewards(spinSettings.rewards);
            StartCoroutine(SwitchLightsAlpha());
            // Har 2 second mein check karo ki ad load ho gayi hai
            InvokeRepeating(nameof(UpdateRewardedAdButtonVisibility), 0f, 2f);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(UpdateRewardedAdButtonVisibility));
        }

        private void UpdateRewardedAdButtonVisibility()
        {
            if (rewardedAdButton == null) return;
            
            bool isFreeButtonEnabled = PlayerPrefs.GetInt("FreeSpin", 0) == 0;
            
            // Agar Free button enabled hai, Watch Ad kabhi show nahi hoga
            if (isFreeButtonEnabled)
            {
                rewardedAdButton.gameObject.SetActive(false);
                return;
            }
            
            // Free button disabled hai - button hamesha show karo, ad ready na ho toh panel dikhega
            rewardedAdButton.gameObject.SetActive(true);
        }

        private IEnumerator SwitchLightsAlpha()
        {
            const float maxSpeed = 100;

            while (true)
            {
                float speedRatio = Mathf.Abs(rb.angularVelocity) / maxSpeed; // Ratio of the current speed to the maximum speed
                speedRatio = Mathf.Min(speedRatio, .9f);
                float delay = 1f - speedRatio; // Higher speed -> smaller delay
                yield return new WaitForSeconds(delay);

                foreach (var light in lights)
                {
                    light.color = new Color(light.color.r, light.color.g, light.color.b, light.color.a == 0 ? 1 : 0);
                }
            }
        }

        public void DefineRewards(RewardSettingSpin[] spinRewards)
        {
            this.spinRewards = spinRewards;
            foreach (var reward in spinRewards)
            {
                var obj = Instantiate(reward.rewardVisualPrefab, spin.transform);
                //rotate to 360/number of rewards
                obj.transform.RotateAround(spin.transform.position, Vector3.forward, 360f / spinRewards.Length * obj.transform.GetSiblingIndex());
                obj.SetCount(reward.count);
                rewards.Add(obj);
            }
        }

        private void BuySpin()
        {
            if (GameManager.instance.coins.Consume(spinSettings.costToSpin))
            {
                ShowCoinsSpendFX(buySpinButton.transform.position);
                Spin();
            }
        }

        public void Spin()
        {
            StartCoroutine(StartSpin());
        }

        private void FreeSpin()
        {
            // Free spin use ho gaya, PlayerPrefs mein mark karo
            PlayerPrefs.SetInt("FreeSpin", 1);
            PlayerPrefs.Save();
            
            freeSpinButton.gameObject.SetActive(false);
            buySpinButton.gameObject.SetActive(true);
            UpdateRewardedAdButtonVisibility(); // Button visibility update karo
            Spin();
        }

        private void WatchAdForSpin()
        {
            if (GoogleAdsManager.instance != null && GoogleAdsManager.instance.IsRewardedAdLoaded())
            {
                GoogleAdsManager.instance.ShowRewardedAd(() => { Spin(); });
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

        public void CloseAdNotLoadedPanel()
        {
            if (_autoHideCoroutine != null) { StopCoroutine(_autoHideCoroutine); _autoHideCoroutine = null; }
            if (adNotLoadedPanel != null) adNotLoadedPanel.SetActive(false);
        }

        private IEnumerator StartSpin()
        {
            freeSpinButton.interactable = false;
            buySpinButton.interactable = false;
            rewardedAdButton.interactable = false;

            float randomVelocity = velocity * Random.Range(0.8f, 2f);

            float timeElapsed = 0;
            isSpinning = true;
            previousRotationMarker = Mathf.FloorToInt(spin.transform.eulerAngles.z / 25);
            
            while(timeElapsed < stoptime)
            {
                var appliedTorque = Mathf.Lerp(0, randomVelocity, timeElapsed / stoptime);
                rb.AddTorque(appliedTorque);
                timeElapsed += Time.deltaTime;
                yield return new WaitForFixedUpdate();
            }

            rb.angularDrag *= 100;
            yield return new WaitWhile(() => rb.angularVelocity != 0);
            isSpinning = false;
            freeSpinButton.interactable = true;
            buySpinButton.interactable = true;
            rewardedAdButton.interactable = true;
            UpdateRewardedAdButtonVisibility(); // Button visibility dobara check karo
            CheckReward(GetWinReward());
        }
        
        private void Update()
        {
            if(isSpinning)
            {
                CheckPlaySound();
            }
        }
        
        private void CheckPlaySound()
        {
            float currentZRotation = spin.transform.eulerAngles.z;
            int currentTenDegreeMarker = Mathf.FloorToInt(currentZRotation / 25);

            if (currentTenDegreeMarker != previousRotationMarker)
            {
                SoundBase.instance.PlaySound(SoundBase.instance.luckySpin);
                previousRotationMarker = currentTenDegreeMarker;
            }
        }

        private int GetWinReward()
        {
            int highestYIndex = 0; // Start with first item's index
            float highestY = rewards[0].transform.position.y; // and its 'y' position

            for (int i = 1; i < rewards.Count; i++)
            {
                // If current item's 'y' position is higher
                if (rewards[i].transform.position.y > highestY)
                {
                    highestY = rewards[i].transform.position.y;
                    highestYIndex = i;
                }
            }
            return highestYIndex;
        }

        public void CheckReward(int rewardIndex)
        {
            Close();
            
            var rewardPopup = MenuManager.instance.ShowPopup<RewardPopup>();
            rewardPopup.SetReward(spinRewards[rewardIndex]);

        }
    }
}