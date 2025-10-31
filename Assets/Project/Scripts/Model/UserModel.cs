using System;
using UnityEngine;

namespace RedPanda.Project
{
    internal sealed class UserModel
    {
        internal CurrencyModel Currency { get; }

        internal UserModel()
        {
            Currency = new CurrencyModel();
        }

        internal void TrySpendCurrency(int amount)
        {
            if (HasCurrency(amount))
            {
                Currency.Spend(amount);
                return;
            }

            Debug.LogWarning("[UserModel::TrySpendCurrency] not enough currency");
        }

        private bool HasCurrency(int amount) => Currency.Value >= amount;

        internal void UpdateInternal()
        {
            Currency.Update();
        }
        
    }
}