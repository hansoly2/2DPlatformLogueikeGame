using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;
    private static object _lock = new object();

    public static T Instance
    {
        get
        {
            // 프로그램 종료 중이면 null 반환 (에러 방지)
            if (applicationIsQuitting) return null;

            lock (_lock)
            {
                if (_instance == null)
                {
                    // 씬에 이미 있는지 찾아본다
                    _instance = (T)FindObjectOfType(typeof(T));

                    if (FindObjectsOfType(typeof(T)).Length > 1)
                    {
                        Debug.LogError("[Singleton] 뭔가 잘못됨! 싱글톤이 2개 이상임!");
                        return _instance;
                    }

                    if (_instance == null)
                    {
                        // 없으면 새로 만든다
                        GameObject singleton = new GameObject();
                        _instance = singleton.AddComponent<T>();
                        singleton.name = "(Singleton) " + typeof(T).ToString();

                        // 씬 넘어가도 파괴되지 않게
                        DontDestroyOnLoad(singleton);
                    }
                }

                return _instance;
            }
        }
    }

    private static bool applicationIsQuitting = false;

// 게임 끌 때 파괴
    public void OnDestroy()
    {
        applicationIsQuitting = true;
    }
}