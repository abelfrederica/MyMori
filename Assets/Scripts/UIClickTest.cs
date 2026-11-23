
using UnityEngine;
using UnityEngine.EventSystems;

public class UIClickTest : MonoBehaviour, IPointerClickHandler,
    IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("OPTION C BERHASIL DIKLIK!");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("POINTER DOWN: " + gameObject.name);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("POINTER UP: " + gameObject.name);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("POINTER ENTER: " + gameObject.name);
    }
}
