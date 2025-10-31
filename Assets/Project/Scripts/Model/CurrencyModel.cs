using System;
using UnityEngine;

namespace RedPanda.Project
{
    internal sealed class CurrencyModel
    {
        private const int CurrencyRegenRatePerSecond = 25; 
        private const int CurrencyMaxLimit = 1000;

        private const float UpdatePeriod = 1f;
        private float _timeToUpdate = 0f;

        public event Action<int> OnUpdated;
        
        public int Value { get; private set; } = 0;

        private void Add(int delta)
        {
            Value = Mathf.Min(Value + delta, CurrencyMaxLimit);
            OnUpdated?.Invoke(Value);
        }

        public void Spend(int amount)
        {
            Value -= amount;
            OnUpdated?.Invoke(Value);
        }

        public void Update()
        {
            if (Value >= CurrencyMaxLimit)
            {
                return;
            }
            
            _timeToUpdate += Time.deltaTime;

            if (_timeToUpdate >= UpdatePeriod)
            {
                _timeToUpdate = 0f;
                Add(CurrencyRegenRatePerSecond);
            }
        }
    }
}
