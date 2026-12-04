using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    [SerializeField] AudioClip clip;
    [SerializeField] GameObject door;
    [SerializeField] GameObject door2;
    [SerializeField] AudioSource source;
    [SerializeField] float delay = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        source.clip = clip;
        source.Play();
        delay -= Time.deltaTime;
        if (delay < 0)
        {
            door.SetActive(false);
            door2.SetActive(false);
        }
    }
}
