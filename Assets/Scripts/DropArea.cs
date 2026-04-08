using UnityEngine;
using UnityEngine.EventSystems;

public class DropArea : MonoBehaviour, IDropHandler
{
    public string correctLabel;
    public Transform flowerParent;

    public GameManager gameManager;

    public void OnDrop(PointerEventData eventData)
    {
        DragLabel dragged = eventData.pointerDrag.GetComponent<DragLabel>();

        if (dragged != null && dragged.labelName == correctLabel)
        {
            RectTransform dragRect = dragged.GetComponent<RectTransform>();
            RectTransform dropRect = GetComponent<RectTransform>();

            dragged.transform.SetParent(flowerParent);

            dragRect.position = dropRect.position;

            dragged.transform.localScale = new Vector3(0.1774737f, 0.1575079f, 0.16045f);

            dragged.enabled = false;

            gameManager.CorrectDrop();
        }
    }
}