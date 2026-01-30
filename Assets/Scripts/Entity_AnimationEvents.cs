using UnityEngine;

public class Entity_AnimationEvents : MonoBehaviour
{
    private Entity player;

    private void Awake()
    {
        player = GetComponentInParent<Entity>();
    }

    public void DamageEnemies()
    {
        player.DamageEnemies();
    }

    private void EnableMovementAndJump()
    {
        player.enabledJumpAndMovement(true);

    }

    private void DisabledMovementAndJump()
    {
        player.enabledJumpAndMovement(false);
    }
}
