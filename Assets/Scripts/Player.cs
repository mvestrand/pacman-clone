using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Audio;

using mvlib;

public class Player : MonoBehaviour {

    [SerializeField] private GameEvent StageReset;
    [SerializeField] private BoolVariable Paused;
    public float moveSpeed = 1;
    private Animator animator;
    public MazeGrid grid;
    private Rigidbody2D rb;
    private AudioSource _audioSource;
    [SerializeField] AudioClip wakaSound;
    [SerializeField] AudioClip deathSound;


    private Vector2 pos;
    private MazeGrid.Directions moveDir;
    private bool dead;
    [SerializeField] private float eatingSpeedModifier = 0.8f;

    void OnEnable() {
        StageReset.Register(OnStageReset);
    }
    void OnDisable() {
        StageReset.Deregister(OnStageReset);
    }

    private int eatingPellets = 0;
    public bool IsEating { get {return eatingPellets > 0;}}

    public void BeginEating() {
        eatingPellets++;
        _audioSource.loop = true;
        if (eatingPellets == 1 && !_audioSource.isPlaying) {
            _audioSource.clip = wakaSound;
            _audioSource.Play();
        }
    }

    public void EndEating() {
        eatingPellets--;
        if (eatingPellets == 0 && _audioSource.clip == wakaSound) {
            _audioSource.loop = false;
        }
    }


    // Start is called before the first frame update
    void Start() {
        _audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        pos = grid.ConvertToLocal(transform.position);
        dead = false;
        rb = GetComponent<Rigidbody2D>();
    }

    void UpdateMoveDirection(Vector2 rawInput) {
        // Get flag for the input direction
        MazeGrid.Directions inputDirs = MazeGrid.VectorToDirections(rawInput);
        MazeGrid.Directions validDirs = grid.GetValidDirections(pos);

        // Check if we have input in a new valid direction
        if ((inputDirs & validDirs & ~moveDir) != MazeGrid.Directions.None) {

            moveDir = MazeGrid.PickDirection(inputDirs & validDirs & ~moveDir);
        }
        // Stop moving if we can no longer move in the same direction
        if ((moveDir & validDirs) == MazeGrid.Directions.None) {
            moveDir = MazeGrid.Directions.None;
        }
    }

    // Update is called once per frame
    void Update() {
        if (dead)
            return;
        if (Paused.Value)
            return;

        Vector2 rawInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        float remainingMovement = moveSpeed * Time.deltaTime;
        if (IsEating)
            remainingMovement *= eatingSpeedModifier;

        do {
            UpdateMoveDirection(rawInput);
            pos = grid.MoveDirection(pos, moveDir, ref remainingMovement);

        } while (moveDir != MazeGrid.Directions.None && remainingMovement > 0);

        if (moveDir != MazeGrid.Directions.None) {
            Vector2 moveDirVector = MazeGrid.DirectionsToVector(moveDir);
            animator.SetFloat("moveX", moveDirVector.x);
            animator.SetFloat("moveY", moveDirVector.y);
            animator.SetBool("moving", true);
        } else {
            animator.SetBool("moving", false);
        }

        rb.MovePosition(grid.ConvertFromLocal2D(pos));
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (Paused.Value)
            return;
        if (other.CompareTag("collectable")) {
            var collectable = other.GetComponent<ICollectable>();
            collectable?.Collect();
        }
    }

    public void OnStageReset() {
        Destroy(this.gameObject);
    }

    public void Die() {
        _audioSource.Stop();
        dead = true;
        animator.SetBool("dead", true);
        _audioSource.PlayOneShot(deathSound);
        GameController.Instance.OnPlayerDeath();        
    }
}
