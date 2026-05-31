using BSDS.Logic;
using BSDS.Packets;

namespace BSDS;

public static class MessageManager
{
    public static void ReceiveMessage(ClientConnection connection, int messageType, byte[] messagePayload)
    {
        var message = LogicLaserMessageFactory.CreateMessageByType(messageType, messagePayload);
        if (message is not null)
        {
            try
            {
                if (!Configuration.Settings.Proxy && message.IsServerToClient())
                    message.Encode(new Dictionary<string, object?>());
                else
                {
                    var fields = message.Decode();
                    if (!Configuration.Settings.Proxy)
                        message.Execute(connection, fields);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        if (!Configuration.Settings.Proxy)
            Messaging.SendMessage(23457, new Dictionary<string, object?> { ["Socket"] = connection.Stream }, connection.Player);
    }
}
