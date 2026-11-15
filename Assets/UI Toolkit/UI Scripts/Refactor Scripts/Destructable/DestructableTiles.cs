using UnityEngine;
using UnityEngine.Tilemaps;

public class DestructableTiles : MonoBehaviour
{
    public Tilemap destructableTileMap;


    private void Start()
    {
        destructableTileMap = GetComponent<Tilemap>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Bullet"))
            return;

        ContactPoint2D contact = collision.GetContact(0);

        Vector2 hitPosition = contact.point;
        Vector2 normal = contact.normal;

        Vector3Int cellPosition = destructableTileMap.WorldToCell(
            hitPosition + normal * 0.05f
        );

        if (!destructableTileMap.HasTile(cellPosition))
        {
            cellPosition = destructableTileMap.WorldToCell(
                hitPosition - normal * 0.05f
            );
        }

        if (destructableTileMap.HasTile(cellPosition))
        {
            destructableTileMap.SetTile(cellPosition, null);
            Debug.Log($"Destroyed tile: {cellPosition}");
        }
    }
}
