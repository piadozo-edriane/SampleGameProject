using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

public class Enemy : Entity
{
    private bool playerDetected;
    protected override void Update()
    {
        JumpCollision();
        MovementFunctionality();
        MovingAnimationMethod();
        characterFlip();
        AttemptToAttack();
    }

    protected override void MovementFunctionality()
    {
        if (canMove)
            rb.linearVelocity = new Vector2(facingDir * moveSpeed, rb.linearVelocity.y);

        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    protected override void AttemptToAttack()
    {
        if(playerDetected)
        {
            anim.SetTrigger("attackTrigger");
        }
    }

    protected override void JumpCollision()
    {
        base.JumpCollision();
        playerDetected = Physics2D.OverlapCircle(attackPoint.position, attackRadius, whatIsTarget);
    }

    protected override void Die()
    {
        anim.enabled = false;
        coll.enabled = false;

        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);

        Destroy(gameObject, 3);
        UI.instance.addKillCount();
    }
}
