using StatusPlus.Content.Projectiles;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Weapons
{
	public class Punisher : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true; // Handles mana, not using ammo, etc. 
		}

		public override void SetDefaults() {
			// DefaultToStaff handles setting various Item values that magic staff weapons use.
			// Hover over DefaultToStaff in Visual Studio to read the documentation!
			Item.DefaultToStaff(ModContent.ProjectileType<SadistBall>(), 16, 40, 20); // Speed; usetime; mana.

            Item.UseSound = SoundID.Item20;
			Item.SetWeaponValues(20, 5);
			Item.SetShopValues(ItemRarityColor.Green2, 10000);
		}

		public override void AddRecipes() {

            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DemoniteBar, 8);
            recipe.AddIngredient(ItemID.ShadowScale, 4);
            recipe.AddIngredient(ItemID.Bone, 10);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.CrimtaneBar, 8);
            recipe2.AddIngredient(ItemID.TissueSample, 4);
            recipe2.AddIngredient(ItemID.Bone, 10);
            recipe2.AddTile(TileID.Anvils);
            recipe2.Register();


        }
	}
}