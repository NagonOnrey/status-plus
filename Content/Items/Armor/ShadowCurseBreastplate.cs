using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Body)]
	public class ShadowCurseBreastplate : ModItem
	{
		public override void SetDefaults() {
			Item.width = 18; // Width of the item
			Item.height = 18; // Height of the item
			Item.value = Item.sellPrice(gold: 5); // How many coins the item is worth
			Item.rare = ItemRarityID.Yellow; // The rarity of the item
			Item.defense = 16; // The amount of defense the item will give when equipped
		}

		public override void UpdateEquip(Player player) {
            player.GetModPlayer<StatusPlayer>().DebuffDmg += 0.4f;
            player.GetModPlayer<StatusPlayer>().ExtraDebuffStacks += 1;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Obsidian, 28);
            recipe.AddIngredient(ItemID.Ectoplasm, 12);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
