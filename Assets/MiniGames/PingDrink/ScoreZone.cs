using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    public SpriteRenderer penicoRendererFront;   // the penico's sprite
    public SpriteRenderer penicoRendererBack; 
    public Color doneColor = Color.green;
    public Sprite doneSprite;               // optional: a recolored version of the penico
    bool done;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (done || !other.CompareTag("Ball")) return;
        done = true;

        if (doneSprite != null) penicoRendererFront.sprite = doneSprite;
        else penicoRendererFront.color = doneColor;
        
        if (doneSprite != null) penicoRendererBack.sprite = doneSprite;
        else penicoRendererBack.color = doneColor;


        PenicoGame.Instance.PenicoDone();
    }
    
    
}