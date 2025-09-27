using System;
using UnityEngine;

public class GameWorld : Singleton<GameWorld>
{
   [SerializeField] private PlayerManager _playerManager;
   [SerializeField] private CustomerManager _customerManager;
   [SerializeField] private CounterManager _counterManager;
   [SerializeField] private BoxManager _boxManager;
   [SerializeField] private MoneyManager _moneyManager;
   [SerializeField] private ScanningBeltManager _scanningBeltManager;
   [SerializeField] private TruckManager _truckManager;

   public PlayerManager PlayerManager => _playerManager;
   public CustomerManager CustomerManager => _customerManager;
   public CounterManager CounterManager => _counterManager;
   public BoxManager BoxManager => _boxManager;
   public MoneyManager MoneyManager => _moneyManager;
   public ScanningBeltManager ScanningBeltManager => _scanningBeltManager;
   public TruckManager TruckManager => _truckManager;

   public AudioSource audioSource;
}
