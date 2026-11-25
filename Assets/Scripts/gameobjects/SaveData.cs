using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    // junk vars below
    // public Difficulty difficulty;
    // public List<int> completedLevelScores = new List<int>();
    // public int averageScore, totalScore;
    // public int transactionsCompleted, 
    public int lastFinishedLevel;
    // public int preTestTotalScore, postTestTotalScore;
    // public int preTestAverageScore, postTestAverageScore;
    // public int preTestCompleted, postTestCompleted;

    // new vars
    public float playerMoney;   // initial amount = 1000 ?
    public bool playerHasLoan;
    public bool hasPendingDelivery;
    public float remainingLoanToPay;

    public void PlayerTookLoan()
    {
        playerHasLoan = true;
    }

    public void PlayerHasDelivery()
    {
        hasPendingDelivery = true;
    }
}
