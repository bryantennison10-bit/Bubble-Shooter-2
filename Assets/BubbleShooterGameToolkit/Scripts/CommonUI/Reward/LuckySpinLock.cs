using UnityEngine;
using UnityEngine.UI;

namespace BubbleShooterGameToolkit.Scripts.CommonUI.Reward
{
    /// <summary>
    /// Lucky Spin Lock — Jab tak level 2 clear na ho, spin lock rahega.
    /// Inspector se lockSprite assign karo (UI Image ke liye).
    /// </summary>
    public class LuckySpinLock : MonoBehaviour
    {
        [Header("Lock Settings")]
        [Tooltip("Is level number par pohonch'ne ke baad spin unlock hoga (default: 3)")]
        [SerializeField] private int unlockAfterLevel = 3;

        [Tooltip("Lock icon ke liye sprite (UI Image me use hoga)")]
        [SerializeField] private Sprite lockSprite;

        [Header("References")]
        [Tooltip("Lock overlay Image — yahi enable/disable hoga")]
        [SerializeField] private Image lockOverlayImage;

        [Tooltip("Spin button jisko lock karna hai")]
        [SerializeField] private Button spinButton;

        private bool isLocked;

        private void Awake()
        {
            // "Level" PlayerPref = current reachable level
            // Level 3 par pohonchne par (Level pref >= 3) unlock ho jaata hai
            int reachedLevel = PlayerPrefs.GetInt("Level", 1);
            isLocked = reachedLevel < unlockAfterLevel;
            ApplyLock();
        }

        private void OnValidate()
        {
            // Editor preview ke liye
            ApplyLock();
        }

        /// <summary>
        /// Lock state apply karta hai: overlay show/hide aur button interactable toggle.
        /// </summary>
        public void ApplyLock()
        {
            if (lockOverlayImage != null)
            {
                lockOverlayImage.gameObject.SetActive(isLocked);

                if (lockSprite != null)
                    lockOverlayImage.sprite = lockSprite;
            }

            if (spinButton != null)
                spinButton.interactable = !isLocked;
        }

        /// <summary>
        /// Code se lock/unlock karne ke liye call karo.
        /// </summary>
        public void SetLocked(bool locked)
        {
            isLocked = locked;
            ApplyLock();
        }

        /// <summary>
        /// Abhi locked hai ya nahi.
        /// </summary>
        public bool IsLocked => isLocked;
    }
}
