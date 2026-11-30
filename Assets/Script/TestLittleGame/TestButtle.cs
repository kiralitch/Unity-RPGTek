using UnityEngine;

public class TestButtle : MonoBehaviour
{
    public float speed;
    public float duration;

    private float StartTime;
    private bool bIsTrigger = false;

    #region UnityEngin

    public void OnShot()
    {
        bIsTrigger = true;
        StartTime = Time.time;
    }

    private void Update()
    {
        if (!bIsTrigger) return;
        
        if (Time.time - StartTime > duration) //现时间减去开始的时间得到中间的时间
        {
            Destroy(gameObject);
            return;
        }
        
        transform.position += transform.forward * Time.deltaTime * speed;
    }

    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        Destroy(gameObject);
    }
}
