
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Ammo
{
	public class PoisonArrow : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 99;
		}

		public override void SetDefaults() {
			Item.width = 14;
			Item.height = 36;

			Item.damage = 6;
			Item.DamageType = DamageClass.Ranged;

			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.knockBack = 1.5f;
			Item.value = Item.sellPrice(copper: 16);
			Item.shoot = ModContent.ProjectileType<Projectiles.PoisonArrowProjectile>(); // The projectile that weapons fire when using this item as ammunition.
			Item.shootSpeed = 3f;
			Item.ammo = AmmoID.Arrow; 
		}


        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.WoodenArrow, 35);
            recipe.AddIngredient(ItemID.Stinger, 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
