using UnityEngine;

public class CameraManager : MonoBehaviour
{
   [SerializeField] Transform playerTransform;

    //desplazamiento de la camara
    [SerializeField] float offsetZ;
    [SerializeField] float offsetY;
    [SerializeField] float smoothSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offsetZ = -30f;
        offsetY = 4f; 
        smoothSpeed = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 offset = new Vector3(0f, offsetY, offsetZ);

        transform.position = playerTransform.position + offset;
    }

    void LateUpdate()
    {
        if (playerTransform == null) return;

        Vector3 offset = new Vector3(0f, offsetY, offsetZ);
        Vector3 desiredPosition = playerTransform.position + offset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
