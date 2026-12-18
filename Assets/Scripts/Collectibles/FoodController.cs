using UnityEngine;
using System.Collections;

public enum FoodType
{
    Apple, Pear, Orange, Banana, Cherry
}

public class FoodController : MonoBehaviour
{
    [SerializeField] public FoodType foodType;

    void Awake()
    {
        foodType = (FoodType)Random.Range(0, 5);
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            switch (foodType)
            {
                case FoodType.Apple: sr.color = Color.red; break;
                case FoodType.Pear: sr.color = new Color(0.5f, 0.9f, 0.2f); break;
                case FoodType.Orange: sr.color = new Color(1f, 0.5f, 0f); break;
                case FoodType.Banana: sr.color = Color.yellow; break;
                case FoodType.Cherry: sr.color = new Color(0.7f, 0f, 0.2f); break;
            }
        }
    }

    public int GetScoreValue()
    {
        switch (foodType)
        {
            case FoodType.Apple: return 10;
            case FoodType.Pear: return 20;
            case FoodType.Orange: return 30;
            case FoodType.Banana: return 40;
            case FoodType.Cherry: return 50;
            default: return 10;
        }
    }

    public void Eat()
    {
        StartCoroutine(EatRoutine());
    }

    IEnumerator EatRoutine()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Vector3 startScale = transform.localScale;
        float t = 0f;
        float duration = 0.15f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            transform.localScale = startScale * (1f + 0.4f * p);
            if (sr != null)
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f - p);
            yield return null;
        }
        Destroy(gameObject);
    }
}