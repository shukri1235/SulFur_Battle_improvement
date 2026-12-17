using BattleImprove;
using BattleImprove.Utils;
using UnityEngine;
using UnityEngine.UI;

public class xCrossHair : PluginInstance<xCrossHair> {
    public Animator crossHairAnim;

    private PluginData.AttackFeedback data;
    private Image[] images;

    private void Start() {
        data = DataManager.AttackFeedbackData;
        
        images = GetComponentsInChildren<Image>();
        // Hide the marker until the first hit, so it doesn't flash when the game launches (cosmetic fix)
        SetImagesEnabled(false);
    }

    public void StartTrigger(string type) {
        
        switch (type) {
            case "Hit":
                HitTrigger();
                break;
            case "Kill":
                KillTrigger();
                break;
        }
    }

    private void HitTrigger() {
        SetImagesEnabled(true);
        crossHairAnim.SetTrigger("Hit");
        this.SetHitColor();
    }


    private void KillTrigger() {
        SetImagesEnabled(true);
        crossHairAnim.SetTrigger("Kill");
        this.SetKillColor();
    }

    private void SetImagesEnabled(bool enabled) {
        foreach (var image in images) {
            image.enabled = enabled;
        }
    }

    private void SetHitColor() {
        foreach (var image in images) {
            image.color = data.hitColor;
        }
    }

    private void SetKillColor() {
        foreach (var image in images) {
            image.color = data.killColor;
        }
    }
}