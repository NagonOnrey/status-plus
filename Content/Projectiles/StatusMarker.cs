// Functions
using Microsoft.Xna.Framework;

// Terraria Info
using StatusPlus.Common.GlobalNPCs;
using StatusPlus.Common.Players;
using System.IO;
using Terraria;
using Terraria.ModLoader;

namespace StatusPlus.Content.Projectiles
{
    public class StatusMarker : ModProjectile
    {
        public int DebuffType => (int)Projectile.ai[0]; // Basically just renaming Projectile.ai[0]. Also makes it an int. 
        public int Duration; // This and StackCount will have to be sent separately to sync multiplayer. 
        public int StackCount;

        public int TargetWhoAmI // Another renaming. Has a 'get' and 'set' because I make debuffs bounce. 
        {
            get => (int)Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }

        private bool initialized = false;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = 600;
        }

        // To sync across multiplayer
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(StackCount);
            writer.Write(Duration);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            StackCount = reader.ReadInt32();
            Duration = reader.ReadInt32();
        }

        // The unique stuff. 
        public override void AI()
        {
            if (!initialized) // On initialisation, set the timeLeft to whatever Duration (It isn't set by the weapon or inherently). 
            {
                Projectile.timeLeft = Duration;
                initialized = true;
            } 

            // Remove this if the npc it's attached to doesn't exist. 
            int npcIndex = TargetWhoAmI;
            if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
            {
                Projectile.Kill();
                return;
            }

            NPC npc = Main.npc[npcIndex];
            if (!npc.active)
            {
                Player owner = Main.player[Projectile.owner];

                // Plaguelord Stuff
                if (owner.GetModPlayer<StatusPlayer>().Plaguelord) 
                {
                    int newTarget = -1;
                    float closestDist = 800f;
                    // Find nearest NPC and retarget
                    for (int i = 0; i < Main.maxNPCs; i++)
                    {
                        NPC candidate = Main.npc[i];
                        if (!candidate.CanBeChasedBy(this)) continue;
                        if (candidate.whoAmI == npcIndex) continue;

                        float dist = Vector2.Distance(npc.Center, candidate.Center);
                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            newTarget = i;
                        }
                    }

                    // If a new target is found, zap to them.
                    if (newTarget != -1)
                    {
                        TargetWhoAmI = newTarget;

                        Vector2 oldPos = npc.Center;

                        npc = Main.npc[newTarget];
                        Vector2 newPos = Main.npc[newTarget].Center;
                        Vector2 dir = newPos - oldPos;
                        float steps = dir.Length() / 8f; // 8 dust per length
                        dir.Normalize();

                        if (MarkerNPC.StackVisuals.TryGetValue(DebuffType, out var visualConfig))
                        {
                            // use visualConfig.DustType for the dust
                            for (int s = 0; s < (int)steps; s++)
                            {
                                Vector2 dustPos = oldPos + dir * s * 8f;
                                Dust.NewDust(dustPos, 1, 1, visualConfig.DustType, 0f, 0f, 0, default, visualConfig.BaseScale);
                            }
                        }

                    }
                    else
                    {
                        Projectile.Kill();
                        return;
                    }
                }

                // Default; if the NPC is no longer active - get rid of the marker. 
                else{
                    Projectile.Kill();
                    return;
                }
            }

            // Marker follows the NPC. 
            Projectile.Center = npc.Center;
            Projectile.gfxOffY = npc.gfxOffY;
        }

        // Debugging. 
        public override void OnKill(int timeLeft)
        {
            if (TargetWhoAmI < 0 || TargetWhoAmI >= Main.npc.Length) return;

            NPC target = Main.npc[TargetWhoAmI];
            if (!target.active) return;

            //Main.NewText($"Stack expired! NPC={TargetWhoAmI}, BuffType={DebuffType}", 255, 100, 0);
        }
    }
}