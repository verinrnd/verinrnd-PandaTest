using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace RedPanda.Project
{
    internal sealed class ShopSection : MonoBehaviour
    {
        private readonly List<OfferItemView> _itemViews = new(3);

        public OfferType sectionType;
        
        [SerializeField] private TMP_Text _title;
        [SerializeField] private RectTransform _root;
        [SerializeField] private AssetReference _template;

        internal void Initialize(IEnumerable<OfferModel> itemModels)
        {
            _title.text = GetName();
            
            itemModels = itemModels.OrderBy(item => item.Config.Rarity);
            
            var handler = _template.LoadAssetAsync<GameObject>();
            handler.Completed += InitItems;
            handler.Release();

            void InitItems(AsyncOperationHandle<GameObject> item)
            {
                foreach (var itemModel in itemModels)
                {
                    var itemObj = Instantiate(item.Result, _root);
                    var itemView = itemObj.GetComponent<OfferItemView>();
                    itemView.Initialize(itemModel);
                    _itemViews.Add(itemView);
                }
            }
        }

        private string GetName() => sectionType.ToString();
    }
}
