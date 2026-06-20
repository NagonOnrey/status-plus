// Functions
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

// Terraria Content
using Terraria;
using Terraria.ModLoader;
using static StatusPlus.Common.GlobalNPCs.MarkerNPC; // This lets you even more easily access the stuff. Just say 'DebuffData' or etc. 
using StatusPlus.Common.Players;
using StatusPlus.Content.Projectiles;

namespace StatusPlus.Common.Systems
{
    public static class MarkerSystem
    {
        public static void SpawnStackMarker(NPC npc, Player player, int buffType, int base_duration)
        {
            // Each player has a 'StatusPlayer' attached to them, with its own attributes. This line gets those attributes. 
            StatusPlayer sp = player.GetModPlayer<StatusPlayer>(); 

            // Ouroboros
            if (sp.OneDebuff)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];
                    if (!p.active || p.type != ModContent.ProjectileType<StatusMarker>()) continue;
                    if (p.ai[1] != npc.whoAmI) continue;
                    if (p.owner != player.whoAmI) continue;
                    if ((int)p.ai[0] == buffType) continue; // THIS IS THE MAIN PART. If it's not the same debuff it'll kill it.

                    p.Kill();
                }
            }

            DebuffData data = DebuffDPS[buffType]; // Gets the associated data of the debuff. 

            float durationMult = sp.DebuffDur; // Gets any modifiers for the duration from the player. 

            // Time Dilator
            if (sp.DoubleHalfDebuffs) 
            {
                durationMult *= 0.5f;
            }
            int duration = (int)(base_duration * durationMult);

            // This sets up some stuff. The alreadyStuck and refreshIndex is basically indicating that they have a refreshing debuff on them. 
            bool alreadyStuck = false; 
            int refreshIndex = -1; // Indicates which debuffs are 'refreshing' debuffs. 
            int maxStacks = data.MaxStacks + sp.ExtraDebuffStacks;

            // activeMarkers is a convenient way to temporarily count this stuff
            List<int> activeMarkers = new List<int>();
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != ModContent.ProjectileType<StatusMarker>()) continue; // Ensures it's an active marker. 
                if (p.ai[0] != buffType || p.ai[1] != npc.whoAmI) continue; // Ensures it has a buffType, and is connected to the current NPC. 
                if (p.owner != player.whoAmI) continue; // Ensures the player owns it. 

                // Treats 'refresh on stack' and normal ones differently. Basically, this detects if it's already on them (if it's a refreshing debuff it finds on them, it will note this). 
                if (data.RefreshOnStack)
                {
                    if (refreshIndex == -1){refreshIndex = i;}
                    else{p.Kill();}
                }

                else{activeMarkers.Add(i);} 
            }

            // Refreshes if they are already afflicted. 
            if (data.RefreshOnStack && refreshIndex != -1)
            {
                alreadyStuck = true; // Don't spawn a new marker. 

                Projectile p = Main.projectile[refreshIndex];
                StatusMarker rsp = (StatusMarker)p.ModProjectile; // Treat it as a specific StatusMarker projectile rather than a generic one. So can access it's unique properties. 

                rsp.StackCount = Math.Min(rsp.StackCount + 1, maxStacks);
                if (p.timeLeft < duration) {p.timeLeft = duration; }
                //Main.NewText($"Stack already active. Current Stacks: {rsp.StackCount}", 255, 255, 0);
            }

            // If they have too many stacks, it kills the oldest one
            while (activeMarkers.Count >= maxStacks)
            {
                int oldest = activeMarkers[0];
                Main.projectile[oldest].Kill();
                activeMarkers.RemoveAt(0);
            }

            // Spawn the projectile, UNLESS it's a refreshing debuff and they already have it. 
            if (!alreadyStuck)
            {
                int proj = Projectile.NewProjectile(
                    player.GetSource_OnHit(npc),
                    npc.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<StatusMarker>(),
                    0,
                    0f,
                    player.whoAmI,
                    buffType,
                    npc.whoAmI);

                if (Main.projectile[proj].ModProjectile is StatusMarker markerProj)
                {
                    markerProj.Duration = duration;
                    if (data.RefreshOnStack)
                        markerProj.StackCount = 1;
                    else
                        markerProj.StackCount = -1;
                }
            }

            // For debugging purposes
            int currentStackCount = activeMarkers.Count + 1; // +1 for the new one

            //Main.NewText($"SpawnStackMarker called! NPC={npc.whoAmI}, Player={player.whoAmI}, BuffType={buffType}, Duration={duration}, CurrentStacks={currentStackCount}", 255, 255, 0);
        }



        // Something to return when getting all the markers on an NPC. 
        public struct NPCMarkerInfo
        {
            public int BuffType;
            public int StackCount;
            public float DPS;
            public StatusMarker StackProj;
            public Player Owner;
            public Projectile ProjectileRef; // For projectile ID to kill it, if necessary. 
        }


        // Collects all the markers on an NPC and information about them. E.g. DPS. 
        public static List<NPCMarkerInfo> CollectStacks(NPC npc) // It's static because it's a function. 
        {

            var list = new List<NPCMarkerInfo>();  // This is a list of info for each marker. The total stacks, how much damage it's doing, etc. 

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                if (!p.active || p.type != ModContent.ProjectileType<StatusMarker>()) continue;
                if (p.ai[1] != npc.whoAmI) continue;
                if (!(p.ModProjectile is StatusMarker stack)) continue;
                if (!DebuffDPS.TryGetValue((int)p.ai[0], out var data)) continue;

                Player owner = Main.player[p.owner];
                if (!owner.active) continue;

                int stacks = data.RefreshOnStack ? stack.StackCount : 1; // If it doesn't refresh on stack, the stack count is 1 per marker. Otherwise, it's the actual number. 
                float dps = data.DPS * owner.GetModPlayer<StatusPlayer>().DebuffDmg * stacks;

                // Time Dilator
                if (owner.GetModPlayer<StatusPlayer>().DoubleHalfDebuffs)
                {
                    dps *= 2f;
                }

                list.Add(new NPCMarkerInfo
                {
                    BuffType = (int)p.ai[0],
                    StackCount = stacks,
                    DPS = dps,
                    StackProj = stack,
                    Owner = owner,
                    ProjectileRef = p
                });
            }

            return list;
        }


    }
}
