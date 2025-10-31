using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RedPanda.Project
{
    internal sealed class ShopView : BaseView
    {
        [SerializeField] private List<ShopSection> _shopSections = new ();

        public void Initialize(ShopModel shopModel)
        {
            foreach (var section in _shopSections)
            {
                section.Initialize(shopModel.Offers.Where(item => item.Config.Type == section.sectionType));
            }
        }
        
        public static IEnumerator ShowView()
        {
           yield return ViewManager.Instance.ShowView(typeof(ShopView));
        }
    }
}
