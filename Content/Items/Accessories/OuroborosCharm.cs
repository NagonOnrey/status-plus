using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Accessories
{
    public class OuroborosCharm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;

            Item.accessory = true;

            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(0, 1, 50, 0);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<StatusPlayer>().DebuffDmg += 2f; // Debuffs do triple damage (should I make this multiplicative?)
            player.GetModPlayer<StatusPlayer>().OneDebuff = true; // Can only apply one debuff.
        }

        // Bought from the Witch Doctor at night

    }
}
