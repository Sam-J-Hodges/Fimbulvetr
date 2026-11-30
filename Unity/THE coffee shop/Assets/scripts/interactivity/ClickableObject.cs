//THIS IS SCRIPT B!!
using UnityEngine;
using UnityEngine.Events;

public class ClickableObject : MonoBehaviour, IClickable
{
    [SerializeField] private UnityEvent onClickAction;

    public void OnClick()
    {
        onClickAction?.Invoke();
        Debug.Log("WOAH NO WAY!!!! YOU FOUND A [hyperlink blocked] !!!");
    }
}