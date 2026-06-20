using Microsoft.Xna.Framework;
using StatusPlus.Common.GlobalNPCs;
using StatusPlus.Common.Players;
using StatusPlus.Common.Systems;
using StatusPlus.Content.Buffs;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Projectiles
{
	public class SpearOfAgesProjectile : ModProjectile
	{
		// Define the range of the Spear Projectile. These are overridable properties, in case you'll want to make a class inheriting from this one.
		protected virtual float HoldoutRangeMin => 24f;
		protected virtual float HoldoutRangeMax => 360f;

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear); // Clone the default values for a vanilla spear. Spear specific values set for width, height, aiStyle, friendly, penetrate, tileCollide, scale, hide, ownerHitCheck, and melee.
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner]; // Since we access the owner player instance so much, it's useful to create a helper local variable for this
			int duration = player.itemAnimationMax; // Define the duration the projectile will exist in frames

			player.heldProj = Projectile.whoAmI; // Update the player's held projectile id

			// Reset projectile time left if necessary
			if (Projectile.timeLeft > duration) {
				Projectile.timeLeft = duration;
			}

			Projectile.velocity = Vector2.Normalize(Projectile.velocity); // Velocity isn't used in this spear implementation, but we use the field to store the spear's attack direction.

			float halfDuration = duration * 0.5f;
			float progress;

			// Here 'progress' is set to a value that goes from 0.0 to 1.0 and back during the item use animation.
			if (Projectile.timeLeft < halfDuration) {
				progress = Projectile.timeLeft / halfDuration;
			}
			else {
				progress = (duration - Projectile.timeLeft) / halfDuration;
			}

			// Move the projectile from the HoldoutRangeMin to the HoldoutRangeMax and back, using SmoothStep for easing the movement
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * HoldoutRangeMin, Projectile.velocity * HoldoutRangeMax, progress);

			// Apply proper rotation to the sprite.
			if (Projectile.spriteDirection == -1) {
				// If sprite is facing left, rotate 45 degrees
				Projectile.rotation += MathHelper.ToRadians(45f);
			}
			else {
				// If sprite is facing right, rotate 135 degrees
				Projectile.rotation += MathHelper.ToRadians(135f);
			}

			// Avoid spawning dusts on dedicated servers
			if (!Main.dedServ) {
				// These dusts are added later, for the 'ExampleMod' effect
				if (Main.rand.NextBool(3)) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Iron, Projectile.velocity.X * 2f, Projectile.velocity.Y * 2f, Alpha: 128, Scale: 1.2f);
				}

				if (Main.rand.NextBool(4)) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Iron, Alpha: 128, Scale: 0.3f);
				}
			}

			return false; // Don't execute vanilla AI.
		}


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int totalDamage = 0;
            List<Projectile> stacksToKill = new();

            int myOwnerIndex = Projectile.owner;

            foreach (var info in MarkerSystem.CollectStacks(target).Where(x => x.Owner.whoAmI == myOwnerIndex && x.BuffType != ModContent.BuffType<ShadowCurse>()))
            {
                totalDamage += (int)(info.StackProj.Duration / 60f * info.DPS);
                stacksToKill.Add(info.ProjectileRef);

                if (MarkerNPC.StackVisuals.TryGetValue(info.BuffType, out var cfg))
                {
                    for (int j = 0; j < 20; j++)
                    {
                        float angle = Main.rand.NextFloat(0, MathHelper.TwoPi);
                        Vector2 vel = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * Main.rand.NextFloat(20f, 50f);
                        Dust d = Dust.NewDustDirect(target.position, target.width, target.height, cfg.DustType, vel.X, vel.Y, 100, default, cfg.BaseScale + cfg.ScalePerStack * info.StackCount);
                        d.noGravity = true;
                    }
                }
            }

            foreach (var proj in stacksToKill)
                proj.Kill();

            if (totalDamage > 0)
            {
                target.StrikeNPC(new NPC.HitInfo
                {
                    Damage = totalDamage,
                    Knockback = 0f,
                    HitDirection = target.direction,
                    Crit = false
                });
            }
        }




    }
}
