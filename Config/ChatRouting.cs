namespace Game_Manager_GoldKingZ;

internal static class ChatRouting
{
    internal static string FormatKey(string team, bool teamChat, bool dead) => team switch
    {
        "T" when dead => teamChat ? "T_DEAD_TEAM" : "T_DEAD_ALL",
        "T" => teamChat ? "T_ALIVE_TEAM" : "T_ALIVE_ALL",
        "CT" when dead => teamChat ? "CT_DEAD_TEAM" : "CT_DEAD_ALL",
        "CT" => teamChat ? "CT_ALIVE_TEAM" : "CT_ALIVE_ALL",
        _ => teamChat ? "SPEC_TEAM" : "SPEC_ALL"
    };

    internal static bool CanReceive(bool teamChat, int mode, bool sameTeam, bool deadToAlive)
    {
        if (teamChat && !sameTeam) return false;
        if (!deadToAlive) return true;
        return mode == 1 || (mode == 3 && sameTeam);
    }
}
