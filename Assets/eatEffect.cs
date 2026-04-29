using UnityEngine;

public class EatEffect : MonoBehaviour
{
    public GameObject eatEffect;

    public void PlayEffect()
    {
        Debug.Log("Effect spawned at: " + transform.position);
        
        GameObject effect = Instantiate(eatEffect, transform.position, Quaternion.identity);

        ParticleSystem ps = effect.GetComponent<ParticleSystem>();

        Color fruitColor = GetComponent<SpriteRenderer>().color;

        var main = ps.main;
        main.startColor = fruitColor;
    }
}