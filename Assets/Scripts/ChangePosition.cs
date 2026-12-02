using Unity.Profiling;
using UnityEngine;

public class ChangePosition : MonoBehaviour
{
    // ProfilerMarker m_Marker;
    void Update()
    {
        this.gameObject.transform.position = new Vector3(Random.Range(-5, 5), Random.Range(1, 3), Random.Range(-5, 5));
    }
}
