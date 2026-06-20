using StatusPlus.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Weapons
{
    public class AtomDestabiliser : ModItem
    {
        public override void SetDefaults()
        {

            Item.width = 62; // Hitbox width of the item.
            Item.height = 32; // Hitbox height of the item.
            Item.rare = ItemRarityID.Yellow; // The color that the item's name will be in-game.
            Item.value = Item.sellPrice(gold: 5); 

            // Use Properties
            Item.useTime = 80; // The item's use time in ticks (60 ticks == 1 second.)
            Item.useAnimation = 80; // The length of the item's use animation in ticks (60 ticks == 1 second.)
            Item.useStyle = ItemUseStyleID.Shoot; // How you use the item (swinging, holding out, etc.)
            Item.autoReuse = true; // Whether or not you can hold click to automatically use it again.

            // The sound that this item plays when used.
            Item.UseSound = new SoundStyle($"{nameof(StatusPlus)}/Assets/Sounds/AtomDestabiliser")
            {
                Volume = 0.9f,
                PitchVariance = 0.2f,
                MaxInstances = 3,
            };

            // Weapon Properties
            Item.DamageType = DamageClass.Ranged; // Sets the damage type to ranged.
            Item.damage = 10; // Sets the item's damage. Note that projectiles shot by this weapon will use its and the used ammunition's damage added together.
            Item.knockBack = 1f; // Sets the item's knockback. Note that projectiles shot by this weapon will use its and the used ammunition's knockback added together.
            Item.noMelee = true; // So the item's animation doesn't do damage.

            // Gun Properties
            Item.shoot = ModContent.ProjectileType<AtomDestabiliserProjectile>(); ; // For some reason, all the guns in the vanilla source have this.
            Item.shootSpeed = 5f; // The speed of the projectile (measured in pixels per frame.) This value equivalent to Handgun
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LaserRifle, 1);
            recipe.AddIngredient(ItemID.MartianConduitPlating, 10);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }

        // This method lets you adjust position of the gun in the player's hands. Play with these values until it looks good with your graphics.
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(2f, -2f);
        }

    }
}
