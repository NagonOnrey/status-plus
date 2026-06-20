using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Accessories
{
    public class ChronalCompressor : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;

            Item.accessory = true;

            Item.rare = ItemRarityID.Pink;
            Item.value = Item.buyPrice(0, 0, 50, 0);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<StatusPlayer>().DoubleHalfDebuffs = true; // Debuffs do double damage but have half duration
            player.GetModPlayer<StatusPlayer>().ExtraDebuffStacks += 1; // Can apply 1 more debuff. 
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<TimeDilator>(), 1);
            recipe.AddIngredient(ModContent.ItemType<Intensifier>(), 1);
            recipe.AddIngredient(ItemID.HallowedBar, 5);
            recipe.AddTile(TileID.TinkerersWorkbench);
            recipe.Register();
        }
    }
}
