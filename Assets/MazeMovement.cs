using UnityEngine;


public class MazeMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 5.0f;
    public float rotationSpeed = 5.0f;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float translation = Input.GetAxis("Vertical") * speed;
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed;

        // first on Z axis, second on X axis
        transform.Rotate(0, 0, translation);
        transform.Rotate(rotation, 0, 0);
 
    
    }
}
