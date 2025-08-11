using System;
using UnityEngine;

[Serializable]
public class Data
{
    public string Name;
    public Vector3 position;
    public Quaternion rotation;
}

public class GameManager : MonoBehaviour
{
    public void LoadGame(string info)
    {
        // json解析
        Data data = JsonUtility.FromJson<Data>(info);
        // 加载场景
        AddressablesManager.Instance.LoadPrefab(data.Name, data.position, data.rotation, go =>
            {
                Debug.Log("加载完成: " + go.name);
            },
            progress =>
            {
                Debug.Log($"加载进度: {progress * 100}%");
            });
    }
    
}