using Microsoft.Xna.Framework;
using StatusPlus.Content.Buffs;
using StatusPlus.Common.Systems;
using StatusPlus.Content.Buffs;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Projectiles
{
	public class AtomDestabiliserProjectile : ModProjectile
	{

		public override void SetDefaults() {
			Projectile.width = 15; // The width of projectile hitbox
			Projectile.height = 15; // The height of projectile hitbox
			Projectile.friendly = true; // Can the projectile deal damage to enemies?
			Projectile.hostile = false; // Can the projectile deal damage to the player?
			Projectile.DamageType = DamageClass.Ranged; // Is the projectile shoot by a ranged weapon?
			Projectile.ignoreWater = true; // Does the projectile's speed be influenced by water?
			Projectile.tileCollide = true; // Can the projectile collide with tiles?
			Projectile.penetrate = -1;
			Projectile.extraUpdates = 100;
            Projectile.hide = true;
		}

        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] > 9f)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 projectilePosition = Projectile.Center;
                    projectilePosition -= Projectile.velocity * ((float)i * 0.25f);
                    int dust = Dust.NewDust(projectilePosition, 60, 60, 226, 0f, 0f, 0, default(Color), 1f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].position = projectilePosition;
                    Main.dust[dust].scale = (float)Main.rand.Next(70, 110) * 0.013f;
                    Main.dust[dust].velocity *= 0.2f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player owner = Main.player[Projectile.owner];
            MarkerSystem.SpawnStackMarker(target, owner, ModContent.BuffType<Destabilised>(), 180);

            // Make some dust

            for (int i = 0; i < 30; i++)
            {
                Dust zapFeedback = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, 226, 0f, 0f, 100, default, 1.5f);
                zapFeedback.velocity *= 1.4f;
                zapFeedback.noGravity = true;
            }
        }
	}
}