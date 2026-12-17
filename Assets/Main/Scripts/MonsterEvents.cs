using UnityEngine;

public class MonsterEvents : MonoBehaviour
{
    public void OnAttackEvent()
    {
        Debug.Log("Animation Event: Attack triggered!");
    }
    public void IfHitEvent()
    {
        Debug.Log("Animation event: Monster got hit!");
    }
}