using UnityEngine;
using System.Collections;
public class Shop : MonoBehaviour
{
    public GameObject shopPanel;
    public int lifeCost = 20;
    public int speedCost = 5;
    public int jumpCost = 15;
    public int keyCost = 50;
    public float speedBoost = 2f;
    public float jumpBoost = 2f;

    public float buffDuration = 10f;

    public void BuyLife()
    {
        if (GameManager.instance.coins >= lifeCost)
        {
            GameManager.instance.coins -= lifeCost;
            GameManager.instance.lives += 1;

            SoundManager.instance?.PlayExtraLife();
        }
    }

    // 🟢 BUY SPEED
    public void BuySpeed()
    {
        if (GameManager.instance.coins < speedCost)
        {
            Debug.Log("Not enough coins");
            return;
        }

        GameManager.instance.coins -= speedCost;

        StartCoroutine(SpeedBoost());
    }

    // 🟢 BUY JUMP
    public void BuyJump()
    {
        if (GameManager.instance.coins < jumpCost)
        {
            Debug.Log("Not enough coins");
            return;
        }

        GameManager.instance.coins -= jumpCost;

        StartCoroutine(JumpBoost());
    }

     IEnumerator SpeedBoost()
    {
        if (PlayerMovement.Instance == null) yield break;

        float originalSpeed = PlayerMovement.Instance.moveSpeed;

        PlayerMovement.Instance.moveSpeed += speedBoost;

        yield return new WaitForSeconds(buffDuration);

        PlayerMovement.Instance.moveSpeed = originalSpeed;
    }

    IEnumerator JumpBoost()
    {
        if (PlayerMovement.Instance == null) yield break;

        float originalJump = PlayerMovement.Instance.jumpForce;

        PlayerMovement.Instance.jumpForce += jumpBoost;

        yield return new WaitForSeconds(buffDuration);

        PlayerMovement.Instance.jumpForce = originalJump;
    }

    public void BuyKey()
    {
        if (GameManager.instance.coins >= keyCost)
        {
            GameManager.instance.coins -= keyCost;
            GameManager.instance.AddKey(1);
        }
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}