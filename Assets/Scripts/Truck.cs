using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Truck : MonoBehaviour
{
    private bool _playerInZone;
    public int maxBoxCount;
    public int curBoxCount;
    public Transform boxPoint;
    
    public UnityAction<Truck> OnPlayerEnter;
    private void Awake()
    {
        Init();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = true;
            StartCoroutine(GetBoxOverTime());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = false;
        }
    }

    private IEnumerator GetBoxOverTime()
    {
        while (_playerInZone)
        {
            OnPlayerEnter?.Invoke(this);
            yield return new WaitForSeconds(0.3f);
        }
    }

    public void Init()
    {
        _playerInZone = false;
        maxBoxCount = 5;
        curBoxCount = 0;
    }
}
