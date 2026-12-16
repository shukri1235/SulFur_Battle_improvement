using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BattleImprove.Utils;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;
using PerfectRandom.Sulfur.Core.World;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BattleImprove.Components.QOL;

public class LootSpawnHelper : PluginInstance<LootSpawnHelper> {
    private PluginData.DeadProtection data;

    private void Start() {
        data = DataManager.DeadProtectionData;
    }

    public void SpawnItems(PluginData.DeadProtection keptItems, Transform transform) {
        this.StartCoroutine(SpawnWeapon(keptItems.weapons, transform));
        keptItems.opened = true;
    }

        private IEnumerator SpawnWeapon(List<InventoryData> weapons, Transform transform) {
        foreach (var item in weapons) {
            // Converts data saved by older mod versions (text names) to the new ids
            InventoryData.HANDLE_LEGACY(item);

            var itemDef = item.id.GetAsset();
            if (itemDef == null) {
                Plugin.LoggingInfo("Dead protection: no item found for " + item.id);
                continue;
            }

            item.attachmentIds = RandomDeleteElement(item.attachmentIds, data.attachmentChance);
            item.enchantmentIds = RandomDeleteElement(item.enchantmentIds, data.enchantmentChance);

            // Losing the barrel puts the weapon back on its default caliber
            if (itemDef is WeaponSO weaponDef && Random.Range(0f, 1f) < data.barrelChance) {
                item.caliberId = weaponDef.caliber;
            }

            var room = StaticInstance<GameManager>.Instance.PlayerUnit.currentRoom;

            StaticInstance<InteractionManager>.Instance.SpawnPickup(
                new Vector3(transform.position.x, transform.position.y, transform.position.z + 0.08f),
                false,
                itemDef,
                room,
                item,
                null,
                0.75f);
            yield return new WaitForSeconds(1f);
        }
    }

    private T[] RandomDeleteElement<T>(T[] array, float chance) {
        if (array == null) return null;
        var list = new List<T>(array);

        foreach (var element in array) {
            var num = Random.Range(0f, 1f);
            Plugin.LoggingInfo("Rolling for " + element + " with chance " + chance + " got " + num);
            if (num < chance) {
                list.Remove(element);
            }
        }
        return list.ToArray();
    }
    
    private string[] RandomDeleteElement(string[] array, float chance) {
        var list = new List<string>(array);

        foreach (var element in list.ToList()) {
            var num = Random.Range(0f, 1f);
            Plugin.LoggingInfo("Rolling for " + element + " with chance " + chance + " got " + num);
            if (num < chance) {
                list.Remove(element);
            }
        }
        return list.ToArray();
    }
}