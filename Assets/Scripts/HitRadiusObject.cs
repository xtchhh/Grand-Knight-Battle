using System.Runtime.CompilerServices;
using Unity.Cinemachine;
using UnityEngine;

public class HitRadiusObject : MonoBehaviour
{
    public bool isHitting;
    private MeshRenderer mesh;
    private float disableTimer;
    private float disableTime = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mesh = GetComponent<MeshRenderer>();
        mesh.material.color = Color.orangeRed;
    }

    // Update is called once per frame
    void Update()
    {
        HandleObjectInstance();
    }

    void HandleObjectInstance()
    {
        /*disableTimer += Time.deltaTime;

        if (disableTimer > disableTime)
        {
            Destroy(this.gameObject);
        }*/

        Debug.DrawRay(this.transform.position, Vector3.up, Color.red);
        if (Physics.Raycast(this.transform.position, Vector3.up, out RaycastHit hit, 3.0f))
        {
            isHitting = true;
        }
        else
        {
            isHitting = false;
        }
    }
}
