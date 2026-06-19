using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;
using StarterAssets;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameControlDashBoard : MonoBehaviour
{
    private UIDocument uiDoc;
    private VisualElement mainScreen;

    // Main dashboard buttons
    private Button blackBoxButton;
    private Button canBusButton;
    private Button dtcButton;
    private Button obdButton;



    // OBD Terminal
    private VisualElement hackingPanel;
    private Label consoleOutputText;
    private Button exitTerminalBtn;
    private Coroutine obdRoutine;

    // DTC Decrypter
    private VisualElement dtcPanel;
    private Button dtcCloseBtn;
    private TextField dtcInputField;
    private Button dtcSearchBtn;
    private Label dtcResultText;

    // CAN Bus Network
    private VisualElement canPanel;
    private Button canCloseBtn;
    private Button canNodeECM;
    private Button canNodeTCM;
    private Button canNodeBCM;
    private Button canNodeABS;
    private Label canResultText;

    // BlackBox
    private VisualElement blackBoxPanel;
    private Button bbCloseBtn;
    private Slider bbTimeSlider;
    private Label bbTimeLabel;
    private Label bbSpeed;
    private Label bbRPM;
    private Label bbThrottle;
    private Label bbBrake;

    // Briefing screen + mobile toggle button
    private VisualElement briefingPanel;
    private Button acceptMissionBtn;
    private Button briefingQuitBtn;
    private VisualElement dashboardPanel;
    private Button mobileToggleDashboardBtn;
    private Button closeDashboardBtn;
    private Button dashboardQuitBtn;

    private bool dashOpen = false;

    // Which tools the player has opened at least once
    private bool visitedOBD      = false;
    private bool visitedDTC      = false;
    private bool visitedCAN      = false;
    private bool visitedBlackBox = false;

    // End screen
    private VisualElement completionPanel;
    private Button        completionExitBtn;
    private bool          allToolsDone = false;

    // Exit confirmation popup
    private VisualElement quitConfirmPanel;
    private Button        quitConfirmYesBtn;
    private Button        quitConfirmNoBtn;

    // Remembers the last zone so the BlackBox RPM doesn't flicker on every drag
    private int prevZone = -1;

    private StarterAssetsInputs playerInputs;

    [Header("Audio Settings")]
    public AudioSource uiAudioSource;
    public AudioClip buttonClickSound;

    private void PlayClickSound()
    {
        if (uiAudioSource != null && buttonClickSound != null)
        {
            uiAudioSource.PlayOneShot(buttonClickSound);
        }
    }

    private void OnEnable()
    {
        uiDoc = GetComponent<UIDocument>();
        if (uiDoc == null)
        {
            Debug.LogError("Missing a UIDocument component!");
            return;
        }

        mainScreen = uiDoc.rootVisualElement;

        // OBD Terminal
        hackingPanel      = mainScreen.Q<VisualElement>("OBD_Panel");
        consoleOutputText = mainScreen.Q<Label>("OBD_TerminalText");
        exitTerminalBtn   = mainScreen.Q<Button>("OBD_CloseButton");

        if (exitTerminalBtn != null)
            exitTerminalBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); HideHackingScreen(); });

        // DTC Decrypter
        dtcPanel      = mainScreen.Q<VisualElement>("DTC_Panel");
        dtcCloseBtn   = mainScreen.Q<Button>("DTC_CloseButton");
        dtcInputField = mainScreen.Q<TextField>("DTC_InputField");
        dtcSearchBtn  = mainScreen.Q<Button>("DTC_SearchButton");
        dtcResultText = mainScreen.Q<Label>("DTC_ResultText");

        if (dtcCloseBtn != null)
            dtcCloseBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); HideHackingScreen(); });
        if (dtcSearchBtn != null)
            dtcSearchBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); RunDatabaseSearch(); });

        // CAN Bus
        canPanel      = mainScreen.Q<VisualElement>("CAN_Panel");
        canCloseBtn   = mainScreen.Q<Button>("CAN_CloseButton");
        obdButton      = mainScreen.Q<Button>("OBD_button");
        dtcButton      = mainScreen.Q<Button>("DTC_Button");
        canBusButton   = mainScreen.Q<Button>("CAN_Bus_Button");
        blackBoxButton = mainScreen.Q<Button>("BlackBox_recording");
        canNodeECM    = mainScreen.Q<Button>("CAN_Node_ECM");
        canNodeTCM    = mainScreen.Q<Button>("CAN_Node_TCM");
        canNodeBCM    = mainScreen.Q<Button>("CAN_Node_BCM");
        canNodeABS    = mainScreen.Q<Button>("CAN_Node_ABS");
        canResultText = mainScreen.Q<Label>("CAN_ResultText");

        if (canCloseBtn != null)
            canCloseBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); HideHackingScreen(); });

        if (canNodeECM != null)
            canNodeECM.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ShowCANNodeData("ECM"); });
        if (canNodeTCM != null)
            canNodeTCM.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ShowCANNodeData("TCM"); });
        if (canNodeBCM != null)
            canNodeBCM.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ShowCANNodeData("BCM"); });
        if (canNodeABS != null)
            canNodeABS.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ShowCANNodeData("ABS"); });

        // BlackBox
        blackBoxPanel = mainScreen.Q<VisualElement>("BlackBox_Panel");
        bbCloseBtn    = mainScreen.Q<Button>("BB_CloseButton");
        bbTimeSlider  = mainScreen.Q<Slider>("BB_TimeSlider");
        bbTimeLabel   = mainScreen.Q<Label>("BB_TimeLabel");
        bbSpeed       = mainScreen.Q<Label>("BB_Speed");
        bbRPM         = mainScreen.Q<Label>("BB_RPM");
        bbThrottle    = mainScreen.Q<Label>("BB_Throttle");
        bbBrake       = mainScreen.Q<Label>("BB_Brake");

        if (bbCloseBtn != null)
            bbCloseBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); HideHackingScreen(); });
        if (bbTimeSlider != null) bbTimeSlider.RegisterValueChangedCallback(evt => UpdateBlackBoxData(evt.newValue));

        // Briefing + mobile UI
        briefingPanel = mainScreen.Q<VisualElement>("Briefing_Panel");
        acceptMissionBtn = mainScreen.Q<Button>("AcceptMissionBtn");
        briefingQuitBtn = mainScreen.Q<Button>("BriefingQuitBtn");

        dashboardPanel = mainScreen.Q<VisualElement>("Dashboard_Panel");
        mobileToggleDashboardBtn = mainScreen.Q<Button>("MobileToggleDashboardBtn");
        closeDashboardBtn = mainScreen.Q<Button>("CloseDashboardBtn");
        dashboardQuitBtn = mainScreen.Q<Button>("QuitGameBtn");

        if (acceptMissionBtn != null)
            acceptMissionBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); StartMission(); });
        if (briefingQuitBtn != null)
            briefingQuitBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ShowQuitConfirm(); });

        if (mobileToggleDashboardBtn != null)
            mobileToggleDashboardBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ToggleDashboard(true); });
        if (closeDashboardBtn != null)
            closeDashboardBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ToggleDashboard(false); });
        if (dashboardQuitBtn != null)
            dashboardQuitBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); ShowQuitConfirm(); });

        // End screen
        completionPanel   = mainScreen.Q<VisualElement>("Completion_Panel");
        completionExitBtn = mainScreen.Q<Button>("Completion_ExitBtn");
        if (completionExitBtn != null)
            completionExitBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); QuitApplication(); });

        // Exit confirmation
        quitConfirmPanel  = mainScreen.Q<VisualElement>("QuitConfirm_Panel");
        quitConfirmYesBtn = mainScreen.Q<Button>("QuitConfirm_YesBtn");
        quitConfirmNoBtn  = mainScreen.Q<Button>("QuitConfirm_NoBtn");
        if (quitConfirmYesBtn != null)
            quitConfirmYesBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); QuitApplication(); });
        if (quitConfirmNoBtn != null)
            quitConfirmNoBtn.RegisterCallback<ClickEvent>(e => { PlayClickSound(); HideQuitConfirm(); });

        ShowBriefingScreen();

        if (blackBoxButton != null)
            blackBoxButton.RegisterCallback<ClickEvent>(HandleBlackBoxClick);
        if (canBusButton != null)
            canBusButton.RegisterCallback<ClickEvent>(HandleCANBusClick);
        if (dtcButton != null)
            dtcButton.RegisterCallback<ClickEvent>(HandleDTCClick);
        if (obdButton != null)
            obdButton.RegisterCallback<ClickEvent>(HandleOBDClick);

        playerInputs = FindFirstObjectByType<StarterAssetsInputs>();
        if (playerInputs == null)
            Debug.LogWarning("Could not find the player controller script.");
    }



    private void ShowOrHideMainButtons(bool isVisible)
    {
        if (dashboardPanel != null) dashboardPanel.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        if (mobileToggleDashboardBtn != null) mobileToggleDashboardBtn.style.display = isVisible ? DisplayStyle.None : DisplayStyle.Flex;
    }

    private void ShowBriefingScreen()
    {
        if (briefingPanel != null) briefingPanel.style.display = DisplayStyle.Flex;
        if (dashboardPanel != null) dashboardPanel.style.display = DisplayStyle.None;
        if (mobileToggleDashboardBtn != null) mobileToggleDashboardBtn.style.display = DisplayStyle.None;

        LockControls(true);
    }

    private void StartMission()
    {
        if (briefingPanel != null) briefingPanel.style.display = DisplayStyle.None;
        if (mobileToggleDashboardBtn != null) mobileToggleDashboardBtn.style.display = DisplayStyle.Flex;

        LockControls(false);
    }

    private void LockControls(bool freeze)
    {
        if (playerInputs != null)
        {
            if (freeze)
            {
                playerInputs.move = Vector2.zero;
                playerInputs.look = Vector2.zero;
                playerInputs.cursorInputForLook = false;
            }
            else
            {
                playerInputs.cursorInputForLook = true;
            }

            // Keep cursor unlocked — locking it breaks the on-screen joysticks on mobile
            playerInputs.cursorLocked = false;
        }

        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    private void QuitApplication()
    {
        Debug.Log("Quit called.");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ShowQuitConfirm()
    {
        if (quitConfirmPanel != null)
            quitConfirmPanel.style.display = DisplayStyle.Flex;
    }

    private void HideQuitConfirm()
    {
        if (quitConfirmPanel != null)
            quitConfirmPanel.style.display = DisplayStyle.None;
    }

    private void Update()
    {
#if UNITY_EDITOR
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
#endif

        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame && dashOpen)
            {
                ToggleDashboard(false);
            }
        }
    }

    private void ToggleDashboard(bool isOpen)
    {
        if (mainScreen == null) return;
        dashOpen = isOpen;

        if (isOpen)
        {
            ShowOrHideMainButtons(true);
            LockControls(true);
        }
        else
        {
            ShowOrHideMainButtons(false);
            HideHackingScreen(false);
            LockControls(false);
        }
    }

    private void HandleBlackBoxClick(ClickEvent evt)
    {
        PlayClickSound();
        ShowOrHideMainButtons(false);
        if (blackBoxPanel != null)
        {
            blackBoxPanel.style.display = DisplayStyle.Flex;
            prevZone = -1;
            if (bbTimeSlider != null)
            {
                bbTimeSlider.value = 0;
                UpdateBlackBoxData(0);
            }
        }
        MarkVisited(ref visitedBlackBox);
    }

    private void UpdateBlackBoxData(float sliderValue)
    {
        if (bbTimeLabel == null) return;

        float tSeconds = 5.0f - (sliderValue / 10f);
        bbTimeLabel.text = $"Time to Impact: T - {tSeconds:F1}s";

        int zone;
        if      (sliderValue < 30) zone = 0;
        else if (sliderValue < 42) zone = 1;
        else                       zone = 2;

        if (zone == prevZone) return;
        prevZone = zone;

        switch (zone)
        {
            case 0:
                bbSpeed.text    = "82 MPH";
                bbRPM.text      = "4200";
                bbThrottle.text = "65 %";
                bbBrake.text    = "OFF";
                if (bbBrake != null) bbBrake.style.color = new StyleColor(new Color32(200, 200, 200, 255));
                break;

            case 1:
                bbSpeed.text    = "78 MPH";
                bbRPM.text      = Random.Range(3100, 4800).ToString("0");
                bbThrottle.text = "100 %";
                bbBrake.text    = "OFF";
                if (bbBrake != null) bbBrake.style.color = new StyleColor(new Color32(200, 200, 200, 255));
                break;

            case 2:
                bbSpeed.text    = "68 MPH";
                bbRPM.text      = "1200";
                bbThrottle.text = "0 %";
                bbBrake.text    = "100 %";
                if (bbBrake != null) bbBrake.style.color = new StyleColor(new Color32(255, 50, 50, 255));
                break;
        }
    }

    private void HandleCANBusClick(ClickEvent evt)
    {
        PlayClickSound();
        ShowOrHideMainButtons(false);
        if (canPanel != null)
        {
            canPanel.style.display = DisplayStyle.Flex;
            if (canResultText != null) canResultText.text = "Select a network node to query its status...";
        }
        MarkVisited(ref visitedCAN);
    }

    private void ShowCANNodeData(string nodeName)
    {
        if (canResultText == null) return;

        switch (nodeName)
        {
            case "ECM":
                canResultText.text = "<b>[ECM] ENGINE CONTROL MODULE</b>\nStatus: ONLINE.\nData: Timing advanced, cylinders 1-4 operating normally. Cylinder 5-8 reporting misfires immediately after impact.";
                break;
            case "TCM":
                canResultText.text = "<b>[TCM] TRANSMISSION CONTROL MODULE</b>\nStatus: ONLINE.\nData: Gear selector locked in DRIVE. Torque converter disengaged standardly upon brake pressure drop.";
                break;
            case "BCM":
                canResultText.text = "<b>[BCM] BODY CONTROL MODULE</b>\nStatus: STANDBY.\nData: Passenger airbag deployment sequence was sent, but deployment mechanism failed (Open Circuit).";
                break;
            case "ABS":
                canResultText.text = "<color=#FF3333><b>[ABS] ANTILOCK BRAKING SYSTEM - CRITICAL FAULT!</b></color>\nStatus: OFFLINE / SHORT TO GROUND.\nData: Left Front Wheel Speed Sensor completely unresponsive. System was unable to apply corrective braking torque before the crash.";
                break;
        }
    }

    private void HandleDTCClick(ClickEvent evt)
    {
        PlayClickSound();
        ShowOrHideMainButtons(false);
        if (dtcPanel != null)
        {
            dtcPanel.style.display = DisplayStyle.Flex;
            if (dtcResultText != null) dtcResultText.text = "Awaiting input...";
            if (dtcInputField != null) dtcInputField.value = "";
        }
        MarkVisited(ref visitedDTC);
    }

    private void RunDatabaseSearch()
    {
        if (dtcInputField == null || dtcResultText == null) return;

        string codeEntered = dtcInputField.value.Trim().ToUpper();

        switch (codeEntered)
        {
            case "P0300":
                dtcResultText.text = "CRITICAL: ENGINE MISFIRE DETECTED\n\nNotes: Multiple cylinders failed to ignite prior to impact. Indicates severe engine stress or potential fuel line sabotage.";
                break;
            case "U0100":
                dtcResultText.text = "CRITICAL: LOST COMMUNICATION WITH ECM/PCM\n\nNotes: The main engine computer lost power or connection exactly 1.2 seconds before the crash.";
                break;
            case "B0021":
                dtcResultText.text = "CRITICAL: PASSENGER CURTAIN AIRBAG CONTROL\n\nNotes: Circuit Open. The airbag failed to deploy due to severed internal wires.";
                break;
            case "C0200":
                dtcResultText.text = "CRITICAL: LEFT FRONT WHEEL SPEED SENSOR\n\nNotes: Sensor malfunction. Antilock Braking System (ABS) was compromised.";
                break;
            case "":
                dtcResultText.text = "Error: Input cannot be empty.";
                break;
            default:
                dtcResultText.text = $"Error: Code '{codeEntered}' not found in the national database.";
                break;
        }
    }

    private void HandleOBDClick(ClickEvent evt)
    {
        PlayClickSound();
        ShowOrHideMainButtons(false);

        if (hackingPanel != null)
        {
            hackingPanel.style.display = DisplayStyle.Flex;
            exitTerminalBtn.style.display = DisplayStyle.None;

            if (obdRoutine != null) StopCoroutine(obdRoutine);
            obdRoutine = StartCoroutine(RunTerminalBoot());
        }
        MarkVisited(ref visitedOBD);
    }

    private void MarkVisited(ref bool flag)
    {
        if (flag) return;
        flag = true;

        if (visitedOBD && visitedDTC && visitedCAN && visitedBlackBox)
            allToolsDone = true;
    }

    private IEnumerator ShowCompletionScreenDelayed()
    {
        yield return new WaitForSeconds(0.4f);
        HideHackingScreen(false);
        ShowOrHideMainButtons(false);
        if (mobileToggleDashboardBtn != null)
            mobileToggleDashboardBtn.style.display = DisplayStyle.None;
        if (completionPanel != null)
            completionPanel.style.display = DisplayStyle.Flex;
        LockControls(true);
    }

    private void HideHackingScreen(bool returnToDashboard = true)
    {
        if (hackingPanel != null)   hackingPanel.style.display   = DisplayStyle.None;
        if (dtcPanel != null)       dtcPanel.style.display       = DisplayStyle.None;
        if (canPanel != null)       canPanel.style.display       = DisplayStyle.None;
        if (blackBoxPanel != null)  blackBoxPanel.style.display  = DisplayStyle.None;

        if (obdRoutine != null) StopCoroutine(obdRoutine);

        if (returnToDashboard && allToolsDone)
        {
            allToolsDone = false;
            StartCoroutine(ShowCompletionScreenDelayed());
            return;
        }

        if (returnToDashboard)
            ShowOrHideMainButtons(true);
    }

    private IEnumerator RunTerminalBoot()
    {
        consoleOutputText.text = "[ANALYST] Connecting diagnostic interface to OBD-II port...";
        yield return new WaitForSeconds(1.2f);

        consoleOutputText.text += "\n[ANALYST] Port detected. Reading vehicle identification data...";
        yield return new WaitForSeconds(0.9f);

        consoleOutputText.text += "\n[DATA] Vehicle VIN confirmed: WBA4928X912Z09";
        yield return new WaitForSeconds(1.0f);

        consoleOutputText.text += "\n[ANALYST] Scanning onboard control modules for stored fault data...";
        yield return new WaitForSeconds(1.5f);

        consoleOutputText.text += "\n[REPORT] 4 diagnostic trouble codes found. Proceed to DTC Analysis.";
        yield return new WaitForSeconds(0.8f);

        consoleOutputText.text += "\n\n[ OBD-II CONNECTION ACTIVE — READY FOR INVESTIGATION ]";

        exitTerminalBtn.style.display = DisplayStyle.Flex;
        obdRoutine = null;
    }
}
