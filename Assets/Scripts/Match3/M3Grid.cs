using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Match3
{
    public class M3Grid : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int xDim;
        [SerializeField] private int yDim;
        [SerializeField] private float fillTime;
        [SerializeField] private float refillTime;
        
        [Space]
        [Header("References")]
        [SerializeField] private M3PiecePrefab[] piecePrefabsArray;
        [SerializeField] private GameObject backgroundPrefab;
        [SerializeField] private M3LevelBase m3LevelBase;
        [SerializeField] private Transform bgParentTransform;
        [SerializeField] private Transform tileParentTransform;
        
        [Space]
        [Header("TEMPORARY")]
        [SerializeField] private bool gameOver;
        
        public static bool IsFilling { get; private set; }

        private Dictionary<M3PieceType, GameObject> _piecePrefabDict = new();
        private M3GamePiece[,] _pieces;
        private M3GamePiece _pressedPiece;
        private M3GamePiece _enteredPiece;
        
        private void Awake()
        {
            _piecePrefabDict.Clear();
            _piecePrefabDict = piecePrefabsArray.ToDictionary(a => a.type, a => a.prefab);
            _pieces = new M3GamePiece[xDim, yDim];
            
            CreateGridBackGround();
            CreateEmptyCells();
            StartCoroutine(FillGrid());

            Unsubscribe();
            Subscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            m3LevelBase.OnGameOver += SetGameOver;
        }

        private void Unsubscribe()
        {
            m3LevelBase.OnGameOver -= SetGameOver;
        }

        private void CreateGridBackGround()
        {
            for (var x = 0; x < xDim; x++)
            {
                for (var y = 0; y < yDim; y++)
                    Instantiate(backgroundPrefab, GetWorldPosition(x, y), Quaternion.identity, bgParentTransform);
            }
        }

        private void CreateEmptyCells()
        {
            for (var x = 0; x < xDim; x++)
            {
                for (var y = 0; y < yDim; y++)
                {
                    if (_pieces[x, y] != null) continue;
                    SpawnNewPiece(x, y, M3PieceType.Empty);
                }
            }
        }

        private void SetGameOver()
        {
            gameOver = true;
        }

        private IEnumerator FillGrid()
        {
            var needsRefill = true;
            IsFilling = true;
            while(needsRefill)
            {
                do
                {
                    yield return new WaitForSeconds(fillTime);
                }while(FillStep());

                needsRefill = ClearAllValidMatches();
                if(needsRefill)
                    yield return new WaitForSeconds(refillTime);
            }

            IsFilling = false;
        }

        private bool FillStep()
        {
            var movedPiece = false;
            
            // We're looking for pieces we can move down and the bottom row can not be moved down
            for (var y = yDim - 2; y >= 0; y--)
            {
                // Going from bottom to top (ignoring the bottom row)
                for (var x = 0; x < xDim; x++)
                {
                    var piece = _pieces[x, y];

                    if (!piece.IsMovable) continue;
                    var pieceBelow = _pieces[x, y + 1];

                    if (pieceBelow.Type != M3PieceType.Empty) continue;
                    Destroy(pieceBelow.gameObject);
                    piece.M3MovableComponent.Move(x, y + 1, fillTime);
                    _pieces[x, y + 1] = piece;
                    SpawnNewPiece(x, y, M3PieceType.Empty);
                    movedPiece = true;
                }
            }

            for (var x = 0; x < xDim; x++)
            {
                var pieceBelow = _pieces[x, 0];
                if (pieceBelow.Type != M3PieceType.Empty) continue;
                Destroy(pieceBelow.gameObject);
                var newPiece = Instantiate(_piecePrefabDict[M3PieceType.Normal], GetWorldPosition(x, -3), Quaternion.identity, tileParentTransform);
                _pieces[x, 0] = newPiece.GetComponent<M3GamePiece>();
                _pieces[x, 0].Init(x, -1, this, M3PieceType.Normal);
                _pieces[x, 0].M3MovableComponent.Move(x, 0, fillTime);
                _pieces[x, 0].M3ColorComponent.SetColor((M3ColorType) Random.Range(1, 6));
                movedPiece = true;
            }
            return movedPiece;
        }

        public Vector2 GetWorldPosition(int x, int y)
        {
            var position = (Vector2)transform.position;
            position = new Vector2(position.x- xDim / 2.0f + x, position.y + yDim / 2.0f - y);
            return position; 
        }
        
        private void SpawnNewPiece(int x, int y, M3PieceType type)
        {
            var newPiece = Instantiate(_piecePrefabDict[type], GetWorldPosition(x, y), Quaternion.identity, tileParentTransform);
            _pieces[x, y] = newPiece.GetComponent<M3GamePiece>();
            _pieces[x, y].Init(x, y, this, type);
        }

        private static bool IsAdjacent(M3GamePiece piece1, M3GamePiece piece2)
        {
            return piece1.X == piece2.X && Mathf.Abs(piece1.Y - piece2.Y) == 1 ||
                   piece1.Y == piece2.Y && Mathf.Abs(piece1.X - piece2.X) == 1;
        }

        private void SwapPieces(M3GamePiece piece1, M3GamePiece piece2)
        {
            if (gameOver)
                return;

            if (!piece1.IsMovable || !piece2.IsMovable) return;
            _pieces[piece1.X, piece1.Y] = piece2;
            _pieces[piece2.X, piece2.Y] = piece1;

            if (GetMatch(piece1, piece2.X, piece2.Y) == null && GetMatch(piece2, piece1.X, piece1.Y) == null)
            {
                _pieces[piece1.X, piece1.Y] = piece1;
                _pieces[piece2.X, piece2.Y] = piece2;
            }
            else
            {
                var piece1X = piece1.X;
                var piece1Y = piece1.Y;

                piece1.M3MovableComponent.Move(piece2.X, piece2.Y, fillTime);
                piece2.M3MovableComponent.Move(piece1X, piece1Y, fillTime);

                ClearAllValidMatches();
                _pressedPiece = null;
                _enteredPiece = null;
                StartCoroutine(FillGrid());
                m3LevelBase.OnMove();
            }
        }
        
        private List<M3GamePiece> GetMatch(M3GamePiece piece, int newX, int newY)
        {
            if (!piece.IsColored) return null;
            var color = piece.M3ColorComponent.Color;
            var horizontalPieces = new List<M3GamePiece>();
            var verticalPieces = new List<M3GamePiece>();
            var matchingPieces = new List<M3GamePiece>();

            // Checking horizontally
            horizontalPieces.Add(piece);
            
            for (var dir = 0; dir <= 1; dir++)
            {
                for (var xOffset = 1; xOffset < xDim; xOffset++)
                {
                    var x = dir == 0 ? newX - xOffset : newX + xOffset;
                    if (x < 0 || x >= xDim) break;
                    if (!_pieces[x, newY].IsColored || _pieces[x, newY].M3ColorComponent.Color != color) break;
                    horizontalPieces.Add(_pieces[x, newY]);
                }
            }

            if (horizontalPieces.Count >= 3) 
                matchingPieces.AddRange(horizontalPieces);
            
            if (matchingPieces.Count >= 3)
                return matchingPieces;

            //Checking vertically
            verticalPieces.Add(piece);
            for (var dir = 0; dir <= 1; dir++)
            {
                for (var yOffset = 1; yOffset < yDim; yOffset++)
                {
                    var y = dir == 0 ? newY - yOffset : newY + yOffset;
                    if (y < 0 || y >= yDim) break;
                    if (!_pieces[newX, y].IsColored || _pieces[newX, y].M3ColorComponent.Color != color) break;
                    verticalPieces.Add(_pieces[newX, y]);
                }
            }
            
            if (verticalPieces.Count >= 3) 
                matchingPieces.AddRange(verticalPieces);
            
            return matchingPieces.Count >= 3 ? matchingPieces : null;
        }

        private bool ClearAllValidMatches()
        {
            var needsRefill = false;
            for (var y = 0; y < yDim; y++)
            {
                for (var x = 0; x < xDim; x++)
                {
                    if (!_pieces[x, y].IsClearable) continue;
                    var match = GetMatch(_pieces[x, y], x, y);
                    if (match == null) continue;
                    foreach (var t in match)
                    {
                        if (!ClearPiece(t.X, t.Y)) continue;
                        needsRefill = true;
                    }
                }
            }
            return needsRefill;
        }

        private bool ClearPiece(int x, int y)
        {
            if (!_pieces[x, y].IsClearable || _pieces[x, y].M3ClearableComponent.IsCleared) 
                return false;
            _pieces[x, y].M3ClearableComponent.Clear();
            M3LevelBase.OnPieceCleared(_pieces[x,y]);
            SpawnNewPiece(x, y, M3PieceType.Empty);
            return true;
        }

        public void PressPiece(M3GamePiece piece)
        {
            _pressedPiece = piece;
        }

        public void EnterPiece(M3GamePiece piece)
        {
            _enteredPiece = piece;
        }

        public void ReleasePiece()
        {
            if(IsAdjacent(_pressedPiece, _enteredPiece)) 
                SwapPieces(_pressedPiece, _enteredPiece);
        }
    }
}