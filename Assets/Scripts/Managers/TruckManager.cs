using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TruckManager : MonoBehaviour
{
    private Queue<GameObject> _poolTruckQueue;
    [SerializeField] private GameObject _truckPrefab;
    [SerializeField] private Transform _truckSpawnPoint;
    [SerializeField] private AudioClip _engineAudioClip;

    private void Awake()
    {
        _poolTruckQueue = new Queue<GameObject>();
    }

    private void TruckInteractionWithPlayer(Truck truck)
    {
        GameWorld.Instance.PlayerManager.PlayerGiveBoxToTruck(truck);
    }
    
    public void TruckSpawn()
    {
        Truck truck;
        if (_poolTruckQueue.Count > 0)
        {
            GameObject obj = _poolTruckQueue.Dequeue();
            obj.SetActive(true);
            obj.transform.position = _truckSpawnPoint.position;
            obj.transform.rotation = Quaternion.identity;
            truck = obj.GetComponent<Truck>();
        }
        else
        {
            GameObject newObj = Instantiate(_truckPrefab, _truckSpawnPoint.position, Quaternion.identity);
            truck = newObj.GetComponent<Truck>();
        }
        
        truck.Init();
        truck.OnPlayerEnter += TruckInteractionWithPlayer;
    }

    public IEnumerator TruckMoveAndDeactivate(Truck truck, bool isDeactivate)
    {
        GameWorld.Instance.audioSource.PlayOneShot(_engineAudioClip);
        float elapsedTime = 0.0f;
        float duration = 2.0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            truck.transform.position += truck.transform.right * (2.0f * Time.deltaTime);

            yield return null;
        }
        
        truck.gameObject.SetActive(false);
        _poolTruckQueue.Enqueue(truck.gameObject);

        if (isDeactivate)
        {
            yield return new WaitForSeconds(2.0f); 
            TruckSpawn();   
        }
    }
}
