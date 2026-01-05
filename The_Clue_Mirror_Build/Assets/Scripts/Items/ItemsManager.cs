using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class ItemsManager : ClientBehaviour
{
    public static ItemsManager Instance { get; private set; }
    [SerializeField] private TextAsset _hatsJson;
    [SerializeField] private TextAsset _setsJson;
    [SerializeField] private TextAsset _gemBundlesJson;


    public Dictionary<int, string> allHats = new Dictionary<int, string>();
    public Dictionary<int, string> allSets = new Dictionary<int, string>();
    public Dictionary<int, string> allGemBundles = new Dictionary<int, string>();
    public override void Awake()
    {
        base.Awake();
        
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else if (Instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }
    }
    private void Start()
    {
        InitializeHats();
        InitializeSets();
        InitializeGemBundles();
    }

    private void InitializeGemBundles()
    {
        var allGemBundles = JsonHelper.FromJson<GemBundle>(_gemBundlesJson.ToString());
        for (int i = 0; i < allGemBundles.Length; i++)
        {
            this.allGemBundles.Add(allGemBundles[i].id, allGemBundles[i].name);
        }
    }

    private void InitializeSets()
    {
        var allSets = JsonHelper.FromJson<Set>(_setsJson.ToString());
        for (int i = 0; i < allSets.Length; i++)
        {
            this.allSets.Add(allSets[i].id, allSets[i].name);
        }
    }

    private void InitializeHats()
    {
        var allHats = JsonHelper.FromJson<Hat>(_hatsJson.ToString());
        for (int i = 0; i < allHats.Length; i++)
        {
            this.allHats.Add(allHats[i].id, allHats[i].name);
        }
    }

    public string GetItemNameWithId(int id)
    {
        if (allHats.ContainsKey(id))
            return allHats[id];
        if (allSets.ContainsKey(id))
            return allSets[id];
        if (allGemBundles.ContainsKey(id))
            return allGemBundles[id];
        else return string.Empty;
    }
}
