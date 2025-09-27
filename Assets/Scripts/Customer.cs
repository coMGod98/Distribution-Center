using System.Collections.Generic;
using UnityEngine;

public enum CustomerState
{
    Create, Enter, Waiting, Paying,Leaving
}

public class Customer : MonoBehaviour
{
    public Animator customerAnimator;
    public CustomerState state;
    public bool isProcessing;

    public Transform boxPoint;
    public Stack<Box> boxStack;

    private void Awake()
    {
        customerAnimator = GetComponentInChildren<Animator>();
        boxStack = new Stack<Box>();
    }

    public void Init()
    {
        state = CustomerState.Create;
        isProcessing = false;
        
        boxStack.Clear();
    }
}
