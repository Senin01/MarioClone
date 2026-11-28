using UnityEngine;

namespace Platformer
{
    /// <summary>
    /// Starts the game automatically when any scene is played, so no scene setup is required.
    /// If a scene already contains a <see cref="GameManager"/>, that one is used instead.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Object.FindObjectOfType<GameManager>() != null) return;
            new GameObject("Game").AddComponent<GameManager>();
        }
    }
}
