namespace IronManClient;

using Comfort.Common;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;
using IronMan.Net;
using Utils;

internal class CorpseCreditSync
{
    public void Enable()
    {
        FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>(OnManagerCreated);
        FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerDestroyedEvent>(OnManagerDestroyed);
        FikaEventDispatcher.SubscribeEvent<PeerConnectedEvent>(OnPeerConnected);
    }

    private void OnManagerCreated(FikaNetworkManagerCreatedEvent evt)
    {
        evt.Manager.RegisterPacket<CorpseCreditPacket>(OnCreditReceived);
        CorpseStatus.CorpseCreditReady -= SendCredit;
        CorpseStatus.CorpseCreditReady += SendCredit;
    }

    private void OnManagerDestroyed(FikaNetworkManagerDestroyedEvent evt)
    {
        CorpseStatus.CorpseCreditReady -= SendCredit;
    }

    private void OnCreditReceived(CorpseCreditPacket packet)
    {
        CorpseStatus.SetLootCredit(packet.CorpseId, packet.ProfileIds);
    }

    private void SendCredit(string corpseId, string[] profileIds)
    {
        var packet = new CorpseCreditPacket { CorpseId = corpseId, ProfileIds = profileIds };
        Singleton<IFikaNetworkManager>.Instance.SendData(ref packet, DeliveryMethod.ReliableOrdered, true);
    }

    private void OnPeerConnected(PeerConnectedEvent evt)
    {
        if (evt.NetworkManager is not FikaServer server)
            return;

        foreach (var credit in CorpseStatus.SyncedCredit)
        {
            var packet = new CorpseCreditPacket { CorpseId = credit.Key, ProfileIds = credit.Value };
            server.SendDataToPeer(ref packet, DeliveryMethod.ReliableOrdered, evt.Peer);
        }
    }
}