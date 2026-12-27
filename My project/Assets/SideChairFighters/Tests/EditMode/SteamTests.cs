using System.Collections.Generic;
using NUnit.Framework;

namespace SCF.Tests
{
    // Do not initialize a Steam client or send real lobby requests in EditMode.
    public sealed class SteamTests
    {
        const ulong LobbyId = 109775241012345679UL;
        const ulong Host = 76561198000000001UL;
        const ulong Guest = 76561198000000002UL;

        [TestCase("SCF-109775241012345679")]
        [TestCase("  109775241012345679\r\n")]
        [TestCase("scf-109775241012345679")]
        public void FullCodeRoundTrips(string code)
        {
            Assert.That(SteamLobby.TryCode(code, out var value), Is.True);
            Assert.That(value, Is.EqualTo(LobbyId));
            Assert.That(SteamLobby.Code(value), Is.EqualTo("SCF-109775241012345679"));
        }

        [TestCase(null)]
        [TestCase("SCF-")]
        [TestCase("SCF-76561198000000001")]
        [TestCase("SCF-109775241012345679+")]
        [TestCase("SCF-109775241012345679\0")]
        [TestCase("SCF-0109775241012345679")]
        [TestCase("18446744073709551616")]
        [TestCase("480")]
        public void InvalidCodesNeverBecomeARequest(string code)
        {
            Assert.That(SteamLobby.TryCode(code, out var id), Is.False);
            Assert.That(id, Is.Zero);
        }

        [Test]
        public void LaunchFollowsSameParser()
        {
            string code = SteamLobby.LaunchCode(new[] { "game", "+connect_lobby", "\"109775241012345679\"" });
            Assert.That(SteamLobby.TryCode(code, out var value), Is.True);
            Assert.That(value, Is.EqualTo(LobbyId));
            Assert.That(SteamLobby.LaunchCode(new[] { "+connect_lobby" }), Is.Null);
        }

        static Dictionary<string, string> Room()
        {
            var data = new Dictionary<string, string>();
            Assert.That(SteamLobby.Publish((key, value) => { data.Add(key, value); return true; }, Host, ulong.MaxValue), Is.True);
            return data;
        }

        [Test]
        public void TwoFriendsKeepSessionWithoutRounding()
        {
            var data = Room();
            var error = SteamLobby.CheckJoin(key => data[key], Guest, Host, Host, 2, true, out var id);
            Assert.That(error, Is.Null);
            Assert.That(id, Is.EqualTo(ulong.MaxValue));
        }

        [TestCase("game", "OtherTest")]
        [TestCase("build", "older")]
        [TestCase("content", "different")]
        [TestCase("protocol", "-1")]
        [TestCase("phase", "fight")]
        [TestCase("host", "76561198000000002")]
        [TestCase("session", "0")]
        [TestCase("session", "invalid")]
        public void SharedAppIdDoesNotBypassLobbyMetadata(string field, string bad)
        {
            var data = Room();
            data["scf." + field] = bad;
            string error = SteamLobby.CheckJoin(key => data[key], Guest, Host, Host, 2, true, out var session);
            Assert.That(error, Is.Not.Null.And.Not.Empty);
            Assert.That(session, Is.Zero);
        }

        [Test]
        public void MembershipOwnerAndCapacityMustMatch()
        {
            var data = Room();
            string Check(ulong me, ulong owner, ulong member, int seats, bool friends) =>
                SteamLobby.CheckJoin(key => data[key], me, owner, member, seats, friends, out _);
            Assert.That(Check(Host, Host, Host, 2, true), Is.Not.Null);
            Assert.That(Check(Guest, Host, Guest, 2, true), Is.Not.Null);
            Assert.That(Check(Guest, Host, 0, 2, true), Is.Not.Null);
            Assert.That(Check(Guest, Host, Host, 3, true), Is.Not.Null);
            Assert.That(Check(Guest, Host, Host, 2, false), Is.Not.Null);
            Assert.That(SteamLobby.Publish((key, value) => !key.EndsWith("build"), Host, 123), Is.False);
        }
    }
}
