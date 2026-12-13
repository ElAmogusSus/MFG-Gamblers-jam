using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SFXManager : MonoBehaviour
{
    public GameObject audioObject;
    public static SFXManager instance;

    private ObjectPool<GameObject> audioPool;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            audioPool = new ObjectPool<GameObject>(
                createFunc: CreateItem,
                actionOnGet: OnGet,
                actionOnRelease: OnRelease,
                collectionCheck: true,   // helps catch double-release mistakes
                defaultCapacity: 20,
                maxSize: 100
                );
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private GameObject CreateItem()
    {
        GameObject pooledObject = Instantiate(audioObject, transform.position, Quaternion.identity);
        pooledObject.SetActive(false);
        return pooledObject;
    }

    private void OnGet(GameObject pooledObject)
    {
        pooledObject.SetActive(true);
    }

    // Called when an item is returned to the pool.
    private void OnRelease(GameObject pooledObject)
    {
        pooledObject.SetActive(false);
    }

    private System.Collections.IEnumerator ReturnAfter(GameObject pooledObject, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        // Give it back to the pool.
        audioPool.Release(pooledObject);
    }

    public void Play(AudioClip clip)
    {
        GameObject audioInstance = audioPool.Get();
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(0.9f, 1.1f);
        audio.Play();
        StartCoroutine(ReturnAfter(audioInstance, audio.clip.length + 0.25f));
    }

    public void Play(AudioClip clip, float volume)
    {
        GameObject audioInstance = audioPool.Get();
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(0.9f, 1.1f);
        audio.volume = volume;
        audio.Play();
        StartCoroutine(ReturnAfter(audioInstance, audio.clip.length + 0.25f));
    }

    public void Play(AudioClip clip, float minPitch, float maxPitch)
    {
        GameObject audioInstance = audioPool.Get();
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(minPitch, maxPitch);
        audio.Play();
        StartCoroutine(ReturnAfter(audioInstance, audio.clip.length + 0.25f));
    }

    public void Play(AudioClip clip, float minPitch, float maxPitch, float volume)
    {
        GameObject audioInstance = audioPool.Get();
        AudioSource audio = audioInstance.GetComponent<AudioSource>();
        audio.clip = clip;
        audio.pitch = Random.Range(minPitch, maxPitch);
        audio.volume = volume;
        audio.Play();
        StartCoroutine(ReturnAfter(audioInstance, audio.clip.length + 0.25f));
    }
}
