using UnityEngine;

public class CameraAnchor : MonoBehaviour
{
    [SerializeField] private Player _targetPlayer;
    [SerializeField] private Vector3 offset;

    private void Update()
    {
        transform.position = _targetPlayer.transform.position + offset;
    }
}
