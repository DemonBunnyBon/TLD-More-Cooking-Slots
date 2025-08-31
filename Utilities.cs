using UnityEngine;
using Il2Cpp;
using MelonLoader;
using UnityEngine.AddressableAssets;
using Harmony;
using UnityEngine.Rendering.RendererUtils;

namespace MoreCookingSlots
{
    internal static class StoveUtils
    {
        public static GameObject InstantiateCookingSpot(GameObject original, GameObject placePointObject, Transform placePoints, Vector3 offset, GameObject fireplace)
        {
            if(!original || !placePointObject || !placePoints || !fireplace)
            {
                MelonLogger.Error("Cannot instantiate cooking spot, not all variables are met.");
                return null;
            }
            else
            {
                GameObject clone = GameObject.Instantiate(original, placePoints);
                clone.transform.localPosition += offset;
                clone.GetComponent<CookingSlot>().m_GearPlacePoint = placePointObject.GetComponent<GearPlacePoint>();
                clone.GetComponent<CookingSlot>().m_FireplaceHost = fireplace.GetComponent<WoodStove>();
                return clone;

            }
        }

        public static GameObject InstantiatePlacePoint(GameObject original, Transform parent, Vector3 offset)
        {
            if(!original || !parent)
            {
                MelonLogger.Error("Cannot instantiate gear place point, not all variables are met.");
                return null;
            }
            else
            {
                GameObject clone = GameObject.Instantiate(original, parent);
                clone.transform.localPosition += offset;
                return clone;
            }
        }

        public static GameObject GetPlacePoints(GameObject stove)
        {
            if(!stove)
            {
                MelonLogger.Error("Cannot get Place Points Transform, stove is null.");
                return null;
            }
            else
            {
                GameObject gi = stove.transform.FindChild("PlacePoints").gameObject;
                if(gi != null)
                {
                    return gi;
                }
                else
                {
                    MelonLogger.Error("Place Points Transform cannot be found.");
                    return null;
                }
            }
        }

        public static void RecreateArrays(GameObject stove, GameObject placePointsObject)
        {
            CookingSlot[] slots = stove.GetComponentsInChildren<CookingSlot>();
            MeshRenderer[] renderers = placePointsObject.GetComponentsInChildren<MeshRenderer>();
            stove.GetComponent<WoodStove>().m_CookingSlots = slots;
            placePointsObject.GetComponent<PlacePoints>().m_PlacePoints = renderers;
        }

    }
}