using UnityEngine;


public class MazeMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 10.0f;
    public float rotationSpeed = 10.0f;

    bool downPressed = false;
    bool leftPressed = false;
    bool rightPressed = false;
    bool upPressed = false;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float translation = Input.GetAxis("Vertical") * speed;
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed;

        transform.Rotate(0, 0, translation);
 
    }
}
