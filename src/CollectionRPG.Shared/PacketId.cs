namespace CollectionRPG.Shared
{
    public enum PacketId : ushort
    {
        Login = 1,
        GachaSingleRequest = 2,
        GachaSingleResponse = 3,
        CreateAccountRequest = 4,
        CreateAccountResponse = 5,
        GachaMultiRequest = 6,
        GachaMultiResponse = 7,
        GachaNakResponse = 8,
    }
}
