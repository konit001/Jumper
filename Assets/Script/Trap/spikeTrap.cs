using UnityEngine;
using System.Collections;

public class SpikeTrap : Trap
{
    public int damage = 1;

    protected override void Update()
    {
        base.Update();
    }

    public override void OnCollisionEnter2D(Collision2D other)
    {
        base.OnCollisionEnter2D(other);

        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(RespawnPlayer(other.transform));
        }
    }

    private IEnumerator RespawnPlayer(Transform player)
    {
        FadeManager.instance.StartFadeOut();
        yield return new WaitUntil(() => !FadeManager.instance.IsFading);
        player.position = WaypointManager.instance.StartWaypoint.transform.position;
        FadeManager.instance.StartFadeIn();
    }
}