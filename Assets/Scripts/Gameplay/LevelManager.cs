using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Coordinates level loading, scene transitions, and victory progression.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        public event Action<string> OnLevelLoading;
        public event Action OnVictory;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        /// <summary>
        /// Loads the specified scene by name. If 'Victory', signals victory completion.
        /// </summary>
        public void LoadNextLevel(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogWarning("[LevelManager] Attempted to load null or empty scene name.");
                return;
            }

            Debug.Log($"[LevelManager] Transitioning to scene: {sceneName}");
            OnLevelLoading?.Invoke(sceneName);

            if (sceneName.Equals("Victory", StringComparison.OrdinalIgnoreCase))
            {
                OnVictory?.Invoke();
                return;
            }

            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// Reloads the currently active scene.
        /// </summary>
        public void RestartCurrentLevel()
        {
            string currentScene = SceneManager.GetActiveScene().name;
            Debug.Log($"[LevelManager] Restarting level: {currentScene}");
            SceneManager.LoadScene(currentScene);
        }
    }
}

