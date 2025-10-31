using DSharpPlus;
using DSharpPlus.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;
using Newtonsoft.Json.Linq;

namespace darwinBot
{
    internal class Notify
    {
        DiscordClient discord;
        public Notify(DiscordClient discord)
        {
            this.discord = discord;
        }
        public async void Start()
        {
            var guild = await discord.GetGuildAsync(1337731140534009898);
            var channel = guild.GetChannel(1337811625964732487);
            Console.WriteLine("set to channel " + channel.Name);

            int lastPlayerCount = 0; //the player count 1 minute ago
            int lastDifferentPlayerCount = 0; //the player count the last time it was different
            DiscordMessage lastMessage = null;

            while (true)
            {
                var newPlayerCount = NumberOfPlayers();
                Console.WriteLine("number of players is " + newPlayerCount);
                if (newPlayerCount != lastPlayerCount)
                {
                    lastMessage = await channel.SendMessageAsync(messageBuilder(newPlayerCount, lastPlayerCount));
                    lastDifferentPlayerCount = lastPlayerCount;
                    lastPlayerCount = newPlayerCount;
                }
                else
                { 
                    if (lastMessage != null)
                    {
                        await lastMessage.ModifyAsync(messageBuilder(newPlayerCount, lastDifferentPlayerCount));
                    }
                }
                await Task.Delay(TimeSpan.FromMinutes(1));
            }
        }
        int NumberOfPlayers()
        {
            //setx STEAM_TOKEN "your_token_here"
            string steamApiKey = Environment.GetEnvironmentVariable("STEAM_TOKEN");
            string appId = "544920"; // Darwin Project App ID
            string url = $"https://api.steampowered.com/ISteamUserStats/GetNumberOfCurrentPlayers/v1/?appid={appId}";

            var client = new RestClient(url);
            var request = new RestRequest();
            var response = client.Get(request);

            if (response.IsSuccessful)
            {
                var json = JObject.Parse(response.Content);
                int playerCount = json["response"]["player_count"]?.Value<int>() ?? 0;
                return playerCount;
            } 
            else
            {
                Console.WriteLine("no response");
                return -1;
            }
        }
        string messageBuilder(int number, int prevNumber)
        {
            var roles = new string[]
                {
                    "0",
                    "<@&1337739669319716905>", //1
                    "<@&1337739790275317771>",
                    "<@&1337739806003822592>",
                    "<@&1337739817680765010>",
                    "<@&1337739832524537857>",
                    "<@&1337739846608883744>",
                    "<@&1337739865277595679>",
                    "<@&1337739880406716447>",
                    "<@&1337739897749897216>",
                    "<@&1337739917043961899>", //10
                    "<@&1338611160768839731>",
                    "<@&1338611197158625300>",
                    "<@&1338611217400598621>",
                    "<@&1338611246869643358>",
                    "<@&1338611270705745940>",
                    "<@&1338611290582683729>", //16
                };

            string pingsString = "";
            for (int i = prevNumber + 1; i <= number && i < roles.Length; i++)
            {
                pingsString += roles[i];
            }
            if(pingsString!="")
            {
                pingsString = $"\n-# {pingsString}";
            }

            long unix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string lastUpdatedString = $" <t:{unix}:R>";

            string playersString = number == 1 ? "- There was **1** player online" : $"- There were **{number}** players online";

            return $"{playersString}{lastUpdatedString}{pingsString}";

        }
    }
}
