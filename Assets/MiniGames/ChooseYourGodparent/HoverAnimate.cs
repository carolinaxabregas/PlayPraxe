using UnityEngine;

public class HoverAnimate : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        anim.speed = 0;            // paused on the first frame
    }

    void OnMouseEnter()
    {
        anim.speed = 1;            // play while hovering
    }

    void OnMouseExit()
    {
        anim.Play(0, 0, 0f);       // back to the first frame
        anim.Update(0f);
        anim.speed = 0;
    }
}