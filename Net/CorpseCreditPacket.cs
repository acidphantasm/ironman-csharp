namespace IronMan.Net;

using Fika.Core.Networking.LiteNetLib.Utils;

public struct CorpseCreditPacket : INetSerializable
{
    public string CorpseId;
    public string[] ProfileIds;

    public void Serialize(NetDataWriter writer)
    {
        writer.Put(CorpseId);
        writer.PutArray(ProfileIds);
    }

    public void Deserialize(NetDataReader reader)
    {
        CorpseId = reader.GetString();
        ProfileIds = reader.GetStringArray();
    }
}