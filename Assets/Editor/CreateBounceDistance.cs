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
        // La plataforma (Cube) tiene centro Y=1 y escala Y=2.5 -> superficie en 2.25.
        // La pelota tiene radio 0.5. Si se aplasta (escala Y < 1), el centro debe bajar
        // para que la base siga tocando la superficie.
        float surfaceY = 2.25f;
        float radius = 0.5f;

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

        // 4 contactos: 0.6, 1.6, 2.6 y 3.35/3.6 s; alturas cada vez menores.
        float[] times = { 0f, 0.6f, 1.15f, 1.6f, 2.05f, 2.6f, 3.0f, 3.35f, 3.6f };
        float[] scalesY = { 1f, 0.85f, 1f, 0.85f, 1f, 0.85f, 1.15f, 1f, 1f };
        float[] heights =
        {
            start.y,
            surfaceY + radius * scalesY[1], 4.2f,
            surfaceY + radius * scalesY[3], 3.6f,
            surfaceY + radius * scalesY[5], 3.1f,
            surfaceY + radius * scalesY[7], surfaceY + radius * scalesY[8]
        };
        // La plataforma va de X=-9.17 a X=0.83; nos quedamos dentro de ella.
        float endX = start.x + 4f;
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
