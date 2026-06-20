using StatusPlus.Content.Projectiles;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Weapons
{
	public class RainbowConnection : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<RainbowConnectionWave>(), 8, 20, 8); // Speed; usetime; mana.
            Item.width = 34;
			Item.height = 40;
			Item.UseSound = SoundID.Item43;

			Item.SetWeaponValues(25, 6);

			Item.SetShopValues(ItemRarityColor.LightRed4, 10000);
		}

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SpellTome, 1);
            recipe.AddIngredient(ItemID.RainbowDye, 1);
            recipe.AddIngredient(ItemID.SoulofLight, 15);
            recipe.AddTile(TileID.Bookcases);
            recipe.Register();
        }


	}
}
