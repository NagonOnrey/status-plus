using StatusPlus.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StatusPlus.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class BarbArianHelmet : ModItem
	{

		public override void SetDefaults() {
			Item.width = 18; // Width of the item
			Item.height = 18; // Height of the item
            Item.value = Item.sellPrice(gold: 1); // How many coins the item is worth
            Item.rare = ItemRarityID.Green; // The rarity of the item
            Item.defense = 4; // The amount of defense the item will give when equipped
		}

		public override bool IsArmorSet(Item head, Item body, Item legs) {
			return body.type == ModContent.ItemType<BarbArianBreastplate>() && legs.type == ModContent.ItemType<BarbArianLeggings>();
		}

		public override void UpdateArmorSet(Player player) {
			player.GetModPlayer<StatusPlayer>().BarbArianSet = true;
            player.setBonus = "True melee attacks apply bleed";
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.08f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.08f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.CactusHelmet, 1);
            recipe.AddIngredient(ItemID.Spike, 12);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
