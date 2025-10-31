using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace RedPanda.Project
{
    public class Game : MonoBehaviour
    {
        public static Game Instance { get; private set; }

        internal static UserModel User { get; private set; } = new();
        internal static ShopModel Shop { get; private set; } = new();

        private void Awake()
        {
            Instance = this;
            InitializeModels();
        }

        private IEnumerator Start()
        {
            yield return ShopView.ShowView();
            ViewManager.Instance.GetView<ShopView>().Initialize(Shop);
        }

        private void InitializeModels()
        {
            User = new UserModel();
            Shop = new ShopModel();
            Shop.Subscribe(User);
        }

        private void Update()
        {
            User.UpdateInternal();
        }
    }
}