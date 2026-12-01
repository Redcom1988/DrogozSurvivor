using System;
using UnityEngine;

namespace DrogozSurvivor.Modules
{
    [Serializable]
    public class CardDefinition
    {
        public string Id;
        public string Name;
        public string Description;
        public string IconTexture;
        [NonSerialized]
        public Sprite Icon;
    }

    internal static class DrogozCardCatalog
    {
        internal const int SlotCount = 5;
        internal const int PointLimit = 15;
        internal const int MaxRank = 5;

        internal static readonly CardDefinition[] Cards =
        {
            // Rocket Launcher
            new CardDefinition
            {
                Id = "rocket_radius",
                Name = "Wide Blast",
                Description = "Each rank adds 0.25m to the Rocket Launcher explosion radius.",
                IconTexture = "card_rocket_damage"
            },
            new CardDefinition
            {
                Id = "rocket_jump",
                Name = "Rocket Jump",
                Description = "Each rank increases rocket self-knockback by 15%.",
                IconTexture = "card_last_rocket"
            },
            new CardDefinition
            {
                Id = "hot_swap",
                Name = "Hot Swap",
                Description = "Each rank gives a 6% chance to refund one Primary rocket on a rocket hit. Failed attempts build toward a guaranteed refund. Salvo waits up to 4s for in-flight refunds and can add up to 6 extra rockets.",
                IconTexture = "card_salvo_recycling"
            },

            // Fire Spit
            new CardDefinition
            {
                Id = "fire_spit_sustain",
                Name = "Lung Capacity",
                Description = "Each rank heals 1% max health per unique Fire Spit detonation enemy hit. Healing is capped at 10% per detonation.",
                IconTexture = "card_fire_spit_sustain"
            },
            new CardDefinition
            {
                Id = "scent_trail",
                Name = "Scent Trail",
                Description = "Each rank reduces Fire Spit cooldown by 0.25s per unique detonation enemy hit. Refund is capped at 5s per detonation (6 second cooldown).",
                IconTexture = "card_rocket_boss"
            },
            new CardDefinition
            {
                Id = "fire_spit_reach",
                Name = "Expanded Blast",
                Description = "Each rank adds 0.7m to the Fire Spit detonation radius.",
                IconTexture = "card_rocket_radius"
            },
            new CardDefinition
            {
                Id = "masterful",
                Name = "Lasting Brand",
                Description = "Each rank adds 0.5s to Draconic Brand duration when a direct Fire Spit hit lands.",
                IconTexture = "card_draconic_brand"
            },

            // Thrust
            new CardDefinition
            {
                Id = "thrust_plating",
                Name = "Survival",
                Description = "Each rank gives 5% damage reduction for 3 seconds after Thrust.",
                IconTexture = "card_thrust_plating"
            },
            new CardDefinition
            {
                Id = "thrust_force",
                Name = "Propel",
                Description = "Each rank increases Thrust impulse and velocity by 10%.",
                IconTexture = "card_rocket_jump"
            },
            new CardDefinition
            {
                Id = "emergency_flare",
                Name = "Emergency Flare",
                Description = "Each rank heals 2% max health immediately after Thrust.",
                IconTexture = "card_salvo_damage"
            },

            // Salvo
            new CardDefinition
            {
                Id = "salvo_recycling",
                Name = "Spitfire",
                Description = "Salvo: each rank reduces Salvo cooldown by 0.2s per unique enemy hit (cap 5s per barrage). Dragon Punch: after Dragon Punch ends, gain 10% movement speed per rank for 3s (cap 50%).",
                IconTexture = "card_fire_spit_reach"
            },
            new CardDefinition
            {
                Id = "bask",
                Name = "Bask",
                Description = "Salvo: each rank heals 1% max health per unique Salvo enemy hit (cap 10% per barrage). Dragon Punch: each rank heals 2% max health per Dragon Punch kill (cap 10% per punch).",
                IconTexture = "card_emergency_flare"
            },
            new CardDefinition
            {
                Id = "hyper_boost",
                Name = "Hyper Boost",
                Description = "Salvo: each rank restores 1% Booster fuel per unique Salvo enemy hit (cap 20% per barrage). Dragon Punch: each rank grants 10% damage reduction while channeling (cap 50%).",
                IconTexture = "card_overdrive"
            },

            // Booster
            new CardDefinition
            {
                Id = "booster_control",
                Name = "Altitude",
                Description = "Each rank adds 5% Booster strafing and steering while flying.",
                IconTexture = "card_booster_reserve"
            },
            new CardDefinition
            {
                Id = "booster_capacity",
                Name = "Adrenaline",
                Description = "When health drops below 30%, gain 10% movement speed per rank for 2 seconds (10 second cooldown).",
                IconTexture = "card_booster_control"
            },
            new CardDefinition
            {
                Id = "overdrive",
                Name = "Concussive Round",
                Description = "Direct Rocket Launcher hits have an 8% chance per rank to stun the enemy hit for 0.5 seconds (5 second cooldown).",
                IconTexture = "card_fire_spit_brand_duration"
            }
        };

        internal static void InitIcons()
        {
            Survivors.Drogoz.DrogozSurvivor survivor = Survivors.Drogoz.DrogozSurvivor.instance;
            if (survivor == null || !survivor.assetBundle)
                return;

            for (int i = 0; i < Cards.Length; i++)
            {
                CardDefinition card = Cards[i];
                Texture2D texture = survivor.assetBundle.LoadAsset<Texture2D>(card.IconTexture);
                if (texture)
                {
                    card.Icon = Sprite.Create(texture,
                        new Rect(0f, 0f, texture.width, texture.height),
                        new Vector2(0.5f, 0.5f), 100f);
                    card.Icon.name = card.Id;
                }
            }
        }

        internal static CardDefinition Find(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            for (int i = 0; i < Cards.Length; i++)
            {
                if (Cards[i].Id == id)
                    return Cards[i];
            }
            return null;
        }

        internal static int IndexOf(string id)
        {
            if (string.IsNullOrEmpty(id))
                return -1;
            for (int i = 0; i < Cards.Length; i++)
            {
                if (Cards[i].Id == id)
                    return i;
            }
            return -1;
        }
    }
}
