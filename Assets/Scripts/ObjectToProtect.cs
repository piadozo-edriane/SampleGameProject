using UnityEngine;

public class ObjectToProtect : Entity
{
    [Header("Extra details")]
    [SerializeField] private Transform player;
    protected override void Update()
    {
        characterFlip();
    }

    protected override void characterFlip()
    {
        if (player.transform.position.x > transform.position.x && facingRight == false)
        {
            Flip();
        }
        else if (player.transform.position.x < transform.position.x && facingRight == true)
        {
            Flip();
        }
    }

    protected override void Die()
    {
        anim.enabled = false;
        coll.enabled = false;

        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);

        Destroy(gameObject, 3);
        UI.instance.EnableGameOverUI();

    }
}
