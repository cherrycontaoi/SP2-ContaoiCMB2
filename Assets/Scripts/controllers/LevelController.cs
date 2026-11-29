using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    public static LevelController Instance { get; private set; }
    public Level[] levels;
    public int[] levelsCompleted;      // Level.levelNo
    public Level currentLevel;
    public GameObject createNewGamePanel;
    public GameObject guidesUI;
    public int currentLevelIndex;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        currentLevelIndex = PlayerData.Instance.lastFinishedLevel+1;    // move to the next level

        if (currentLevelIndex == 0)
        {
            InventoryController.Instance.InitializeDisplays();
        }

        if (currentLevelIndex < levels.Length)
        {
            StartCurrentLevel();
        }
        else if (SceneManager.GetActiveScene().name == "TutorialScene")
        {
            currentLevelIndex = 0;
            StartCurrentLevel();
        }
        else
        {
            createNewGamePanel.SetActive(true);
            Debug.Log("No more levels left!");
        }
    }

    private void StartCurrentLevel()
    {
        if (currentLevelIndex == 0)
        {
            GameStats.Instance.TurnOnGuides();
        }
        else
        {
            GameStats.Instance.TurnOffGuides();
        }
        Calculator.Instance.ResetCalculator();
        OtherScreensController.Instance.HideScreen();
        currentLevel = levels[currentLevelIndex];

        // AllowAnnotation(currentLevel.levelType);

        levels[currentLevelIndex].StartLevel();
    }

    public void StartNextLevel()
    {
        currentLevelIndex++;

        if (currentLevelIndex == 0)
        {
            GameStats.Instance.TurnOnGuides();
        }
        else
        {
            GameStats.Instance.TurnOffGuides();
        }
        Calculator.Instance.ResetCalculator();

        if (currentLevelIndex < levels.Length)
        {
            OtherScreensController.Instance.HideScreen();
            currentLevel = levels[currentLevelIndex];
            // AllowAnnotation(currentLevel.levelType);
            levels[currentLevelIndex].StartLevel();
        }
        else
        {
            SaveController.Instance.SaveGame();
            SceneManager.LoadScene("EndCutscene");
            Debug.Log("No more levels left!");
        }
    }

}
