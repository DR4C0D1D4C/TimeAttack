using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject timer;
    [SerializeField] private GameObject gameOver;

    [Header("Valores")]
    [SerializeField] private float movementForce = 7.0f;
    [SerializeField] private float jumpForce = 7.0f;
    [SerializeField] private float startingTime = 20.0f;
    [SerializeField] private float pickUpExtraTime = 5.0f;

    PlayerBaseState _currentState;
    PlayerStateFactory _states;

    public PlayerBaseState CurrentState { get { return _currentState; } set { _currentState = value; } }
}
