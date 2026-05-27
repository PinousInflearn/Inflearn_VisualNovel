using UnityEngine;
using UnityEngine.UI;

public class ItemController : MonoBehaviour
{
    public Animator animator;
    public Image itemImage;
    public Sprite[] items;

    public void GetItem(int value)
    {
        animator.gameObject.SetActive(true);
        animator.Play("ItemOn");
        itemImage.sprite = items[value];
    }

    public void Hide()
    {
        animator.Play("ItemHide");
        Invoke("HideObject", 0.5f);
    }

    private void HideObject()
    {
        animator.gameObject.SetActive(false);
    }
}
