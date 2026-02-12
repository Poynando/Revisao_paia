using System;
using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] private float movespeed;
    private InputControls inputcontrols;
    //private Vector2 InputDirection;
    private Rigidbody rb;
    private Vector2 InputDirection => inputcontrols.Player.Move.ReadValue<Vector2>();
    private void Awake()
    
    {
        rb = GetComponent<Rigidbody>();
        inputcontrols = new InputControls();
        inputcontrols.Enable();
       // InputControls.PlayerActions.Move.performed += HandleMovement;
    }

    //private void HandleMovement(InputAction.CallbackContext obj)
  //  {
//InputDirection =obj.ReadValue<Vector2>();
  //  }

    private void Update()
    {
        float moveX = InputDirection.x * movespeed * Time.deltaTime;
        float moveZ = InputDirection.y * movespeed * Time.deltaTime;
        transform.Translate(moveX,0, moveZ );
    }

    private void OnDestroy()
    {
        throw new NotImplementedException();
    }

    private void OnDisable()
    {
        inputcontrols.Disable();
    }

    private void OnCollisionEnter(Collision other)
    {
        print("you die"+ other.transform.name);
    }
}
   
