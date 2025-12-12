using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseManager : MonoBehaviour
{
    public GameObject thePrefabToSpawn;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Camera theCamera = Camera.main;
            Ray ray = theCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                Debug.Log("Yes, we hit " + hitInfo.collider.gameObject.name);
                // Vector3 spawnSpot = hitInfo.point;
                Vector3 spawnSpot = hitInfo.collider.transform.position + hitInfo.normal;
                Instantiate(thePrefabToSpawn, spawnSpot, Quaternion.identity);
            }
        }
    }
}
