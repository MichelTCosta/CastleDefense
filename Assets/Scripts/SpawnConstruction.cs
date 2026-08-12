using UnityEngine;

public class SpawnConstruction : MonoBehaviour
{
    [SerializeField]private Transform spawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaceConstruction(GameObject obj)
    {
        Instantiate(obj, spawnPosition.position, obj.transform.rotation);
    }
}
