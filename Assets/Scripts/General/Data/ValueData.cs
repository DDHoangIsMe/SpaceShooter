using UnityEngine;

public static partial class ValueData
{
    // Numb
    public const int MIN_BLOCK = 10;
    public const float INTERVAL_CELL_GASP = 0.08f;
    public const float SCORE_CELL_TIME = 0.18f;
    public static readonly int[] SCORE_VALUE = new int[] { 10, 40, 100, 200, 400, 1000};

    //String
    public static readonly string[] SCORE_NAME = new string[]
    {
        "Nice", "Good", "Excelent", "PERFECT", "SUPREME", "EXOTIC"
    };

    //Color
    public static readonly Color32[] COLOR_TYPE = new Color32[] 
    {
        new Color32(96, 123, 255, 102),    //blue
        new Color32(155, 72, 17, 102),     //brown
        new Color32(100, 255, 100, 102),   //green
        new Color32(100, 255, 242, 102),   //lightBlue
        new Color32(255, 177, 100, 102),   //orange
        new Color32(255, 100, 249, 102),   //pink
        new Color32(255, 96, 96, 102),     //red
        new Color32(253, 255, 100, 102)    //yellow
    };
}