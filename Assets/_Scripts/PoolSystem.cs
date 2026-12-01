using System.Collections.Generic;
using UnityEngine;

public class PoolSystem : MonoBehaviour
{
    public static PoolSystem poolSystem;

    //make dictionary
    [SerializeField] Dictionary<GameObject, int> poolObjects = new Dictionary<GameObject, int>();

    //make list for spawned objects
    List<GameObject> spawnedObjects = new List<GameObject>();

    //spawn the pool
    private void Awake()
    {
        //make static object if it doesnt exist already
        if (poolSystem == null)
            poolSystem = this;
        else
            Destroy(this.gameObject);
    }
    private void Start()
    {
        //loop through every key with foreach
        foreach (KeyValuePair<GameObject, int> pair in poolObjects)
        {
            int amount = pair.Value;
            GameObject keyObject = pair.Key;

            for(int i = 0; i < amount; i++)
            {
                //instantiate gameObject
                GameObject spawnedObject = Instantiate(keyObject);
                //make the name of the spawned object the same as the prefabs name
                spawnedObject.name = keyObject.name;
                //add objects to list
                spawnedObjects.Add(spawnedObject);
                //deactivate spawned object
                spawnedObject.SetActive(false);
            }
        }
    }

    //find object in pool
    public GameObject FindObject(GameObject obj)
    {
        GameObject found = null;
        //find specified object
        foreach(GameObject item in spawnedObjects)
        {
           if(item.name == obj.name)
            {
                found = item;
                break;
            }
        }
        //remove it from the pool
        spawnedObjects.Remove(found);
        //return opbject
        return found;
    }

    //return object to pool
    public void ReturnToPool(GameObject obj)
    {
        //deactivate the gameobject and add it back to the pool
        if(!spawnedObjects.Contains(obj))
            spawnedObjects.Add(obj);
        obj.SetActive(false);
    }
}
