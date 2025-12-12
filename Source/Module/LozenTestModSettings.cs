namespace Celeste.Mod.LozenTestMod.Module;

[SettingName("Lozen Test Mod")]
public class LozenTestModSettings : EverestModuleSettings {

    public static LozenTestModSettings Instance { get; private set; }

    public LozenTestModSettings() {
        Instance = this;
    }
}