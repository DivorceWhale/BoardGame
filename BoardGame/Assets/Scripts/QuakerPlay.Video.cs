using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Sprint 4 video: recording scenes. Both are copies of Sprint-1.unity; this file only drives them.
//   Video_Turn:     3 players (Fernando, Chance, Jared). Fast-forwards the setup, the opening placement and the
//                   first rounds until the tower has some height, then stops at the start of a round, at real speed.
//                   You play that round by hand for the uncut turn (shot 4).
//   Video_Collapse: same setup. Fast-forwards until the tower is tall, then waits. Press Space and the build plays
//                   at real speed, each player placing as high as it safely goes, until the tower collapses and the
//                   loser banner shows (shots 5 and 6). Collapse is still half of the tallest tower, so with 16 blocks at
//                   least 8 have to come down: one block falling off never ends it. The Console says how many came down
//                   in the final fall; if it was only a few, press Play again for a bigger one. The first two event cards are Main Shock (two shakes) and Power Flickers
//                   (double speed), both real cards from the deck.
// Start the Unity Recorder when the Console says READY. Nothing here changes a rule: every move goes through the
// same buttons and the same Place() path the full-game tests use.
public partial class QuakerPlay
{
    [Header("Sprint 4 video scenes (Video_Turn, Video_Collapse)")]
    public float videoFastForward = 6f;      // time scale while building the tower before READY
    public float videoStepSeconds = 1.2f;    // real-speed pause before each automatic click, so a viewer can follow
    public int videoTurnTowerBlocks = 7;     // Video_Turn: blocks on the tower before your round
    public int videoCollapseTowerBlocks = 16;// Video_Collapse: blocks on the tower before Space
    public int videoBigFall = 6;             // Video_Collapse: fewer blocks than this in the final fall = retake
    [Tooltip("0 = a new game every Play. When a take looks good, put the seed from the Console here to get the same game again.")]
    public int videoSeed = 0;
    public float videoLoserBannerSeconds = 4.5f; // how long the "loses game" banner stays up before the result box

    static readonly string[] VideoNames = { "Fernando", "Chance", "Jared" };

    bool IsVideoScene()
    {
        string n = gameObject.scene.name;
        return n == "Video_Turn" || n == "Video_Collapse";
    }

    void StartVideoShot()
    {
        string scene = gameObject.scene.name;
        if (scene == "Video_Turn") StartCoroutine(VideoShot(false));
        else if (scene == "Video_Collapse") StartCoroutine(VideoShot(true));
    }

    int VideoTowerBlocks()
    {
        int n = 0;
        foreach (Rigidbody rb in placed) if (rb != null && OnTower(rb)) n++;
        return n;
    }

    IEnumerator VideoShot(bool collapse)
    {
        yield return null;

        // 1. Setup through its own buttons, as a player would.
        ShowSetup();
        yield return null;
        int seed = videoSeed != 0 ? videoSeed : (collapse ? 1 + (System.Environment.TickCount & 0x7fff) : 4207);
        GameRandom.Instance.seed = seed;
        if (collapse) Debug.Log("[Video] Seed " + seed + " (put it in Video Seed on QuakerPlay to repeat this game).");
        Press(countButtons[VideoNames.Length - 2]);
        for (int i = 0; i < VideoNames.Length; i++) nameFields[i].text = VideoNames[i];
        ChooseScenario(null);   // Standard: the rulebook game
        Press(startButton);
        yield return null;
        if (machine == null) { Debug.LogWarning("[Video] Start match did not start a match."); yield break; }

        // 2. Fast-forward: a tidy tower, built through the real phases.
        System.Random rnd = new System.Random(seed);
        int target = collapse ? videoCollapseTowerBlocks : videoTurnTowerBlocks;
        Debug.Log("[Video] Building the tower (fast-forward). Wait for READY in the Console.");
        Time.timeScale = videoFastForward;
        int guard = 0;
        while (guard++ < 20000)
        {
            yield return null;
            if (busy || shaking) continue;
            if (machine.MatchOver) { Debug.LogWarning("[Video] The match ended while fast-forwarding. Press Play again."); Time.timeScale = 1f; yield break; }
            if (gameOverPanel != null && gameOverPanel.activeSelf) { Press(nextButton); continue; }   // fell early: next game, keep going
            if (s.phase == TurnPhase.Event && VideoTowerBlocks() >= target) break;
            VideoStep(collapse ? Bot.Builder : Bot.Showcase, rnd);   // Builder: stacks up in the middle, so the tower is tall
        }
        Time.timeScale = 1f;
        while (busy || shaking) yield return null;

        if (!collapse)
        {
            StageEvents(new[] { 2 });   // Light Tremor: no effect, so the turn shows the plain loop
            Debug.Log("[Video] READY. Start the Unity Recorder and play this round by hand: Draw Event, each player's Draw Block, "
                + "each placement, Start the shake. " + VideoTowerBlocks() + " blocks on the tower; " + s.players[s.turnOrder[0]].name + " is the first player.");
            yield break;
        }

        // 3. Video_Collapse: wait for Space, then play at real speed until the tower comes down.
        StageEvents(new[] { 19, 15 });   // Main Shock (two shakes), then Power Flickers (double speed)
        Debug.Log("[Video] READY. " + VideoTowerBlocks() + " blocks on the tower. Start the Unity Recorder, then press Space in the Game view.");
        while (Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame) yield return null;
        Debug.Log("[Video] Rolling.");

        int rounds = 0, lastRound = s.roundInGame, downBefore = BlocksDown();
        while (!(gameOverPanel != null && gameOverPanel.activeSelf) && !machine.MatchOver)
        {
            yield return null;
            if (busy || shaking) continue;
            yield return new WaitForSeconds(videoStepSeconds);
            if (busy || shaking || (gameOverPanel != null && gameOverPanel.activeSelf) || machine.MatchOver) continue;
            if (s.roundInGame != lastRound) { lastRound = s.roundInGame; if (++rounds >= 12) { Debug.LogWarning("[Video] 12 rounds and the tower still stands. Press Play again."); yield break; } }
            downBefore = BlocksDown();
            VideoStep(Bot.Risky, rnd);   // as high as it safely goes
        }
        int lastFall = BlocksDown() - downBefore;
        if (lastFall >= videoBigFall)
            Debug.Log("[Video] Done: " + lastFall + " blocks came down in the final fall (tower peak " + towerPeak + "). The loser banner has shown and the result box is up. Stop the Recorder. Seed " + seed + ".");
        else
            Debug.LogWarning("[Video] Only " + lastFall + " blocks came down in the final fall (the rest came down in earlier rounds). Press Play again for a bigger fall.");
    }

    // One click of whatever the game is waiting for, the way a player would do it.
    void VideoStep(Bot bot, System.Random rnd)
    {
        switch (s.phase)
        {
            case TurnPhase.Opening:
            {
                List<CardData> left = new List<CardData>();
                foreach (CardData c in blockStyles) if (RuleCheck.SupplyLeft(s, c) > 0) left.Add(c);
                if (left.Count == 0) return;
                openingStyle = left[rnd.Next(left.Count)];
                SafePlace(openingStyle, bot, rnd);
                return;
            }
            case TurnPhase.Event:
                if (drawEventButton != null && drawEventButton.interactable) Press(drawEventButton);
                return;
            case TurnPhase.Draw:
                if (s.deckShort) return;
                if (drawBlockButton != null && drawBlockButton.interactable) Press(drawBlockButton);
                return;
            case TurnPhase.Place:
            {
                if (RuleCheck.RivalPending(s))
                {
                    foreach (int i in s.turnOrder)
                        if (i != s.activePlayer) { ClickAction("Rival: " + s.players[i].name); return; }
                    return;
                }
                if (RuleCheck.AftershocksPending(s)) { ClickAction("Run the aftershocks"); return; }
                if (s.buildTurn < 0) return;
                PlayerState p = s.players[s.buildTurn];
                if (p.heldBlock == null)
                {
                    if (drawBlockButton != null && drawBlockButton.interactable) Press(drawBlockButton);   // second draw (Structural Audit)
                    return;
                }
                if (NeedsReady() && readyConfirmed != ReadyKey()) { Press(readyButton); return; }
                SafePlace(p.heldBlock, bot, rnd);
                return;
            }
            case TurnPhase.Shake:
                ClickAction("Start the shake");
                return;
        }
    }
}
