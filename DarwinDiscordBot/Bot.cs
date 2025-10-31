using DSharpPlus;
using DSharpPlus.EventArgs;
using DSharpPlus.Interactivity;
using DSharpPlus.Interactivity.Extensions;
using DSharpPlus.SlashCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;


namespace darwinBot
{
    public class Bot
    {
        public DiscordClient Client { get; private set; }
        public InteractivityExtension Interactivity { get; private set; }
        public async Task RunAsync()
        {
            /*
            // Get the current working directory
            string currentDirectory = Directory.GetCurrentDirectory();
            Console.WriteLine("Current Directory: " + currentDirectory);

            // Set a new working directory
            string newDirectory = currentDirectory.Remove(currentDirectory.IndexOf(@"bin\Debug\net8.0"));
            Directory.SetCurrentDirectory(newDirectory);

            // Verify that the working directory has been changed
            currentDirectory = Directory.GetCurrentDirectory();
            Console.WriteLine("New Current Directory: " + currentDirectory);*/


            //create client
            var discord = new DiscordClient(new DiscordConfiguration()
            {
                //setx DISCORD_TOKEN "your_token_here"
                Token = Environment.GetEnvironmentVariable("DARWIN_TOKEN"),
                TokenType = TokenType.Bot,
                Intents = DiscordIntents.AllUnprivileged | DiscordIntents.MessageContents
            });

            /*

            //enable interactivity
            discord.UseInteractivity(new InteractivityConfiguration
            {
                Timeout = TimeSpan.FromDays(2)

            });

            //auto respond to button clicks and selection menus excpet uhh when i actually want to respond to them myself
            discord.ComponentInteractionCreated += async (s, e) => //button presses
            {
                if (!e.Interaction.Data.CustomId.Contains("NSP"))
                {
                    Console.WriteLine("surpressed button");
                    await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);
                }
            };

            //auto respond to modals
            discord.ModalSubmitted += async (s, e) =>
            {
                await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);
            };


            //enable slash commands
            var slash = discord.UseSlashCommands();
            slash.RegisterCommands<Commands>();*/

            var notify = new Notify(discord);
            notify.Start();

            await discord.ConnectAsync();
            await Task.Delay(-1);




        }


        private Task Client_Ready(DiscordClient sender, ReadyEventArgs e)
        {
            return Task.CompletedTask;
        }
    }
}
