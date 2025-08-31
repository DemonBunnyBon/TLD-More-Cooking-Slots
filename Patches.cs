using MelonLoader;
using UnityEngine;
using Il2CppInterop;
using Il2CppInterop.Runtime.Injection;
using System.Collections;
using Il2CppTLD.Gear;
using Il2Cpp;
using Il2CppTLD.IntBackedUnit;
using Il2CppVLB;
using Il2CppNodeCanvas.Tasks.Actions;
using Il2CppSteamworks;
using Il2CppTLD.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine.UIElements;
using JetBrains.Annotations;
using Il2CppSystem.Dynamic.Utils;



namespace MoreCookingSlots
{

    internal static class Patches
    {
        [HarmonyPatch(typeof(WoodStove), "Awake")]

        public class AddCookingSlots
        {
            public static void Postfix(ref WoodStove __instance)
            {
                GameObject gi = __instance.gameObject;
                GameObject placePoint;
                GameObject cookingPoint;
                GameObject placePointsObject;
                GameObject placeClone;
                GameObject cookingClone;
                CookingSlot[] slots;             
                MeshRenderer[] renderers;

                if(gi.name.Contains("INTERACTIVE_FirePlace") && Settings.instance.fireplaces)
                {

                    if(gi.scene.name == "HubRegion")
                    {
                        gi.transform.eulerAngles = new Vector3(0, 15.5f, 0);
                    }

                    cookingPoint = StoveUtils.GetPlacePoints(gi).transform.FindChild("Cylinder").gameObject;     
                    placePoint = gi.transform.FindChild("GearPlacePoint").gameObject;

                    if(cookingPoint != null && placePoint != null)
                    {
                        cookingPoint.transform.localPosition -= new Vector3(0.2f, 0, -0.015f);
                        placePoint.transform.localPosition -= new Vector3(0.2f, 0, 0);

                        placePointsObject = StoveUtils.GetPlacePoints(gi);

                        placeClone = StoveUtils.InstantiatePlacePoint(placePoint, placePointsObject.transform,new Vector3(0.4f, 0, 0));
                        cookingClone = StoveUtils.InstantiateCookingSpot(cookingPoint, placeClone, placePointsObject.transform, new Vector3(0.4f, 0, 0), gi);

                        StoveUtils.RecreateArrays(gi, placePointsObject);

                        cookingPoint = StoveUtils.GetPlacePoints(gi).transform.FindChild("Cylinder (1)").gameObject;
                        cookingPoint.transform.localPosition += new Vector3(0.115f, 0, 0.1f);
                        placePoint = gi.transform.FindChild("GearPlacePoint (1)").gameObject;
                        placePoint.transform.localPosition += new Vector3(0.115f, 0, 0.1f);
                    }

                }

                if(gi.name.Contains("INTERACTIVE_RimGrill") && Settings.instance.grill)
                {
                    cookingPoint = StoveUtils.GetPlacePoints(gi).transform.FindChild("Cylinder (1)").gameObject;
                    placePoint = gi.transform.FindChild("OBJ_RimGrillRack").FindChild("GearPlacePoint (1)").gameObject;
                    Transform t = gi.transform.Find("OBJ_RimGrillRack");

                    if (cookingPoint != null && placePoint != null)
                    {
                        placePointsObject = StoveUtils.GetPlacePoints(gi);

                        placeClone = StoveUtils.InstantiatePlacePoint(placePoint, t, new Vector3(-0.07f, 0, -0.15f));
                        cookingClone = StoveUtils.InstantiateCookingSpot(cookingPoint, placeClone, placePointsObject.transform, new Vector3(-0.07f, 0, -0.15f), gi);

                        placeClone = StoveUtils.InstantiatePlacePoint(placePoint, t, new Vector3(-0.2f, 0, 0.1f));
                        cookingClone = StoveUtils.InstantiateCookingSpot(cookingPoint, placeClone, placePointsObject.transform, new Vector3(-0.2f, 0, 0.1f), gi);

                        cookingPoint.transform.localPosition += new Vector3(0, 0, 0.03f);
                        placePoint.transform.localPosition += new Vector3(0, 0, 0.03f);

                        StoveUtils.RecreateArrays(gi, placePointsObject);
                    }
                }

                if (gi.name.Contains("INTERACTIVE_FireBarrel") && Settings.instance.barrel)
                {
                    cookingPoint = StoveUtils.GetPlacePoints(gi).transform.FindChild("Cylinder (1)").gameObject;
                    placePoint = gi.transform.FindChild("OBJ_RimGrillRack").FindChild("GearPlacePoint (1)").gameObject;
                    Transform t = gi.transform.Find("OBJ_RimGrillRack");

                    cookingPoint.transform.localScale = new Vector3(0.15f, 0.005f, 0.15f);

                    if (cookingPoint != null && placePoint != null)
                    {
                        placePointsObject = StoveUtils.GetPlacePoints(gi);

                        placeClone = StoveUtils.InstantiatePlacePoint(placePoint, t, new Vector3(0.16f, 0, 0.1f));
                        cookingClone = StoveUtils.InstantiateCookingSpot(cookingPoint, placeClone, placePointsObject.transform, new Vector3(0.16f, 0, 0.1f), gi);

                        placeClone = StoveUtils.InstantiatePlacePoint(placePoint, t, new Vector3(0, 0, -0.13f));
                        cookingClone = StoveUtils.InstantiateCookingSpot(cookingPoint, placeClone, placePointsObject.transform, new Vector3(0, 0, -0.13f), gi);
                        cookingPoint.transform.localPosition += new Vector3(-0.05f,0,0.05f);
                        placePoint.transform.localPosition += new Vector3(-0.05f, 0, 0.05f);

                        cookingPoint = StoveUtils.GetPlacePoints(gi).transform.FindChild("Cylinder").gameObject;
                        cookingPoint.transform.localScale = new Vector3(0.15f, 0.005f, 0.15f);

                        StoveUtils.RecreateArrays(gi, placePointsObject);
                    }
                }

            }

        }



    }
}

