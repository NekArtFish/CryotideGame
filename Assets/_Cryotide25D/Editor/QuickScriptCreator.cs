#if UNITY_EDITOR
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;
using UnityEngine;

[Overlay(typeof(SceneView), "Cryotide Quick Tools", true)]
public class CryotideQuickOverlay : ToolbarOverlay
{
    CryotideQuickOverlay() : base(NewScriptToolbarBtn.id) { }
}

[EditorToolbarElement(id, typeof(SceneView))]
class NewScriptToolbarBtn : EditorToolbarButton
{
    public const string id = "Cryotide/NewScriptBtn";
    public NewScriptToolbarBtn() { text = "+ C#"; tooltip = "Создать C# файл в текущей папке Project"; clicked += QuickScriptCreator.OpenWindow; }
}

public class QuickScriptCreator : EditorWindow
{
    private string scriptName = "";
    private string targetDir = "Assets/_Cryotide25D/Scripts/ShelterBase";
    private bool focusDone;

    [MenuItem("Cryotide/Создать C# скрипт %&n")]
    public static void OpenWindow()
    {
        var win = GetWindow<QuickScriptCreator>(true, "Новый C# скрипт", true);
        win.targetDir = ResolveSelectedFolder();
        win.minSize = new Vector2(400, 122); win.maxSize = new Vector2(400, 122);
        win.ShowUtility();
    }

    private static string ResolveSelectedFolder()
    {
        if (Selection.activeObject == null) return "Assets/_Cryotide25D/Scripts/ShelterBase";
        string assetPath = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(assetPath)) return "Assets/_Cryotide25D/Scripts/ShelterBase";
        return AssetDatabase.IsValidFolder(assetPath) ? assetPath : Path.GetDirectoryName(assetPath).Replace('\\', '/');
    }

    void OnGUI()
    {
        GUILayout.Space(6);
        GUILayout.Label($"Папка: {targetDir}", EditorStyles.miniLabel);
        GUILayout.Label("Имя класса (без .cs) -> нажми Enter:", EditorStyles.boldLabel);
        GUI.SetNextControlName("ScriptNameInput");
        scriptName = EditorGUILayout.TextField(scriptName);
        if (!focusDone) { EditorGUI.FocusTextInControl("ScriptNameInput"); focusDone = true; }

        bool enter = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
        if (GUILayout.Button("Создать мгновенно [Enter]", GUILayout.Height(26)) || enter)
        {
            string clean = scriptName.Trim().Replace(".cs", "");
            if (string.IsNullOrEmpty(clean)) return;
            Directory.CreateDirectory(Path.GetFullPath(targetDir));
            string fullPath = Path.GetFullPath($"{targetDir}/{clean}.cs");
            if (!File.Exists(fullPath)) File.WriteAllText(fullPath, $"using UnityEngine;\n\npublic class {clean} : MonoBehaviour\n{{\n}}\n");
            Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
            AssetDatabase.Refresh();
            Close();
        }
    }
}
#endif
