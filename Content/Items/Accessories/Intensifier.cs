using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Accessories
{
    public class Intensifier : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;

            Item.accessory = true;

            Item.rare = ItemRarityID.Orange;
            Item.value = Item.buyPrice(0, 0, 50, 0);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<StatusPlayer>().ExtraDebuffStacks += 1; // Can apply 1 more debuff. 
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddRecipeGroup(RecipeGroupID.IronBar, 3);
            recipe.AddIngredient(ItemID.Wire, 5);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
