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
    public NewScriptToolbarBtn() { text = "+ C#"; tooltip = "Создать C# файл без паузы на компиляцию"; clicked += QuickScriptCreator.OpenWindow; }
}

public class QuickScriptCreator : EditorWindow
{
    private string scriptName = "";
    private bool focusDone;

    [MenuItem("Cryotide/Создать C# скрипт %&n")]
    public static void OpenWindow()
    {
        var win = GetWindow<QuickScriptCreator>(true, "Новый C# скрипт", true);
        win.minSize = new Vector2(360, 105); win.maxSize = new Vector2(360, 105);
        win.ShowUtility();
    }

    void OnGUI()
    {
        GUILayout.Space(8);
        GUILayout.Label("Имя класса (без .cs) -> нажми Enter:", EditorStyles.boldLabel);
        GUI.SetNextControlName("ScriptNameInput");
        scriptName = EditorGUILayout.TextField(scriptName);
        if (!focusDone) { EditorGUI.FocusTextInControl("ScriptNameInput"); focusDone = true; }

        bool enter = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
        if (GUILayout.Button("Создать мгновенно [Enter]", GUILayout.Height(26)) || enter)
        {
            string clean = scriptName.Trim().Replace(".cs", "");
            if (string.IsNullOrEmpty(clean)) return;
            string path = Path.GetFullPath($"Assets/_Cryotide25D/Scripts/{clean}.cs");
            if (!File.Exists(path)) File.WriteAllText(path, $"using UnityEngine;\n\npublic class {clean} : MonoBehaviour\n{{\n}}\n");
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            Close();
        }
    }
}
#endif
