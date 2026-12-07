using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class HazardPool : MonoBehaviour
{
    public ObjectPool<Hazard> hazardPool;
    public Hazard hazardPrefab;
    public int defaultCapacity;
    public int maximumCapacity;

    private void Awake()
    {
        hazardPool = new ObjectPool<Hazard>(
            createFunc: CreateItem,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,   // helps catch double-release mistakes
            defaultCapacity: defaultCapacity,
            maxSize: maximumCapacity
        );
    }

    private Hazard CreateItem()
    {
        Hazard newHazard = Instantiate(hazardPrefab, transform.position, Quaternion.identity);
        newHazard.parentPool = this;
        return newHazard;
    }

    private void OnGet(Hazard pooledHazard)
    {
        pooledHazard.gameObject.SetActive(true);
    }

    private void OnRelease(Hazard pooledHazard)
    {
        pooledHazard.gameObject.SetActive(false);
    }

    private void OnDestroyItem(Hazard pooledHazard)
    {
        Destroy(pooledHazard.gameObject);
    }
}
