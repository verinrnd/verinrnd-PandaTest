using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedPanda.Project
{
    internal sealed class NestedScrollRect : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private ScrollRect _parentScrollRect;
        private ScrollRect _myScrollRect;
        private bool _isDraggingHorizontal;

        private void Awake()
        {
            _myScrollRect = GetComponent<ScrollRect>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (Mathf.Abs(eventData.delta.x) > Mathf.Abs(eventData.delta.y))
            {
                _isDraggingHorizontal = true;
                _myScrollRect.OnBeginDrag(eventData);
            }
            else
            {
                _isDraggingHorizontal = false;
                _parentScrollRect.OnBeginDrag(eventData);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDraggingHorizontal)
            {
                _parentScrollRect.OnDrag(eventData);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_isDraggingHorizontal)
            {
                _parentScrollRect.OnEndDrag(eventData);
            }
            
            _isDraggingHorizontal = false;
        }
    }
}