using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StatusPlus.Common.GlobalNPCs;
using StatusPlus.Common.Players;
using StatusPlus.Common.Systems;
using StatusPlus.Content.Buffs;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Projectiles
{
	public class RainbowConnectionWave : ModProjectile
	{
		// Define the range of the Spear Projectile. These are overridable properties, in case you'll want to make a class inheriting from this one.
		protected virtual float HoldoutRangeMin => 24f;
		protected virtual float HoldoutRangeMax => 800f;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 5;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
        }


        //private Vector2 initialVelocity;
        private Vector2 initialPosition;
        private bool initialized;
        private float duration = 60;

        private static readonly (float threshold, int buff, Color dustColor)[] ProgressTiers =
        {
            (15f, BuffID.OnFire,       Color.Orange),
            (30f, BuffID.Frostburn,   Color.CornflowerBlue),
            (45f, BuffID.CursedInferno,Color.LimeGreen),
            (60f, BuffID.ShadowFlame, Color.Plum),
            (75f, BuffID.OnFire3,     Color.OrangeRed),
            (90f, BuffID.Frostburn2,  Color.LightBlue),
            (100f, ModContent.BuffType<Superfire>(), Color.Navy)
        };

        private static (int buff, Color color) GetTier(float progressPerc)
        {
            foreach (var tier in ProgressTiers)
            {
                if (progressPerc < tier.threshold)
                    return (tier.buff, tier.dustColor);
            }

            // fallback (should never happen)
            return (BuffID.OnFire, Color.White);
        }

        // I should find a way to make it so that the start and end point is constant - and things that increase the velocity are actual buffs. 
        public override bool PreAI() 
        {

            if (!initialized)
            {
                //initialVelocity = Projectile.velocity;
                initialPosition = Projectile.Center;
                initialized = true;
            }

            Vector2 direction = Vector2.Normalize(Projectile.velocity);

            Projectile.rotation = direction.ToRotation();

            float progress;

            progress = (duration - Projectile.timeLeft) / duration;

            Projectile.ai[0] = progress;

            float easedProgress = 1.0f - (1.0f - progress*0.8f) * (1.0f - progress*0.8f);

            Vector2 start = initialPosition + direction * HoldoutRangeMin;
            Vector2 end = initialPosition + direction * HoldoutRangeMax;

            Projectile.Center = Vector2.Lerp(start, end, easedProgress);

            //Projectile.scale = MathHelper.Lerp(0.5f, 4f, easedProgress);

            float progressPerc = Projectile.ai[0] * 100f;
            var tier = GetTier(progressPerc);

            for (int i = 0; i<5; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.height,
                    Projectile.width,
                    309,
                    Projectile.velocity.X * .2f,
                    Projectile.velocity.Y * .2f,
                    200,
                    tier.color,
                    1.2f
                );

                dust.velocity += Projectile.velocity * 0.3f;
                dust.velocity *= 0.2f;
            }

            for (int i = 0; i < 1; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.height,
                    Projectile.width,
                    309,
                    0, 0,
                    254,
                    tier.color,
                    0.3f
                );

                dust.velocity += Projectile.velocity * 0.5f;
                dust.velocity *= 0.5f;
            }

            return false; // Don't execute vanilla AI.
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            float progressPerc = Projectile.ai[0] * 100f;
            Player owner = Main.player[Projectile.owner];

            foreach (var (threshold, buff, color) in ProgressTiers)
            {
                if (progressPerc < threshold)
                {
                    MarkerSystem.SpawnStackMarker(target, owner, buff, 180);
                    break;
                }
            }
        }




    }
}
