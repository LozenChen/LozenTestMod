global using Celeste.Mod.LozenTestMod.Utils;

namespace Celeste.Mod.LozenTestMod.Module;

public class LozenTestModule : EverestModule {

    public static LozenTestModule Instance;

    public static LozenTestModSettings Settings => LozenTestModSettings.Instance;
    public LozenTestModule() {
        Instance = this;
        AttributeUtils.CollectMethods<LoadAttribute>();
        AttributeUtils.CollectMethods<UnloadAttribute>();
        AttributeUtils.CollectMethods<InitializeAttribute>();
    }

    public override Type SettingsType => typeof(LozenTestModSettings);

    public override void Load() {
        AttributeUtils.Invoke<LoadAttribute>();
    }


    public override void Unload() {
        AttributeUtils.Invoke<UnloadAttribute>();
    }

    public override void Initialize() {
        AttributeUtils.Invoke<InitializeAttribute>();
    }

}




