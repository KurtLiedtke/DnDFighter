using TMPro;
using UnityEngine;

public class InitiativeTurnHighlighter : MonoBehaviour
{
    [SerializeField] private float outlineWidth = 0.25f;
    [SerializeField] private Color outlineColor = Color.red;

    private TMP_Text[] initiativeTexts;
    private int currentTurnIndex;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AddToInitiativePanel()
    {
        GameObject initiativePanel = GameObject.Find("Initiative");
        if (initiativePanel != null && initiativePanel.GetComponent<InitiativeTurnHighlighter>() == null)
        {
            initiativePanel.AddComponent<InitiativeTurnHighlighter>();
        }
    }

    private void Start()
    {
        initiativeTexts = GetComponentsInChildren<TMP_Text>(true);
        currentTurnIndex = 0;

        InputMap.Instance.NextPlayerEvent += AdvanceTurn;
        HighlightCurrentTurn();
    }

    private void OnDestroy()
    {
        if (InputMap.Instance != null)
        {
            InputMap.Instance.NextPlayerEvent -= AdvanceTurn;
        }
    }

    public void AdvanceTurn()
    {
        if (initiativeTexts == null || initiativeTexts.Length == 0)
        {
            return;
        }

        initiativeTexts[currentTurnIndex].outlineWidth = 0f;
        currentTurnIndex = (currentTurnIndex + 1) % initiativeTexts.Length;
        HighlightCurrentTurn();
    }

    public void SetTurn(int index)
    {
        if (initiativeTexts == null || initiativeTexts.Length == 0)
        {
            return;
        }

        foreach (TMP_Text text in initiativeTexts)
        {
            text.outlineWidth = 0f;
        }

        currentTurnIndex = Mathf.Clamp(index, 0, initiativeTexts.Length - 1);
        HighlightCurrentTurn();
    }

    private void HighlightCurrentTurn()
    {
        if (initiativeTexts == null || initiativeTexts.Length == 0)
        {
            return;
        }

        TMP_Text currentText = initiativeTexts[currentTurnIndex];
        currentText.outlineColor = outlineColor;
        currentText.outlineWidth = outlineWidth;
        currentText.ForceMeshUpdate();
    }
}
