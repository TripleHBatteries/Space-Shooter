using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BunkerDisAppear : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Minimum time between state changes")]
    public float minInterval = 1f;
    
    [Tooltip("Maximum time between state changes")]
    public float maxInterval = 5f;
    
    [Tooltip("Should objects start visible or invisible?")]
    public bool startVisible = false;

    private Transform[] childObjects;

    void Start()
    {
        // Get all direct child objects
        childObjects = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            childObjects[i] = transform.GetChild(i);
            childObjects[i].gameObject.SetActive(startVisible);
        }

        // Start coroutines for each child
        foreach (Transform child in childObjects)
        {
            StartCoroutine(ToggleVisibility(child));
        }
    }

    IEnumerator ToggleVisibility(Transform obj)
    {
        while (true)
        {
            // Wait for random interval
            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);
            
            // Toggle active state
            obj.gameObject.SetActive(!obj.gameObject.activeSelf);
        }
    }
}