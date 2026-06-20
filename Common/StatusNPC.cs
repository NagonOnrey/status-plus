using Microsoft.Xna.Framework;
using StatusPlus.Content.Items.Accessories;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Common.GlobalNPCs
{
	internal class StatusNPC : GlobalNPC
	{
        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType == NPCID.WitchDoctor)
            {
                shop.Add(ModContent.ItemType<TimeDilator>(), Condition.TimeNight);
            }
        }

    }
}
