using System.Collections.Generic;
using PlayFab.ClientModels;
using SpaceShooter.Model;

public static class DataPlayfab
{
    public static GetAccountInfoResult UserInfo;
    public static int LevelType;
    public static GetLeaderboardResult LeaderboardResult;
    public static ModelGiftCode[] CodeInfo;
    public static string CHPlayLink, DiscordLink, FaceLink;
    public static ModelNotice NoticeMainMenu;
    public static Dictionary<string, string> UnitDatas = new Dictionary<string, string>();
    public static ModelTargetsData[] TargetsData;
}