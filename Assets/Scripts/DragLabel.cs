using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragLabel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    RectTransform rectTransform;
    Canvas canvas;
    CanvasGroup canvasGroup;

    Vector2 startPos;
    Transform startParent;

    public string labelName;

    public GameObject finger;   // assign finger object in inspector

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // hide finger when user starts dragging
        // if (finger != null)
        // {
        //     finger.SetActive(false);
        // }

        startPos = rectTransform.anchoredPosition;
        startParent = transform.parent;

        transform.SetParent(canvas.transform);
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (transform.parent == canvas.transform)
        {
            transform.SetParent(startParent);
            rectTransform.anchoredPosition = startPos;
        }
    }
}