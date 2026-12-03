using System;
using UnityEngine;

namespace GravitySwitch.Gameplay
{
    public struct LevelMetadata
    {
        public int LevelNumber;
        public int ChapterNumber;
        public string ChapterName;
        public string LevelTitle;
        public string SceneName;
        public string Description;
    }

    /// <summary>
    /// Manages persistent 30-level unlocking across 6 chapters, completion tracking,
    /// star ratings, and Energy Blaster weapon unlock state.
    /// Persists data across game sessions via PlayerPrefs while preserving existing save keys.
    /// </summary>
    public class LevelProgressManager : MonoBehaviour
    {
        private static LevelProgressManager instance;
        public static LevelProgressManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<LevelProgressManager>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("LevelProgressManager");
                        instance = go.AddComponent<LevelProgressManager>();
                    }
                }
                return instance;
            }
        }

        public const int MaxLevels = 30;
        public const int MaxChapters = 6;
        public const int LevelsPerChapter = 5;

        private const string PrefKeyUnlockedPrefix = "GS_LEVEL_UNLOCKED_";
        private const string PrefKeyCompletedPrefix = "GS_LEVEL_COMPLETED_";
        private const string PrefKeyStarsPrefix = "GS_LEVEL_STARS_";
        private const string PrefKeyBlasterUnlocked = "GS_WEAPON_BLASTER_UNLOCKED";

        public static event Action OnProgressChanged;

        private static readonly string[] ChapterNames = new string[]
        {
            "CHAPTER 1 — AWAKENING",
            "CHAPTER 2 — SECURITY BREACH",
            "CHAPTER 3 — REACTOR CRISIS",
            "CHAPTER 4 — LOST LABORATORY",
            "CHAPTER 5 — STATION COLLAPSE",
            "CHAPTER 6 — FINAL ESCAPE"
        };

        private static readonly string[] LevelTitles = new string[]
        {
            // Chapter 1: Awakening (1-5)
            "First Steps", "Upside Down", "Four Directions", "Laser Corridor", "First Contact",
            // Chapter 2: Security Breach (6-10)
            "Drone Patrol", "Electric Factory", "Turret Defense", "Locked Sector", "Security Guardian",
            // Chapter 3: Reactor Crisis (11-15)
            "Gravity Mines", "Meltdown", "Shield Units", "Energy Maze", "Reactor Sentinel",
            // Chapter 4: Lost Laboratory (16-20)
            "Specimen Escape", "Magnetic Fields", "Invisible Threat", "Containment Breach", "Experiment X",
            // Chapter 5: Station Collapse (21-25)
            "Falling Debris", "Deadly Passage", "Gravity Distortion", "Escape Countdown", "Defense Core",
            // Chapter 6: Final Escape (26-30)
            "Last Transmission", "Zero Gravity", "Final Gauntlet", "Escape Pod Access", "NOVA-07 Overlord"
        };

        private static readonly string[] LevelDescriptions = new string[]
        {
            // Chapter 1
            "Movement and jumping tutorial inside the awakening bay.",
            "Floor and ceiling binary gravity inversion puzzle.",
            "Four-direction cardinal gravity traversal tutorial (Q/E/SPACE).",
            "Navigate deadly laser barriers and high-voltage electric traps.",
            "Unlock the Energy Blaster and defeat the blocking Patrol Robot.",
            // Chapter 2
            "Evade and engage flying Security Drones patrolling the upper deck.",
            "Synchronize jumps across moving platforms over electric factory pits.",
            "Use gravity walls to flank and destroy stationary Auto Turrets.",
            "Retrieve the security keycard to unseal the locked sector bulkhead.",
            "BOSS 01: Defeat the armored Security Guardian by targeting its weak core.",
            // Chapter 3
            "Navigate attraction and repulsion fields around volatile Gravity Mines.",
            "Cross collapsing meltdown platforms before thermal structural failure.",
            "Outmaneuver frontal-armored Shield Robots using ceiling and wall angles.",
            "Activate multi-switch energy circuits to unlock the reactor maze doors.",
            "BOSS 02: Destroy the Reactor Sentinel amidst laser sweeps and drones.",
            // Chapter 4
            "Survive fast-moving Experimental Creatures escaped from cryo-pods.",
            "Traverse automatic Magnetic Field zones that force directional gravity shifts.",
            "Detect and eliminate cloaked Camouflage Enemies before they strike.",
            "Repel containment breach enemy waves to unseal the quarantine airlock.",
            "BOSS 03: Triumph over Experiment X and its shifting gravity assault.",
            // Chapter 5
            "Dodge falling station debris and structural hull collapses.",
            "Thread a deadly gauntlet combining timed lasers, spikes, and turrets.",
            "Master unstable gravity distortion chambers along the fractured spine.",
            "Race against the evacuation countdown timer to reach the blast doors.",
            "BOSS 04: Dismantle the multi-phase stationary Defense Core.",
            // Chapter 6
            "Restore communication terminal uplinks under heavy robotic guard.",
            "Navigate controlled Zero-Gravity vacuum chambers with thruster momentum.",
            "Conquer the ultimate test of 4-way gravity, combat, and puzzle locks.",
            "Solve the final multi-lock access puzzle to prime the orbital escape pod.",
            "FINAL BOSS: Defeat the 3-phase NOVA-07 Overlord and launch to safety."
        };

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureLevelOneUnlocked();
        }

        private static void EnsureLevelOneUnlocked()
        {
            if (PlayerPrefs.GetInt(PrefKeyUnlockedPrefix + "1", 1) != 1)
            {
                PlayerPrefs.SetInt(PrefKeyUnlockedPrefix + "1", 1);
                PlayerPrefs.Save();
            }
        }

        public static LevelMetadata GetLevelMetadata(int levelNumber)
        {
            int clamped = Mathf.Clamp(levelNumber, 1, MaxLevels);
            int idx = clamped - 1;
            int chapterIdx = idx / LevelsPerChapter;

            return new LevelMetadata
            {
                LevelNumber = clamped,
                ChapterNumber = chapterIdx + 1,
                ChapterName = ChapterNames[chapterIdx],
                LevelTitle = LevelTitles[idx],
                SceneName = GetSceneNameForLevel(clamped),
                Description = LevelDescriptions[idx]
            };
        }

        public static string GetChapterTitle(int chapterNumber)
        {
            int idx = Mathf.Clamp(chapterNumber, 1, MaxChapters) - 1;
            return ChapterNames[idx];
        }

        public static string GetLevelTitle(int levelNumber)
        {
            int idx = Mathf.Clamp(levelNumber, 1, MaxLevels) - 1;
            return LevelTitles[idx];
        }

        public static string GetLevelDescription(int levelNumber)
        {
            int idx = Mathf.Clamp(levelNumber, 1, MaxLevels) - 1;
            return LevelDescriptions[idx];
        }

        public static bool IsBossLevel(int levelNumber)
        {
            return levelNumber == 10 || levelNumber == 15 || levelNumber == 20 || levelNumber == 25 || levelNumber == 30;
        }

        public static bool IsWeaponUnlockedForLevel(int levelNumber)
        {
            // Weapon is strictly locked in Levels 1-4 until obtained in Level 5
            if (levelNumber < 5) return false;
            if (levelNumber > 5) return true;
            return PlayerPrefs.GetInt(PrefKeyBlasterUnlocked, 0) == 1;
        }

        public static void UnlockBlasterWeapon()
        {
            PlayerPrefs.SetInt(PrefKeyBlasterUnlocked, 1);
            PlayerPrefs.Save();
        }

        public static bool IsLevelUnlocked(int levelNumber)
        {
            if (levelNumber <= 1) return true;
            if (levelNumber > MaxLevels) return false;

            if (PlayerPrefs.GetInt(PrefKeyUnlockedPrefix + levelNumber, 0) == 1)
            {
                return true;
            }

            return IsLevelCompleted(levelNumber - 1);
        }

        public static bool IsLevelCompleted(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > MaxLevels) return false;
            return PlayerPrefs.GetInt(PrefKeyCompletedPrefix + levelNumber, 0) == 1;
        }

        public static int GetStars(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > MaxLevels) return 0;
            return PlayerPrefs.GetInt(PrefKeyStarsPrefix + levelNumber, 0);
        }

        public static void CompleteLevel(int levelNumber, int stars = 3)
        {
            if (levelNumber < 1 || levelNumber > MaxLevels) return;

            PlayerPrefs.SetInt(PrefKeyCompletedPrefix + levelNumber, 1);
            if (levelNumber >= 5)
            {
                PlayerPrefs.SetInt(PrefKeyBlasterUnlocked, 1);
            }

            int currentStars = PlayerPrefs.GetInt(PrefKeyStarsPrefix + levelNumber, 0);
            if (stars > currentStars)
            {
                PlayerPrefs.SetInt(PrefKeyStarsPrefix + levelNumber, Mathf.Clamp(stars, 1, 3));
            }

            int nextLevel = levelNumber + 1;
            if (nextLevel <= MaxLevels)
            {
                PlayerPrefs.SetInt(PrefKeyUnlockedPrefix + nextLevel, 1);
            }

            PlayerPrefs.Save();
            Debug.Log($"[LevelProgressManager] Level {levelNumber:D2} ({GetLevelTitle(levelNumber)}) completed with {stars} stars! Next level: {nextLevel:D2}");
            OnProgressChanged?.Invoke();
        }

        public static void CompleteLevelFromScene(string sceneName, int stars = 3)
        {
            int levelNum = GetLevelIndexFromSceneName(sceneName);
            if (levelNum > 0)
            {
                CompleteLevel(levelNum, stars);
            }
        }

        public static int GetHighestUnlockedLevel()
        {
            for (int i = MaxLevels; i >= 1; i--)
            {
                if (IsLevelUnlocked(i))
                {
                    return i;
                }
            }
            return 1;
        }

        public static string GetSceneNameForLevel(int levelNumber)
        {
            int clamped = Mathf.Clamp(levelNumber, 1, MaxLevels);
            return $"Level{clamped:D2}";
        }

        public static string GetNextSceneForLevel(int levelNumber)
        {
            if (levelNumber >= MaxLevels) return "Victory";
            return GetSceneNameForLevel(levelNumber + 1);
        }

        public static int GetLevelIndexFromSceneName(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return -1;

            // Parse any "LevelXX..." pattern (e.g. "Level01", "Level01_Training", "Level15", "Level30")
            if (sceneName.StartsWith("Level", StringComparison.OrdinalIgnoreCase) && sceneName.Length >= 7)
            {
                string numPart = sceneName.Substring(5, 2);
                if (int.TryParse(numPart, out int parsed) && parsed >= 1 && parsed <= MaxLevels)
                {
                    return parsed;
                }
            }
            return -1;
        }

        public static void ResetProgress()
        {
            for (int i = 1; i <= MaxLevels; i++)
            {
                PlayerPrefs.DeleteKey(PrefKeyUnlockedPrefix + i);
                PlayerPrefs.DeleteKey(PrefKeyCompletedPrefix + i);
                PlayerPrefs.DeleteKey(PrefKeyStarsPrefix + i);
            }
            PlayerPrefs.DeleteKey(PrefKeyBlasterUnlocked);
            PlayerPrefs.SetInt(PrefKeyUnlockedPrefix + "1", 1);
            PlayerPrefs.Save();
            Debug.Log("[LevelProgressManager] Progress reset across all 30 levels: Only Level 1 unlocked.");
            OnProgressChanged?.Invoke();
        }
    }
}
