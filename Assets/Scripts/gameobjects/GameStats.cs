using TMPro;
using UnityEngine;

public class GameStats : MonoBehaviour
{
    public static GameStats Instance { get; private set; }

    public bool hasDelivery;
    public bool hasLoan;
    public bool remainingLoanToPay;
    public float playerMoney = 500; // initial value

    public TMP_Text moneyText;

    private void Update()
    {
        moneyText.text = playerMoney.ToString();
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void PlayerTookLoan()
    {
        hasLoan = true;
    }

    public void PlayerHasDelivery()
    {
        hasDelivery = true;
    }

    public void Deposit(float amountToAdd)
    {
        playerMoney += amountToAdd;
    }

    public void Withdraw(float amountToDeduct)
    {
        playerMoney -= amountToDeduct;
    }

}
