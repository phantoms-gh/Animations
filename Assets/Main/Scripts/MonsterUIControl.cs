using UnityEngine;
using UnityEngine.UI;

public class MonsterUIControl : MonoBehaviour
{
    public Animator monsterAnimator;
    public Button attackButton;
    public Button hitButton;

    void Start()
    {
        attackButton.onClick.AddListener(() => monsterAnimator.SetTrigger("Attack"));
        hitButton.onClick.AddListener(() => monsterAnimator.SetTrigger("Damage"));
    }
}