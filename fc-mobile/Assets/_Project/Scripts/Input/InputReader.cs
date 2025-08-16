using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    public Vector2 Move { get; set; }
    public bool Sprint { get; set; }
    public bool Pass { get; set; }
    public bool Shoot { get; set; }

    public void OnMove(InputAction.CallbackContext ctx) => Move = ctx.ReadValue<Vector2>();
    public void OnSprint(InputAction.CallbackContext ctx) => Sprint = ctx.ReadValueAsButton();
    public void OnPass(InputAction.CallbackContext ctx) { if (ctx.performed) Pass = true; if (ctx.canceled) Pass = false; }
    public void OnShoot(InputAction.CallbackContext ctx) { if (ctx.performed) Shoot = true; if (ctx.canceled) Shoot = false; }
}
