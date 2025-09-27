using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private Joystick _joystick;
    [SerializeField] private AudioClip _getAudioClip;
    [SerializeField] private AudioClip _giveAudioClip;
    [SerializeField] private AudioClip _stackAudioClip;
    
    public Player player;
    private void Update()
    {
        PlayerMove();
    }

    private void PlayerMove()
    {
        Vector2 dir = _joystick.InputDirection;
        Vector3 move = Vector3.zero;
        move.x = dir.x;
        move.z = dir.y;

        if (dir != Vector2.zero)
        {
            player.transform.Translate(move * (5f * Time.deltaTime), Space.World);
            player.transform.rotation = Quaternion.LookRotation(move);
        }
        
        player.playerAnimator.SetFloat("x", dir.magnitude);
    }

    public void PlayerGetBox(Box box)
    {
        player.boxStack.Push(box);
        GameWorld.Instance.audioSource.PlayOneShot(_getAudioClip);
        StartCoroutine(GameWorld.Instance.BoxManager.BoxCurveMove(player.boxPoint, box, player.boxStack.Count - 1, 1.0f, null));
    }

    public void PlayerGetMoney(GameObject money)
    {
        GameWorld.Instance.audioSource.PlayOneShot(_getAudioClip);
        GameWorld.Instance.MoneyManager.totalMoney += 1;
        StartCoroutine(GameWorld.Instance.MoneyManager.MoneyCurveMove(money, money.transform, player.transform, null));
    }

    public void PlayerGiveBoxToTruck(Truck truck)
    {
        if (player.boxStack.Count > 0)
        {
            Box box = player.boxStack.Peek();
            if (box.BoxState == BoxState.Scanned)
            {
                if (truck.maxBoxCount > truck.curBoxCount)
                {
                    GameWorld.Instance.audioSource.PlayOneShot(_giveAudioClip);
                    box = player.boxStack.Pop();
                    truck.curBoxCount++;
                    GameWorld.Instance.BoxManager.BoxMoveAndDeactivate(truck, box);
                }
            }
        }
    }
    
    public void PlayerGiveBoxToBelt(ScanningBelt scanningBelt)
    {
        while (player.boxStack.Count > 0)
        {
            Box box = player.boxStack.Peek();
            if (box.BoxState == BoxState.Paid)
            {
                GameWorld.Instance.audioSource.PlayOneShot(_stackAudioClip);
                box = player.boxStack.Pop();
                scanningBelt.paidBoxStack.Push(box);
                int idx = scanningBelt.paidBoxStack.Count - 1;
                
                GameWorld.Instance.BoxManager.BoxStacking(scanningBelt.paidBoxPoint, box, idx);
            }
            else
            {
                break;
            }
        }
    }

    public void PlayerGiveMoney(RequiredMoney requiredMoney)
    {
        GameWorld.Instance.audioSource.PlayOneShot(_giveAudioClip);
        GameWorld.Instance.MoneyManager.totalMoney -= 1;
        requiredMoney.currentAmount--;
        GameObject money = GameWorld.Instance.MoneyManager.MoneySpawn(player.transform);
        StartCoroutine(GameWorld.Instance.MoneyManager.MoneyCurveMove(money, money.transform, requiredMoney.transform,
            () =>
            {
                requiredMoney.moneyText.text = requiredMoney.currentAmount.ToString();
            }));
    }
}
