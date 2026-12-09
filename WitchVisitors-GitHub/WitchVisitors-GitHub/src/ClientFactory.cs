using UnityEngine;

namespace WitchVisitors
{
    /// <summary>把一位 WitchCharacter 组装成游戏可用的 StoreClient。</summary>
    internal static class ClientFactory
    {
        internal static StoreClient Create(WitchCharacter character)
        {
            StoreClient client = new StoreClient();
            client.identifier = "witch_" + character.Id;
            client.displayName = character.DisplayName;
            client.spriteName = CharacterSprites.KeyOf(character);
            client.clientFaction = character.Faction;
            client.clientIntent = StoreClient.ClientIntent.DIALOGUE;
            client.dismissable = true;
            client.bubbleColor = "DEFAULT";

            Dialogue dialogue = new Dialogue();
            dialogue.SetText(character.DisplayName, character.Greeting);
            dialogue.SetEndAction(LeaveAfterDialogue);
            client.mainDialogue = dialogue;

            Reactions.Apply(client, character);
            ModHelper.SetClientSource(client, ModEntry.ModId);
            client.CanReturn = false;
            client.CanReturnAsBuyer = false;
            StoryKit.HookPlayerRemoval(client);
            return client;
        }

        private static void LeaveAfterDialogue()
        {
            if (DialogUIManager.Instance != null)
            {
                DialogUIManager.Instance.CurrentClientLeave();
            }
        }
    }
}
