using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator playerAnimator;
    public int maxBoxCount;
    public Transform boxPoint;
    public Stack<Box> boxStack;

    private void Awake()
    {
        playerAnimator = GetComponentInChildren<Animator>();
        maxBoxCount = 4;
        boxStack = new Stack<Box>();
    }
}
