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

using BubbleShooterGameToolkit.Scripts.CommonUI.Popups;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BubbleShooterGameToolkit.Scripts.CommonUI.Reward
{
    public class SpinOpenButton : MonoBehaviour
    {
        [SerializeField]
        private Button spinButton;

        [SerializeField]
        private GameObject freeSpinLabel;

        [Header("Lock Settings")]
        [Tooltip("Is level number par pohonch'ne ke baad spin unlock hoga (default: 3)")]
        [SerializeField] private int unlockAfterLevel = 3;

        [Tooltip("Lock overlay Image — level unlock hone tak dikhega")]
        [SerializeField] private Image lockOverlayImage;

        [Tooltip("Lock icon sprite")]
        [SerializeField] private Sprite lockSprite;

        [Header("Lock Message")]
        [Tooltip("Panel GameObject jo click par show hoga (apna UI Panel assign karo)")]
        [SerializeField] private GameObject lockPanel;

        [Tooltip("Panel ke andar TextMeshPro label")]
        [SerializeField] private TextMeshProUGUI lockMessageText;

        [Tooltip("Panel band karne wala Close Button")]
        [SerializeField] private Button lockPanelCloseButton;

        [Tooltip("User ko dikhne wala message")]
        [SerializeField] private string lockMessage = "Complete Level 2 to unlock Lucky Spin!";

        private void Awake()
        {
            if (SceneManager.GetActiveScene().name == "main")
                gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            spinButton.onClick.AddListener(OpenSpin);
            CheckFree();
            ApplyLockState();

            if (lockPanel != null)
                lockPanel.SetActive(false);

            if (lockPanelCloseButton != null)
                lockPanelCloseButton.onClick.AddListener(CloseLockPanel);
        }

        private void OnDisable()
        {
            spinButton.onClick.RemoveListener(OpenSpin);

            if (lockPanelCloseButton != null)
                lockPanelCloseButton.onClick.RemoveListener(CloseLockPanel);
        }

        private bool IsLocked => PlayerPrefs.GetInt("Level", 1) < unlockAfterLevel;

        private void ApplyLockState()
        {
            if (lockOverlayImage != null)
            {
                lockOverlayImage.gameObject.SetActive(IsLocked);
                if (lockSprite != null)
                    lockOverlayImage.sprite = lockSprite;
            }
        }

        private void ShowLockMessage()
        {
            if (lockPanel == null) return;

            if (lockMessageText != null)
                lockMessageText.text = lockMessage;

            lockPanel.SetActive(true);

            // Scale se pop-in animation
            lockPanel.transform.localScale = Vector3.zero;
            lockPanel.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack);
        }

        private void CloseLockPanel()
        {
            if (lockPanel == null) return;

            lockPanel.transform.DOScale(Vector3.zero, 0.18f).SetEase(Ease.InBack)
                .OnComplete(() => lockPanel.SetActive(false));
        }

        private void CheckFree()
        {
            freeSpinLabel.SetActive(PlayerPrefs.GetInt("FreeSpin", 0) == 0);
        }

        private void OpenSpin()
        {
            if (IsLocked)
            {
                ShowLockMessage();
                return;
            }

            MenuManager.instance.ShowPopup<LuckySpin>(null, (x) => CheckFree());
        }
    }
}