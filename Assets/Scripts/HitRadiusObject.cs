using System.Runtime.CompilerServices;
using Unity.Cinemachine;
using UnityEngine;

public class HitRadiusObject : MonoBehaviour
{
    private MeshRenderer mesh;
    private float disableTimer;
    public float disableTime = 1f;

    void Awake()
    {
        CacheData();
    }

    void CacheData()
    {
        mesh = GetComponent<MeshRenderer>();
        mesh.material.color = Color.red;
    }

    void Update()
    {
        HandleObjectInstance();
    }

    void HandleObjectInstance()
    {
        disableTimer += Time.deltaTime;

        if (disableTimer > disableTime)
        {
            Destroy(this.gameObject);
        }
    }
}
