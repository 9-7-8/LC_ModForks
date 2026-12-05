using UnityEngine;
using UnityEngine.Video;

public class GameBoyCartridgeScript : GrabbableObject
{
    public Material cartrigeMat;
    public VideoClip videoClip;
    public string URL;
    public bool isURLCartridge = false;

    private bool isEnteringURL = false;

    public override void Start()
    {
        base.Start();
        scrapValue = 378;
    }

    public override void ItemActivate(bool used, bool buttonDown = true)
    {
        base.ItemActivate(used, buttonDown);
        if (buttonDown && playerHeldBy != null && isURLCartridge && !isEnteringURL)
        {
            OpenURLInput();
        }
    }

    // v81 fork: the box is drawn by UrlInputPanel in the game's terminal style; the original drew it with IMGUI
    // (OnGUI), in Unity's default skin and font. Same keys and the same result.
    private void OpenURLInput()
    {
        isEnteringURL = true;
        UrlInputPanel.Open(URL ?? "", text => URL = text, CloseURLInput);
        playerHeldBy.isTypingChat = true;
        playerHeldBy.disableLookInput = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void CloseURLInput()
    {
        if (!isEnteringURL) return;
        isEnteringURL = false;
        UrlInputPanel.Close();
        if (playerHeldBy != null)
        {
            playerHeldBy.isTypingChat = false;
            playerHeldBy.disableLookInput = false;
        }
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // v81 fork: if the cartridge goes away with the box open, close it and give the player back their controls
    public override void OnDestroy()
    {
        CloseURLInput();
        base.OnDestroy();
    }
}
