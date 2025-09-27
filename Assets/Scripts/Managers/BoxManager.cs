using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BoxManager : MonoBehaviour
{
    private Queue<GameObject> _poolBoxQueue;
    [SerializeField] private GameObject _boxPrefab;
    
    private void Awake()
    {
        _poolBoxQueue = new Queue<GameObject>();
        GameWorld.Instance.CustomerManager.CustomerSpawned += BoxSpawn;
    }

    private void BoxSpawn(Customer customer)
    {
        int count = Random.Range(1, 6);
        for (int i = 0; i < count; i++)
        {
            Box box;
            if (_poolBoxQueue.Count > 0)
            {
                GameObject obj = _poolBoxQueue.Dequeue();
                obj.SetActive(true);
                obj.transform.position = customer.boxPoint.position + new Vector3(0f, i * 0.5f, 0);
                obj.transform.rotation = Quaternion.identity;
                obj.transform.SetParent(customer.boxPoint);
                box = obj.GetComponent<Box>();
            }
            else
            {
                GameObject newObj = Instantiate(_boxPrefab, customer.boxPoint.position + new Vector3(0f, i * 0.5f, 0), Quaternion.identity, customer.boxPoint);
                box = newObj.GetComponent<Box>();
            }
            box.BoxState = BoxState.Pending;
            customer.boxStack.Push(box);
        }
    }

    public void BoxMoveAndDeactivate(Truck truck, Box box)
    {
        StartCoroutine(BoxCurveMove(truck.boxPoint, box, 0, 2.0f, () =>
        {
            box.gameObject.SetActive(false);
            _poolBoxQueue.Enqueue(box.gameObject);
            if (truck.curBoxCount == truck.maxBoxCount)
            {
                StartCoroutine(GameWorld.Instance.TruckManager.TruckMoveAndDeactivate(truck, true));
            }
        }));
    }

    public IEnumerator BoxStraightMove(Transform start, Transform end, Transform stackPoint, Stack<Box> startStack, Stack<Box> endStack, BoxState boxState)
    {
        float elapsedTime = 0.0f;
        float duration = 3.0f;
        Box box = startStack.Pop();
        box.transform.position = start.position;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            box.transform.position = Vector3.Lerp(start.position, end.position, t);

            yield return null;
        }
        
        endStack.Push(box);
        int idx = endStack.Count - 1;
        box.BoxState = boxState;
        
        BoxStacking(stackPoint, box, idx);
    }
    
    public void BoxStacking(Transform basePos, Box box, int index)
    {
        int rowSize = 4;
        int colSize = 4;
        int layerSize = rowSize * colSize;

        float spacingX = 0.6f;
        float spacingZ = 0.6f;
        float spacingY = 0.5f;

        int layer = index / layerSize;
        int positionInLayer = index % layerSize;

        int row = positionInLayer / rowSize;
        int col = positionInLayer % colSize;

        float offsetX = (colSize - 1) * spacingX / 2f;
        float offsetZ = (rowSize - 1) * spacingZ / 2f;
        
        Vector3 targetPos = basePos.position + 
                            new Vector3(col * spacingX - offsetX, layer * spacingY, -row * spacingZ + offsetZ);
        
        box.transform.position = targetPos;
        box.transform.rotation = Quaternion.identity;
        box.transform.SetParent(basePos);
    }
    
    public IEnumerator BoxCurveMove(Transform destination, Box box, int index, float peak, UnityAction OnComplete)
    {
        float elapsedTime = 0.0f;
        float duration = 0.2f;
        Vector3 startPos = box.transform.position;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            Vector3 targetPos = destination.position + new Vector3(0, index * 0.5f, 0);
            Vector3 peakPos = (startPos + targetPos) / 2 + Vector3.up * peak;

            Vector3 m1 = Vector3.Lerp(startPos, peakPos, t);
            Vector3 m2 = Vector3.Lerp(peakPos, targetPos, t);

            box.transform.position = Vector3.Lerp(m1, m2, t);
            
            yield return null;
        }
        
        box.transform.position = destination.position + new Vector3(0, index * 0.5f, 0);
        box.transform.SetParent(destination);
        box.transform.localRotation = Quaternion.identity;

        OnComplete?.Invoke();
    }
}
