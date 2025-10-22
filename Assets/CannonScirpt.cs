using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonScirpt : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float shootingForce;
    [SerializeField] Transform firePointTR;
    [SerializeField] float rotationSpeed;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            Shoot();
        }
        float x = Input.GetAxis("Horizontal");
        transform.Rotate(x * rotationSpeed, 0, 0);
    }
    void Shoot()
    {
        GameObject clon;
        clon = Instantiate(bulletPrefab, firePointTR.position, firePointTR.rotation);
        clon.GetComponent<Rigidbody>().AddForce(firePointTR.up * shootingForce, ForceMode.Impulse);

    }
}
