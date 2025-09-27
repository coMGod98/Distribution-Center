using UnityEngine;

public enum BoxState
{
    Pending, Paid, WaitScanning, Scanned
}
public class Box : MonoBehaviour
{
    public BoxState BoxState;
}
