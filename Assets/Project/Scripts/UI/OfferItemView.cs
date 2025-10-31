using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace RedPanda.Project
{
internal sealed class OfferItemView : MonoBehaviour
{
    private static readonly Color CommonColor = new(0.22f, 0.47f, 0.78f, 1f);
    private static readonly Color RareColor = new(0.8f, 0.26f, 0.9f, 1f);
    private static readonly Color EpicColor = new(0.95f, 0.68f, 0.28f, 1f);
    
    [SerializeField] private Image _background;
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _title;
    [SerializeField] private TMP_Text _price;
    [SerializeField] private Button _button;
    [SerializeField] private CanvasGroup _canvasGroup;
    
    private OfferModel _offerModel;
    private OfferConfig _data;
    private Material _grayscaleMaterial;
    
    public void Initialize(OfferModel offer)
    {
        _offerModel = offer;
        _data = offer.Config;
        _offerModel.OnChangeCanBuy += CheckCanBuy;
        _button.onClick.AddListener(OnBuyClick);
        
        SetupElements();
        SetCanBuy(_offerModel.CanBuy);
        SetNeedShow(_offerModel.NeedShow);
    }
    
    private void OnDestroy()
    {
        _offerModel.OnChangeCanBuy += CheckCanBuy;
        _button.onClick.RemoveAllListeners();
    }
    
    private void SetupElements()
    {
        _title.text = _data.Title;
        _title.color = _data.Rarity switch
        {
            OfferRarity.Common => CommonColor,
            OfferRarity.Rare => RareColor,
            OfferRarity.Epic => EpicColor,
            _ => CommonColor
        };
        _price.text = $"x{_data.Cost}";

        StartCoroutine(SetupIcon());
        StartCoroutine(SetupBack());
    }
    
    private IEnumerator SetupIcon()
    {
        var handle = Addressables.LoadAssetAsync<Sprite>(_data.IconId);
        yield return handle;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            _icon.sprite = handle.Result;
        }
    }

    private IEnumerator SetupBack()
    {
        var handle = Addressables.LoadAssetAsync<Sprite>(GetRarityBack(_data.Rarity));
        yield return handle;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            _background.sprite = handle.Result;
        }
    }

    private void SetNeedShow(bool isNeedShow)
    {
        gameObject.SetActive(isNeedShow);
    }

    private void CheckCanBuy() => SetCanBuy(_offerModel.CanBuy);

    private string GetRarityBack(OfferRarity rarity)
    {
        const string rootAddress = "Assets/Project/Content/UI";
        switch (rarity)
        {
            case OfferRarity.Epic:
                return $"{rootAddress}/background_epic";
            case OfferRarity.Rare:
                return $"{rootAddress}/background_rare";
            case OfferRarity.Common:
            default:
                return $"{rootAddress}/background_common";
        }
    }

    private void OnBuyClick()
    {
        _offerModel.Buy();
        SetNeedShow(_offerModel.NeedShow);
    }
    
    private void SetCanBuy(bool isCanBuy)
    {
        _background.material = isCanBuy ? default : MaterialHelper.Grayscale;
        _icon.material = isCanBuy ? default : MaterialHelper.Grayscale;
        _button.interactable = isCanBuy;
    }
}
}
