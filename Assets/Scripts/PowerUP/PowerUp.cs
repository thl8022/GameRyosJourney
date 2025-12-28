using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType
    {
        ExtraLife,
        DoubleJump,
        SpeedBoost
    }

    [Header("Tipo do PowerUp")]
    public PowerUpType type;

    [Header("Configurações Gerais")]
    [Tooltip("Use 0 ou negativo para infinito")]
    public float duration = 8f;
    public int lifeAmount = 1;
    public float speedBonus = 8f;

    [Header("Ícones do HUD")]
    public Sprite doubleJumpIcon;
    public Sprite speedBoostIcon;

    private PowerupUI powerupUI;
    private PlayerController player;
    private PlayerHealthSystem health;

    private void Start()
    {
        powerupUI = FindFirstObjectByType<PowerupUI>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.GetComponent<PlayerController>();
            health = playerObj.GetComponent<PlayerHealthSystem>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.powerUp);

        bool infinite = duration <= 0f;

        switch (type)
        {
            case PowerUpType.ExtraLife:
                if (health != null)
                    health.AddLife(lifeAmount);

                powerupUI?.ShowMessage("Vida Extra!");
                break;

            case PowerUpType.DoubleJump:
                if (player != null)
                    player.EnableDoubleJump(duration);

                powerupUI?.ShowMessage(
                    infinite ? "Pulo Duplo Infinito!" : "Pulo Duplo Ativado!"
                );

                // 🔥 MOSTRA ÍCONE MESMO SE FOR INFINITO
                powerupUI?.Show(doubleJumpIcon, infinite ? -1f : duration);
                break;

            case PowerUpType.SpeedBoost:
                if (player != null)
                    player.AddSpeed(speedBonus, duration);

                powerupUI?.ShowMessage(
                    infinite ? "Velocidade Infinita!" : "Velocidade Aumentada!"
                );

                // 🔥 MOSTRA ÍCONE MESMO SE FOR INFINITO
                powerupUI?.Show(speedBoostIcon, infinite ? -1f : duration);
                break;
        }

        Destroy(gameObject);
    }
}
