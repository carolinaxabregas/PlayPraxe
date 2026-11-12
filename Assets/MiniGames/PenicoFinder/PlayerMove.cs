using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 3f;
    Animator anim;

    void Start() => anim = GetComponent<Animator>();

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal"); // A/D
        float y = Input.GetAxisRaw("Vertical");   // W/S

        // one direction at a time
        if (x != 0) y = 0;

        Vector2 dir = new Vector2(x, y);
        transform.Translate(dir * speed * Time.deltaTime);

        anim.SetFloat("moveX", x);
        anim.SetFloat("moveY", y);
    }
}