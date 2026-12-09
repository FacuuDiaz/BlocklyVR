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
    public enum State { IDLE, PLAYER_MUST_MOVE, PLAYER_MOVING, PLAYER_STOP_MOVING, PLAYER_MUST_ROTATE, PLAYER_ROTATING, PLAYER_STOP_ROTATING, STOPPED, FINISHED }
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
        // Sin acciones: antes el catch se llamaba a sí mismo y terminaba en StackOverflow.
        if (Actions == null || Actions.Length == 0)
            return ActionsAvailables.Stop;

        // Al terminar la lista se reinicia el recorrido (el auto del menú da vueltas en loop).
        if (indexActions >= Actions.Length)
            ResetProgram();

        currentAction = Actions[indexActions];
        indexActions++;
        return currentAction;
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

    // Componentes cacheados: antes se buscaban con GetComponent en cada frame (10 autos en el menú).
    private CarMovement Movement;
    private CarRotation Rotation;

    private void Awake()
    {
        Movement = GetComponent<CarMovement>();
        Rotation = GetComponent<CarRotation>();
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
                if (Movement.state == CarMovement.State.IDLE)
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
                if (Rotation.state == CarRotation.State.IDLE)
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
