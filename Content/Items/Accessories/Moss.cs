using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Accessories
{
    public class Moss : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;

            Item.accessory = true;

            Item.rare = ItemRarityID.Green;
            Item.value = Item.buyPrice(0, 0, 50, 0);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<StatusPlayer>().DebuffDur += 0.5f; // 50% longer debuff duration
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddRecipeGroup("StatusPlus:Moss", 4);
            recipe.AddIngredient(ItemID.Vine, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
