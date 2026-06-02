using UnityEngine;

public class GravityChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity = new Vector3(0f, -9.92f*2, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
