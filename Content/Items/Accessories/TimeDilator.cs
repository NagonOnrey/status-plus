using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Accessories
{
    public class TimeDilator : ModItem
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
            player.GetModPlayer<StatusPlayer>().DoubleHalfDebuffs = true; // Debuffs do double damage but have half duration
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Marble, 20);
            recipe.AddIngredient(ItemID.Granite, 20);
            recipe.AddIngredient(ItemID.MeteoriteBar, 4);
            recipe.AddIngredient(ItemID.GoldWatch, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.Marble, 20);
            recipe2.AddIngredient(ItemID.Granite, 20);
            recipe2.AddIngredient(ItemID.MeteoriteBar, 4);
            recipe2.AddIngredient(ItemID.PlatinumWatch, 1);
            recipe2.AddTile(TileID.WorkBenches);
            recipe2.Register();
        }
    }
}
