using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerHandler))]
public class CharacterUIHandler : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerHandler myPlayerHandler;
    [SerializeField] private PlayerVoteHandler myPlayerVoteManager;
    [SerializeField] private PlayerKillHandler myKillManager;
    [SerializeField] private PlayerVentHandler myVentHandler;
    [SerializeField] private PlayerBombPlanter myBombHandler;
    [SerializeField] private PlayerRoleHandler myRoleHandler;
    [SerializeField] private PlayerTaskHandler myTaskHandler;
    [SerializeField] private PlayerLightSabotageHandler myLightSabotageHandler;

    [SerializeField] GameObject playerCanvasPrefab;
    [HideInInspector] public GameObject myCanvas;

    [SerializeField] private TMP_Text displayNameText;

    [SerializeField] List<GameObject> listOfMiniGames;





    public int currentTaskType = 0;

    #region Button Prefabs
    [Header("Insert Button Prefabs")]
    [SerializeField] private GameObject taskButtonPrefab;

    [SerializeField] private GameObject voteButtonPrefab;

    [SerializeField] private GameObject killButtonPrefab;

    [SerializeField] private GameObject lightSabotageButtonPrefab;

    [SerializeField] private GameObject plantBombButtonPrefab;

    [SerializeField] private GameObject defuseBombButtonPrefab;

    [SerializeField] private GameObject miniMapButtonPrefab;

    [SerializeField] private GameObject startGameButtonPrefab;

    [SerializeField] private GameObject guestBookButtonPrefab;

    [SerializeField] private GameObject fixLightButtonPrefab;

    [SerializeField] private GameObject ventInButtonPrefab;

    [SerializeField] private GameObject ventOutButtonPrefab;

    [SerializeField] private GameObject exitGameButtonPrefab;


    #endregion
    #region Button Cache
    [HideInInspector] public Button killButton;

    [HideInInspector] public Button lightSabotageButton;

    [HideInInspector] public Button plantBombButton;

    [HideInInspector] public Button defuseBombButton;

    [HideInInspector] public Button voteButton;

    [HideInInspector] public Button ventInButton;

    [HideInInspector] public Button ventOutButton;

    [HideInInspector] public Button guestBookButton;

    [HideInInspector] public Button fixLightButton;

    [HideInInspector] public Button miniMapButton;
    
    [HideInInspector] public Button inventoryButton;



    [HideInInspector] public Button taskButton;

    [HideInInspector] public VoteWindowManager voteWindowUI;

    [HideInInspector] public Button exitGameButton;
    #endregion
    [Header("Vote Window")]
    [SerializeField] private GameObject voteWindowUIPrefab;
    [SerializeField] GameObject voteEndNotice;
    [Header("Death Notice")]
    [SerializeField] private DeathUI deathNotice;
    [Header("EndGameMessage")]
    [SerializeField] private EndGameAnimationHandler endGameUI;
    private TMP_Text lightSabotageTextCooldown = null;
    private TMP_Text plantBombButtonTextCooldown = null;
    [Header("MiniMap Ui Prefab")]
    [Tooltip("The Object That Will be Spawned/Enabled or Disabled In The Game")]
    [SerializeField] private GameObject miniMapPrefab;
    [Header("In Game HUD")]
    [SerializeField] private GameObject missionBoxPrefab;
    [SerializeField] private GameObject bombWarningPrefab;
    [Header("Special Stuff")]
    [SerializeField] private GameObject guestBookWindowPrefab;
    [SerializeField] private GameObject fixLightPrefab;
    [SerializeField] private GameObject defuseBombPrefab;
    private MissionBoxUI missionBoxUI;
    private BombUI bombUI = null;
    [SerializeField] private Button exitGameButtonFinal;
    [SerializeField] private GameObject exitGamePanelPrefab;
    private GameObject miniMapObject;
    private GameObject exitGamePanel;

    [HideInInspector]public bool isCorpseReport = false;

    private List<GameObject> cachedWindows = new List<GameObject>();
    
    private GameObject joyStick =null;
    private GameObject endGameNotification;

    [HideInInspector]public bool isVoteButton = false;

    #region ExitButton
    public void SpawnExitButton()
    {
        var instantiatedExitGameButton = Instantiate(exitGameButtonPrefab, myCanvas.transform);

        exitGameButton = instantiatedExitGameButton.GetComponent<Button>();

        exitGameButton.onClick.AddListener(() => OnButtonExit());

    }
    public void OnButtonExit()
    {
        if(exitGameButtonFinal==null)
        {
            var instantiatedExitGamePanel = Instantiate(exitGamePanelPrefab, myCanvas.transform);
            exitGamePanel = instantiatedExitGamePanel;
            //Wow This Code Is Shit
            exitGameButtonFinal = exitGamePanel.transform.Find("YesButton").GetComponent<Button>();

            exitGameButtonFinal.onClick.AddListener(() => OnButtonExitFinal());
        }
        else
        {
            exitGamePanel.SetActive(true);
        }
    }
    public void OnButtonExitFinal() => myPlayerHandler.ExitGame();

    #endregion
    #region MiniMap
    private void SpawnMiniMapButtonAndMiniMap()
    {
        GameObject instantiatedMiniMapButton = Instantiate(miniMapButtonPrefab, myCanvas.transform);
        miniMapButton = instantiatedMiniMapButton.GetComponent<Button>();
        miniMapButton.onClick.AddListener(() => OnButtonMiniMap());
        miniMapObject = Instantiate(miniMapPrefab, transform);
        miniMapObject.SetActive(false);
    }

    private void OnButtonMiniMap()
    {
        MiniMapHandler myMiniMapHandler = GetComponent<MiniMapHandler>();
        myMiniMapHandler.SetupMiniMapHandler(miniMapObject.GetComponentInChildren<MiniMapUiHandler>());
        myMiniMapHandler.UpdatePositionInMiniMap();
        myMiniMapHandler.UpdatePositionOfVoteButton();
        myMiniMapHandler.UpdateMiniMap();
        miniMapObject.SetActive(true);
    }
    private void DespawnMiniMap()
    {
        Destroy(miniMapObject);
        Destroy(miniMapButton.gameObject);
    }
    #endregion
    #region VoteWindow

    public void SpawnVoteExtension() => voteWindowUI.SpawnVoteExtensionWindow();

    public void DeactivateVoteButtons() => voteWindowUI.DeactivateAllVoteButtons();

    public void ShowEndVoteNotification(string message)
    {
        var instantiatedNotice = Instantiate(voteEndNotice, myCanvas.transform);
        var noticeText = instantiatedNotice.GetComponentInChildren<TMP_Text>();
        noticeText.text = message;

        Destroy(instantiatedNotice, 5f);
    }

    public void ShowFinalCountOfVotes(List<VoteResult> receivedCountOfVotes,List<int> portraitIdOfSkippers)
    {
        voteWindowUI.ShowFinalCountOfVotes(receivedCountOfVotes,portraitIdOfSkippers);
    }
    public void VoteIsDone()
    {
        voteButton.interactable = false;

        voteWindowUI.VoteIsDone();
    }
    public void SpawnVoteWindowUI(List<VotePlayer> receivedVotePlayers,int voteStarterId, bool isCorpseReport)
    {
        ClearUI();

        GameObject instantiatedVoteWindowUI = Instantiate(voteWindowUIPrefab, myCanvas.transform);

        voteWindowUI = instantiatedVoteWindowUI.GetComponent<VoteWindowManager>();
        foreach (var votePlayer in receivedVotePlayers)
        {
            if (votePlayer.playerID != voteStarterId) continue;
            voteWindowUI.InitializeVoteWindow(votePlayer.portraitID,isCorpseReport);
        }
        voteWindowUI.SpawnVoteButtonsForEachPlayer(receivedVotePlayers,voteStarterId);

    }
    public void UpdateVoteTime(int remainingTime) => voteWindowUI.timeRemainingText.text = remainingTime.ToString();

    #endregion
    #region KillButton
    private void OnButtonKill() => myKillManager.Kill();

    public void ActivateKillButton()
    {
        if (myKillManager.KillCooldownRemaining == 0)
        {
            killButton.interactable = true;
        }

    }
    public void DeActivateKillButton() => killButton.interactable = false;

    #endregion
    #region guestBookButton
    public void ActivateGuestBookButton()
    {
        if(guestBookButton == null)
        {
            GameObject instantiatedGuestBookButton = Instantiate(guestBookButtonPrefab, myCanvas.transform);
            guestBookButton = instantiatedGuestBookButton.GetComponent<Button>();
            guestBookButton.onClick.AddListener(() => OnButtonGuestBook());
        }
        guestBookButton.gameObject.SetActive(true);
    }
    public void OnButtonGuestBook()
    {
        GameObject instantiatedGuestBookWindow = Instantiate(guestBookWindowPrefab, transform);
        instantiatedGuestBookWindow.GetComponent<GuestBookUI>().InitializeGuestBook(myTaskHandler.RetrievedGuestBookInfos);
    }
    public void DeactivateGuestBookButton()
    {
        if (guestBookButton == null) return;
        guestBookButton.gameObject.SetActive(false);
    }
    #endregion
    #region VentInButton
    public void ActivateVentInButton()
    {
        if(ventInButton == null)
        {
            GameObject instantiatedVentButton = Instantiate(ventInButtonPrefab, myCanvas.transform);
            ventInButton = instantiatedVentButton.GetComponent<Button>();
            ventInButton.onClick.AddListener(() => OnButtonVentIn());
        }
        ventInButton.gameObject.SetActive(true);
    }
    public void OnButtonVentIn()
    {
        myVentHandler.SetCanvas(myCanvas);
        myVentHandler.GoInVent();
        if(myRoleHandler.IsMurderer)
        {
            killButton.gameObject.SetActive(false);
            voteButton.gameObject.SetActive(false);
        }
        if(myRoleHandler.IsVenter)
        {
            taskButton.gameObject.SetActive(false);
            voteButton.gameObject.SetActive(false);
        }
        if(joyStick == null ) joyStick = GetComponentInChildren<FixedJoystick>().gameObject;
        joyStick.gameObject.SetActive(false);
        ActivateVentOutButton();
        DeactivateVentInButton();
    }
    public void DeactivateVentInButton()
    {
        if (ventInButton == null) return;
        ventInButton.gameObject.SetActive(false);
    }
    private void DespawnVentInButton()
    {
        if (ventInButton == null) return;
        Destroy(ventInButton.gameObject);
    }
    #endregion
    #region VentOutButton

    public void ActivateVentOutButton()
    {
        if(ventOutButton ==null)
        {
            GameObject instantiatedVentOutButton = Instantiate(ventOutButtonPrefab, myCanvas.transform);
            ventOutButton = instantiatedVentOutButton.GetComponent<Button>();
            ventOutButton.onClick.AddListener(() => OnButtonVentOut());
        }
        ventOutButton.gameObject.SetActive(true);
    }
    public void OnButtonVentOut()
    {
        myVentHandler.SetCanvas(myCanvas);
        myVentHandler.GetOutOfVent();
        if (myRoleHandler.IsMurderer)
        {
            killButton.gameObject.SetActive(true);
            voteButton.gameObject.SetActive(true);
        }
        if (myRoleHandler.IsVenter)
        {
            taskButton.gameObject.SetActive(true);
            voteButton.gameObject.SetActive(true);
        }
        if (joyStick == null) joyStick = GetComponentInChildren<FixedJoystick>().gameObject;
        joyStick.gameObject.SetActive(true);
        DeactivateVentOutButton();
    }
    public void DeactivateVentOutButton()
    {
        ventOutButton.gameObject.SetActive(false);
        ActivateVentInButton();
    }
    private void DespawnVentOutButton()
    {
        if (ventOutButton == null) return;
        Destroy(ventOutButton.gameObject);
    }
    #endregion
    #region LightSabotageButton
    public void UpdateLightSabotageCooldown(int cooldownRemaining)
    {
        if (lightSabotageTextCooldown == null) return;
        lightSabotageTextCooldown.text = cooldownRemaining <= 0 ?
            string.Empty : cooldownRemaining.ToString();
    }
    public void ActivateLightSabotageButton()
    {
        lightSabotageButton.interactable = true;
    }
    public void OnButtonLightSabotage()
    {
        DeactivateLightSabotageButton();
        myLightSabotageHandler.SabotageLights();
    }
    public void DeactivateLightSabotageButton()
    {
        lightSabotageButton.interactable = false;
    }
    #endregion
    #region FixLightButton
    public void ActivateFixLightButton()
    {
        if (fixLightButton == null)
        {
            GameObject instantiatedFixLightButton = Instantiate(fixLightButtonPrefab, myCanvas.transform);
            fixLightButton = instantiatedFixLightButton.GetComponent<Button>();
            fixLightButton.onClick.AddListener(() => OnButtonFixLight());
        }
        fixLightButton.gameObject.SetActive(true);
    }
    public void OnButtonFixLight()
    {
        var miniGameObject = Instantiate(fixLightPrefab, transform);
        cachedWindows.Add(miniGameObject);
        myCanvas.SetActive(false);
    }
    public void DeactivateFixLightButton()
    {
        if (fixLightButton == null) return;
        fixLightButton.gameObject.SetActive(false);
    }
    private void DespawnFixLightButton()
    {
        if (fixLightButton == null) return;
        Destroy(fixLightButton.gameObject);
    }

    #endregion
    #region PlantBombButton
    public void UpdatePlantBombCooldownButton(int cooldownRemaining)
    {
        if (plantBombButtonTextCooldown == null) return;
        plantBombButtonTextCooldown.text = cooldownRemaining <= 0 ?
            string.Empty : cooldownRemaining.ToString();
    }
    public void ActivatePlantBombButton()
    {
        plantBombButton.interactable = true;
    }
    public void OnButtonPlantBomb()
    {
        DeactivatePlantBombButton();
        myBombHandler.PlantBomb();
    }
    public void DeactivatePlantBombButton()
    {
        plantBombButton.interactable = false;
    }
    #endregion
    #region DefuseBombButton
    public void ActivateDefuseBombButton()
    {
        if(defuseBombButton == null)
        {
            GameObject instantiatedDefuseBombButton = Instantiate(defuseBombButtonPrefab, myCanvas.transform);
            defuseBombButton = instantiatedDefuseBombButton.GetComponent<Button>();
            defuseBombButton.onClick.AddListener(() => OnButtonDefuseBomb());
        }
        defuseBombButton.gameObject.SetActive(true);
    }
    public void OnButtonDefuseBomb()
    {
        var miniGameObject = Instantiate(defuseBombPrefab, transform);
        cachedWindows.Add(miniGameObject);
        myCanvas.SetActive(false);
    }
    public void DeactivateDefuseBombButton()
    {
        if (defuseBombButton == null) return;
        defuseBombButton.gameObject.SetActive(false);
    }
    public void DespawnDefuseBombButton()
    {
        if (defuseBombButton == null) return;
        Destroy(defuseBombButton.gameObject);
    }
    #endregion
    #region BombWarning
    public void ActivateWarningAndTimer()
    {
        if(bombUI == null)
        {
            var instantiatedBombWarning = Instantiate(bombWarningPrefab, myCanvas.transform);
            bombUI = instantiatedBombWarning.GetComponent<BombUI>();
        }
    }
    public void UpdateBombsTimer(int newTime)
    {
        if (bombUI == null) return;
        bombUI.SetBombTimer(newTime);
    }
    public void DectivateWarningAndTimer()
    {
        var bombUIWarning = bombUI.gameObject;
        bombUI = null;
        Destroy(bombUIWarning);
    }
    #endregion
    public void ShowEndGameMessage(GameResultDNTO gameResult)
    {
        ClearUI();
        endGameNotification = Instantiate(endGameUI.gameObject, transform);
        endGameNotification.GetComponent<EndGameAnimationHandler>().GetEndGameResult(gameResult);
    }

    private void ClearUI()
    {
        if (cachedWindows.Count > 0)
        {
            foreach (var window in cachedWindows)
            {
                Destroy(window);
            }
            cachedWindows.Clear();
            myCanvas.SetActive(true);
        }
    }

    public void DestroyEndGameMessage() => Destroy(endGameNotification);

    public void PassTaskToMissionBox(LocalTask newTask)
    {
        if (missionBoxUI == null) SpawnMissionBoxUIPrefab();
        missionBoxUI.RecieveTasksAndShowInUI(newTask);
    }
    public void ShowDeathNotice(int murdererCharacterCode)
    {
        ClearUI();
        var deathUI = Instantiate(deathNotice, myCanvas.transform);
        deathUI.SetMurdererImage(murdererCharacterCode);
        Destroy(deathUI.gameObject, 10f);
        cachedWindows.Add(deathUI.gameObject);
    }
    public void SpawnPlayerCanvas() => myCanvas = Instantiate(playerCanvasPrefab, gameObject.transform);

    

    public void SpawnUIElementsForMurderer()
    {
        GameObject instantiatedKillButton = Instantiate(killButtonPrefab, myCanvas.transform);
        killButton = instantiatedKillButton.GetComponent<Button>();
        killButton.onClick.AddListener(() => OnButtonKill());
        killButton.interactable = false;

        SpawnMiniMapButtonAndMiniMap();

        GameObject instantiatedVoteButton = Instantiate(voteButtonPrefab, myCanvas.transform);
        voteButton = instantiatedVoteButton.GetComponent<Button>();
        voteButton.onClick.AddListener(() => OnButtonVote());
        voteButton.interactable = false;

        GameObject instantiatedLightSabotageButton = Instantiate(lightSabotageButtonPrefab, myCanvas.transform);
        lightSabotageButton = instantiatedLightSabotageButton.GetComponent<Button>();
        lightSabotageButton.onClick.AddListener(() => OnButtonLightSabotage());
        lightSabotageButton.interactable = false;
        lightSabotageTextCooldown = lightSabotageButton.GetComponentInChildren<TMP_Text>();

        GameObject instantiatedPlantBombButton = Instantiate(plantBombButtonPrefab, myCanvas.transform);
        plantBombButton = instantiatedPlantBombButton.GetComponent<Button>();
        plantBombButton.onClick.AddListener(() => OnButtonPlantBomb());
        plantBombButton.interactable = false;
        plantBombButtonTextCooldown = plantBombButton.GetComponentInChildren<TMP_Text>();
    }
    public void DespawnUIElementsForMurderer()
    {
        Destroy(killButton.gameObject);
        Destroy(voteButton.gameObject);
        Destroy(lightSabotageButton.gameObject);
        Destroy(plantBombButton.gameObject);
        DespawnFixLightButton();
        DespawnVentInButton();
        DespawnVentOutButton();
        DespawnDefuseBombButton();

        DespawnMiniMap();
    }
 
    public void SpawnUIElementForDetective()
    {

        GameObject instantiatedTaskButton = Instantiate(taskButtonPrefab, myCanvas.transform);
        taskButton = instantiatedTaskButton.GetComponent<Button>();
        taskButton.onClick.AddListener(() => OnButtonTask());
        taskButton.interactable = false;

        GameObject instantiatedVoteButton = Instantiate(voteButtonPrefab, myCanvas.transform);
        voteButton = instantiatedVoteButton.GetComponent<Button>();
        voteButton.onClick.AddListener(() => OnButtonVote());
        voteButton.interactable = false;

        SpawnMissionBoxUIPrefab();

        SpawnMiniMapButtonAndMiniMap();

    }
    public void DespawnUIElementsForDetective()
    {
        Destroy(taskButton.gameObject);
        Destroy(voteButton.gameObject);
        Destroy(missionBoxUI.gameObject);
        DespawnDefuseBombButton();
        DespawnMiniMap();
        DespawnFixLightButton();
    }
    public void DespawnUIElementsForVenter()
    {
        DespawnUIElementsForDetective();
        DespawnVentInButton();
        DespawnVentOutButton();
    }
    private void SpawnMissionBoxUIPrefab()
    {
        if (missionBoxUI != null) return;
        GameObject instantiatedMissionBox = Instantiate(missionBoxPrefab, myCanvas.transform);
        missionBoxUI = instantiatedMissionBox.GetComponent<MissionBoxUI>();
    }

    public void PassDoneTaskToMissionBox(LocalTask doneTask) => missionBoxUI.UpdateTask(doneTask);

    private void OnButtonVote()
    { 
        voteButton.interactable = false;
        myPlayerVoteManager.InitiateVoting(isCorpseReport,myPlayerHandler.InGameID,isVoteButton);
    }
    private void OnButtonTask()
    {
        var miniGameObject =Instantiate(listOfMiniGames[currentTaskType],transform);
        cachedWindows.Add(miniGameObject);
        if(currentTaskType ==(int) taskTypeNumbers.Puzzle)
        {
            myCanvas.SetActive(false);
        }
    }
    public void ActivateCanvas() => myCanvas.SetActive(true);
    
}
