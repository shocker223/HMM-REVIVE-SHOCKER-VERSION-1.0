using System;
using System.Collections.Generic;
using System.Linq;
using HmmRevive.Launcher;
using Xunit;

namespace HmmRevive.Launcher.Tests
{
    public class LobbyChatTests
    {
        private static Lobby NewLobby() => new Lobby(19697, 19696, Builds.Steam);

        private static Lobby.Member Join(Lobby lobby, string name, string team)
        {
            var member = lobby.Join(name, Program.Version, new[] { Builds.Steam }, false, out string error);
            Assert.NotNull(member);
            Assert.Null(error);
            Assert.Null(lobby.Update(member.Token, new Dictionary<string, object> { ["team"] = team }));
            return member;
        }

        private static string[] ChatTexts(Lobby lobby, Lobby.Member viewer) =>
            ((object[])lobby.Snapshot(viewer.Token)["chat"])
                .Cast<Dictionary<string, object>>()
                .Select(line => (string)line["text"])
                .ToArray();

        [Fact]
        public void GeneralChatRemainsVisibleToBothTeamsAndTeamChatIsPrivate()
        {
            var lobby = NewLobby();
            var blue = Join(lobby, "BluePlayer", "blue");
            var red = Join(lobby, "RedPlayer", "red");

            Assert.Null(lobby.Say(blue.Token, "hello everyone", "general"));
            Assert.Null(lobby.Say(blue.Token, "blue strategy", "blue"));
            Assert.Null(lobby.Say(red.Token, "red strategy", "red"));

            Assert.Contains("hello everyone", ChatTexts(lobby, blue));
            Assert.Contains("hello everyone", ChatTexts(lobby, red));
            Assert.Contains("blue strategy", ChatTexts(lobby, blue));
            Assert.DoesNotContain("blue strategy", ChatTexts(lobby, red));
            Assert.Contains("red strategy", ChatTexts(lobby, red));
            Assert.DoesNotContain("red strategy", ChatTexts(lobby, blue));
        }

        [Fact]
        public void APlayerCannotSendToTheOtherTeamChannel()
        {
            var lobby = NewLobby();
            var blue = Join(lobby, "BluePlayer", "blue");
            Assert.Equal("You can only message your own team.", lobby.Say(blue.Token, "secret", "red"));
        }

        [Fact]
        public void PlayersWithoutATeamCanOnlySeeGeneralChat()
        {
            var lobby = NewLobby();
            var blue = Join(lobby, "BluePlayer", "blue");
            var host = lobby.Join("Host", Program.Version, new[] { Builds.Steam }, true, out string error);
            Assert.NotNull(host);
            Assert.Null(error);
            Assert.Null(lobby.Say(blue.Token, "blue only", "blue"));
            Assert.DoesNotContain("blue only", ChatTexts(lobby, host));
            Assert.Equal("You can only message your own team.", lobby.Say(host.Token, "no team", "blue"));
        }
    }
}
