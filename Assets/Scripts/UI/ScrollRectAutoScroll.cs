using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollRectAutoScroll : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float scrollSpeed;

    private readonly List<Selectable> selectables = new();
    private ScrollRect scrollRect;
    private GameObject lastSelected;
    private Vector2 nextScrollPosition = Vector2.up;
    private bool mouseOver;

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    private void OnEnable()
    {
        RefreshSelectables();
        lastSelected = null;
    }

    private void Start()
    {
        RefreshSelectables();
        UpdateTarget(true);
    }

    private void Update()
    {
        if (EventSystem.current == null) return;
        GameObject current = EventSystem.current.currentSelectedGameObject;
        if (current != lastSelected)
        {
            lastSelected = current;
            UpdateTarget(false);
        }

        if (mouseOver)
        {
            nextScrollPosition = scrollRect.normalizedPosition;
            return;
        }

        scrollRect.normalizedPosition = Vector2.Lerp(
            scrollRect.normalizedPosition,
            nextScrollPosition,
            scrollSpeed * Time.unscaledDeltaTime);
    }

    private void RefreshSelectables()
    {
        selectables.Clear();
        if (scrollRect != null && scrollRect.content != null)
            scrollRect.content.GetComponentsInChildren(selectables);
    }

    private void UpdateTarget(bool instant)
    {
        if (lastSelected == null && EventSystem.current != null)
            lastSelected = EventSystem.current.currentSelectedGameObject;
        if (lastSelected == null) return;

        if (!lastSelected.TryGetComponent<Selectable>(out var selected)) return;

        int index = selectables.IndexOf(selected);
        if (index < 0)
        {
            RefreshSelectables();
            index = selectables.IndexOf(selected);
            if (index < 0) return;
        }

        float y = selectables.Count > 1 ? 1f - index / (float)(selectables.Count - 1) : 1f;
        nextScrollPosition = new Vector2(0f, y);

        if (instant) scrollRect.normalizedPosition = nextScrollPosition;
    }

    public void OnPointerEnter(PointerEventData eventData) => mouseOver = true;

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseOver = false;
        UpdateTarget(false);
    }
}