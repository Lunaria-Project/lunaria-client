using UnityEngine;

public class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
{
    public static T Instance => GetInstance();
    public static bool HasInstance => _instance && !_isDestroyed;

    private static T _instance;
    private static readonly object _lock = new();
    private static bool _isDestroyed;

    private static T GetInstance()
    {
        if (_isDestroyed)
        {
            LogManager.Log($"Singleton {typeof(T)} is Destroyed");
            return null;
        }

        lock (_lock)
        {
            if (!_instance)
            {
                var singletonObject = new GameObject(typeof(T).Name);
                _instance = singletonObject.AddComponent<T>();
                DontDestroyOnLoad(singletonObject);
            }

            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (!_instance)
        {
            _instance = (T)this;
            // DontDestroyOnLoad는 최상위 오브젝트에만 적용된다. 자식이면 최상위 오브젝트를 따라 유지된다
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else if (_instance != this)
        {
            LogManager.LogErrorPack("Instance already exists", this);
            Destroy(gameObject);
        }
    }

    protected virtual void Start() { }

    protected virtual void Update() { }

    private void OnApplicationQuit()
    {
        _isDestroyed = true;
    }

    protected virtual void OnDestroy()
    {
        _instance = null;
    }
}