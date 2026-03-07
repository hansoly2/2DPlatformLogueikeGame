using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class DataManager : MonoBehaviour
{
    private const string SAVE_PATH = "/saveData.json";

    public static void Save(PlayerData data)
    {
        // 객체를 JSON 문자열로 변환 (예쁘게 보려면 true)
        string json = JsonUtility.ToJson(data, true);
        
        // 파일 경로 합치기 (이게 제일 안전함)
        string path = Application.persistentDataPath + SAVE_PATH;

        // 파일 쓰기
        File.WriteAllText(path, json);
    }

    public static PlayerData Load()
    {
        string path = Application.persistentDataPath + SAVE_PATH;
        
        // 파일이 존재하면?
        if (File.Exists(path))
        {
            // 파일 읽기
            string json = File.ReadAllText(path);

            // JSON 문자열을 PlayerData 객체로 변환
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);
            return data;
        }
        else // 파일 없으면 (처음 실행)
        {
            // 빈 데이터(기본값) 반환
            return new PlayerData(); 
        }
    }
}
