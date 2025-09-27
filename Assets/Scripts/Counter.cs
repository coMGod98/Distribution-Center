using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Counter : MonoBehaviour
{
    private bool _playerInZone;
    public bool playerInMoneyZone;
    public bool playerInBoxZone;
    public Transform customerStackPoint;
    public Transform counterStackPoint;
    public Transform moneyStackPoint;
    public Stack<Box> customerBoxStack;
    public Stack<Box> counterBoxStack;
    public Stack<GameObject> moneyStack;
    public UnityAction<Counter> OnPlayerEnter;

    private void Awake()
    {
        _playerInZone = false;
        customerBoxStack = new Stack<Box>();
        counterBoxStack = new Stack<Box>();
        moneyStack = new Stack<GameObject>();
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
