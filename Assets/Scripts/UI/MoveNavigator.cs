using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Chess;

namespace Chess.Game {
	public class MoveNavigator : MonoBehaviour {

		public BoardUI boardUI;
		public TMP_Text moveNumberText;
		public UnityEngine.UI.Button previousButton;
		public UnityEngine.UI.Button nextButton;
		public UnityEngine.UI.Button firstButton;
		public UnityEngine.UI.Button lastButton;

		private List<Move> allMoves;
		private Board replayBoard;
		private int currentMoveIndex; // -1 = before first move (start position), 0+ = after that move number
		private bool isNavigating; // Prevents adding new moves while navigating

		void Awake () {
			allMoves = new List<Move> ();
			replayBoard = new Board ();
			currentMoveIndex = -1;
			isNavigating = false;
		}

		public void Initialize (Board initialBoard) {
			allMoves.Clear ();
			// Copy board by loading its FEN position
			string fen = FenUtility.CurrentFen (initialBoard);
			replayBoard.LoadPosition (fen);
			currentMoveIndex = -1;
			UpdateButtons ();
			UpdateDisplay ();
		}

		public void AddMove (Move move) {
			if (!isNavigating) {
				allMoves.Add (move);
				currentMoveIndex = allMoves.Count - 1;
				// Rebuild replay board from start and replay all moves to ensure it's correct
				replayBoard.LoadStartPosition ();
				for (int i = 0; i < allMoves.Count; i++) {
					replayBoard.MakeMove (allMoves[i], inSearch: true);
				}
				UpdateButtons ();
				UpdateDisplay ();
			}
		}

		public void SetMoves (List<Move> moves, Board currentBoard) {
			allMoves.Clear ();
			allMoves.AddRange (moves);
			// Copy current board position to replay board
			string fen = FenUtility.CurrentFen (currentBoard);
			replayBoard.LoadPosition (fen);
			currentMoveIndex = allMoves.Count - 1;
			UpdateButtons ();
			UpdateDisplay ();
		}

		public void GoToFirstMove () {
			isNavigating = true;
			replayBoard.LoadStartPosition ();
			currentMoveIndex = -1;
			UpdateBoardDisplay ();
			UpdateButtons ();
			UpdateDisplay ();
		}

		public void GoToPreviousMove () {
			if (currentMoveIndex >= 0) {
				isNavigating = true;
				// Undo the current move - use inSearch=true since we're just replaying
				Move moveToUndo = allMoves[currentMoveIndex];
				replayBoard.UnmakeMove (moveToUndo, inSearch: true);
				currentMoveIndex--;
				UpdateBoardDisplay ();
				UpdateButtons ();
				UpdateDisplay ();
			}
		}

		public void GoToNextMove () {
			if (currentMoveIndex < allMoves.Count - 1) {
				isNavigating = true;
				currentMoveIndex++;
				Move moveToMake = allMoves[currentMoveIndex];
				replayBoard.MakeMove (moveToMake, inSearch: true);
				UpdateBoardDisplay ();
				UpdateButtons ();
				UpdateDisplay ();
			}
		}

		public void GoToLastMove () {
			replayBoard.LoadStartPosition ();
			currentMoveIndex = -1;
			// Replay all moves - use inSearch=true since we're just replaying
			for (int i = 0; i < allMoves.Count; i++) {
				replayBoard.MakeMove (allMoves[i], inSearch: true);
				currentMoveIndex = i;
			}
			// When at last move, we're at the current position, so stop navigating
			isNavigating = false;
			UpdateBoardDisplay ();
			UpdateButtons ();
			UpdateDisplay ();
		}

		void UpdateBoardDisplay () {
			if (boardUI != null) {
				boardUI.UpdatePosition (replayBoard);
				boardUI.ResetSquareColours (false);
			}
		}

		void UpdateButtons () {
			if (previousButton != null) {
				previousButton.interactable = currentMoveIndex >= 0;
			}
			if (nextButton != null) {
				nextButton.interactable = currentMoveIndex < allMoves.Count - 1;
			}
			if (firstButton != null) {
				firstButton.interactable = currentMoveIndex >= 0;
			}
			if (lastButton != null) {
				lastButton.interactable = currentMoveIndex < allMoves.Count - 1;
			}
		}

		void UpdateDisplay () {
			if (moveNumberText != null) {
				if (currentMoveIndex < 0) {
					moveNumberText.text = "Start Position";
				} else {
					int moveNumber = (currentMoveIndex / 2) + 1;
					bool isWhiteMove = (currentMoveIndex % 2 == 0);
					if (isWhiteMove) {
						moveNumberText.text = $"Move {moveNumber} (White)";
					} else {
						moveNumberText.text = $"Move {moveNumber} (Black)";
					}
				}
			}
		}

		public void StopNavigating () {
			isNavigating = false;
		}

		public bool IsNavigating () {
			return isNavigating;
		}
	}
}

