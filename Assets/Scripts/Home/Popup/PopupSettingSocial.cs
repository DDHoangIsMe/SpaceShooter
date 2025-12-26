using UnityEngine;

public class PopupSettingSocial : PopupBase
{
    public void OnClickCHPLay()
    {
        if (DataPlayfab.CHPlayLink == null)
            return;
        Application.OpenURL(DataPlayfab.CHPlayLink);
    }
    public void OnClickDiscord()
    {
        if (DataPlayfab.DiscordLink == null)
            return;
        Application.OpenURL(DataPlayfab.DiscordLink);
    }
    public void OnClickFace()
    {
        if (DataPlayfab.FaceLink == null)
            return;
        Application.OpenURL(DataPlayfab.FaceLink);
    }
}