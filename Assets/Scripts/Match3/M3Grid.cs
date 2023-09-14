using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Match3
{
    public class M3Grid : MonoBehaviour
    {
        private const int XDim = 5;
        private const int YDim = 7;
        
        [Header("Settings")] 
        [SerializeField] private float fillTime;
        [SerializeField] private float refillTime;
        [SerializeField] private int movesLimit;

        [Space] [Header("References")] [SerializeField]
        private M3PiecePrefab[] piecePrefabsArray;

        [SerializeField] private GameObject backgroundPrefab;
        [SerializeField] private Transform bgParentTransform;
        [SerializeField] private Transform tileParentTransform;

        [Space] [Header("TEMPORARY")] [SerializeField]
        private bool gameOver;

        public static bool IsFilling { get; private set; }
        public static Action<int> OnGameOver;
        public static Action<int> OnMovesCountChanged;

        private Dictionary<M3PieceType, GameObject> _piecePrefabDict = new();
        private M3GamePiece[,] _pieces;
        private M3GamePiece _pressedPiece;
        private M3GamePiece _enteredPiece;
        private bool _collectibleSpawned;
        private bool _notInitGrid;

        private enum CardinalDirection
        {
            E,
            W,
            N,
            S
        }


        private void Awake()
        {
            _piecePrefabDict.Clear();
            _piecePrefabDict = piecePrefabsArray.ToDictionary(a => a.type, a => a.prefab);
            _pieces = new M3GamePiece[XDim, YDim];

            CreateGridBackGround();
            CreateEmptyCells();
            StartCoroutine(FillGrid());

        }

        private void Start()
        {
            OnMovesCountChanged?.Invoke(movesLimit);
        }

        private void CreateGridBackGround()
        {
            for (var x = 0; x < XDim; x++)
            {
                for (var y = 0; y < YDim; y++)
                    Instantiate(backgroundPrefab, GetWorldPosition(x, y), Quaternion.identity, bgParentTransform);
            }
        }

        private void CreateEmptyCells()
        {
            for (var x = 0; x < XDim; x++)
            {
                for (var y = 0; y < YDim; y++)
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
            while (needsRefill)
            {
                do
                {
                    yield return new WaitForSeconds(fillTime);
                } while (FillStep());

                needsRefill = ClearAllValidMatches();
                if (needsRefill) yield return new WaitForSeconds(refillTime);
            }

            IsFilling = false;
            if (!FindAnyMatches())
            {
                Debug.LogError("No Matches");
                OnGameOver?.Invoke(0);
            }
        }

        private bool FillStep()
        {
            var movedPiece = false;

            //Looking for pieces we can move down and the bottom row can not be moved down
            for (var y = YDim - 2; y >= 0; y--)
            {
                // Going from bottom to top (ignoring the bottom row)
                for (var x = 0; x < XDim; x++)
                {
                    var piece = _pieces[x, y];
                    if (!piece.IsMovable) continue;

                    var pieceBelow = _pieces[x, y + 1];
                    if (pieceBelow.Type != M3PieceType.Empty) continue;
                    Destroy(pieceBelow.gameObject);
                    _pieces[x, y + 1] = piece;
                    piece.M3MovableComponent.Move(x, y + 1, fillTime);
                    SpawnNewPiece(x, y, M3PieceType.Empty);
                    movedPiece = true;
                }
            }

            for (var x = 0; x < XDim; x++)
            {
                var pieceBelow = _pieces[x, 0];
                if (pieceBelow.Type != M3PieceType.Empty) continue;
                Destroy(pieceBelow.gameObject);
                GameObject newPiece;
                var canSpawnCollectible = Random.Range(0f, 1f);
                if (canSpawnCollectible >= 0.74f && !_collectibleSpawned && _notInitGrid)
                {
                    _collectibleSpawned = true;
                    newPiece = Instantiate(_piecePrefabDict[M3PieceType.Collectible], GetWorldPosition(x, -3),
                        Quaternion.identity, tileParentTransform);
                    _pieces[x, 0] = newPiece.GetComponent<M3GamePiece>();
                    _pieces[x, 0].Init(x, -1, this, M3PieceType.Collectible);
                }
                else
                {
                    newPiece = Instantiate(_piecePrefabDict[M3PieceType.Normal], GetWorldPosition(x, -3),
                        Quaternion.identity, tileParentTransform);
                    _pieces[x, 0] = newPiece.GetComponent<M3GamePiece>();
                    _pieces[x, 0].Init(x, -1, this, M3PieceType.Normal);
                    _pieces[x, 0].M3ColorComponent.SetColor((M3ColorType) Random.Range(1, 6));
                }
                _pieces[x, 0].M3MovableComponent.Move(x, 0, fillTime);
                movedPiece = true;
            }

            return movedPiece;
        }

        private void SpawnNewPiece(int x, int y, M3PieceType type)
        {
            var newPiece = Instantiate(_piecePrefabDict[type], GetWorldPosition(x, y), Quaternion.identity,
                tileParentTransform);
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

            if (GetMatch(piece1, piece2.X, piece2.Y) == null && GetMatch(piece2, piece1.X, piece1.Y) == null && (!piece1.IsCollectible || !piece2.IsCollectible))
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
                movesLimit--;
                OnMovesCountChanged?.Invoke(movesLimit);
                if (movesLimit > 0) return;
                SetGameOver();
                OnGameOver?.Invoke(0);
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
                for (var xOffset = 1; xOffset < XDim; xOffset++)
                {
                    var x = dir == 0 ? newX - xOffset : newX + xOffset;
                    if (x is < 0 or >= XDim) break;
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
                for (var yOffset = 1; yOffset < YDim; yOffset++)
                {
                    var y = dir == 0 ? newY - yOffset : newY + yOffset;
                    if (y is < 0 or >= YDim) break;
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
            for (var y = 0; y < YDim; y++)
            {
                for (var x = 0; x < XDim; x++)
                {
                    if (!_pieces[x, y].IsClearable) continue;
                    if (_pieces[x, y].IsCollectible)
                    {
                        if (y != YDim - 1) continue;
                        ClearPiece(x, y);
                        needsRefill = true;
                    }
                    else
                    {
                        var match = GetMatch(_pieces[x, y], x, y);
                        if (match == null) continue;
                        //ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
                        foreach (var t in match)
                        {
                            if (!ClearPiece(t.X, t.Y)) continue;
                            needsRefill = true;
                            _notInitGrid = true;
                        }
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
            OnM3GamePieceCleared(_pieces[x, y]);
            SpawnNewPiece(x, y, M3PieceType.Empty);
            return true;
        }

        private bool FindAnyMatches()
        {
            int count;
            for (var i = 0; i < YDim; i++)
            {
                count = GetAllPossibleMatches(new Vector2(0, i), CardinalDirection.E, XDim);
                if (count > 0)
                    return true;
            }

            for (var i = 0; i < XDim; i++)
            {
                count = GetAllPossibleMatches(new Vector2(i, 0), CardinalDirection.N, YDim);
                if (count > 0)
                    return true;
            }

            return false;
        }

        private int GetAllPossibleMatches(Vector2 coords, CardinalDirection cardinalDirection, int size)
        {
            var checkCell = _pieces[(int) coords.x, (int) coords.y];
            var matchLength = 0;
            var length = 0;
            for (var i = 0; i < size; i++)
            {
                var workingCoords = coords;
                switch (cardinalDirection)
                {
                    case CardinalDirection.E:
                        workingCoords.x += i;
                        break;
                    case CardinalDirection.W:
                        workingCoords.x -= i;
                        break;
                    case CardinalDirection.N:
                        workingCoords.y += i;
                        break;
                    case CardinalDirection.S:
                        workingCoords.y -= i;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(cardinalDirection), cardinalDirection, null);
                }

                var x = (int)workingCoords.x;
                var y = (int)workingCoords.y;
                if (!_pieces[x, y].IsClearable) continue;
                var cell = _pieces[x, y];
                if (checkCell != null)
                {
                    if(checkCell.IsColored && cell.IsColored && checkCell.M3ColorComponent.Color == cell.M3ColorComponent.Color)
                    {
                        matchLength++;
                        continue;
                    }
                }
                else
                {
                    checkCell = cell;
                    matchLength++;
                    continue;
                }

                if (matchLength >= 3)
                    length++;
                checkCell = null;
            }
            return length;
        }
        
        private void OnM3GamePieceCleared(M3GamePiece m3GamePiece)
        {
            switch (m3GamePiece.Type)
            {
                case M3PieceType.Empty:
                    break;
                case M3PieceType.Normal:
                    break;
                case M3PieceType.Collectible:
                    OnGameOver?.Invoke(1);
                    SetGameOver();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public Vector2 GetWorldPosition(int x, int y)
        {
            var position = (Vector2) transform.position;
            position = new Vector2((position.x - 2.5f) + x, (position.y + 3.5f) - y);
            return position;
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
            if (IsAdjacent(_pressedPiece, _enteredPiece))
                SwapPieces(_pressedPiece, _enteredPiece);
        }
    }
}