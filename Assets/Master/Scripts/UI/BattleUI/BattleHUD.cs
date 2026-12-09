using UnityEngine;
using UnityEngine.UI;
using TMPro;

using RPGTest.Battle;

namespace RPGTest.UI.BattleUI
{
    public class BattleHUD : MonoBehaviour
    {
        [Header("UI Components")]
        public GameObject visualCanvasHUD;
        public TMP_Text nameText;
        public TMP_Text levelText;
        public Slider hpSlider;
        public Slider mpSlider;

        private BattleUnit unit;

        public void Bind(BattleUnit battleUnit)
        {
            Unbind();
            unit = battleUnit;

            nameText.text = unit.Stats.Name;
            levelText.text = $"Lvl.{unit.Stats.Level}";

            UpdateHP(unit.CurrentHP, unit.MaxHP);
            UpdateMP(unit.CurrentMP, unit.MaxMP);

            unit.HealthChanged += UpdateHP;
            unit.ManaChanged += UpdateMP;
            unit.Died += HideHUD;
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (unit == null) return;

            unit.HealthChanged -= UpdateHP;
            unit.ManaChanged -= UpdateMP;
            unit.Died -= HideHUD;
            unit = null;
        }

        private void UpdateHP(int current, int max)
        {
            hpSlider.maxValue = max;
            hpSlider.value = current;
        }

        private void UpdateMP(int current, int max)
        {
            mpSlider.maxValue = max;
            mpSlider.value = current;
        }

        private void HideHUD()
        {
            visualCanvasHUD.SetActive(false);
        }
    }
}
