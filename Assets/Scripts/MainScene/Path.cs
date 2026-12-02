using UnityEngine;
using UnityEngine.Events;

public class Path : MonoBehaviour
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
    public enum State { IDLE, PLAYER_MUST_MOVE, PLAYER_MOVING, PLAYER_STOP_MOVING, PLAYER_MUST_ROTATE, PLAYER_ROTATING, PLAYER_STOP_ROTATING, STOPPED }
    public State state = State.IDLE;

    public enum ActionsAvailables { Stop, Move, TurnRight, TurnLeft }
    public ActionsAvailables[] Actions;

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
        state = State.IDLE;
        //orientation = 0;
        currentNode = initialNode;
    }

    private ActionsAvailables GetAction()
    {
        try
        {
            currentAction = Actions[indexActions];
            indexActions++;
            return currentAction;
        }
        catch
        {
            ResetProgram();
            return GetAction();
            //return ActionsAvailables.Stop;
        }
    }

    private State NextAction()
    {
        ActionsAvailables action = GetAction();
        if (action == ActionsAvailables.Move)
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
        CarMovement Movement = GetComponent<CarMovement>();
        CarRotation Rotation = GetComponent<CarRotation>();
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
                    //PlayerMovement.targetPoint = newTarget;
                    //PlayerMovement.startMovement();
                }
                state = State.PLAYER_MOVING;
                break;
            case State.PLAYER_MOVING:
                if (Movement.state == CarMovement.State.IDLE) state = State.PLAYER_STOP_MOVING;
                break;
            case State.PLAYER_STOP_MOVING:
                state = NextAction();
                break;
            case State.PLAYER_MUST_ROTATE:
                UpdateOrientationPlayer(currentAction);
                if (currentAction == ActionsAvailables.TurnLeft)
                    Rotation.StartRotationLeft();
                else
                    Rotation.StartRotationRight();
                state = State.PLAYER_ROTATING;
                break;
            case State.PLAYER_ROTATING:
                if (Rotation.state == CarRotation.State.IDLE) state = State.PLAYER_STOP_ROTATING;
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
                if (GetComponent<CarMovement>().state == CarMovement.State.IDLE)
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
                if (GetComponent<CarRotation>().state == CarRotation.State.IDLE)
                {
                    NextState();
                }
                break;
            case State.PLAYER_STOP_ROTATING:
                NextState();
                break;
            case State.STOPPED:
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
