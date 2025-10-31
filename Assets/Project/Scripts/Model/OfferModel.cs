using System;

namespace RedPanda.Project
{
    public sealed class OfferModel
    {
        public event Action<OfferModel> OnBuy;
        public event Action OnChangeCanBuy;
        
        public OfferConfig Config { get; }
        public bool NeedShow => _buyCount < Config.BuyLimit;
        
        public bool CanBuy
        {
            get => _canBuy;

            private set
            {
                if (value != _canBuy)
                {
                    _canBuy = value;
                    OnChangeCanBuy?.Invoke();
                }
            }
        }
        private bool _canBuy;
        
        private int _buyCount;
        private bool _hasEnoughCurrency;
        
        public OfferModel(OfferConfig config)
        {
            Config = config;
            CanBuy = NeedShow && _hasEnoughCurrency;
        }

        public void Buy()
        {
            if (_buyCount >= Config.BuyLimit)
            {
                throw new InvalidOperationException();
            }

            _buyCount++;
            CanBuy = NeedShow && _hasEnoughCurrency;
            OnBuy?.Invoke(this);
        }
        
        public void SetHasCurrency(int currency)
        {
            _hasEnoughCurrency = currency >= Config.Cost;
            CanBuy = _buyCount < Config.BuyLimit && _hasEnoughCurrency;
        }
    }
}