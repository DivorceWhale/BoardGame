using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Digital Prototype Sprint 1, backlog items 13 and 14 (Sprint-1 scene only, QuakerPlay.sprint1):
//   13. Collapse meter: blocks that have come down this game vs. blocks needed for a collapse.
//   14. Tower height readout: how many layers the tower stands.
// Both read the same numbers the collapse check uses (QuakerPlay.Collapse.cs), so the meter fills to the top exactly
// when the game calls a collapse.
public partial class QuakerPlay
{
    GameObject towerPanel;
    TMP_Text towerHeightText, collapseText;
    Image collapseFill;
    float nextTowerReadout;

    void UpdateTowerPanel()
    {
        bool show = machine != null && !machine.MatchOver && setupPanel != null && !setupPanel.activeSelf;
        if (towerPanel == null)
        {
            if (!show || canvasRoot == null) return;
            BuildTowerPanel();
        }
        if (towerPanel.activeSelf != show) towerPanel.SetActive(show);
        if (!show || Time.time < nextTowerReadout) return;
        nextTowerReadout = Time.time + 0.25f;

        // 14. Height: layers from the tower base to the top of the highest block still on the tower.
        float top = baseTop;
        int onTower = 0;
        foreach (Rigidbody rb in placed)
        {
            if (rb == null || !OnTower(rb)) continue;
            onTower++;
            top = Mathf.Max(top, RenderBounds(rb.gameObject).max.y);
        }
        int layers = onTower == 0 ? 0 : Mathf.Max(1, Mathf.RoundToInt((top - baseTop) / cell));
        towerHeightText.text = "<b>Tower:</b> " + layers + (layers == 1 ? " layer" : " layers") + "   <size=80%>" + onTower + " blocks</size>";

        // 13. Collapse meter: the same test as IsCollapse, cameDown >= collapseMinBlocks and >= collapseShare * peak.
        int down = BlocksDown();
        int needed = Mathf.Max(collapseMinBlocks, Mathf.CeilToInt(collapseShare * towerPeak - 0.001f));
        float k = needed > 0 ? Mathf.Clamp01((float)down / needed) : 0f;
        collapseFill.fillAmount = k;
        collapseFill.color = Color.Lerp(new Color(0.3f, 0.8f, 0.4f), new Color(0.9f, 0.25f, 0.2f), k);
        collapseText.text = "<b>Collapse:</b> " + down + " of " + needed + " blocks down";
    }

    void BuildTowerPanel()
    {
        Image bg = Panel(canvasRoot.transform, new Color(0.06f, 0.07f, 0.09f, 0.82f));
        bg.name = "TowerPanel";
        bg.raycastTarget = false;
        RectTransform rt = bg.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-17f, 112f);   // under the Current Block panel, above the supply bar
        rt.sizeDelta = new Vector2(288f, 150f);
        towerPanel = bg.gameObject;

        towerHeightText = B6Text(rt, "Height", "", 24, FontStyles.Normal, TextAlignmentOptions.Left, Color.white);
        B6Place(towerHeightText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(256f, 40f));

        collapseText = B6Text(rt, "Collapse", "", 20, FontStyles.Normal, TextAlignmentOptions.Left, Color.white);
        B6Place(collapseText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(256f, 32f));
        foreach (TMP_Text line in new[] { towerHeightText, collapseText })
        {
            line.textWrappingMode = TextWrappingModes.NoWrap;   // one line each, shrunk to fit the panel
            line.enableAutoSizing = true;
            line.fontSizeMin = 13;
            line.fontSizeMax = line == towerHeightText ? 22 : 19;
        }

        Image track = Panel(rt, new Color(1f, 1f, 1f, 0.15f));
        track.name = "MeterTrack";
        track.raycastTarget = false;
        B6Place(track.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(256f, 22f));
        collapseFill = Panel(track.rectTransform, Color.green);
        collapseFill.name = "MeterFill";
        collapseFill.raycastTarget = false;
        collapseFill.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
        collapseFill.type = Image.Type.Filled;
        collapseFill.fillMethod = Image.FillMethod.Horizontal;
        collapseFill.fillAmount = 0f;
        RectTransform fr = collapseFill.rectTransform;
        fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = fr.offsetMax = Vector2.zero;
    }
}
