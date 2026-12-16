using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VV.EditorTools
{
    public static class EditorGUIExtensions
    {
        /// <summary>
        /// IMGUI's folder field with a browse button.
        /// </summary>
        /// <param name="folderPath"></param>
        /// <param name="fieldName"></param>
        public static void DrawFolderPath(ref string folderPath, string fieldName, string panelTitle = "Select Folder", string defaultPath = "Assets")
        {
            EditorGUILayout.BeginHorizontal();
            folderPath = EditorGUILayout.TextField(fieldName, folderPath);
            if (GUILayout.Button("Browse", GUILayout.Width(60)))
            {
                string path = EditorUtility.OpenFolderPanel(panelTitle, defaultPath, "");
                if (!string.IsNullOrEmpty(path))
                {
                    if (path.StartsWith(Application.dataPath))
                        folderPath = defaultPath + path.Substring(Application.dataPath.Length);
                    else
                        EditorUtility.DisplayDialog("Invalid Folder", "Please select a folder inside your Unity project's Assets directory.", "OK");
                }
            }
            EditorGUILayout.EndHorizontal();
        }
        
        public static void EnsureDirectoryExists(string relativeFolderPath)
        {
            if (AssetDatabase.IsValidFolder(relativeFolderPath))
                return;

            string parent = Path.GetDirectoryName(relativeFolderPath)?.Replace("\\", "/");
            string newFolderName = Path.GetFileName(relativeFolderPath);

            EnsureDirectoryExists(parent); // recurse to make sure parent chain exists too
            AssetDatabase.CreateFolder(parent, newFolderName);
            AssetDatabase.Refresh();
        }

        public static void DrawSearchBar(ref string searchFilter, Action onValueChanged=null)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            EditorGUI.BeginChangeCheck();
            searchFilter = EditorGUILayout.TextField(searchFilter, EditorStyles.toolbarSearchField);
            if (EditorGUI.EndChangeCheck())
            {
                onValueChanged?.Invoke();
            }
            if (GUILayout.Button("Clear", EditorStyles.toolbarButton, GUILayout.Width(45)))
            {
                searchFilter = string.Empty;
                GUI.FocusControl(null);
                onValueChanged?.Invoke();
            }
            EditorGUILayout.EndHorizontal();
        }
        
        public static void RollbackCreatedAssets(List<string> assetPaths)
        {
            // Delete in reverse order in case of dependencies (e.g. sub-assets, nested folders)
            for (int i = assetPaths.Count - 1; i >= 0; i--)
            {
                string path = assetPaths[i];
                if (AssetDatabase.DeleteAsset(path))
                    Debug.Log($"Rolled back: {path}");
                else
                    Debug.LogWarning($"Failed to delete during rollback: {path}");
            }
        }
    }
}