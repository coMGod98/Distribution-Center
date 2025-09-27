using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class MoneyManager : MonoBehaviour
{
    private Queue<GameObject> _poolMoneyQueue;
    [SerializeField] private GameObject _moneyPrefab;
    [SerializeField] private List<RequiredMoney> _requiredMonies;
    [SerializeField] private TextMeshProUGUI moneyTxt;

    public int totalMoney;

    private void Awake()
    {
        _poolMoneyQueue = new Queue<GameObject>();
        foreach (var required in _requiredMonies)
        {
            required.OnPlayerEnter += RequiredMoneyInteractionWithPlayer;
        }
        _requiredMonies[0].Init(10, GameWorld.Instance.ScanningBeltManager.SpawnScanningBelt);
        _requiredMonies[1].Init(30, GameWorld.Instance.TruckManager.TruckSpawn);
    }

    private void Start()
    {
        UpdateMoneyTxt();
    }

    private void RequiredMoneyInteractionWithPlayer(RequiredMoney requiredMoney)
    {
        if (requiredMoney.currentAmount > 0)
        {
            if (totalMoney > 0) GameWorld.Instance.PlayerManager.PlayerGiveMoney(requiredMoney);
        }
        else
        {
            requiredMoney.gameObject.SetActive(false);
            requiredMoney.transform.SetParent(null);
            requiredMoney.Spawn();
        }
    }

    public GameObject MoneySpawn(Transform spawnPoint)
    {
        if (_poolMoneyQueue.Count > 0)
        {
            GameObject obj = _poolMoneyQueue.Dequeue();
            obj.SetActive(true);
            obj.transform.position = spawnPoint.position;
            obj.transform.rotation = Quaternion.identity;
            obj.transform.SetParent(spawnPoint);
            return obj;
        }
        else
        {
            GameObject newObj = Instantiate(_moneyPrefab, spawnPoint.position, Quaternion.identity, spawnPoint);
            return newObj;
        }
    }
    
    private void MoneyStacking(Transform basePos, GameObject money, int index)
    {
        int rowSize = 4;
        int colSize = 4;
        int layerSize = rowSize * colSize;

        float spacingX = 0.6f;
        float spacingZ = 0.25f;
        float spacingY = 0.1f;

        int layer = index / layerSize;
        int positionInLayer = index % layerSize;

        int row = positionInLayer / rowSize;
        int col = positionInLayer % colSize;

        float offsetX = (colSize - 1) * spacingX / 2f;
        float offsetZ = (rowSize - 1) * spacingZ / 2f;
        
        Vector3 targetPos = basePos.position + 
                            new Vector3(col * spacingX - offsetX, layer * spacingY, -row * spacingZ + offsetZ);

        money.transform.position = targetPos;
        money.transform.SetParent(basePos);
    }

    public void AddMoneyToStack(Transform basePos, Stack<GameObject> moneyStack, int amount)
    {
        for (int i = 0; i < amount * 5; i++)
        {
            GameObject money = MoneySpawn(basePos);
            moneyStack.Push(money);
            int idx = moneyStack.Count - 1;
            
            MoneyStacking(basePos, money, idx);
        }
    }
    
    public IEnumerator MoneyCurveMove(GameObject money, Transform start, Transform end, UnityAction onComplete)
    {
        bool isActive = money.gameObject.activeSelf;
        
        if(!isActive) money.gameObject.SetActive(true);
        
        float elapsedTime = 0.0f;
        float duration = 0.2f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            
            Vector3 peakPosition = (start.position + end.position) / 2 + Vector3.up * 1.0f;
            
            Vector3 m1 = Vector3.Lerp(start.position, peakPosition, t);
            Vector3 m2 = Vector3.Lerp(peakPosition, end.position, t);
            
            money.transform.position = Vector3.Lerp(m1, m2, t);
            yield return null;
        }

        if (isActive)
        {
            money.gameObject.SetActive(false);
            money.transform.SetParent(end.transform);
            _poolMoneyQueue.Enqueue(money.gameObject);
            onComplete?.Invoke();
        }
        
        UpdateMoneyTxt();
    }

    private void UpdateMoneyTxt()
    {
        moneyTxt.text = totalMoney.ToString();
    }
}
