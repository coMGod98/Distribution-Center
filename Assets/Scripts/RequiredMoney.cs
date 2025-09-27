using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RequiredMoney : MonoBehaviour
{
    private bool _playerInZone;
    public TextMeshPro moneyText;
    public int requiredAmount;
    public int currentAmount;
    public UnityAction Spawn;
    
    public UnityAction<RequiredMoney> OnPlayerEnter;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = true;
            StartCoroutine(GetMoneyOverTime());
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInZone = false;
        }
    }
    
    private IEnumerator GetMoneyOverTime()
    {
        while (_playerInZone)
        {
            OnPlayerEnter.Invoke(this);
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void Init(int requiredAmount, UnityAction spawn)
    {
        _playerInZone = false;
        this.requiredAmount = requiredAmount;
        currentAmount = this.requiredAmount;
        moneyText.text = currentAmount.ToString();
        Spawn += spawn;
    }
}
