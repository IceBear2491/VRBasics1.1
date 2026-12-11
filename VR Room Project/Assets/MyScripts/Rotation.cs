using UnityEngine;

public class Rotation : MonoBehaviour
{

    [SerializeField] private float turn = 30.0f;

    // Update is called once per frame
    private void Update()
    {
        transform.Rotate(0, turn * Time.deltaTime, 0, Space.Self);
    }
}
