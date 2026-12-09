using UnityEngine;

public class Rotation : MonoBehaviour
{

    [SerializeField] private float turn = 4.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, turn * Time.deltaTime, 0);
    }
}
