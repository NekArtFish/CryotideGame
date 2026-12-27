#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;
using UnityEngine;

/// <summary>
/// Плавающая панель-оверлей в окне Scene View с кнопкой [+ C#] + горячая клавиша Ctrl+Alt+N.
/// </summary>
[Overlay(typeof(SceneView), "Cryotide Quick Tools", true)]
public class CryotideQuickOverlay : ToolbarOverlay
{
    CryotideQuickOverlay() : base(NewScriptToolbarBtn.id) { }
}

[EditorToolbarElement(id, typeof(SceneView))]
class NewScriptToolbarBtn : EditorToolbarButton
{
    public const string id = "Cryotide/NewScriptBtn";

    public NewScriptToolbarBtn()
    {
        text = "+ C#";
        tooltip = "Быстро создать C# скрипт (Ctrl+Alt+N)";
        clicked += QuickScriptCreator.OpenWindow;
    }
}

public class QuickScriptCreator : EditorWindow
{
    private string scriptName = "";
    private bool focusDone;

    [MenuItem("Cryotide/Создать C# скрипт %&n")]
    public static void OpenWindow()
    {
        var win = GetWindow<QuickScriptCreator>(true, "Новый C# скрипт", true);
        win.minSize = new Vector2(360, 110);
        win.maxSize = new Vector2(360, 110);
        win.ShowUtility();
    }

    void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("Имя класса (без .cs) -> нажми Enter:", EditorStyles.boldLabel);

        GUI.SetNextControlName("ScriptNameInput");
        scriptName = EditorGUILayout.TextField(scriptName);
        if (!focusDone) { EditorGUI.FocusTextInControl("ScriptNameInput"); focusDone = true; }

        GUILayout.Space(8);
        bool enterPressed = Event.current.type == EventType.KeyDown &&
                            (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);

        if (GUILayout.Button("Создать и открыть [Enter]", GUILayout.Height(28)) || enterPressed)
            CreateScript();
    }

    private void CreateScript()
    {
        string cleanName = scriptName.Trim().Replace(".cs", "");
        if (string.IsNullOrEmpty(cleanName)) return;

        string folder = "Assets/_Cryotide25D/Scripts";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        string path = $"{folder}/{cleanName}.cs";
        if (!File.Exists(path))
        {
            File.WriteAllText(path, $"using UnityEngine;\n\npublic class {cleanName} : MonoBehaviour\n{{\n}}\n");
            AssetDatabase.Refresh();
        }

        var asset = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
        if (asset != null) AssetDatabase.OpenAsset(asset);
        Close();
    }
}
#endif
