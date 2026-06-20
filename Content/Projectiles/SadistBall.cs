using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace StatusPlus.Content.Projectiles
{
	public class SadistBall : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 300;
		}


        // It floats forwards and slows down; but homes in on nearby enemies
        public override void AI() {

			if (Main.rand.NextBool(3)) {
				Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 60, Projectile.velocity.X * 0.5f, Projectile.velocity.Y * 0.5f);
			}

            float projDestinationX = Projectile.position.X;
            float projDestinationY = Projectile.position.Y;
            float maxHomingDistance = 300f;
            bool isHoming = false;

            // Search through all of the NPCs to find a target.
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC searchNPC = Main.npc[i];
                // If the target can be homed on to.
                if (searchNPC.CanBeChasedBy(this))
                {
                    // Get the target's position.
                    float targetPosX = searchNPC.position.X + (searchNPC.width / 2);
                    float targetPosY = searchNPC.position.Y + (searchNPC.height / 2);
                    // Find the distance from the projectile to the target.
                    float distanceFromProjToTarget = Math.Abs(Projectile.position.X + (Projectile.width / 2) - targetPosX) + Math.Abs(Projectile.position.Y + (Projectile.height / 2) - targetPosY);
                    // If the distance is within the max homing distance and the projectile has line of sight.
                    if (distanceFromProjToTarget < maxHomingDistance && Collision.CanHit(Projectile.position, Projectile.width, Projectile.height, searchNPC.position, searchNPC.width, searchNPC.height))
                    {
                        maxHomingDistance = distanceFromProjToTarget;
                        projDestinationX = targetPosX;
                        projDestinationY = targetPosY;
                        isHoming = true;
                    }
                }
            }

            if (isHoming)
            {
                float speed = 4f;

                Vector2 finalVelocity = (new Vector2(projDestinationX, projDestinationY) - Projectile.Center).SafeNormalize(-Vector2.UnitY) * speed;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, finalVelocity, 1f / 12f);
            }

            Projectile.velocity *= 0.95f;

        }

        // Spawns dust and plays sound on death
        public override void OnKill(int timeLeft) {
			for (int k = 0; k < 5; k++) {
				Dust.NewDust(Projectile.position + Projectile.velocity, Projectile.width, Projectile.height, 60, Projectile.oldVelocity.X * 0.5f, Projectile.oldVelocity.Y * 0.5f);
			}
			//SoundEngine.PlaySound(SoundID.Item54, Projectile.position);
		}

        // Making it do bonus damage based on the number of debuffs on the opponent. The sadism part.

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {

            // Counting debuffs on the target
            int debuffCount = 0;

            for (int i = 0; i < target.buffType.Length; i++)
            {
                int buff = target.buffType[i];
                if (buff > 0 && Main.debuff[buff])
                {
                    debuffCount++;
                }
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != ModContent.ProjectileType<StatusMarker>()) continue;
                if (p.ai[1] != target.whoAmI) continue;

                // Count one per stack
                debuffCount++;
            }

            // Actually makes the change to damage
            modifiers.ScalingBonusDamage += debuffCount * 0.2f;
        }

	}
}