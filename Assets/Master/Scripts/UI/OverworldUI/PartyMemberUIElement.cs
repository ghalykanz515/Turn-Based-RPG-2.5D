using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RPGTest.Data;

namespace RPGTest.UI.OverworldUI
{
    public class PartyMemberUIElement : MonoBehaviour
    {
        [Header("UI Ref")]
        public TMP_Text nameText;
        public TMP_Text levelText;

        [Space]
        [Header("Character Image")]
        public Image avatarImage;

        [Space]
        [Header("Sliders")]
        public Slider hpSlider;
        public Slider mpSlider;

        public void SetupUI(CharacterRuntime member)
        {
            CharacterData data = member.Data;

            nameText.text = member.Name;
            levelText.text = $"Lvl.{member.Level}";

            if (avatarImage != null)
            {
                avatarImage.sprite = data.characterPortrait;
                avatarImage.rectTransform.anchoredPosition = new Vector2(data.rectPosX, data.rectPosY);
                avatarImage.rectTransform.sizeDelta = new Vector2(data.rectWidth, data.rectHeight);
            }

            hpSlider.maxValue = member.MaxHP;
            hpSlider.value = member.CurrentHP;

            mpSlider.maxValue = member.MaxMP;
            mpSlider.value = member.CurrentMP;
        }
    }
}
