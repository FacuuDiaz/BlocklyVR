using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PathTutorialMovement : MonoBehaviour
{
    [SerializeField] private int orientation = 0;
    [SerializeField] private Transform initialNode;
    [SerializeField] private Transform currentNode;
    [SerializeField] private Transform finalNode;
    [SerializeField] private TutorialActionsAvailables currentAction;
    public UnityEvent OnStart;
    public UnityEvent OnEnableScript;
    public UnityEvent OnComplete;
    public UnityEvent OnFailed;

    private int indexActions = 0;
    // Índice de la acción que se está ejecutando (-1 si todavía no arrancó). Lo usa el panel de ejecución.
    public static int ExecutingIndex = -1;
    public enum State { IDLE, PLAYER_MUST_MOVE, PLAYER_MOVING, PLAYER_STOP_MOVING, PLAYER_MUST_ROTATE, PLAYER_ROTATING, PLAYER_STOP_ROTATING, STOPPED, FINISHED }
    public static State state = State.IDLE;

    public enum TutorialActionsAvailables { Stop, Move, TurnRight, TurnLeft }

    public static TutorialActionsAvailables[] TutorialActions = new TutorialActionsAvailables[5];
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

    public void UpdateOrientationPlayer(TutorialActionsAvailables action)
    {
        if (action == TutorialActionsAvailables.TurnLeft)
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
    }

    private TutorialActionsAvailables GetAction()
    {
        try
        { 
            currentAction = TutorialActions[indexActions];
            indexActions++;
            ExecutingIndex = indexActions - 1;
            return currentAction;

        }
        catch
        {
            return TutorialActionsAvailables.Stop;
        }
    }

    private State NextAction()
    {
        TutorialActionsAvailables action = GetAction();
        if (action == TutorialActionsAvailables.Move)
        {
            return State.PLAYER_MUST_MOVE;
        }
        else if (action == TutorialActionsAvailables.TurnLeft || action == TutorialActionsAvailables.TurnRight)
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
        TutorialMovement Movement = GetComponent<TutorialMovement>();
        TutorialRotation Rotation = GetComponent<TutorialRotation>();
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
                    Movement.targetPoint = newTarget;
                    Movement.startMovement();
                }
                state = State.PLAYER_MOVING;
                break;
            case State.PLAYER_MOVING:
                if (Movement.state == TutorialMovement.State.IDLE) state = State.PLAYER_STOP_MOVING;
                break;
            case State.PLAYER_STOP_MOVING:
                state = NextAction();
                break;
            case State.PLAYER_MUST_ROTATE:
                UpdateOrientationPlayer(currentAction);
                if (currentAction == TutorialActionsAvailables.TurnLeft)
                    Rotation.StartRotationLeft();
                else
                    Rotation.StartRotationRight();
                state = State.PLAYER_ROTATING;
                break;
            case State.PLAYER_ROTATING:
                if (Rotation.state == TutorialRotation.State.IDLE) state = State.PLAYER_STOP_ROTATING;
                break;
            case State.PLAYER_STOP_ROTATING:
                state = NextAction();
                break;
            default:
                break;
        }
    }


    void Start()
    {
        OnStart.Invoke();

    }
    private void OnEnable()
    {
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
                if (GetComponent<TutorialMovement>().state == TutorialMovement.State.IDLE)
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
                if (GetComponent<TutorialRotation>().state == TutorialRotation.State.IDLE)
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
