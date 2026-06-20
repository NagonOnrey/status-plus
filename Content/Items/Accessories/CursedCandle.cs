using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Accessories
{
    public class CursedCandle : ModItem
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
            player.GetModPlayer<StatusPlayer>().DebuffDmg += 0.5f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.WaterCandle, 1);
            recipe.AddIngredient(ItemID.DemoniteOre, 5);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.WaterCandle, 1);
            recipe2.AddIngredient(ItemID.CrimtaneOre, 5);
            recipe2.AddTile(TileID.WorkBenches);
            recipe2.Register();
        }
    }
}
