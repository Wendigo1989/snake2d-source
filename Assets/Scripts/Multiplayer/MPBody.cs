using UnityEngine;

public class MPBody : MonoBehaviour
{
    [SerializeField] MultiplayerManager gameManager;
    [SerializeField] Player player;
    bool shielding = false;

    public void TriggerShield() => shielding = !shielding;

    void OnTriggerEnter2D(Collider2D col)
    {
        switch (col.tag)
        {
            case "SnakeBody":
                if (!shielding)
                {
                    Debug.Log("Collision with snake body!");
                    gameManager.GameOver(player);
                }
                break;

            case "Food":
                FoodController food = col.GetComponent<FoodController>();
                if (food != null)
                {
                    gameManager.FoodConsumed(player, food);
                    food.Eat();
                }
                break;

            case "PowerUp":
                gameManager.PowerUpConsumed(player, col.GetComponent<PowerUpController>().powerUpType);
                Destroy(col.gameObject);
                break;
        }
    }
}