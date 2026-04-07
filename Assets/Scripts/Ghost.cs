using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

using mvlib;

public class Ghost : MonoBehaviour {

    [SerializeField] private DynamicGameEvent scoreGhost;
    [SerializeField] private FloatEvent PowerStart;
    [SerializeField] private GameEvent PowerWarning;
    [SerializeField] private GameEvent PowerEnd;
    [SerializeField] private BoolVariable Paused;
    [SerializeField] private GameEvent StageReset;

    public enum State {
        Normal = 0,
        Scared = 1,
        Dead = 2,
        Holding = 3
    }

    public float moveSpeed = 1;
    [SerializeField] private int ghostType;
    private Animator animator;
    public MazeGrid grid;
    public EnemySpawn RespawnPoint;
    private Rigidbody2D rb;

    [SerializeField] private int basePoints;
    private Vector2 pos;
    [SerializeField] private MazeGrid.Directions moveDir;
    [SerializeField] private State state;

    private float moveToTargetSpeed = 1;
    [SerializeField] private bool isMovingToTarget = false;
    private Vector2 primaryTarget;
    private Vector2 secondaryTarget;
    private Action moveAction; // Action to run after completing move
    
    private void SwapTargets() {
        Vector2 temp = primaryTarget;
        primaryTarget = secondaryTarget;
        secondaryTarget = temp;
    }

    public void ReleaseGhost() {
        isMovingToTarget = false;
        state = State.Normal;
        animator?.SetInteger("ghostState", (int)State.Normal);
        moveDir = MazeGrid.Directions.None;
    }

    public void HoldGhost() {
        state = State.Holding;
        animator?.SetInteger("ghostState", (int)State.Normal);
        moveDir = MazeGrid.Directions.None;
    }

    public void MoveToTarget(Vector2 target, Action callback, float speed = -1) {
        if (speed <= 0)
            speed = moveSpeed;
        moveToTargetSpeed = speed;
        isMovingToTarget = true;
        primaryTarget = target;
        moveAction = callback;
    }    

    public void Wiggle(Vector2 targetA, Vector2 targetB, float speed = -1) {
        if (speed <= 0)
            speed = moveSpeed;
        moveToTargetSpeed = speed;
        isMovingToTarget = true;
        primaryTarget = targetA;
        secondaryTarget = targetB;
        moveAction = SwapTargets;
    }




    void OnEnable() {
        PowerStart.Register(OnPowerStart);
        PowerWarning.Register(OnPowerAlmostOver);
        PowerEnd.Register(OnPowerEnd);
        StageReset.Register(OnStageReset);
    }

    void OnDisable() {
        PowerStart.Deregister(OnPowerStart);
        PowerWarning.Deregister(OnPowerAlmostOver);
        PowerEnd.Deregister(OnPowerEnd);
        StageReset.Deregister(OnStageReset);
    }

    // Start is called before the first frame update
    void Start() {
        animator = GetComponent<Animator>();
        pos = grid.ConvertToLocal(transform.position);
        rb = GetComponent<Rigidbody2D>();
        animator.SetInteger("ghostState", (int)State.Normal);
        animator.SetInteger("ghostType", ghostType);
        animator.SetBool("flashing", false);
    }

    void UpdateMoveDirection() {
        // Get flag for the input direction
        MazeGrid.Directions validDirs = grid.GetValidDirections(pos);
        if (moveDir == MazeGrid.Directions.None) 
            moveDir = MazeGrid.PickDirection(validDirs, UnityEngine.Random.Range(0, MazeGrid.CountDirections(validDirs)));

        int validDirCount = MazeGrid.CountDirections(validDirs);
        if (validDirCount == 1) { // At deadend
            moveDir = validDirs;
        } else if (validDirCount >= 2) { 
            // Remove the direction we came from
            validDirs = validDirs & ~MazeGrid.GetOpposite(moveDir);
            moveDir = MazeGrid.PickDirection(validDirs, UnityEngine.Random.Range(0, MazeGrid.CountDirections(validDirs)));
        } else {
            moveDir = MazeGrid.Directions.None;
        }
    }

    

    // Update is called once per frame
    void Update() {
        if (Paused.Value)
            return;
        UpdateMovement();
    }

    private void UpdateMovement() {

        if (!isMovingToTarget) {
            float remainingMovement = moveSpeed * Time.deltaTime;
            do {
                UpdateMoveDirection();
                pos = grid.MoveDirection(pos, moveDir, ref remainingMovement);

            } while (moveDir != MazeGrid.Directions.None && remainingMovement > 0);

            if (moveDir != MazeGrid.Directions.None) {
                Vector2 moveDirVector = MazeGrid.DirectionsToVector(moveDir);
                animator.SetFloat("moveX", moveDirVector.x);
                animator.SetFloat("moveY", moveDirVector.y);
            }        
        } else {
            float remainingMovement = moveToTargetSpeed * Time.deltaTime;
            Vector2 oldPos = pos;
            pos.x = Mathf.MoveTowards(pos.x, primaryTarget.x, remainingMovement);
            remainingMovement -= Mathf.Abs(pos.x - oldPos.x);
            if (remainingMovement > 0)
                pos.y = Mathf.MoveTowards(pos.y, primaryTarget.y, remainingMovement);
            Vector2 totalMovement = pos-oldPos;
            //Debug.LogFormat("Pos: {0},{1}   Target: {2},{3}",pos.x,pos.y, primaryTarget.x, primaryTarget.y);
            if (pos.x == primaryTarget.x && pos.y == primaryTarget.y) {
                moveAction?.Invoke();

            }

            animator.SetFloat("moveX", totalMovement.x);
            animator.SetFloat("moveY", totalMovement.y);

        }
        rb.MovePosition(grid.ConvertFromLocal2D(pos));
    }

    void OnCollisionEnter2D(Collision2D col) {
        if (state == State.Dead || state == State.Holding)
            return;
        if (col.transform.CompareTag("player")) {
            if (state == State.Scared) {
                this.Die(true);                
            }
            else if (state == State.Normal) {
                Player player = col.transform.GetComponent<Player>();
                player.Die();
            }
        }

    }

    void OnPowerStart() {
        if (state == State.Normal) {
            animator.SetInteger("ghostState", (int)State.Scared);
            animator.SetBool("flashing", false);
            state = State.Scared;
        }
    }

    void OnPowerAlmostOver() {
        if (state== State.Scared) {
            animator.SetBool("flashing", true);
        }
    }

    void OnPowerEnd() {
        if (state == State.Scared) {
            animator.SetInteger("ghostState", (int)State.Normal);
            state = State.Normal;
        }
    }

    void OnStageReset() {
        Destroy(this.gameObject);
    }

    public void Die(bool addScore = false) {
        switch (state) {
        case State.Normal:
        case State.Scared:
            if (addScore) {
                scoreGhost.Raise<int, Vector2>(basePoints, new Vector2(transform.position.x, transform.position.y));
            }
            animator.SetInteger("ghostState", (int)State.Dead);
            state = State.Dead;
            var audioSource = GetComponent<AudioSource>();
            audioSource?.Play();
            RespawnPoint.StartRespawn();
            break;
        case State.Dead:
            break;
        case State.Holding:
            break;
        }
    }
}