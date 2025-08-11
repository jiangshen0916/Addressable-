using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AddressablesManager : MonoBehaviour
{
    public static AddressablesManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 加载 Prefab 并实例化
    /// </summary>
    public void LoadPrefab(string address, Vector3 position, Quaternion rotation, Action<GameObject> onLoaded, Action<float> onProgress = null)
    {
        StartCoroutine(LoadPrefabRoutine(address, position, rotation, onLoaded, onProgress));
    }

    private IEnumerator LoadPrefabRoutine(string address, Vector3 position, Quaternion rotation, Action<GameObject> onLoaded, Action<float> onProgress)
    {
        var handle = Addressables.LoadAssetAsync<GameObject>(address);

        // 进度监听
        while (!handle.IsDone)
        {
            onProgress?.Invoke(handle.PercentComplete);
            yield return null;
        }

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            GameObject instance = Instantiate(handle.Result, position, rotation);
            onLoaded?.Invoke(instance);
        }
        else
        {
            Debug.LogError($"[Addressables] 加载失败: {address}");
        }
    }

    /// <summary>
    /// 卸载实例
    /// </summary>
    public void ReleaseInstance(GameObject instance)
    {
        if (instance != null)
        {
            Addressables.ReleaseInstance(instance);
        }
    }

    /// <summary>
    /// 卸载 Asset（非实例化的资源）
    /// </summary>
    public void ReleaseAsset<T>(AsyncOperationHandle<T> handle)
    {
        Addressables.Release(handle);
    }
}