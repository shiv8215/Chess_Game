using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;
using Chess;

namespace Chess.Game {
	public class MoveHistoryUI : MonoBehaviour {

		public TMP_Text moveHistoryText;
		private List<Move> moves;
		private Board tempBoard; // Used for generating move notation

		void Awake () {
			moves = new List<Move> ();
			tempBoard = new Board ();
		}

		public void ClearHistory () {
			moves.Clear ();
			UpdateDisplay ();
		}

		public void AddMove (Move move, Board boardBeforeMove) {
			moves.Add (move);
			UpdateDisplay ();
		}

		public void SetMoves (List<Move> gameMoves, Board currentBoard) {
			moves.Clear ();
			moves.AddRange (gameMoves);
			UpdateDisplay ();
		}

		void UpdateDisplay () {
			if (moveHistoryText == null) {
				return;
			}

			StringBuilder sb = new StringBuilder ();
			tempBoard.LoadStartPosition ();

			for (int i = 0; i < moves.Count; i++) {
				Move move = moves[i];
				
				// Get move notation using the board state before this move
				// Convert board to FEN and use PGNCreator's public method
				string fen = FenUtility.CurrentFen (tempBoard);
				string moveNotation = PGNCreator.NotationFromMove (fen, move);
				tempBoard.MakeMove (move);

				// Add move number for white moves
				if (i % 2 == 0) {
					sb.Append (((i / 2) + 1).ToString () + ". ");
				}

				sb.Append (moveNotation);
				sb.Append (" ");
			}

			moveHistoryText.text = sb.ToString ();
		}
	}
}

