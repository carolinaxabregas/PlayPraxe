using UnityEngine;

public class ClickProfile : MonoBehaviour
{
    public GameObject profile;          // this character's profile image
    static GameObject current;          // the profile currently open

    void OnMouseDown()
    {
        if (current != null) current.SetActive(false);

        if (current == profile)         // clicking again closes it
        {
            current = null;
            return;
        }

        profile.SetActive(true);
        current = profile;
    }
}