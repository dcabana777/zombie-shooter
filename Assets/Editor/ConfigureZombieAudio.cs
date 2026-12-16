using UnityEngine;
using UnityEditor;
using System;
using System.Linq;

public static class ConfigureZombieAudio
{
    const string AudioPath = "Assets/Audio/Audio/SFX/";

    [MenuItem("Tools/ZombieShooter/Configure All Zombie Audio")]
    public static void ConfigureAll()
    {
        Configure("SlowZombie", 0.9f, false);
        Configure("RunnerZombie", 1.1f, false);
        Configure("BulkyZombie", 0.75f, false);
        Configure("BossZombie", 0.8f, true);

        AssetDatabase.SaveAssets();
        Debug.Log("Zombie audio configuration finished.");
    }

    static void Configure(string name, float pitch, bool boss)
    {
        string path = "Assets/Prefabs/Enemies/" + name + ".prefab";

        GameObject root = PrefabUtility.LoadPrefabContents(path);

        try
        {
            AudioSource source = root.GetComponent<AudioSource>();

            if (source == null)
                source = root.AddComponent<AudioSource>();

            source.playOnAwake = false;
            source.loop = false;
            source.volume = 1f;
            source.pitch = pitch;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0f;
            source.minDistance = 2f;
            source.maxDistance = 30f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;

            var audio = root.GetComponents<MonoBehaviour>()
                .FirstOrDefault(c => c != null &&
                    c.GetType().Name == "ZombieAudio");

            if (audio == null)
            {
                var type = TypeCache.GetTypesDerivedFrom<MonoBehaviour>()
                    .FirstOrDefault(t => t.Name == "ZombieAudio");

                if (type == null)
                    throw new Exception("ZombieAudio script not found.");

                audio = (MonoBehaviour)root.AddComponent(type);
            }

            SerializedObject data = new SerializedObject(audio);

            Assign(data, "idleSound", boss
                ? "Boss/Bruiser_EntranceRoar.wav"
                : "Zombies/Zombie_IdleGroan.wav");

            Assign(data, "attackSound", boss
                ? "Boss/Bruiser_GroundSmash.wav"
                : "Zombies/Zombie_Attack.wav");

            Assign(data, "hurtSound",
                "Zombies/Zombie_Hurt.wav");

            Assign(data, "deathSound", boss
                ? "Boss/Bruiser_Death.wav"
                : "Zombies/Zombie_Death.wav");

            Assign(data, "footstepSound", boss
                ? "Boss/Bruiser_HeavyFootsteps.wav"
                : "Player/Player_Footsteps.wav");

            data.ApplyModifiedPropertiesWithoutUndo();

            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (component == null ||
                    component.GetType().Name != "ZombieAnimator")
                    continue;

                SerializedObject animator = new SerializedObject(component);
                var reference = animator.FindProperty("zombieAudio");

                if (reference != null)
                {
                    reference.objectReferenceValue = audio;
                    animator.ApplyModifiedPropertiesWithoutUndo();
                }
                else
                {
                    Debug.LogWarning(name + ": Verify Zombie Animator audio reference.");
                }
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Debug.Log("Configured: " + name);
        }
        catch (Exception e)
        {
            Debug.LogError(name + ": " + e.Message);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void Assign(SerializedObject data, string field, string file)
    {
        var property = data.FindProperty(field);
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioPath + file);

        if (property == null || clip == null)
            throw new Exception("Missing field or clip: " + field + " / " + file);

        property.objectReferenceValue = clip;
    }
}
