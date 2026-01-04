using UnityEngine;
using UnityEngine.InputSystem;

public class Movement1 : MonoBehaviour
{

    public Vector2 direction; //방향성을 담는 변수

    public float speed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float xOffset = direction.x * 10f * Time.deltaTime * speed;
        float yOffset = direction.y * 10f * Time.deltaTime * speed;

        transform.position += new Vector3(xOffset, yOffset, 0);
        
        
        

    }

    public void OnMove(InputValue value)
    {
        direction = value.Get<Vector2>();
    }
    
    
    
    
}
