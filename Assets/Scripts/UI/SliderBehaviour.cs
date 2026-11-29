using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderBehaviour : MonoBehaviour, ISubmitHandler, ICancelHandler, IDeselectHandler, IPointerUpHandler
{
    public static bool IsEditing { get; private set; }

    [SerializeField] private Color editColor;
    [SerializeField] private UnityEvent onAdjustFinished;
    private float valueOnEnter;

    private Slider slider;
    private Navigation originalNavigation;
    private Graphic handleGraphic;
    private Color originalColor;
    private bool editing;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        originalNavigation = slider.navigation;

        if (slider.handleRect != null)
        {
            handleGraphic = slider.handleRect.GetComponent<Graphic>();
            if (handleGraphic != null) originalColor = handleGraphic.color;
        }
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (editing) ExitEdit(true);
        else EnterEdit();
    }

    public void OnCancel(BaseEventData eventData)
    {
        if (!editing) return;
        ExitEdit(true);
        eventData.Use();
    }


    public void OnDeselect(BaseEventData eventData)
    {
        if (editing) ExitEdit(false);
    }

    private void OnDisable()
    {
        if (editing) ExitEdit(false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        onAdjustFinished?.Invoke();
    }

    private void EnterEdit()
    {
        editing = true;
        IsEditing = true;
        valueOnEnter = slider.value;

        originalNavigation = slider.navigation;
        Navigation nav = originalNavigation;
        nav.mode = Navigation.Mode.None;
        slider.navigation = nav;

        if (handleGraphic != null) handleGraphic.color = editColor;
    }

    private void ExitEdit(bool notify)
    {
        editing = false;
        IsEditing = false;

        slider.navigation = originalNavigation;
        if (handleGraphic != null) handleGraphic.color = originalColor;

        if (notify && !Mathf.Approximately(slider.value, valueOnEnter))
            onAdjustFinished?.Invoke();
    }
}
