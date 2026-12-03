using Unity.VisualScripting;
using UnityEngine;

public class BobAndSpin : MonoBehaviour
{
    [SerializeField] Vector3 spinRate = new Vector3(0, 45, 0);
    [SerializeField] float bobHeight = .2f;
    [SerializeField] float bobSpeed = .5f;
    Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = this.gameObject.transform.position;
        startPos.y += bobHeight / 2;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(spinRate * Time.deltaTime);
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
