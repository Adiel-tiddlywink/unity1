using UnityEngine;

public class GMScript : MonoBehaviour 
{ 
    public GameObject bread; 
    public GameObject explosionPrefab;
    public int health;

    public AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        health = 0;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            health += 1;

            if (health == 10)
            {
                DestroyObject(bread);
            }
        }

        if(Input.GetKeyDown(KeyCode.B))
        {
            audioSource.Play();
        }    
    }

    void DestroyObject(GameObject obj)
    {
        Instantiate(explosionPrefab, obj.transform.position, Quaternion.identity);
        audioSource.Play();
        Destroy(obj);
        Debug.Log(obj.name + " has been destroyed");
    }
}