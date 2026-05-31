namespace BSDS.Instances;

public static class Alliance
{
    public static Database.ClubData CreateClubData(ClientConnection connection, Dictionary<string, object?> fields)
    {
        var clubId = (int[])fields["ClubID"]!;
        return new Database.ClubData
        {
            HighID = clubId[0],
            LowID = clubId[1],
            Name = (string)fields["Name"]!,
            Description = (string)fields["Description"]!,
            BadgeID = ((int[])fields["Badge"]!)[1],
            RegionID = ((int[])fields["Region"]!)[1],
            Type = (int)fields["Type"]!,
            TrophiesRequired = (int)fields["RequiredTrophies"]!,
            FamilyFriendly = (bool)fields["FamilyFriendly"]!,
            Members = new Dictionary<string, Database.ClubMember>
            {
                [connection.Player.Id[1].ToString()] = new()
                {
                    HighID = connection.Player.Id[0],
                    LowID = connection.Player.Id[1],
                    Name = connection.Player.Name,
                    Role = 2,
                    Trophies = connection.Player.Trophies,
                    NameColor = connection.Player.Namecolor,
                    Thumbnail = connection.Player.Thumbnail
                }
            },
            ChatData = []
        };
    }
}
