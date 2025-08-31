using ModSettings;

namespace MoreCookingSlots
{
    internal class Settings : JsonModSettings
    {
        internal static Settings instance = new Settings();

        [Section("Adjustmenets")]
        [Name("Enable Fireplaces")]
        [Description("Whether or not fireplaces should have an extra cooking slot added. (2 -> 3) [Requires scene reload/transition]")]
        public bool fireplaces = true;
        [Name("Enable Fire Barrels")]
        [Description("Whether or not fire barrels should have extra cooking slots added. (2 -> 4) [Requires scene reload/transition]")]
        public bool barrel = true;
        [Name("Enable Rim Grill")]
        [Description("Whether or not the rim grill should have extra cooking slots added. (2 -> 4) [Requires scene reload/transition]")]
        public bool grill = true;


        [Section("Reset Settings")]
        [Name("Reset To Default")]
        [Description("Resets all settings to Default. (Confirm and Scene Transition/Reload required.)")]
        public bool ResetSettings = false;


        protected override void OnConfirm()
        {
            ApplyReset();
            instance.ResetSettings = false;
            base.OnConfirm();
            base.RefreshGUI();
        }

        public static void ApplyReset()
        {
            if (instance.ResetSettings == true)
            {
                instance.fireplaces = true;
                instance.barrel = true;
                instance.grill = true;
                instance.ResetSettings = false;
            }
        }
    }


}
