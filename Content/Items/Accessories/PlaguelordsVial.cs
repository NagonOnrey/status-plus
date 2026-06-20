using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Accessories
{
    public class PlaguelordsVial : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;

            Item.accessory = true;

            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.buyPrice(0, 2, 50, 0);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<StatusPlayer>().Plaguelord = true; // Do more damage per debuff on the enemy
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ToxicFlask, 1);
            recipe.AddIngredient(ItemID.FlaskofVenom, 1);
            recipe.AddIngredient(ItemID.FlaskofCursedFlames, 1);
            recipe.AddTile(TileID.AlchemyTable);
            recipe.Register();
        }
    }
}
