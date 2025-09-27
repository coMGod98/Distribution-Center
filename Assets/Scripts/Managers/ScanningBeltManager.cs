using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ScanningBeltManager : MonoBehaviour
{
    [SerializeField] private GameObject _scanningBeltPrefab;
    [SerializeField] private Transform _scanningBeltSpawnPoint;
    private List<ScanningBelt> _scanningBelts;

    private void Awake()
    {
        _scanningBelts = new List<ScanningBelt>();
    }

    private void Update()
    {
        foreach (var scanningBelt in _scanningBelts)
        {
            ScanningBeltCheckPlayerInZone(scanningBelt);
            if (!scanningBelt.isProcessing && scanningBelt.paidBoxStack.Count > 0)
            {
                StartCoroutine(ScanningBeltGetBox(scanningBelt));
            }
        }
    }

    private IEnumerator ScanningBeltGetBox(ScanningBelt scanningBelt)
    {
        scanningBelt.isProcessing = true;
        while (scanningBelt.paidBoxStack.Count > 0)
        {
            StartCoroutine(GameWorld.Instance.BoxManager.BoxStraightMove(scanningBelt.startBoxPoint, scanningBelt.endBoxPoint, scanningBelt.scannedBoxPoint, 
                scanningBelt.paidBoxStack, scanningBelt.scannedBoxStack, BoxState.Scanned));
            
            yield return new WaitForSeconds(2.0f);
        }
        scanningBelt.isProcessing = false;
    }

    private IEnumerator ScanningBeltGiveOverTime(ScanningBelt scanningBelt)
    {
        while (scanningBelt.playerInBoxZone)
        {
            Box box = scanningBelt.scannedBoxStack.Pop();
            GameWorld.Instance.PlayerManager.PlayerGetBox(box);

            yield return new WaitForSeconds(0.1f);
        }
    }

    private void ScanningBeltCheckPlayerInZone(ScanningBelt scanningBelt)
    {
        if (scanningBelt.scannedBoxStack.Count > 0
            && Vector3.Distance(scanningBelt.scannedBoxPoint.transform.position, GameWorld.Instance.PlayerManager.player.transform.position) < 1.5f 
            && GameWorld.Instance.PlayerManager.player.boxStack.Count < GameWorld.Instance.PlayerManager.player.maxBoxCount)
        {
            if (!scanningBelt.playerInBoxZone)
            {
                scanningBelt.playerInBoxZone = true;
                StartCoroutine(ScanningBeltGiveOverTime(scanningBelt));
            }
        }
        else
        {
            scanningBelt.playerInBoxZone = false;
        }
    }

    private void ScanningBeltInteractionWithPlayer(ScanningBelt scanningBelt)
    {
        GameWorld.Instance.PlayerManager.PlayerGiveBoxToBelt(scanningBelt);
    }

    public void SpawnScanningBelt()
    {
        GameObject newObj = Instantiate(_scanningBeltPrefab, _scanningBeltSpawnPoint.position, Quaternion.identity,
            _scanningBeltSpawnPoint);
        ScanningBelt scanningBelt = newObj.GetComponent<ScanningBelt>();
        _scanningBelts.Add(scanningBelt);
        scanningBelt.OnPlayerEnter += ScanningBeltInteractionWithPlayer;
    }
}
