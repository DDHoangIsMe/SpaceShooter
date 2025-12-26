public enum GiftType
{
    Point,
    Star
}

public enum NoticeType
{
    Notify,
    Optional,
    Compusory,
    Pending,
    None
}

public class ModelGiftCode
{
    public int ID;
    public string Code;
    public int Value;
    public GiftType Type;
}

public class ModelLink
{
    public string Link;
}

public class ModelNotice
{
    public string Version;
    public NoticeType Forced;
    public string UpdateRequire;
    public string UpdateInfor;
}