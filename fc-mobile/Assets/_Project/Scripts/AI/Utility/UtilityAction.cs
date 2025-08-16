using UnityEngine;

public abstract class UtilityAction : MonoBehaviour
{
    protected Blackboard bb;
    protected Ball ball;
    public float weight = 1f;
    protected virtual void Awake(){ bb = GetComponent<Blackboard>(); ball = FindObjectOfType<Ball>(); }
    public abstract float Score();
    public abstract void Execute();
}
