using System;
using System.Globalization;
using Steamworks;

namespace SCF
{
    // Pure validation. In particular no account ID, shortened lobby ID or float conversion.
    public static class SteamLobby
    {
        public const string Game = "SideChairFighters";
        public const string Prefix = "scf.";
        static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        public static string Code(ulong id) => "SCF-" + id.ToString(Culture);

        public static bool TryCode(string input, out ulong id)
        {
            id = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;
            string digits = input.Trim();
            if (digits.StartsWith("SCF-", StringComparison.OrdinalIgnoreCase)) digits = digits.Substring(4);
            if (!ulong.TryParse(digits, NumberStyles.None, Culture, out var value) ||
                digits != value.ToString(Culture)) return false;
            var steamId = (CSteamID)value;
            if (!steamId.IsValid() || !steamId.IsLobby()) return false;
            id = value;
            return true;
        }

        public static string LaunchCode(string[] args)
        {
            for (int i = 0; i + 1 < args.Length; i++)
                if (string.Equals(args[i], "+connect_lobby", StringComparison.OrdinalIgnoreCase))
                    return args[i + 1].Trim('"');
            return null;
        }

        public static bool Publish(Func<string, string, bool> write, ulong host, ulong session)
        {
            return write(Prefix + "game", Game) &&
                   write(Prefix + "host", host.ToString(Culture)) &&
                   write(Prefix + "protocol", DemoVersion.Protocol.ToString(Culture)) &&
                   write(Prefix + "build", DemoVersion.Build) &&
                   write(Prefix + "content", DemoVersion.Content) &&
                   write(Prefix + "session", session.ToString(Culture)) &&
                   write(Prefix + "phase", "lobby");
        }

        public static string CheckJoin(Func<string, string> read, ulong local, ulong owner,
            ulong otherMember, int seats, bool friends, out ulong session)
        {
            session = 0;
            if (read(Prefix + "game") != Game) return "Das ist keine Side Chair Fighters-Lobby.";
            if (seats != 2 || local == 0 || owner == 0 || owner == local || owner != otherMember ||
                read(Prefix + "host") != owner.ToString(Culture))
                return "Host oder Plätze stimmen nicht mehr. Bitte erneut einladen.";
            if (!friends) return "Für diese Runde müsst ihr auf Steam befreundet sein.";
            if (read(Prefix + "phase") != "lobby") return "Diese Runde läuft bereits.";
            if (read(Prefix + "protocol") != DemoVersion.Protocol.ToString(Culture) ||
                read(Prefix + "build") != DemoVersion.Build || read(Prefix + "content") != DemoVersion.Content)
                return "Andere Spielversion oder Inhalte. Entpackt beide dieselbe ZIP.";
            if (!ulong.TryParse(read(Prefix + "session"), NumberStyles.None, Culture, out session) || session == 0)
                return "Sitzungskennung fehlt. Bitte eine neue Runde erstellen.";
            return null;
        }
    }
}
