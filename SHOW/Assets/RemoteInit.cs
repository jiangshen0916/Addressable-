using UnityEngine;
using UnityEngine.AddressableAssets;

public class RemoteInit : MonoBehaviour
{
    //  远程加载游戏场景
    public void LoadGame(string path,string info)
    {
        Addressables.InitializeAsync().Completed += initHandle =>
        {
            // 加载远程 catalog
            Addressables.LoadContentCatalogAsync(path)
                .Completed += catalogHandle =>
            {
                Debug.Log("远程 Addressables Catalog 加载完成");
                AddressablesManager.Instance.LoadPrefab(info, Vector3.zero, Quaternion.identity, go =>
                {
                    Debug.Log("加载完成: " + go.name);
                });
            };
        };
    }
}