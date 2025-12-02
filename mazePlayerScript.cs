using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections;

public class mazePlayerScript : MonoBehaviour
{
    [SerializeField] private Vector2 moveInput;
    [SerializeField] private Vector2 oldPos;
    [SerializeField] private Vector2 pos;
    [SerializeField] private bool collided;
    public static event Action<string> mazeExit;
    private bool isMoving = false;
    [SerializeField] Transform trans;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] float speed;
    [SerializeField] private InputAction moveAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //oldPos = new Vector2(trans.position.x, trans.position.y);
        pos = new Vector2(trans.position.x, trans.position.y);
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        if(moveInput != Vector2.zero && !isMoving)
        {
            oldPos = rb.position;
            moveInput.x = Mathf.Round(moveInput.x);
            moveInput.y = Mathf.Round(moveInput.y);
            Vector2 newPos = rb.position + moveInput;

            if (newPos.x <= 9 && newPos.x >= 0 && newPos.y <= 9 && newPos.y >= 0)
            {
                pos = newPos;
                isMoving = true;
            }
            else
            {
                Debug.Log("NOPE");
            }
            
        }

        if (isMoving)
        {
            Vector2 newPos = Vector2.MoveTowards(rb.position, pos, speed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);

            if (Vector2.Distance(rb.position, pos) < 0.01f)
            {
                rb.MovePosition(pos);
                isMoving = false;
            }
        }
    }

/*
    void OnMove(InputValue movevalue)
    {
        if (isMoving) return;
        oldPos = rb.position;

        print("move input recieved");

        moveInput = movevalue.Get<Vector2>();
        
    }
*/

    void OnCollisionEnter2D(Collision2D collider)
    {
        print(collider.gameObject.tag);
        if (collider.gameObject.tag == "mazeCellWall")
        {
            print("WALL!");
            rb.position = oldPos;
            isMoving = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        print(other.gameObject.tag);
        if (other.gameObject.tag == "mazeCell")
        {
            mazeCellData cell = other.gameObject.GetComponent<mazeCellData>();
            if (cell.goodExit)
            {
                mazeExit?.Invoke("good");
            }
            else if (cell.badExit)
            {
                mazeExit?.Invoke("bad");
            }
        }
    }

}
