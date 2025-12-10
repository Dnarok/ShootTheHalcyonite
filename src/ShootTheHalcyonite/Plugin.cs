using BepInEx;
using RoR2;
using R2API;
using RoR2BepInExPack.GameAssetPathsBetter;
using UnityEngine;
using UnityEngine.AddressableAssets;
using BepInEx.Configuration;
using System;
using EntityStates.BrotherMonster;

namespace ExamplePlugin;

[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        Log.Init(Logger);
        
        Log.Info($"Plugin {Name} is loaded!");

        On.RoR2.HalcyoniteShrineInteractable.Start += OnStart;
    }

    private void OnStart(On.RoR2.HalcyoniteShrineInteractable.orig_Start orig, RoR2.HalcyoniteShrineInteractable self)
    {
        self.combatDirector.combatSquad.onMemberAddedServer += onHalcyoniteSpawned;
        void onHalcyoniteSpawned(CharacterMaster master)
        {
            if (master)
            {
                var body = master.GetBody();
                if (body && body.bodyIndex == BodyCatalog.FindBodyIndex("HalcyoniteBody"))
                {
                    var rewards = body.gameObject.GetComponent<DeathRewards>();
                    if (rewards)
                    {
                        if (rewards.bossDropTable == null)
                        {
                            rewards.bossDropTable = new ExplicitPickupDropTable();
                        }

                        var epdt = rewards.bossDropTable as ExplicitPickupDropTable;
                        if (epdt != null)
                        {
                            HG.ArrayUtils.ArrayAppend(ref epdt.pickupEntries, new ExplicitPickupDropTable.PickupDefEntry
                            {
                                pickupWeight = 1,
                                pickupDef = DLC2Content.Elites.Aurelionite
                            });
                            self.combatDirector.combatSquad.onMemberAddedServer -= onHalcyoniteSpawned;
                        }
                    }
                }
            }
        }
    }
}