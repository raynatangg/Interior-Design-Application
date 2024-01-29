//#if UNITY_EDITOR
//using UnityEditor;
//using UnityEngine;

//[CustomEditor(typeof(ProjectSettingsManager)), CanEditMultipleObjects]
//public class ProjectSettingsManagerEditor : Editor
//{
//    /// <summary>
//    /// Helps to simplify the ProjectSettingsManager component in Unity Editor Inspector tab
//    /// </summary>
    
//    public SerializedProperty
//        experienceType_Prop,
//        networkLobby_Prop,
//        anchorMode_Prop,
//        qrCodeToLookout_Prop,
//        continuousTracking_Prop,
//        objectAnchorId_Prop,
//        mainSceneLoader_Prop,
//        hasLobbySystem_Prop,
//        lobbyManagerPrefab_Prop,
//        handMenu_Prop,
//        hasDissonance_Prop,
//        networkSceneTransition_Prop;

//    void OnEnable()
//    {
//        // Setup the SerializedProperties
//        experienceType_Prop = serializedObject.FindProperty("experienceType");
//        networkLobby_Prop = serializedObject.FindProperty("networkLobby");
//        anchorMode_Prop = serializedObject.FindProperty("anchorMode");
//        qrCodeToLookout_Prop = serializedObject.FindProperty("qrCodeToLookout");
//        continuousTracking_Prop = serializedObject.FindProperty("continuousTracking");
//        objectAnchorId_Prop = serializedObject.FindProperty("objectAnchorIdToLookout");
//        mainSceneLoader_Prop = serializedObject.FindProperty("mainSceneLoader");
//        hasLobbySystem_Prop = serializedObject.FindProperty("hasLobbySystem");
//        lobbyManagerPrefab_Prop = serializedObject.FindProperty("lobbyManagerPrefab");
//        handMenu_Prop = serializedObject.FindProperty("handMenu");
//        hasDissonance_Prop = serializedObject.FindProperty("hasDissonance");
//        networkSceneTransition_Prop = serializedObject.FindProperty("networkSceneTransition");
//    }

//    public override void OnInspectorGUI()
//    {
//        serializedObject.Update();

//        //EditorGUILayout.PropertyField(experienceType_Prop);

//        //ProjectSettingsManager.ExperienceType et = (ProjectSettingsManager.ExperienceType)experienceType_Prop.enumValueIndex;
//        //bool isMultiplayer = false;
//        bool hasLobbySystem = hasLobbySystem_Prop.boolValue;
//        bool hasDissonance = hasDissonance_Prop.boolValue;

//        //switch (et)
//        //{
//        //    case ProjectSettingsManager.ExperienceType.Singleplayer:
//        //        isMultiplayer = false;
//        //        break;

//        //    case ProjectSettingsManager.ExperienceType.Multiplayer:
//        //        EditorGUILayout.HelpBox("Please remember to update the Photon App ID under Window > Photon Unity Networking > Highlight Server Settings > App Id PUN", MessageType.Info);
//        //        EditorGUILayout.PropertyField(networkLobby_Prop, new GUIContent("Network Lobby"));

//        //        isMultiplayer = true;
//        //        break;
//        //}

//        EditorGUILayout.PropertyField(networkLobby_Prop, new GUIContent("Network Lobby"));
//        EditorGUILayout.PropertyField(mainSceneLoader_Prop, new GUIContent("Main Scene Loader"));
//        EditorGUILayout.PropertyField(handMenu_Prop, new GUIContent("Hand Menu"));

//        EditorGUILayout.PropertyField(anchorMode_Prop);
//        ProjectSettingsManager.AnchorMode am = (ProjectSettingsManager.AnchorMode)anchorMode_Prop.enumValueIndex;

//        switch (am)
//        {
//            case ProjectSettingsManager.AnchorMode.None:
//                EditorGUILayout.HelpBox("No anchor mode selected for multiplayer application, users will not experience proper shared experience!", MessageType.Warning);
//                break;

//            case ProjectSettingsManager.AnchorMode.Spatial:
//                //EditorGUILayout.HelpBox("Please remember to update the Azure Spatial Anchor credential fields under \nAnchorManagersController > AzureSpatialAnchorManager > Spatial Anchor Manager (Script)", MessageType.Info);
//                EditorGUILayout.HelpBox("Spatial Anchor not available. Do not use!", MessageType.Error);
//                break;

//            case ProjectSettingsManager.AnchorMode.QRCode:
//                EditorGUILayout.PropertyField(qrCodeToLookout_Prop, new GUIContent("QR Code String To Locate"));
//                EditorGUILayout.PropertyField(continuousTracking_Prop, new GUIContent("Allow Continuous Tracking"));
//                break;

//            case ProjectSettingsManager.AnchorMode.Object:
//                EditorGUILayout.HelpBox("Please remember to update the Azure Object Anchor credential fields under Assets/AzureObjectAnchors.SDK/Resources/ObjectAnchorsConfig", MessageType.Info);
//                EditorGUILayout.PropertyField(objectAnchorId_Prop, new GUIContent("Azure Object Anchor Model Filename"));
//                break;

//            case ProjectSettingsManager.AnchorMode.Image:
//                EditorGUILayout.HelpBox("Image Anchor not implemented yet. Do not use!", MessageType.Error);
//                break;
//        }


//        EditorGUILayout.PropertyField(hasLobbySystem_Prop, new GUIContent("Has Lobby System?"));

//        if (hasLobbySystem)
//            EditorGUILayout.PropertyField(lobbyManagerPrefab_Prop, new GUIContent("Lobby Manager Prefab"));
//        else
//            EditorGUILayout.HelpBox("If disabled, application will only look for a specific port to check for available server", MessageType.Info);

//        EditorGUILayout.PropertyField(hasDissonance_Prop, new GUIContent("Has Dissonance?"));

//        if (hasDissonance)
//            EditorGUILayout.PropertyField(networkSceneTransition_Prop, new GUIContent("Network Scene Transition"));
//        else
//            EditorGUILayout.HelpBox("If disabled, application will use mainSceneLoader", MessageType.Info);

//        serializedObject.ApplyModifiedProperties();
//    }
//}
//#endif