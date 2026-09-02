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

using System;
using System.Collections.Generic;
using System.Linq;
using BubbleShooterGameToolkit.Scripts.CommonUI.Popups;
using BubbleShooterGameToolkit.Scripts.Settings;
using UnityEngine;

namespace BubbleShooterGameToolkit.Scripts.CommonUI.Daily
{
    public class DailyBonus : PopupWithCurrencyLabel
    {
        // Array of handles representing each day
        [SerializeField]
        public DayHandle[] dayHandles;
        // Instance of the custom scriptable object that stores daily bonus settings
        private DailyBonusSettings settings;
        private int rewardStreak;

        // This method is automatically called when the script becomes enabled
        public void OnEnable()
        {
            // Load daily bonus settings
            settings = LoadSettings("Settings/DailyBonusSettings");

            // Update the reward streak count and store it
            rewardStreak = UpdateRewardStreak();

            // Update each day handle based on the current reward streak
            UpdateDayHandles(rewardStreak);
        }

        // Loads and returns daily bonus settings stored at the specified path
        public DailyBonusSettings LoadSettings(string path)
        {
            return Resources.Load<DailyBonusSettings>(path);
        }

        // Checks the last reward date and the current date 
        // to determine and update the reward streak
        public int UpdateRewardStreak()
        {
            DateTime today = DateTime.Today;
            DateTime lastRewardDate = DateTime.Parse(PlayerPrefs.GetString("DailyBonusDay", today.Subtract(TimeSpan.FromDays(1)).ToString()));

            if (today > lastRewardDate)
            {
                // Get or initialize the start date (set once on very first claim)
                string startDateStr = PlayerPrefs.GetString("DailyBonusStartDate", "");
                DateTime startDate;
                if (string.IsNullOrEmpty(startDateStr))
                {
                    startDate = today;
                    PlayerPrefs.SetString("DailyBonusStartDate", today.ToString());
                }
                else
                {
                    startDate = DateTime.Parse(startDateStr);
                }

                // Day number = actual days elapsed from start date (missed days are skipped)
                int daysPassed = (today - startDate).Days;
                int rewardStreak = (int)Mathf.Repeat(daysPassed, dayHandles.Length);

                // Reset claimed days if a new cycle has started
                int currentCycle = daysPassed / dayHandles.Length;
                int savedCycle = PlayerPrefs.GetInt("ClaimedDaysCycle", 0);
                if (currentCycle != savedCycle)
                {
                    PlayerPrefs.SetInt("ClaimedDaysCycle", currentCycle);
                    PlayerPrefs.DeleteKey("ClaimedDays");
                }

                PlayerPrefs.SetString("DailyBonusDay", today.ToString());
                PlayerPrefs.SetInt("RewardStreak", rewardStreak);
                return rewardStreak;
            }

            return GetRewardStreak();
        }

        // Updates the status of each day handle in the scene 
        // according to the current reward streak
        public void UpdateDayHandles(int rewardStreak)
        {
            var claimedDays = GetClaimedDays();
            for (var i = 0; i < dayHandles.Length; i++)
            {
                var dayHandle = dayHandles[i];
                var coinsCount = settings.rewards[i].count;
                dayHandle.SetDay(i + 1, settings.rewards[i]);

                EDailyStatus status;
                if (i < rewardStreak)
                    status = claimedDays.Contains(i) ? EDailyStatus.passed : EDailyStatus.locked;
                else if (i == rewardStreak)
                    status = EDailyStatus.current;
                else
                    status = EDailyStatus.locked;

                dayHandle.SetStatus(status);
            }
        }

        // Gets and returns the reward streak count from player preferences 
        public int GetRewardStreak()
        {
            return PlayerPrefs.GetInt("RewardStreak", -1);
        }

        // Returns set of day indices that were actually claimed by the user
        private HashSet<int> GetClaimedDays()
        {
            string data = PlayerPrefs.GetString("ClaimedDays", "");
            var set = new HashSet<int>();
            if (!string.IsNullOrEmpty(data))
                foreach (var s in data.Split(','))
                    if (int.TryParse(s, out int d)) set.Add(d);
            return set;
        }

        // Saves the given day index as claimed in player preferences
        private void AddClaimedDay(int dayIndex)
        {
            var claimed = GetClaimedDays();
            claimed.Add(dayIndex);
            PlayerPrefs.SetString("ClaimedDays", string.Join(",", claimed));
        }

        public override void Close()
        {
            dayHandles[rewardStreak].RewardData.resource.Add(dayHandles[rewardStreak].RewardData.count);
            AddClaimedDay(rewardStreak);
            var dayHandle = dayHandles.First(i=>i.DailyStatus == EDailyStatus.current);
            topPanel.AnimateCoins(dayHandle.transform.position,"+"+ dayHandle.RewardData.count, () => base.Close());
        }
    }
}