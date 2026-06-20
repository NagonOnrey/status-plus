using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using StatusPlus.Common.GlobalNPCs;
using StatusPlus.Common.Systems;
using StatusPlus.Content.Buffs;
using StatusPlus.Content.Projectiles;


namespace StatusPlus.Common.Players
{
    public class StatusPlayer : ModPlayer
    {

        public bool HolyFlamesArrows;
        public bool SharpEdges;
        public bool ShadowCurseSetHood;
        public bool BarbArianSet;
        public bool OneDebuff;
        public bool Sadistic;
        public bool DoubleHalfDebuffs;
        public bool Plaguelord;
        public float DebuffDmg;
        public float DebuffDur;
        public float DebuffLifesteal;
        public int ExtraDebuffStacks;

        private int healTimer = 0;

        public override void ResetEffects()
        {
            HolyFlamesArrows = false;
            SharpEdges = false;
            ShadowCurseSetHood = false;
            BarbArianSet = false;
            OneDebuff = false;
            Sadistic = false;
            DoubleHalfDebuffs = false;
            Plaguelord = false;

            DebuffDmg = 1f;
            DebuffDur = 1f;
            DebuffLifesteal = 0f;
            ExtraDebuffStacks = 0;
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ShadowCurseSetHood)
            {
                MarkerSystem.SpawnStackMarker(target, Player, ModContent.BuffType<ShadowCurse>(), 6000);
            }

            if (BarbArianSet)
            {
                Item item = Player.HeldItem;
                if ((item.DamageType.CountsAsClass(DamageClass.Melee)) && (item.shoot == ProjectileID.None))
                {
                    MarkerSystem.SpawnStackMarker(target, Player, ModContent.BuffType<Bloodied>(), 480);
                }
            }
        }

        // Sadism stuff
        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Sadistic) ApplySadism(target, ref modifiers);
        }

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Sadistic) ApplySadism(target, ref modifiers);
        }

        private void ApplySadism(NPC target, ref NPC.HitModifiers modifiers)
        {
            int sadismCount = 0;

            for (int i = 0; i < target.buffType.Length; i++)
            {
                int buff = target.buffType[i];
                if (buff > 0 && Main.debuff[buff]) sadismCount++;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != ModContent.ProjectileType<StatusMarker>()) continue;
                if (p.ai[1] != target.whoAmI) continue;
                sadismCount++;
            }

            modifiers.ScalingBonusDamage += sadismCount * 0.05f;
        }


        public override void PostUpdate()
        {
            healTimer++;

            if (healTimer >= 60)
            {
                healTimer = 0;

                Player player = this.Player;
                if (!player.active) return;

                DebuffHeal(player);
            }


        }

        private void DebuffHeal(Player player)
        {
            float totalDPS = 0f;
            int healAmount = 0;


            // Loop over all projectiles once
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != ModContent.ProjectileType<StatusMarker>())
                    continue;

                if (!(p.ModProjectile is StatusMarker stack))
                    continue;

                if (p.owner != player.whoAmI)
                    continue; // Only your projectiles

                if (!MarkerNPC.DebuffDPS.TryGetValue((int)p.ai[0], out var data))
                    continue;

                // Calculate DPS for this stack
                int stacks = data.RefreshOnStack ? stack.StackCount : 1;
                float dps = data.DPS * stacks * DebuffDmg;

                if ((int)p.ai[0] == ModContent.BuffType<HolyFlames>())
                {
                    healAmount += (int)(dps * 0.5f);
                }

                totalDPS += dps;
            }

            if (totalDPS <= 0)
                return;

            // Apply lifesteal (5% of dps usually)
            healAmount += (int)(totalDPS * DebuffLifesteal);
            if (healAmount > 0)
            {
                healAmount = healAmount > 20 ? 20 : healAmount; // Cap healing at 20 HP per second

                player.statLife += healAmount;
                player.statLife = Math.Min(Player.statLife, Player.statLifeMax2);

                player.HealEffect(healAmount, broadcast: true);
            }
        }





    }
}
