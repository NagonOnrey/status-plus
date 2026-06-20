// Functions and basic things. E.g. Lists. 
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic; 
using System.Linq;

// Terraria specific things. 
using Terraria; // Core game things. E.g. NPC. 
using Terraria.ID; // Dust IDs and etc. 
using Terraria.ModLoader; // ModNPC, GlobalNPC and etc. 
using StatusPlus.Common.Systems; // This allows me to use things from this namespace, without typing out the 'full' name. 
using StatusPlus.Content.Buffs;

namespace StatusPlus.Common.GlobalNPCs // This is the 'full name'. 
{
    internal class MarkerNPC : GlobalNPC // Class declaration. Basically, a set of 'things' (attributes, functions, etc). I am making a class from this other class.
        // Internal: Only read by files in this project. 
    {

        private static readonly HashSet<int> ConvertedDebuffs = new() // HashSet: Every item is unique, so lookup is faster. 
        {
            BuffID.OnFire,
            BuffID.OnFire3,
            BuffID.Poisoned,
            BuffID.CursedInferno,
            BuffID.Venom,
            BuffID.ShadowFlame,
            BuffID.Frostburn,
            BuffID.Frostburn2,
            ModContent.BuffType<Superfire>()
        };

        // MAIN CODE -----------------------------------------------------------------------------------

        // Debuff conversion to a stack marker. 

        // Record who hit the NPC
        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            RecordHit(npc, player);
        }

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.owner >= 0)
                RecordHit(npc, Main.player[projectile.owner]);
        }

        // Finds the ID of the debuff, deletes it, and calls to replace with an equivalent stack marker. 
        private void RecordHit(NPC npc, Player player)
        {
            foreach (int buff in ConvertedDebuffs)
            {
                if (npc.HasBuff(buff))
                {
                    int buffIndex = npc.FindBuffIndex(buff);
                    int base_duration = npc.buffTime[buffIndex];

                    npc.DelBuff(buffIndex);

                    MarkerSystem.SpawnStackMarker(npc, player, buff, base_duration);
                }
            }
        }


        // Handling of Damage Over Time
        public readonly struct DebuffData // A struct is like a really clean list. A collection of data. 
        {
            public readonly int DPS;
            public readonly int MaxStacks;
            public readonly bool RefreshOnStack;
            public readonly float LifeSteal;

            // This is a 'constructor': The thing to run when you create a new 'DebuffData' instance. 
            public DebuffData(int dps, int maxStacks = 2, bool refreshOnStack = false, float lifeSteal = 0f) 
            {
                DPS = dps;
                MaxStacks = maxStacks;
                RefreshOnStack = refreshOnStack;
                LifeSteal = lifeSteal;
            }
        }

        // Creating a Dictionary linking BuffIDs to DebuffData, which I'm defining here! All the properties of these status effects. 
        public static readonly Dictionary<int, DebuffData> DebuffDPS = new()
        {
            { BuffID.OnFire,        new DebuffData(4) },
            { BuffID.Frostburn,     new DebuffData(8) },
            { BuffID.CursedInferno, new DebuffData(12, refreshOnStack: true) },
            { BuffID.OnFire3,       new DebuffData(15) },
            { BuffID.ShadowFlame,   new DebuffData(15) },
            { BuffID.Frostburn2,    new DebuffData(25) },
            { BuffID.Poisoned,      new DebuffData(3, maxStacks: 4) },
            { BuffID.Venom,         new DebuffData(15, maxStacks: 4) },
            { ModContent.BuffType<Superfire>(),
                new DebuffData(100, maxStacks: 1) },
            { ModContent.BuffType<ShadowCurse>(),
                new DebuffData(1, maxStacks: 100000, refreshOnStack: true) },
            { ModContent.BuffType<HolyFlames>(),
                new DebuffData(10, maxStacks: 1, lifeSteal : 0.5f) },
            { ModContent.BuffType<Bloodied>(),
                new DebuffData(6, maxStacks: 10, refreshOnStack: true) },
            { ModContent.BuffType<Destabilised>(),
                new DebuffData(50, maxStacks: 100, refreshOnStack: true) },
        };


        // Overriding this Hook. Not sure how you might change 'base' vanilla stuff though...would you have to account for the existing damage? 
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            float totalDPS = 0f;
            foreach (var info in MarkerSystem.CollectStacks(npc))
                totalDPS += info.DPS;

            if (totalDPS <= 0) return;

            if (npc.lifeRegen > 0) npc.lifeRegen = 0;
            npc.lifeRegen -= (int)(totalDPS * 2f);
            if (damage < (int)totalDPS) damage = (int)totalDPS;
        }

        // Stops bosses being immune to debuffs (might make worm enemies too easy but...oh well...)
        public override void SetDefaults(NPC npc)
        {
            if (npc.boss)
            {
                foreach (int buffID in ConvertedDebuffs)
                {
                    npc.buffImmune[buffID] = false;
                }
            }
        }




        // Rendering/Particle Visuals

        // Struct to easily setup what a debuff looks like. 
        public struct StackVisualConfig
        {
            public int DustType;
            public Vector3 LightColor;
            public float BaseScale;
            public float ScalePerStack;
            public float LightStrength;
            public bool EmitsLight;
            public bool RefreshesOnStack;


            public StackVisualConfig(
                int dustType,
                Vector3 lightColor = default,
                bool emitsLight = true,
                float baseScale = 1.2f,
                float scalePerStack = 0.15f,
                float lightStrength = 0.04f,
                bool refreshesOnStack = false)
            {
                DustType = dustType;
                LightColor = lightColor;
                EmitsLight = lightColor != default;
                BaseScale = baseScale;
                ScalePerStack = scalePerStack;
                LightStrength = lightStrength;
                RefreshesOnStack = refreshesOnStack;
            }
        }

        // Dictionary relating each debuff to its visuals. 

        public static readonly Dictionary<int, StackVisualConfig> StackVisuals = new()
        {

            {
                BuffID.OnFire,
                new StackVisualConfig(
                    DustID.Torch,
                    new Vector3(1f, 0.3f, 0.1f)
                )
            },


            {
                BuffID.OnFire3,
                new StackVisualConfig(
                    DustID.Torch,
                    new Vector3(1f, 0.3f, 0.1f),
                    baseScale: 3.5f,
                    scalePerStack: 0.25f
                )
            },


            {
                BuffID.Frostburn,
                new StackVisualConfig(
                    DustID.IceTorch,
                    new Vector3(0.1f, 0.6f, 1f)
                )
            },


            {
                BuffID.Frostburn2,
                new StackVisualConfig(
                    DustID.IceTorch,
                    new Vector3(0.1f, 0.6f, 1f),
                    baseScale: 3.5f,
                    scalePerStack: 0.25f
                )
            },


            {
                BuffID.Poisoned,
                new StackVisualConfig(
                    46,
                    new Vector3(0.02f, 0.08f, 0.02f)
                )
            },


            {
                BuffID.Venom,
                new StackVisualConfig(
                    171,
                    new Vector3(0.05f, 0.02f, 0.08f)
                )
            },


            {
                BuffID.ShadowFlame,
                new StackVisualConfig(
                    DustID.Shadowflame,
                    new Vector3(0.5f, 0.2f, 0.8f),
                    baseScale: 1.9f,
                    scalePerStack: 0.2f
                )
            },


            {
                BuffID.CursedInferno,
                new StackVisualConfig(
                    DustID.CursedTorch,
                    new Vector3(0.2f, 1f, 0.3f),
                    refreshesOnStack : true
                )
            },


            {
                ModContent.BuffType<Superfire>(),
                new StackVisualConfig(
                    41,
                    new Vector3(0.1f, 0.1f, 0.6f)
                )
            },


            {
                ModContent.BuffType<ShadowCurse>(),
                new StackVisualConfig(
                    54,
                    baseScale: 0.1f,
                    scalePerStack: 0.1f,
                    refreshesOnStack : true)
            },


            {
                ModContent.BuffType<HolyFlames>(),
                new StackVisualConfig(
                    55,
                    new Vector3(0.3f, 0.3f, 0f)
                )
            },


            {
                ModContent.BuffType<Bloodied>(),
                new StackVisualConfig(
                    5,
                    refreshesOnStack : true
                )
            },


            {
                ModContent.BuffType<Destabilised>(),
                new StackVisualConfig(
                    226,
                    new Vector3(0.4f, 0.2f, 0f),
                    baseScale: 0.5f,
                    scalePerStack: 0.05f,
                    refreshesOnStack : true
                )
            },

        };



        // Helper to draw the visual effect. 
        private void DrawStackVisual( // Basically a function (private void)
        NPC npc,
        int stacks,
        StackVisualConfig cfg)
            {
                int visualStacks = Math.Min(stacks, 10);

                if (Main.rand.Next(10) < visualStacks + 1)
                {
                    Dust d = Dust.NewDustDirect(
                        npc.position,
                        npc.width,
                        npc.height,
                        cfg.DustType,
                        npc.velocity.X * 0.4f,
                        npc.velocity.Y * 0.4f,
                        100,
                        default,
                        cfg.BaseScale + visualStacks * cfg.ScalePerStack
                    );

                    d.noGravity = true;
                    d.velocity *= 1.6f;
                    d.velocity.Y -= 0.4f;

                if (cfg.EmitsLight)
                    {
                        Lighting.AddLight(
                            npc.Center,
                            cfg.LightColor * cfg.LightStrength * visualStacks
                        );
                    }
                }
            }



        // Drawing the effect. 
        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            var stacks = MarkerSystem.CollectStacks(npc);

            if (!stacks.Any())
                return;

            // Count stacks per buff type
            var stackCounts = new Dictionary<int, int>();

            foreach (var info in stacks)
            {
                if (!MarkerNPC.StackVisuals.TryGetValue(info.BuffType, out var cfg))
                    continue;

                if (cfg.RefreshesOnStack)
                {
                    // Only take the StackCount from one projectile
                    if (!stackCounts.ContainsKey(info.BuffType))
                        stackCounts[info.BuffType] = info.StackProj.StackCount;
                }
                else
                {
                    stackCounts.TryGetValue(info.BuffType, out int count);
                    stackCounts[info.BuffType] = count + 1;
                }
            }

            // Draw visuals
            foreach (var (buffType, stacksCount) in stackCounts)
            {
                if (MarkerNPC.StackVisuals.TryGetValue(buffType, out var cfg))
                    DrawStackVisual(npc, stacksCount, cfg);
            }
        }



    }
}
