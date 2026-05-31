using BSDS.Database;
using BSDS.Files;

namespace BSDS.Wrappers;

public static class AllianceHeaderEntry
{
    public static void Encode(ByteStream stream, ClubDatabaseHandler clubDb, ClubData clubData)
    {
        stream.WriteLong(clubData.HighID, clubData.LowID);
        stream.WriteString(clubData.Name);
        stream.WriteDataReference(8, clubData.BadgeID);
        stream.WriteVInt(clubData.Type);
        stream.WriteVInt(clubData.Members.Count);
        stream.WriteVInt(clubDb.GetTotalTrophies(clubData));
        stream.WriteVInt(clubData.TrophiesRequired);
        stream.WriteDataReference(0);
        stream.WriteString(Regions.GetRegionById(clubData.RegionID));
        stream.WriteVInt(0);
        stream.WriteBoolean(clubData.FamilyFriendly);
        stream.WriteVInt(0);
    }
}
