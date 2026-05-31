using System.Text.Json;
using BSDS.Commands.Client;

namespace BSDS.Commands;

public static class LogicCommandManager
{
    private static readonly Dictionary<int, string> CommandNames = new()
    {
        [201] = "LogicChangeAvatarNameCommand",
        [505] = "LogicSetPlayerThumbnailCommand",
        [519] = "LogicPurchaseOfferCommand",
        [527] = "LogicSetPlayerNameColorCommand"
    };

    private static readonly Dictionary<int, Func<byte[], LogicCommand>> Creators = new()
    {
        [201] = data => new Server.LogicChangeAvatarNameCommand(data),
        [505] = data => new LogicSetPlayerThumbnailCommand(data),
        [519] = data => new LogicPurchaseOfferCommand(data),
        [527] = data => new LogicSetPlayerNameColorCommand(data)
    };

    public static string GetCommandsName(int commandType) =>
        CommandNames.TryGetValue(commandType, out var name) ? name : commandType.ToString();

    public static bool CommandExist(int commandType) => CommandNames.ContainsKey(commandType);

    public static LogicCommand? CreateCommand(int commandType, byte[]? commandPayload = null)
    {
        commandPayload ??= [];
        if (Creators.TryGetValue(commandType, out var creator))
        {
            Console.WriteLine($"{commandType} : {GetCommandsName(commandType)} created");
            return creator(commandPayload);
        }
        if (CommandNames.ContainsKey(commandType))
            Console.WriteLine($"{commandType} : {GetCommandsName(commandType)} skipped");
        else
            Console.WriteLine($"{commandType} skipped");
        return null;
    }

    public static bool IsServerToClient(int commandType) => commandType is >= 200 and < 500;
}
