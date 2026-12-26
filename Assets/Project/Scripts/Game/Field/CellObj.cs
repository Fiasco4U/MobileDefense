using UnityEngine;

public class CellObj : MonoBehaviour
{
    [SerializeField] SpriteRenderer frame;

    Color color;

    public void SetItem(Vector3 position, Vector2 size, bool front)
    {
        transform.position = position;

        frame.size = size;

        color = front ? new Color(0.55f, 0.32f, 0.3f, 0.55f) : new Color(0.3f, 0.38f, 0.55f, 0.55f);

        SetHighlight(false);
    }

    public void SetHighlight(bool highlight)
    {
        frame.color = highlight ? new Color(1f, 0.95f, 0.5f, 0.8f) : color;
    }
}
