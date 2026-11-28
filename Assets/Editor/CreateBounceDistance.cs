using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreateBounceDistance
{
    private const string ScenePath = "Assets/CreativeCore_Animation/Scenes/TutorialScene_Animation_Outdoor.unity";
    private const string AnimFolder = "Assets/CreativeCore_Animation/Animations";
    private const string ClipPath = AnimFolder + "/Bounce_Distance.anim";
    private const string ControllerPath = AnimFolder + "/Bounce_Distance.controller";

    public static void Run()
    {
        if (!AssetDatabase.IsValidFolder(AnimFolder))
        {
            AssetDatabase.CreateFolder("Assets/CreativeCore_Animation", "Animations");
        }

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        GameObject ball = GameObject.Find("Ball");
        if (ball == null)
        {
            Debug.LogError("No se encontro Ball en la escena");
            return;
        }

        Vector3 start = ball.transform.localPosition;
        float groundY = 0.5f;

        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, ClipPath);
        }
        else
        {
            AnimationUtility.SetEditorCurves(clip, new EditorCurveBinding[0], new AnimationCurve[0]);
        }

        clip.frameRate = 24f;
        clip.wrapMode = WrapMode.Loop;

        // 3+ rebotes: contactos en 0.6, 1.6 y 2.6 s; alturas cada vez menores.
        float[] times = { 0f, 0.6f, 1.15f, 1.6f, 2.05f, 2.6f, 3.0f, 3.35f, 3.6f };
        float[] heights = { start.y, groundY, 2.2f, groundY, 1.45f, groundY, 0.95f, groundY, groundY };
        float[] scalesY = { 1f, 0.8f, 1f, 0.8f, 1f, 0.8f, 1.2f, 1f, 1f };
        float endX = start.x + 9f;
        float z = start.z;

        AnimationCurve curveX = new AnimationCurve();
        AnimationCurve curveY = new AnimationCurve();
        AnimationCurve curveZ = new AnimationCurve();
        AnimationCurve curveScaleY = new AnimationCurve();

        for (int i = 0; i < times.Length; i++)
        {
            float t = times[i];
            float x = Mathf.Lerp(start.x, endX, t / times[times.Length - 1]);

            AddKey(curveX, t, x, AnimationUtility.TangentMode.Linear);
            AddKey(curveY, t, heights[i], AnimationUtility.TangentMode.ClampedAuto);
            AddKey(curveZ, t, z, AnimationUtility.TangentMode.Linear);
            AddKey(curveScaleY, t, scalesY[i], AnimationUtility.TangentMode.ClampedAuto);
        }

        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.x"), curveX);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.y"), curveY);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.z"), curveZ);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.y"), curveScaleY);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        Animator animator = ball.GetComponent<Animator>();
        if (animator == null)
        {
            animator = ball.AddComponent<Animator>();
        }

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        }
        else if (controller.layers.Length > 0 && controller.layers[0].stateMachine != null)
        {
            controller.layers[0].stateMachine.states = new ChildAnimatorState[0];
        }

        if (controller.layers.Length > 0 && controller.layers[0].stateMachine != null)
        {
            AnimatorState state = controller.layers[0].stateMachine.AddState("Bounce_Distance");
            state.motion = clip;
            controller.layers[0].stateMachine.defaultState = state;
        }

        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;

        EditorUtility.SetDirty(clip);
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("LISTO: Bounce_Distance creado con " + times.Length + " fotogramas clave y 4 contactos.");
    }

    private static void AddKey(AnimationCurve curve, float time, float value, AnimationUtility.TangentMode mode)
    {
        int index = curve.AddKey(new Keyframe(time, value));
        AnimationUtility.SetKeyLeftTangentMode(curve, index, mode);
        AnimationUtility.SetKeyRightTangentMode(curve, index, mode);
    }
}
