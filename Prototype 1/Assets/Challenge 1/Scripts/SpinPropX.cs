using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class SpinPropX : MonoBehaviour
{
    public float rotationSpeed;
    public bool propSpinsRight = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (propSpinsRight == false)
        {
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        } else if (propSpinsRight == true)
        {
            transform.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);
        }
    }
}
