using UnityEngine;
using AlgoDungeon.Sorting;
using AlgoDungeon.Core;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactRange = 10f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

        MonsterTile closestTile = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            MonsterTile tile = hit.GetComponent<MonsterTile>();

            if (tile == null)
                continue;

            float distance = Vector2.Distance(transform.position, tile.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTile = tile;
            }
        }

        if (closestTile == null)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySelectMonster();

        closestTile.OnInteract();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}