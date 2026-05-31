using BSDS.Commands;
using BSDS.Commands;
using BSDS.Logic;

namespace BSDS.Packets.Client.Home;

public sealed class EndClientTurnMessage(byte[] messageData) : PiranhaMessage(messageData)
{
    public override int MessageVersion => 0;
    public override int GetMessageType() => 14102;
    public override void Encode(Dictionary<string, object?> fields, Instances.Player? player = null) { }

    public override Dictionary<string, object?> Decode()
    {
        ReadBoolean();
        var fields = new Dictionary<string, object?>
        {
            ["Tick"] = ReadVInt(),
            ["Checksum"] = ReadVInt(),
            ["CommandsCount"] = ReadVInt()
        };
        ParseFields(fields);

        var commands = new List<Dictionary<string, object?>>();
        for (var i = 0; i < (int)fields["CommandsCount"]!; i++)
        {
            var command = new Dictionary<string, object?> { ["ID"] = ReadVInt() };
            var commandId = (int)command["ID"]!;
            if (LogicCommandManager.CommandExist(commandId))
            {
                var instance = LogicCommandManager.CreateCommand(commandId);
                Console.WriteLine($"Command {LogicCommandManager.GetCommandsName(commandId)}");
                if (instance is not null)
                {
                    command["Fields"] = instance.Decode(this);
                    command["Instance"] = instance;
                }
            }
            commands.Add(command);
        }
        fields["Commands"] = commands;
        return fields;
    }

    public override void Execute(ClientConnection callingInstance, Dictionary<string, object?> fields)
    {
        fields["Socket"] = callingInstance.Stream;
        if (fields["Commands"] is not List<Dictionary<string, object?>> commands) return;
        foreach (var command in commands)
        {
            if (!command.TryGetValue("Instance", out var instanceObj) || instanceObj is not LogicCommand instance)
                continue;
            if (command.TryGetValue("Fields", out var fieldsObj) && fieldsObj is Dictionary<string, object?> commandFields)
                instance.Execute(callingInstance, commandFields);
        }
    }
}
