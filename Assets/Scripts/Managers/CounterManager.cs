using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CounterManager : MonoBehaviour
{
    private List<Counter> _counters;
    [SerializeField] private AudioClip _cashAudioClip;

    private void Awake()
    {
        _counters = new List<Counter>();
        Counter[] allCounters = FindObjectsOfType<Counter>();
        foreach (var counter in allCounters)
        {
            _counters.Add(counter);
            counter.OnPlayerEnter += CounterInteractionWithPlayer;
        }
    }

    private void Update()
    {
        foreach (var counter in _counters)
        {
            CounterCheckPlayerInZone(counter);
        }
    }

    private IEnumerator CounterGiveOverTime(Counter counter)
    {
        while (counter.playerInMoneyZone)
        {
            GameObject money = counter.moneyStack.Pop();
            money.transform.SetParent(null);
            GameWorld.Instance.PlayerManager.PlayerGetMoney(money);

            yield return new WaitForSeconds(0.1f);
        }

        while (counter.playerInBoxZone)
        {
            Box box = counter.counterBoxStack.Pop();
            GameWorld.Instance.PlayerManager.PlayerGetBox(box);
            
            yield return new WaitForSeconds(0.1f);
        }
    }

    private void CounterCheckPlayerInZone(Counter counter)
    {
        if (counter.moneyStack.Count > 0 && Vector3.Distance(counter.moneyStackPoint.transform.position,
                GameWorld.Instance.PlayerManager.player.transform.position) < 1.5f)
        {
            if (!counter.playerInMoneyZone)
            {
                counter.playerInMoneyZone = true;
                StartCoroutine(CounterGiveOverTime(counter));
            }
        }
        else if (counter.counterBoxStack.Count > 0 
                 && Vector3.Distance(counter.counterStackPoint.transform.position, GameWorld.Instance.PlayerManager.player.transform.position) < 1.5f 
                                                   && GameWorld.Instance.PlayerManager.player.boxStack.Count < GameWorld.Instance.PlayerManager.player.maxBoxCount)
        {
            if (!counter.playerInBoxZone)
            {
                counter.playerInBoxZone = true;
                StartCoroutine(CounterGiveOverTime(counter));
            }
        }
        else
        {
            counter.playerInMoneyZone = false;
            counter.playerInBoxZone = false;
        }
    }

    private void CounterInteractionWithPlayer(Counter counter)
    {
        var customer = GameWorld.Instance.CustomerManager.payingCustomer;
        if (customer != null && !customer.isProcessing)
        {
            Box box = GameWorld.Instance.CustomerManager.CustomerGiveBox();
            if (box != null)
            {
                counter.customerBoxStack.Push(box);
                StartCoroutine(GameWorld.Instance.BoxManager.BoxCurveMove(counter.customerStackPoint, box, counter.customerBoxStack.Count - 1, 1.0f, null));
            }
            else
            {
                GameWorld.Instance.audioSource.PlayOneShot(_cashAudioClip);
                GameWorld.Instance.MoneyManager.AddMoneyToStack(counter.moneyStackPoint, counter.moneyStack, counter.customerBoxStack.Count);
                while (counter.customerBoxStack.Count > 0)
                {
                    Box paidBox = counter.customerBoxStack.Pop();
                    counter.counterBoxStack.Push(paidBox);
                    int idx = counter.counterBoxStack.Count - 1;
                    paidBox.BoxState = BoxState.Paid;

                    GameWorld.Instance.BoxManager.BoxStacking(counter.counterStackPoint, paidBox, idx);
                }
            }
        }
    }
}
