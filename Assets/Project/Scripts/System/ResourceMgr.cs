using System.Collections.Generic;
using UnityEngine;

public class ResourceMgr : Singleton<ResourceMgr>
{
    Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
    Dictionary<string, GameObject> effects = new Dictionary<string, GameObject>();
    Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    Dictionary<string, AudioSource> fx = new Dictionary<string, AudioSource>();
    Dictionary<string, float> fxTimes = new Dictionary<string, float>();

    const float FXInterval = 0.05f;

    public GameObject GetPrefab(string type, string key)
    {
        string path = string.Format("Prefabs/{0}/{1}", type, key);

        if (!prefabs.ContainsKey(path))
        {
            prefabs.Add(path, Resources.Load<GameObject>(path));
        }

        return Instantiate(prefabs[path]);
    }

    public GameObject GetEffect(string type, string key)
    {
        string path = string.Format("Effects/{0}/{1}", type, key);

        if (!effects.ContainsKey(path))
        {
            effects.Add(path, Resources.Load<GameObject>(path));
        }

        return Instantiate(effects[path]);
    }

    public Sprite GetSprite(string type, string key)
    {
        string path = string.Format("Textures/{0}/{1}", type, key);

        if (!sprites.ContainsKey(path))
        {
            sprites.Add(path, Resources.Load<Sprite>(path));
        }

        return sprites[path];
    }

    public void PlayFX(string key)
    {
        string path = string.Format("Sounds/FX/{0}", key);

        if (!fx.ContainsKey(path))
        {
            GameObject obj = Instantiate(Resources.Load<GameObject>(path), transform);

            obj.name = key;

            fx.Add(path, obj.GetComponent<AudioSource>());
            fxTimes.Add(path, -FXInterval);
        }

        if (Time.unscaledTime - fxTimes[path] < FXInterval)
        {
            return;
        }

        fxTimes[path] = Time.unscaledTime;

        fx[path].PlayOneShot(fx[path].clip);
    }
}
