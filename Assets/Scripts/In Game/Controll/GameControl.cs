using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class GameControl : SceneSingleton<GameControl>
{
    public static SpriteAtlas AtlasBlock;

    public static Sprite GetSpriteBlock(string nameBlock)
    {
        return AtlasBlock.GetSprite(nameBlock);
    }
}
