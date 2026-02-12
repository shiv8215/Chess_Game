using UnityEngine;
using UnityEngine.SceneManagement;

namespace Chess.Game {
	public class MainMenu : MonoBehaviour {
		
		private const string GameModeKey = "ChessGameMode";
		private const string GameSceneName = "Chess";

		public enum GameMode {
			HumanVsHuman,
			HumanVsAI,
			AIVsAI
		}

		public void PlayHumanVsHuman () {
			PlayerPrefs.SetInt (GameModeKey, (int)GameMode.HumanVsHuman);
			PlayerPrefs.Save ();
			SceneManager.LoadScene (GameSceneName);
		}

	public void PlayHumanVsAI () {
		PlayerPrefs.SetInt (GameModeKey, (int)GameMode.HumanVsAI);
		PlayerPrefs.SetInt ("HumanPlaysWhite", 1); // Default: human plays white
		PlayerPrefs.Save ();
		SceneManager.LoadScene (GameSceneName);
	}

	public void PlayWhite () {
		PlayerPrefs.SetInt (GameModeKey, (int)GameMode.HumanVsAI);
		PlayerPrefs.SetInt ("HumanPlaysWhite", 1);
		PlayerPrefs.Save ();
		SceneManager.LoadScene (GameSceneName);
	}

	public void PlayBlack () {
		PlayerPrefs.SetInt (GameModeKey, (int)GameMode.HumanVsAI);
		PlayerPrefs.SetInt ("HumanPlaysWhite", 0);
		PlayerPrefs.Save ();
		SceneManager.LoadScene (GameSceneName);
	}

		public void PlayAIVsAI () {
			PlayerPrefs.SetInt (GameModeKey, (int)GameMode.AIVsAI);
			PlayerPrefs.Save ();
			SceneManager.LoadScene (GameSceneName);
		}

		public void ExportGame () {
			// Export functionality is available during gameplay in Chess scene
			// This is a placeholder for menu - export is typically done during gameplay
			Debug.Log ("Export functionality is available during gameplay");
		}

		public void QuitGame () {
			#if UNITY_EDITOR
				UnityEditor.EditorApplication.isPlaying = false;
			#else
				Application.Quit ();
			#endif
		}
	}
}

