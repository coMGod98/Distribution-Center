using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ScanningBelt : MonoBehaviour
{
    private bool _playerInZone;

    public bool isProcessing;
    public bool playerInBoxZone;
    public Transform startBoxPoint;
    public Transform endBoxPoint;
    public Transform paidBoxPoint;
    public Transform scannedBoxPoint;
    public Stack<Box> paidBoxStack;
    public Stack<Box> scannedBoxStack;

    public UnityAction<ScanningBelt> OnPlayerEnter;

    private void Awake()
    {
        isProcessing = false;
        _playerInZone = false;
        paidBoxStack = new Stack<Box>();
        scannedBoxStack = new Stack<Box>();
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
    
}
