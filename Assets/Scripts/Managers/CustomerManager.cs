using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class CustomerManager : MonoBehaviour
{
    private NavMeshPath _navMeshPath;
    private List<Customer> _customers;
    private Queue<GameObject> _poolCustomerQueue;
    private Queue<Customer> _waitingCustomers;
    private List<Vector3> _waitingPositions;
    
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _enterPoint;
    [SerializeField] private Transform _waitingPoint;
    [SerializeField] private Transform _payingPoint;
    [SerializeField] private List<Transform> _leavingPoint;
    [SerializeField] private GameObject[] customerPrefabArray;
    
    public Customer payingCustomer;
    public UnityAction<Customer> CustomerSpawned;

    private void Awake()
    {
        _navMeshPath = new NavMeshPath();
        _customers = new List<Customer>();
        _poolCustomerQueue = new Queue<GameObject>();
        _waitingCustomers = new Queue<Customer>();
        _waitingPositions = new List<Vector3>();
        CalculateLinePosition(_waitingPoint, _waitingPositions);

        payingCustomer = null;
        
        Customer[] allCustomers = FindObjectsOfType<Customer>();
        foreach (var customer in allCustomers)
        {
            _customers.Add(customer);
            customer.Init();
        }
    }

    private void Update()
    {
        CustomerAI();
    }

    private void Start()
    {
        StartCoroutine(StartSpawnLoop());
    }
    
    private void CustomerAI()
    {
        for (int i = _customers.Count - 1; i >= 0; --i)
        {
            Customer customer = _customers[i];

            switch (customer.state)
            {
                case CustomerState.Create:
                    OnChangeCustomerState(customer, CustomerState.Enter);
                    break;
                case CustomerState.Enter:
                    if (!customer.isProcessing) OnChangeCustomerState(customer, CustomerState.Waiting);
                    break;
                case CustomerState.Waiting:
                    if (!customer.isProcessing)
                    {
                        if (payingCustomer == null && _waitingCustomers.Count > 0)
                        {
                            payingCustomer = _waitingCustomers.Dequeue();
                            OnChangeCustomerState(payingCustomer, CustomerState.Paying);
                        }
                    }
                    break;
                case CustomerState.Paying:
                case CustomerState.Leaving:
                    break;
            }
        }
    }

    private void OnChangeCustomerState(Customer customer, CustomerState state)
    {
        if (customer.state != state)
        {
            customer.state = state;
            switch (customer.state)
            {
                case CustomerState.Create:
                    break;
                case CustomerState.Enter:
                    CustomerMove(customer, _enterPoint.position);
                    break;
                case CustomerState.Waiting:
                    _waitingCustomers.Enqueue(customer);
                    UpdateWaitingCustomerPosition();
                    break;
                case CustomerState.Paying:
                    UpdateWaitingCustomerPosition();
                    CustomerMove(customer, _payingPoint.position);
                    break;
                case CustomerState.Leaving:
                    if (!customer.isProcessing) StartCoroutine(Leaving(customer));
                    break;
            }
        }
    }
    
    private void CalculateLinePosition(Transform basePos, List<Vector3> positions)
    {
        Vector3 startPos = basePos.position;
        Vector3 direction = -basePos.right;

        for (int i = 0; i < 8; i++)
        {
            Vector3 position = startPos + direction * (i * 0.9f);
            positions.Add(position);
        }
    }

    private void UpdateWaitingCustomerPosition()
    {
        int idx = 0;
        foreach (var waitingCustomer in _waitingCustomers)
        {
            CustomerMove(waitingCustomer, _waitingPositions[idx]);
            idx++;
        }
    }

    private void CustomerMove(Customer customer, Vector3 destination)
    {
        if (_navMeshPath != null)
        {
            if (NavMesh.CalculatePath(customer.transform.position, destination, NavMesh.AllAreas, _navMeshPath))
            {
                switch (_navMeshPath.status)
                {
                    case NavMeshPathStatus.PathComplete:
                    case NavMeshPathStatus.PathPartial:
                        if (!customer.isProcessing) StartCoroutine(MovingByPath(customer, _navMeshPath.corners));
                        break;
                    case NavMeshPathStatus.PathInvalid:
                        break;
                }
            }
        }
        else
        {
            _navMeshPath = new NavMeshPath();
        }
    }

    private IEnumerator Leaving(Customer customer)
    {
        foreach (var leavingPoint in _leavingPoint)
        {
            if (leavingPoint == null) continue;
            CustomerMove(customer, leavingPoint.position);
            yield return new WaitUntil(() => customer.isProcessing == false);
        }

        _customers.Remove(customer);
        customer.gameObject.SetActive(false);
        _poolCustomerQueue.Enqueue(customer.gameObject);
    }

    private IEnumerator MovingByPath(Customer customer, Vector3[] path)
    {
        customer.isProcessing = true;
        customer.customerAnimator.SetFloat("x", 1.0f);
        int curIdx = 1;
        while (curIdx < path.Length)
        {
            Vector3 moveDir = path[curIdx] - customer.transform.position;
            float moveDist = moveDir.magnitude;
            moveDir.Normalize();
            
            if (moveDir != Vector3.zero) customer.transform.rotation = Quaternion.LookRotation(moveDir);
            
            while (moveDist > 0.0f)
            {
                float delta = 4.0f * Time.deltaTime;
                if (delta > moveDist) delta = moveDist;
                customer.transform.Translate(moveDir * delta, Space.World);
                moveDist -= delta;
                
                yield return null;
            }

            curIdx++;
            yield return null;
        }
        customer.isProcessing = false;
        customer.customerAnimator.SetFloat("x", 0.0f);
    }
    
    private IEnumerator StartSpawnLoop()
    {
        while (true)
        {
            if (_customers.Count < 5)
            {
                CustomerSpawn();
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    private void CustomerSpawn()
    {
        Customer customer;
        if (_poolCustomerQueue.Count > 0)
        {
            GameObject obj = _poolCustomerQueue.Dequeue();
            obj.SetActive(true);
            obj.transform.position = _spawnPoint.position;
            obj.transform.rotation = Quaternion.identity;
            customer = obj.GetComponent<Customer>();
        }
        else
        {
            GameObject newObj = Instantiate(customerPrefabArray[Random.Range(0, customerPrefabArray.Length)], _spawnPoint.position, Quaternion.identity);
            customer = newObj.GetComponent<Customer>();
        }
        
        customer.Init();
        _customers.Add(customer);
        
        CustomerSpawned?.Invoke(customer);

    }

    public Box CustomerGiveBox()
    {
        Customer customer = payingCustomer;

        if (customer.boxStack.Count <= 0)
        {
            if (payingCustomer == customer) payingCustomer = null;
            OnChangeCustomerState(customer, CustomerState.Leaving);
            return null;
        }

        return customer.boxStack.Pop();
    }
}
