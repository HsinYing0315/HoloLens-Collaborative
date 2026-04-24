using Microsoft.MixedReality.Toolkit.Experimental.UI;
using Microsoft.MixedReality.Toolkit.UI;
using TMPro;
using UnityEngine;

/// <summary>
/// 掛在 DialogMedium_192x128 根物件上，取代 DialogShell。
///
/// Unity 設定步驟：
///   1. 根物件移除 DialogShell，改掛此腳本。
///   2. Inspector 指派欄位。
///   3. 按鈕接線：
///      - DescriptionText 加 Interactable → OnClick → OpenKeyboard()
///      - ButtonTwoA Interactable → OnClick → ConfirmParticipant1()
///      - ButtonTwoB Interactable → OnClick → ConfirmParticipant2()
///   4. 確保 ButtonTwoA / ButtonTwoB 為 Active（DialogShell 移除後需手動開啟）
/// </summary>
public class ParticipantSetupPanel : MonoBehaviour
{
    [Header("Dialog 文字元件")]
    public TextMeshPro titleText;        // TitleText
    public TextMeshPro descriptionText;  // DescriptionText — 顯示組號，點擊開鍵盤

    [Header("按鈕（請在 Inspector 指定）")]
    public ButtonConfigHelper participant1Button;  // ButtonTwoA
    public ButtonConfigHelper participant2Button;  // ButtonTwoB

    [Header("選填：錯誤提示")]
    public TextMeshPro feedbackText;

#if WINDOWS_UWP
    private MixedRealityKeyboard keyboard;
    private bool wasKeyboardVisible;
#endif

    private int selectedGroup = 1;

    void Start()
    {
#if WINDOWS_UWP
        keyboard = gameObject.AddComponent<MixedRealityKeyboard>();
        wasKeyboardVisible = false;
#endif
        SetupButtons();
        if (titleText != null) titleText.text = "受測者設定";
        RefreshDescription();
    }

    private void SetupButtons()
    {
        if (participant1Button != null)
        {
            participant1Button.gameObject.SetActive(true);
            participant1Button.MainLabelText = "第 1 位";
        }
        else
        {
            Debug.LogWarning("[ParticipantSetupPanel] participant1Button 未在 Inspector 指定。請指派 ButtonTwoA。");
        }

        if (participant2Button != null)
        {
            participant2Button.gameObject.SetActive(true);
            participant2Button.MainLabelText = "第 2 位";
        }
        else
        {
            Debug.LogWarning("[ParticipantSetupPanel] participant2Button 未在 Inspector 指定。請指派 ButtonTwoB。");
        }
    }

    void Update()
    {
#if WINDOWS_UWP
        if (keyboard == null) return;

        bool visible = keyboard.Visible;

        if (visible)
        {
            string typed = keyboard.Text;
            if (int.TryParse(typed, out int g) && g >= 1 && g <= 14)
                selectedGroup = g;
            RefreshDescription();
        }
        else if (wasKeyboardVisible)
        {
            RefreshDescription();
        }

        wasKeyboardVisible = visible;
#endif
    }

    // DescriptionText 的 Interactable → OnClick
    public void OpenKeyboard()
    {
#if WINDOWS_UWP
        keyboard.ShowKeyboard(selectedGroup.ToString(), false);
#else
        Debug.Log("[ParticipantSetupPanel] MixedRealityKeyboard 僅在 HoloLens/UWP 上可用。");
#endif
    }

    // ButtonTwoA → 選第 1 位並確認
    public void ConfirmParticipant1() => Confirm(1);

    // ButtonTwoB → 選第 2 位並確認
    public void ConfirmParticipant2() => Confirm(2);

    private void Confirm(int participantNumber)
    {
        if (selectedGroup < 1 || selectedGroup > 14)
        {
            if (feedbackText != null) feedbackText.text = "請先輸入 1–14 之間的組別";
            return;
        }

        if (ParticipantManager.Instance == null)
        {
            Debug.LogError("[ParticipantSetupPanel] 找不到 ParticipantManager。");
            return;
        }

        ParticipantManager.Instance.SetParticipant(selectedGroup, participantNumber);
        gameObject.SetActive(false);
    }

    private void RefreshDescription()
    {
        if (descriptionText != null)
            descriptionText.text = $"組別：{selectedGroup}\n（點擊以輸入 1–14）";
    }
}
