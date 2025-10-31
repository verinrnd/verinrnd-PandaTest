using TMPro;
using UnityEngine;

namespace RedPanda.Project
{
    public class CurrencyView : MonoBehaviour
    {
        [SerializeField] private TMP_Text value;

        private void Start()
        {
            UpdateCurrency(Game.User.Currency.Value);
            Game.User.Currency.OnUpdated += UpdateCurrency;
        }

        private void OnDestroy()
        {
            Game.User.Currency.OnUpdated -= UpdateCurrency;
        }

        private void UpdateCurrency(int newValue)
        {
            value.text = newValue.ToString();
        }

    }
}
