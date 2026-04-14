using UnityEngine;
using System.Collections.Generic;
using System.IO;

[System.Serializable]
public class SessionData
{
    public int totalClicks = 0;
    public float timeSpent = 0f;
    public List<string> objectsClicked = new List<string>();
    public List<string> playerPositions = new List<string>();
}

public class DataLogger : MonoBehaviour
{
    public static DataLogger Instance;
    public Transform player;
    public float logInterval = 2f;

    private SessionData data = new SessionData();
    private float startTime;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        startTime = Time.time;
        InvokeRepeating(nameof(LogPosition), 0f, logInterval);
        Debug.Log("DataLogger démarré !");
    }

    void Update()
    {
        data.timeSpent = Time.time - startTime;
    }

    public void LogClick(string objectName)
    {
        data.totalClicks++;
        data.objectsClicked.Add(objectName);
        Debug.Log("Clic enregistré : " + objectName
                + " | Total : " + data.totalClicks);
    }

    void LogPosition()
    {
        if (player == null) return;
        string pos = string.Format("({0:F2}, {1:F2}, {2:F2})",
            player.position.x,
            player.position.y,
            player.position.z);
        data.playerPositions.Add(pos);
        Debug.Log("Position : " + pos);
    }

    void OnApplicationQuit()
    {
        SaveToJSON();
    }

    void SaveToJSON()
    {
        data.timeSpent = Time.time - startTime;
        string json = JsonUtility.ToJson(data, true);
        string path = Application.persistentDataPath + "/session_data.json";
        File.WriteAllText(path, json);
        Debug.Log("Fichier sauvegardé : " + path);
    }
}