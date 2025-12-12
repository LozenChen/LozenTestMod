using Monocle;
using System.Text;

namespace Celeste.Mod.LozenTestMod.Test;
public static class BugReproduce {

    // Everest 5986

    public static void ReproduceSteps() {
        // 0. enable only this mod, and fully restart the game
        // 1. console "load 7", enter room a-00
        // 2. console "find_trigger"
        //    find that there is CameraOffsetTrigger * 1 and ChangeRespawnTrigger * 1 in this level
        //    and that Tracker.GetEntities<AnySubclassOfTrigger>() finds no trigger.
        //    This is as expected: CameraOffsetTrigger and ChangeRespawnTrigger themselves are not tracked
        // 3. console "get_camera_offset_trigger",
        //    we get CameraOffsetTrigger * 1, as expected.
        //    Step 2 can be skipped and it makes no difference

        // 0. enable only this mod, and fully restart the game
        // 1. before entering level, console "add_trigger_to_tracker"
        //    trigger itself is already Tracked(true), so we expect that this should have no effect
        // 2. console "load 7", enter room a-00
        // 3. console "find_trigger" if you like
        // 4. console "get_camera_offset_trigger",
        //    we get CameraOffsetTrigger * 0, unexpected.

    }

    [Monocle.Command("get_camera_offset_trigger", "use GetEntitiesTrackIfNeeded<> to get CameraOffsetTrigger")]
    public static void GetCameraOffsetTrigger() {
        if (Engine.Scene is not Level level || level.Tracker is not Tracker tracker) {
            Log("Not in Level!");
            return;
        }

        Log($"Tracker gets CameraOffsetTrigger * {tracker.GetEntitiesTrackIfNeeded<CameraOffsetTrigger>().Count}");
    }

    [Monocle.Command("add_trigger_to_tracker", "even though they are already tracked")]
    public static void AddTriggerToTracker() {
        Tracker.AddTypeToTracker(type: typeof(Trigger), trackedAs: null, inheritAll: true);
    }

    [Monocle.Command("find_trigger", "find trigger in two ways")]
    public static void CompareTrigger() {
        if (Engine.Scene is not Level level || level.Tracker is not Tracker tracker) {
            Log("Not in Level!");
            return;
        }
        StringBuilder sb = new();
        int trackerCount = 0;
        sb.AppendLine("\n------------------\nTracker searching ...");
        foreach (KeyValuePair<Type, List<Entity>> keyValuePair2 in tracker.Entities) {
            if (keyValuePair2.Key.IsSubclassOf(typeof(Trigger))) {
                trackerCount += keyValuePair2.Value.Count;
                sb.AppendLine($" |- Tracker contains {keyValuePair2.Key} * {keyValuePair2.Value.Count}");
            }
        }
        sb.AppendLine($"And Tracker contains {typeof(Trigger)} * {tracker.Entities[typeof(Trigger)].Count}");


        sb.AppendLine("------------------\nManually searching ...");
        int manualCount = 0;
        Dictionary<Type, int> levelTriggerDict = new();
        foreach (Entity e in level.Entities) {
            if (e is Trigger) {
                manualCount++;
                Type type = e.GetType();
                if (levelTriggerDict.TryGetValue(type, out int count)) {
                    levelTriggerDict[type] = count + 1;
                }
                else {
                    levelTriggerDict[type] = 1;
                }
            }
        }
        foreach (Type type in levelTriggerDict.Keys.OrderBy(x => x.ToString())) {
            sb.AppendLine($" |- Level contains {type} * {levelTriggerDict[type]}");
        }
        sb.AppendLine("------------------");
        sb.AppendLine("Result:");
        sb.AppendLine($"Tracker.GetEntities<AnySubclassOfTrigger>() finds {trackerCount} triggers (some might be counted multiple times)");
        sb.AppendLine($"Tracker contains {tracker.Entities[typeof(Trigger)].Count} triggers");
        sb.AppendLine($"Level contains {manualCount} triggers");
        Log(sb.ToString());
    }


    [Monocle.Command("log_tracker", "log tracker")]
    public static void LogTracker() {
        StringBuilder sb = new();
        sb.AppendLine($"\nTrackedTypeVersion: {Tracker.TrackedTypeVersion}");
        sb.AppendLine("TrackedEntityTypes:");
        foreach (KeyValuePair<Type, List<Type>> keyValuePair in Tracker.TrackedEntityTypes) {
            sb.AppendLine($" |- {keyValuePair.Key.PadToMultiple(32)} --> BaseClasses: [{string.Join(", ", keyValuePair.Value)}]");
        }
        sb.AppendLine($" -> TrackedEntityTypes.Count: {Tracker.TrackedEntityTypes.Count}");

        sb.AppendLine("\nStoredEntityTypes");
        sb.AppendLine(string.Join("\n", Tracker.StoredEntityTypes.Select(x => $" |- {x}")));
        sb.AppendLine($" -> StoredEntityTypes.Count: {Tracker.StoredEntityTypes.Count}");

        if (Engine.Scene is Level level && level.Tracker is Tracker tracker) {
            sb.AppendLine("\nEntities:");
            foreach (KeyValuePair<Type, List<Entity>> keyValuePair2 in tracker.Entities) {
                sb.AppendLine($" |- Count: {keyValuePair2.Value.Count.PadToMultiple(4)}, {keyValuePair2.Key}");
            }
        }

        Log(sb.ToString());
    }


    [Monocle.Command("tracker_refresh", "let tracker refresh")]
    public static void Refresh() {
        Tracker.Refresh();
        Log("Tracker refreshed");
    }
    public static string PadToMultiple(this object obj, int multiple = 8) {
        string input = obj?.ToString() ?? "";
        if (input.IsNullOrEmpty()) {
            return "";
        }
        int curr = input.Length;
        int target = ((curr + multiple - 1)/ multiple )*multiple;
        return input.PadRight(target);
    }

    private static void Log(object obj) {
        Logger.Debug("LozenTest", obj.ToString());
        if (Engine.Scene is not null) {
            Celeste.Commands.Log(obj);
        }
    }

}
