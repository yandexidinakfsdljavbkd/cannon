using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SimulationCourse
{
    public static class CannonSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/CannonAndTargets.unity";
        private const string CannonModel = "Assets/Stylish Cannon Pack/Prefabs/Cannon_4.prefab";
        private const string BallModel = "Assets/Ball Pack/Prefabs/BombBall.prefab";
        private const string TargetModel = "Assets/Glowing Rifts/Shooting Target/ShootingTarget.prefab";

        [MenuItem("SimulationCourse/Build Cannon Scene")]
        private static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            Camera.main.transform.SetPositionAndRotation(new Vector3(0f, 6f, -12f), Quaternion.Euler(12f, 0f, 0f));

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(10f, 1f, 10f);

            var cannon = new GameObject("Cannon");
            AddModel(CannonModel, cannon.transform, 2.5f);
            Transform cannonModel = cannon.transform.GetChild(0);
            cannonModel.Rotate(0f, 90f, 0f, Space.World);
            Renderer[] cannonRenderers = cannonModel.GetComponentsInChildren<Renderer>();
            Bounds cannonBounds = Measure(cannonRenderers);
            cannonModel.position -= new Vector3(cannonBounds.center.x, cannonBounds.min.y, cannonBounds.center.z);
            cannonBounds = Measure(cannonRenderers);

            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(cannon.transform, false);
            muzzle.SetLocalPositionAndRotation(new Vector3(0f, cannonBounds.center.y, cannonBounds.max.z + 0.3f),
                Quaternion.Euler(-20f, 0f, 0f));

            var trajectory = cannon.AddComponent<TrajectoryRenderer>();
            var controller = cannon.AddComponent<CannonController>();

            GameObject projectile = CreateSphereBody("ProjectileTemplate", BallModel);
            projectile.AddComponent<QuadraticDrag>();
            projectile.SetActive(false);

            GameObject target = CreateSphereBody("TargetTemplate", TargetModel);
            target.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            target.AddComponent<Rigidbody>().useGravity = false;
            var targetComponent = target.AddComponent<Target>();
            target.SetActive(false);

            var spawner = new GameObject("TargetSpawner").AddComponent<TargetSpawner>();
            spawner.transform.position = new Vector3(0f, 8f, 40f);

            Assign(controller, "_muzzle", muzzle);
            Assign(controller, "_trajectory", trajectory);
            Assign(controller, "_projectileTemplate", projectile);
            Assign(controller, "_spawner", spawner);
            Assign(spawner, "_template", targetComponent);

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static GameObject CreateSphereBody(string name, string modelPath)
        {
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = name;
            Object.DestroyImmediate(body.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(body.GetComponent<MeshFilter>());

            Bounds bounds = AddModel(modelPath, body.transform, 1f);
            body.transform.GetChild(0).position -= bounds.center;
            return body;
        }

        private static Bounds AddModel(string path, Transform parent, float size)
        {
            GameObject model = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path), parent);
            model.name = "Model";

            foreach (Collider c in model.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            foreach (Rigidbody rb in model.GetComponentsInChildren<Rigidbody>()) Object.DestroyImmediate(rb);

            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers) ConvertToUrp(r.sharedMaterials);

            Vector3 current = Measure(renderers).size;
            model.transform.localScale *= size / Mathf.Max(current.x, current.y, current.z);
            return Measure(renderers);
        }

        private static Bounds Measure(Renderer[] renderers)
        {
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
            return bounds;
        }

        private static void ConvertToUrp(Material[] materials)
        {
            foreach (Material m in materials)
            {
                if (m == null || !m.shader.name.StartsWith("Standard")) continue;

                Texture texture = m.GetTexture("_MainTex");
                Color color = m.color;
                m.shader = Shader.Find("Universal Render Pipeline/Lit");
                m.SetTexture("_BaseMap", texture);
                m.SetColor("_BaseColor", color);
                EditorUtility.SetDirty(m);
            }
        }

        private static void Assign(Object owner, string field, Object value)
        {
            var so = new SerializedObject(owner);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
