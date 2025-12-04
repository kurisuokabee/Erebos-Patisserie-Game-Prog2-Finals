using UnityEngine;

public class Car : MonoBehaviour
{
    public float speed;


    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        
        Destroy(gameObject, 10f);
        
    }
}
