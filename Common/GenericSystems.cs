using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Common
{
    public class RecipeSystem : ModSystem
    {
        public override void AddRecipeGroups()
        {
            RecipeGroup group = new RecipeGroup(
                () => "Any Moss",
                ItemID.GreenMoss,
                ItemID.BrownMoss,
                ItemID.RedMoss,
                ItemID.BlueMoss,
                ItemID.PurpleMoss,
                ItemID.LavaMoss,
                ItemID.KryptonMoss,
                ItemID.XenonMoss,
                ItemID.ArgonMoss,
                ItemID.RainbowMoss,
                ItemID.VioletMoss
            );
            RecipeGroup.RegisterGroup("StatusPlus:Moss", group);
        }
    }
}