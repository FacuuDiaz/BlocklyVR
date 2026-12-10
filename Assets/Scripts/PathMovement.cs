using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class PathMovement : MonoBehaviour
{
    [SerializeField] private int orientation = 0;
    [SerializeField] private Transform initialNode;
    [SerializeField] private Transform currentNode;
    [SerializeField] private Transform finalNode;
    [SerializeField] private ActionsAvailables currentAction;
    public UnityEvent OnStart;
    public UnityEvent OnEnableScript;
    public UnityEvent OnComplete;
    public UnityEvent OnFailed;
    public UnityEvent OnTerminated;

    private int indexActions = 0;
    // Índice de la acción que se está ejecutando (-1 si todavía no arrancó). Lo usa el panel de ejecución.
    public static int ExecutingIndex = -1;
    public enum State { IDLE, PLAYER_MUST_MOVE, PLAYER_MOVING, PLAYER_STOP_MOVING, PLAYER_MUST_ROTATE, PLAYER_ROTATING, PLAYER_STOP_ROTATING, STOPPED, FINISHED }
    public static State state = State.IDLE;

    public enum ActionsAvailables { Stop, Move, TurnRight, TurnLeft }

    public static ActionsAvailables[] Actions = new ActionsAvailables[25];
    public Transform GetNextTargetNode(Transform node)
    {
        Node script = node.gameObject.GetComponent<Node>();
        Transform nextTargetPoint = script.GetNextPoint(orientation);
        return nextTargetPoint;
    }

    public void UpdateCurrentNode(Transform node)
    {
        if (node != null)
        {
            currentNode = node;
        }
    }

    public void UpdateOrientationPlayer(ActionsAvailables action)
    {
        if (action == ActionsAvailables.TurnLeft)
        {
            orientation++;
            orientation %= 4;
        }
        else
        {
            orientation--;
            orientation = ((orientation % 4) + 4) % 4;
        }
    }

    public void ResetProgram()
    {
        indexActions = 0;
        ExecutingIndex = -1;
        state = State.IDLE;
        orientation = 0;
        currentNode = initialNode;
    }

    public void ResetPlayer()
    {
        transform.position = initialNode.transform.position;
        transform.rotation = initialNode.transform.rotation;
        if (BuildPath.currentFinalLevel == 2)
        {
            transform.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);
            transform.eulerAngles = new Vector3(0, 90, 0);
        }
        if (BuildPath.currentFinalLevel == 3)
        {
            transform.rotation = new Quaternion(0, 0.702645957f, 0, -0.711539626f);
            transform.eulerAngles = new Vector3(0, 270f, 0);


        }
    }

    private ActionsAvailables GetAction()
    {
        try
        {
            currentAction = Actions[indexActions];
            indexActions++;
            ExecutingIndex = indexActions - 1;
            return currentAction;

        }
        catch
        {
            return ActionsAvailables.Stop;
        }
    }

    private State NextAction()
    {
        ActionsAvailables action = GetAction();
        if (action ==  ActionsAvailables.Move)
        {
            return State.PLAYER_MUST_MOVE;
        }
        else if (action == ActionsAvailables.TurnLeft || action == ActionsAvailables.TurnRight)
        {
            return State.PLAYER_MUST_ROTATE;
        }
        else
        {
            return State.STOPPED;
        }
        
    }


    private void NextState()
    {
        switch (state)
        {
            case State.IDLE:
                state = NextAction();
                break;
            case State.PLAYER_MUST_MOVE:
                Transform newTarget = GetNextTargetNode(currentNode);
                if (newTarget != null)
                {
                    UpdateCurrentNode(newTarget);
                    PlayerMovement.targetPoint = newTarget;
                    PlayerMovement.startMovement();
                }
                state = State.PLAYER_MOVING;
                break;
            case State.PLAYER_MOVING:
                if (PlayerMovement.state == PlayerMovement.State.IDLE) state = State.PLAYER_STOP_MOVING;
                break;
            case State.PLAYER_STOP_MOVING:
                state = NextAction();
                break;
            case State.PLAYER_MUST_ROTATE:
                UpdateOrientationPlayer(currentAction);
                if (currentAction == ActionsAvailables.TurnLeft)
                    PlayerRotation.StartRotationLeft();
                else
                    PlayerRotation.StartRotationRight();
                state = State.PLAYER_ROTATING;
                break;
            case State.PLAYER_ROTATING:
                if (PlayerRotation.state == PlayerRotation.State.IDLE) state = State.PLAYER_STOP_ROTATING;
                break;
            case State.PLAYER_STOP_ROTATING:
                state = NextAction();
                break;
            default:
                break;
        }
    }

    void InitializeNodes()
    {
        if (BuildPath.InitialNode != null)
        {
            initialNode = BuildPath.InitialNode.transform;
        }
        if (BuildPath.FinalNode != null)
        {
            finalNode = BuildPath.FinalNode.transform;
        }
    }

    void Start()
    {
        OnStart.Invoke();

    }
    private void OnEnable()
    {
        InitializeNodes();
        OnEnableScript.Invoke();
    }
    void Update()
    {
        switch (state)
        {
            case State.IDLE:
                NextState();
                break;
            case State.PLAYER_MUST_MOVE:
                NextState();
                break;
            case State.PLAYER_MOVING:
                if (PlayerMovement.state == PlayerMovement.State.IDLE)
                {
                    NextState();
                }
                break;
            case State.PLAYER_STOP_MOVING:
                NextState();
                break;
            case State.PLAYER_MUST_ROTATE:
                NextState();
                break;
            case State.PLAYER_ROTATING:
                if (PlayerRotation.state == PlayerRotation.State.IDLE)
                {
                    NextState();
                }
                break;
            case State.PLAYER_STOP_ROTATING:
                NextState();
                break;
            case State.STOPPED:
                // Pasar a FINISHED ANTES de invocar los eventos: antes se quedaba en STOPPED
                // y OnComplete/OnFailed se disparaban en cada frame. Si un listener llama a
                // ResetProgram (IDLE), ese valor se respeta.
                state = State.FINISHED;
                if (currentNode == finalNode)
                {
                    OnComplete.Invoke();
                    if (BuildPath.currentFinalLevel >= 3)
                        OnTerminated.Invoke();
                }
                else
                {
                    OnFailed.Invoke();
                }
                break;
            default:
                break;
        }

    }

}
