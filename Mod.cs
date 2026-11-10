using System.Collections.Generic;
using System.Reflection;
using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.Settings;
using PrefabAssetFixes.Systems;
using StarQ.Shared.Extensions;
using StarQ.Shared.Generators;

namespace PrefabAssetFixes
{
    [GenerateModInfo]
    public partial class Mod : IMod
    {
        public void OnLoad(UpdateSystem updateSystem)
        {
            LogHelper.Init(Id, log);
            LocaleHelper.Init(Id, Name, GetReplacements);

            m_Setting = new Setting(this);
            m_Setting.RegisterInOptionsUI();
            AssetDatabase.global.LoadSettings(nameof(Id), m_Setting, new Setting(this));

            updateSystem.UpdateBefore<AssetFixSystem, Game.Serialization.ElectricityGraphSystem>(
                SystemUpdatePhase.Deserialize
            );
        }

        public void OnDispose()
        {
            LocaleHelper.Dispose();
            m_Setting?.UnregisterInOptionsUI();
            m_Setting = null;
        }

        public static Dictionary<string, string> GetReplacements()
        {
            return new() { };
        }
    }
}
