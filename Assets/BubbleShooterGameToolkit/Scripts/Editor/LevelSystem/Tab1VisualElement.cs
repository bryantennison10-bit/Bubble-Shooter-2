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
using BubbleShooterGameToolkit.Scripts.Gameplay.PlayObjects.Types;
using BubbleShooterGameToolkit.Scripts.LevelSystem;
using BubbleShooterGameToolkit.Scripts.Settings;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BubbleShooterGameToolkit.Scripts.Editor.LevelSystem
{
    public class Tab1VisualElement : VisualElement
    {
        private readonly SerializedObject levelSerializedObject;
        private LevelEditor levelEditor;
        private readonly Level level;
        private int prevSizeY;
        private Color[] ballColors;
        private GameObject[] ballPrefabs;

        public Tab1VisualElement(SerializedObject levelSerializedObject, Level level, LevelEditor levelEditor)
        {
            this.levelEditor = levelEditor;
            this.levelSerializedObject = levelSerializedObject;
            this.level = level;
            ballColors = Resources.Load<GameplaySettings>("Settings/GameplaySettings").ballColors;
            LoadBallPrefabs();
            AddToClassList("tab1-visual-element");
            DrawTab1(AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/BubbleShooterGameToolkit/UIBuilder/GeneralEditor.uxml").CloneTree());
        }

        private void LoadBallPrefabs()
        {
            var guids = AssetDatabase.FindAssets("t:GameObject", new[] { "Assets/BubbleShooterGameToolkit/Prefabs/Balls/1BallsSimple" });
            var ballList = new List<GameObject>();
            
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null && prefab.GetComponent<ColorBall>() != null)
                {
                    ballList.Add(prefab);
                }
            }
            
            ballList.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
            ballPrefabs = ballList.ToArray();
        }

        private void DrawTab1(TemplateContainer visualTree)
        {
            this.Clear();

            visualTree.Q<EnumField>("LevelType").RegisterCallback<ChangeEvent<Enum>>(evt =>
            {
                if(!Equals(evt.newValue, evt.previousValue))
                    levelEditor.tab2VisualElement.Reload();
            });

            visualTree.Q<IntegerField>("SizeY").RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    var blocksLength = level.Length + (level.sizeY - prevSizeY) * level.sizeX;
                    level.Resize(blocksLength);
                    levelEditor.ReloadField();
                }
            });
            var star1 = visualTree.Q<IntegerField>("Star1");
            var star2 = visualTree.Q<IntegerField>("Star2");
            var star3 = visualTree.Q<IntegerField>("Star3");
            star1.bindingPath = "stars.Array.data[0]";
            star2.bindingPath = "stars.Array.data[1]";
            star3.bindingPath = "stars.Array.data[2]";
            star1.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    if (star1.value < 0)
                        star1.value = 0;
                    if (star2.value < star1.value)
                        star2.value = star1.value + 1;
                    if (star3.value < star2.value)
                        star3.value = star2.value + 1;
                }
            });
            star2.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    if (star2.value < star1.value)
                        star2.value = star1.value + 1;
                    if(star3.value < star2.value)
                        star3.value = star2.value + 1;
                }
            });
            star3.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter)
                {
                    if(star3.value < star2.value)
                        star3.value = star2.value + 1;
                }
            });

            var randomBallColorsProperty = levelSerializedObject.FindProperty("randomBallColors");
            if (randomBallColorsProperty.arraySize != ballPrefabs.Length)
            {
                randomBallColorsProperty.arraySize = ballPrefabs.Length;
                levelSerializedObject.ApplyModifiedProperties();
            }

            var randomColorsContainer = visualTree.Q<VisualElement>("RandomColors").Q<VisualElement>();
            randomColorsContainer.Clear();

            for (int i = 0; i < ballPrefabs.Length; i++)
            {
                var toggle = new Toggle();
                if (i == 0) toggle.label = "Colors Random ball";
                toggle.name = $"rnd{i}";
                toggle.bindingPath = $"randomBallColors.Array.data[{i}]";
                toggle.style.flexGrow = 1;
                var toggleElement = toggle.Q("unity-checkmark");
                if (i < ballColors.Length)
                    toggleElement.style.unityBackgroundImageTintColor = ballColors[i];
                randomColorsContainer.Add(toggle);
            }
            
            this.Add(visualTree);
        }
    }
}