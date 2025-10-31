using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace RedPanda.Project
{
    internal sealed class ViewManager : MonoBehaviour
    {
        [SerializeField] private RectTransform _contentRoot;
        
        public static ViewManager Instance { get; private set; }
        
        private readonly Dictionary<Type, BaseView> _typeToViews = new();

        private void Awake()
        {
            Instance = this;
        }

        public IEnumerator ShowView(Type viewType)
        {
            if (!_typeToViews.ContainsKey(viewType))
            {
                 yield return StartCoroutine(LoadView(viewType));
            }
            
            _typeToViews[viewType].gameObject.SetActive(true);
        }

        public TView GetView<TView>() where TView : BaseView
        {
            return _typeToViews[typeof(TView)] as TView;
        }

        private IEnumerator LoadView(Type viewType)
        {
            var handle = Addressables.InstantiateAsync($"{viewType.Name}", _contentRoot);
            yield return handle;
            
            _typeToViews[viewType] = handle.Result.GetComponent<BaseView>();
        }
    }
}
