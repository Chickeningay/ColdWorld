using System.Collections.Generic;
using UnityEngine;

public class BaseManager : MonoBehaviour
{
    Dictionary<GeneratorScript,HashSet<Vector3Int>> generators = new Dictionary<GeneratorScript,HashSet<Vector3Int>>();
    
    public static BaseManager Instance;  

    void Awake()
    {
        Instance = this;                 
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Register(GeneratorScript gen)
    {
        generators[gen] = gen.enclosed;
    }
    public void Unregister(GeneratorScript gen)
    {
        generators.Remove(gen);
    }

    public GeneratorScript GetBaseAt(Vector3Int position)
    {
        foreach (KeyValuePair<GeneratorScript, HashSet<Vector3Int>> pair in generators)
        {
            if (pair.Value.Contains(position))
            {
                return pair.Key;
            }
        }

        return null;
    }
    public bool IsInBase(Vector3Int position)
    {
        return GetBaseAt(position) != null;
    }
    
}
