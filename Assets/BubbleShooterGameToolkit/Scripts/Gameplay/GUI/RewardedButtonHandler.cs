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

using BubbleShooterGameToolkit.Scripts.Ads.AdUnits;
using BubbleShooterGameToolkit.Scripts.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BubbleShooterGameToolkit.Scripts.Gameplay.GUI
{
    public class RewardedButtonHandler : MonoBehaviour
    {
        [SerializeField]
        public AdReference adReference;
        [SerializeField]
        private Button rewardedButton;

        [SerializeField]
        public UnityEvent onRewardedAdComplete;

        [Tooltip("True karo agar ye button FreeSpin check ignore kare (e.g. PreFail mein)")]
        [SerializeField] private bool ignoreFreeSpin = false;

        private void Awake()
        {
            rewardedButton?.onClick.AddListener(ShowRewardedAd);
        }

        private void OnEnable()
        {
            CheckActivation();
            // Har 2 second mein check karo ki ad load ho gayi hai
            InvokeRepeating(nameof(CheckActivation), 0f, 2f);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(CheckActivation));
        }

        public void CheckActivation()
        {
            if (rewardedButton == null) return;

            // FreeSpin check sirf tab karo jab ignoreFreeSpin false ho (Lucky Spin ke liye)
            if (!ignoreFreeSpin && PlayerPrefs.GetInt("FreeSpin", 0) == 0)
            {
                rewardedButton.gameObject.SetActive(false);
                return;
            }

            // Button hamesha visible (PreFail) ya ad loaded hone par (LuckySpin)
            rewardedButton.gameObject.SetActive(true);
        }

        public void ShowRewardedAd()
        {
            GoogleAdsManager.instance.ShowRewardedAd(() => onRewardedAdComplete?.Invoke());
            CheckActivation();
        }
    }
}