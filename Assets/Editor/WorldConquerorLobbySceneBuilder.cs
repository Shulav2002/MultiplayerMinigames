using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using WorldConqueror;

public static class WorldConquerorLobbySceneBuilder
{
    private const string ScenePath = "Assets/games/WorldConqueror/Scene/WorldConqueror.unity";

    [MenuItem("Tools/World Conqueror/Rebuild Lobby UI in Scene")]
    public static void Build()
    {
        WorldConquerorMapBootstrap bootstrap = UnityEngine.Object.FindFirstObjectByType<WorldConquerorMapBootstrap>();
        if (bootstrap == null) throw new InvalidOperationException("Open the World Conqueror scene first.");
        WorldConquerorLobby lobby = bootstrap.GetComponent<WorldConquerorLobby>();
        if (lobby == null) lobby = bootstrap.gameObject.AddComponent<WorldConquerorLobby>();
        lobby.BuildLobbyInEditor();
        EditorSceneManager.MarkSceneDirty(bootstrap.gameObject.scene);
    }

    public static void RunBatch()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        Build();
        WorldConquerorLobby lobby = UnityEngine.Object.FindFirstObjectByType<WorldConquerorLobby>();
        if (lobby == null || lobby.transform.Find("WorldConquerorUI/Lobby/LobbyCard/GlobeOverview/RotatingEarth") == null)
            throw new InvalidOperationException("The lobby globe was not created in the scene.");
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save the World Conqueror scene.");
        Debug.Log("World Conqueror editor lobby saved with scene UI.");
    }

    public static void ValidateBatch()
    {
        EditorSceneManager.OpenScene(ScenePath);
        WorldConquerorLobby lobby = UnityEngine.Object.FindFirstObjectByType<WorldConquerorLobby>();
        if (lobby == null || lobby.transform.Find("WorldConquerorUI/Lobby/LobbyCard/GlobeOverview/RotatingEarth") == null)
            throw new InvalidOperationException("The saved lobby or globe is missing.");
        SerializedObject serializedLobby = new(lobby);
        if (serializedLobby.FindProperty("maps").arraySize != 5 ||
            serializedLobby.FindProperty("mapButtons").arraySize != 5)
            throw new InvalidOperationException("The saved map choices or buttons are incomplete.");
        foreach (string field in new[] { "lobbyRoot", "matchRoot", "selectionLabel", "startButton",
                     "difficultyButton", "personalityButton", "backButton" })
            if (serializedLobby.FindProperty(field).objectReferenceValue == null)
                throw new InvalidOperationException("The saved lobby reference is missing: " + field);
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
            throw new InvalidOperationException("The saved EventSystem is missing.");
        MeshFilter[] meshes = UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
        if (meshes.Length < 10 || Array.Exists(meshes, mesh => mesh.sharedMesh == null))
            throw new InvalidOperationException("The existing map meshes were not preserved.");
        Debug.Log("World Conqueror saved editor lobby and map meshes validated.");
    }
}
