using Game.Modding;
using Game.Settings;
using PrefabAssetFixes.Systems;
using StarQ.Shared.Generators;

namespace PrefabAssetFixes
{
    [GenerateSettingCommonAttribute]
    [SettingsUIGroupOrder(FunctionalGroup, VisualGroup, LogTab)]
    [SettingsUIShowGroupName(FunctionalGroup, VisualGroup)]
    public partial class Setting : ModSetting
    {
        public override void SetDefaults()
        {
            Prison = true;
            Hospital = true;
            HoveringPoles = true;
            USSWHospital = true;
            RSClinic = true;
            LHTBusStation02 = true;
            LHTTaxiDepot01 = true;
            LHTTramDepot01 = true;
            LHTCargoHarbor01 = true;
            RHTBusStation01 = true;
            NLLowHousehold = true;
            FRCiltyHall = true;
            IndustrialCompanyWorker = 1;
        }

        public const string FunctionalGroup = "FunctionalGroup";
        public const string VisualGroup = "VisualGroup";

        [SettingsUISection(GeneralTab, FunctionalGroup)]
        [SettingsUISlider(
            min = 1,
            max = 20,
            step = 1,
            scaleDragVolume = true,
            updateOnDragEnd = true
        )]
        public int IndustrialCompanyWorker { get; set; }

        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool Prison { get; set; }

        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool Hospital { get; set; }

        [SettingsUIDisableByCondition(
            typeof(AssetFixSystem),
            nameof(AssetFixSystem.HasRP_USSW),
            true
        )]
        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool USSWHospital { get; set; }

        [SettingsUIDisableByCondition(
            typeof(AssetFixSystem),
            nameof(AssetFixSystem.HasRP_CNorUSSW),
            true
        )]
        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool HoveringPoles { get; set; }

        [SettingsUIDisableByCondition(
            typeof(AssetFixSystem),
            nameof(AssetFixSystem.HasDLC_MA),
            true
        )]
        [SettingsUISection(GeneralTab, FunctionalGroup)]
        public bool RSClinic { get; set; }

        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool LHTBusStation02 { get; set; }

        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool LHTTaxiDepot01 { get; set; }

        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool LHTTramDepot01 { get; set; }

        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool LHTCargoHarbor01 { get; set; }

        [SettingsUISection(GeneralTab, VisualGroup)]
        public bool RHTBusStation01 { get; set; }

        [SettingsUIDisableByCondition(
            typeof(AssetFixSystem),
            nameof(AssetFixSystem.HasRP_NL),
            true
        )]
        [SettingsUISection(GeneralTab, FunctionalGroup)]
        public bool NLLowHousehold { get; set; }

        [SettingsUIDisableByCondition(
            typeof(AssetFixSystem),
            nameof(AssetFixSystem.HasRP_FR),
            true
        )]
        [SettingsUISection(GeneralTab, FunctionalGroup)]
        public bool FRCiltyHall { get; set; }
    }
}
