using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class HazardPool : MonoBehaviour
{
    public string tag;
    public ObjectPool<GameObject> pool;
    public GameObject hazardPrefab;
    public int defaultCapacity;
    public int maximumCapacity;

    [HideInInspector] public Color hazardRed = new Color(0xEC, 0x23, 0x23);
    [HideInInspector] public Color hazardPink = new Color(0xFF, 0x8A, 0x8A);

    private void Awake()
    {
        pool = new ObjectPool<GameObject>(
            createFunc: CreateItem,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,   // helps catch double-release mistakes
            defaultCapacity: defaultCapacity,
            maxSize: maximumCapacity
        );
    }

    private GameObject CreateItem()
    {
        GameObject newHazard = Instantiate(hazardPrefab, transform.position, Quaternion.identity);
        newHazard.GetComponent<Hazard>().parentPool = this;
        return newHazard;
    }

    private void OnGet(GameObject pooledHazard)
    {
        pooledHazard.SetActive(true);
    }

    private void OnRelease(GameObject pooledHazard)
    {
        pooledHazard.SetActive(false);
    }

    private void OnDestroyItem(GameObject pooledHazard)
    {
        Destroy(pooledHazard);
    }
}
