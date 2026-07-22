using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public struct Coord
{
    public int x;
    public int y;

    public Coord(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public bool CheckCoordInBoardIndex()
    {
        if (x < 0 || x >= 15) return false;
        if (y < 0 || y >= 15) return false;

        return true;
    }
}

public enum BoardLocationStatus
{
    Blank,
    BlackStone,
    WhiteStone,
    ForbiddenMoveBlack
}

public struct Stone
{
    Coord location;
    BoardLocationStatus status;

    public Stone(Coord location, BoardLocationStatus status)
    {
        this.location = location;
        this.status = status;
    }
}

public struct ForbiddenMoveUnlockCondition
{
    public Coord forbiddenMove { get; private set; }
    public Coord unlockForbiddenMoveConditionLocation { get; private set; }
    public bool is3 { get; private set; }

    public ForbiddenMoveUnlockCondition(Coord forbiddenMove, Coord unlockForbiddenMoveConditionLocation, bool is3)
    {
        this.forbiddenMove = forbiddenMove;
        this.unlockForbiddenMoveConditionLocation = unlockForbiddenMoveConditionLocation;
        this.is3 = is3;
    }
}

public struct ForbiddenMoveUnlockCondition2
{
    public Coord forbiddenMove { get; private set; }
    public Coord unlockForbiddenMoveCondition1Location { get; private set; }
    public Coord unlockForbiddenMoveCondition2Location { get; private set; }
    public bool is3 { get; private set; }

    public ForbiddenMoveUnlockCondition2(Coord forbiddenMove, Coord unlockForbiddenMoveCondition1Location, Coord unlockForbiddenMoveCondition2Location, bool is3)
    {
        this.forbiddenMove = forbiddenMove;
        this.unlockForbiddenMoveCondition1Location = unlockForbiddenMoveCondition1Location;
        this.unlockForbiddenMoveCondition2Location = unlockForbiddenMoveCondition2Location;
        this.is3 = is3;
    }
}

public class Gomoku2 : MonoBehaviour
{
    enum Direction
    {
        RightUp = 0,
        Right,
        RightDown,
        Down,
        LeftDown,
        Left,
        LeftUp,
        Up
    }

    private Vector2 boardLocation = default;
    private readonly Vector2Int[] directions = new Vector2Int[]
    {
        new (1, 1),
        new (1, 0),
        new (1, -1),
        new (0, -1),
        new (-1, -1),
        new (-1, 0),
        new (-1, 1),
        new (0, 1),
    };

    private BoardLocationStatus[,] board = default;
    private bool isBlackTurn = true;
    private bool isGameOver = false;
    private GameObject[,] prefabOnBoardArray = new GameObject[15, 15];

    [SerializeField] private GameObject blackStonePrefab = default;
    [SerializeField] private GameObject whiteStonePrefab = default;
    [SerializeField] private GameObject forbiddenMoveBlackPrefab = default;
    [SerializeField] private GameObject opaqueWhitePrefab = default;
    [SerializeField] private GameObject opaqueBlackPrefab = default;
    private Text WinText = default;

    private GameObject opaqueWhiteObject = default;
    private GameObject opaqueBlackObject = default;

    private void Awake()
    {
        board = new BoardLocationStatus[15, 15];

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                board[i, j] = BoardLocationStatus.Blank;
            }
        }

        boardLocation = transform.position;
        InputManager.Instance.OnLMBClicked += OnLMBClicked;

        opaqueBlackObject = Instantiate(opaqueBlackPrefab);
        opaqueWhiteObject = Instantiate(opaqueWhitePrefab);

        opaqueBlackObject.SetActive(false);
        opaqueWhiteObject.SetActive(false);
        WinText = FindAnyObjectByType<Text>();
        WinText.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        InputManager.Instance.OnLMBClicked -= OnLMBClicked;
    }

    private void Update()
    {
        if (isGameOver)
        {
            HideOpaqueStone();
            return;
        }

        Vector2 mouseLocation = InputManager.Instance.MouseLocation;

        bool isMouseXOnBoard = boardLocation.x + (-7.5f) < mouseLocation.x && mouseLocation.x < boardLocation.x + 7.5f;
        bool isMouseYOnBoard = boardLocation.y + (-7.5f) < mouseLocation.y && mouseLocation.y < boardLocation.y + 7.5f;

        bool isMouseOnBoard = isMouseXOnBoard && isMouseYOnBoard;

        if (!isMouseOnBoard)
        {
            HideOpaqueStone();
            return;
        }

        Coord boardIndex = ConvertMouseLocationToBoardIndex(mouseLocation);

        if (!CanPlace(boardIndex))
        {
            HideOpaqueStone();
            return;
        }

        Vector2 boardMouseLocation = ConvertBoardIndexToUnityLocation(boardIndex);

        if (isBlackTurn)
        {
            opaqueBlackObject.SetActive(true);
            opaqueWhiteObject.SetActive(false);
            opaqueBlackObject.transform.position = boardMouseLocation;
        }
        else
        {
            opaqueWhiteObject.SetActive(true);
            opaqueBlackObject.SetActive(false);
            opaqueWhiteObject.transform.position = boardMouseLocation;
        }
    }

    private void HideOpaqueStone()
    {
        opaqueBlackObject.SetActive(false);
        opaqueWhiteObject.SetActive(false);
    }

    private void OnLMBClicked(Vector2 mouseLocation)
    {
        if (isGameOver) return;

        bool isMouseXOnBoard = boardLocation.x + (-7.5f) < mouseLocation.x && mouseLocation.x < boardLocation.x + 7.5f;
        bool isMouseYOnBoard = boardLocation.y + (-7.5f) < mouseLocation.y && mouseLocation.y < boardLocation.y + 7.5f;

        bool isMouseOnBoard = isMouseXOnBoard && isMouseYOnBoard;

        if (!isMouseOnBoard) return;

        Coord boardIndex = ConvertMouseLocationToBoardIndex(mouseLocation);

        if (!CanPlace(boardIndex)) return;

        PlaceStone(boardIndex);
    }

    private Coord ConvertMouseLocationToBoardIndex(Vector2 mouseLocation)
    {
        int x = Mathf.RoundToInt(mouseLocation.x - boardLocation.x) + 7;
        int y = Mathf.RoundToInt(mouseLocation.y - boardLocation.y) + 7;

        Debug.Log($"[Debug] ConvertMouseLocationToBoardIndex -> mouseLocation : {mouseLocation.x}, {mouseLocation.y} / 변환된 boardIndex : {x}, {y}");

        return new Coord(x, y);
    }

    private Vector2 ConvertBoardIndexToUnityLocation(Coord boardIndex)
    {
        float x = boardIndex.x + boardLocation.x - 7;
        float y = boardIndex.y + boardLocation.y - 7;

        return new Vector2(x, y);
    }

    private bool CanPlace(Coord boardIndex)
    {
        if (!boardIndex.CheckCoordInBoardIndex()) return false;

        BoardLocationStatus boardIndexStatus = board[boardIndex.x, boardIndex.y];

        if (boardIndexStatus != BoardLocationStatus.Blank)
        {
            if (!isBlackTurn && boardIndexStatus == BoardLocationStatus.ForbiddenMoveBlack)
                return true;

            return false;
        }

        return true;
    }

    private void Win()
    {
        isGameOver = true;
        HideOpaqueStone();

        if (isBlackTurn)
        {
            Debug.Log("흑 승리!");
            WinText.gameObject.SetActive(true);
            WinText.text = "흑 승리!";
            return;
        }

        WinText.gameObject.SetActive(true);
        WinText.text = "백 승리!";
        Debug.Log("백 승리!");
    }

    private void PlaceStone(Coord boardIndex)
    {
        if (!CanPlace(boardIndex)) return;

        BoardLocationStatus stoneStatus = isBlackTurn ? BoardLocationStatus.BlackStone : BoardLocationStatus.WhiteStone;
        board[boardIndex.x, boardIndex.y] = stoneStatus;

        bool isWin = CheckWin(boardIndex, stoneStatus);

        if (isWin)
        {
            ClearForbiddenMove();
            RenewBoardPrefab();
            Win();
            return;
        }

        RenewForbiddenMove();
        RenewBoardPrefab();

        isBlackTurn = !isBlackTurn;
    }

    private bool CheckWin(Coord boardIndex, BoardLocationStatus stoneStatus)
    {
        for (int i = 0; i < 4; i++)
        {
            int stoneTotal = CheckStraightLineAtDirection(boardIndex, (Direction)i, stoneStatus);

            if (stoneStatus == BoardLocationStatus.BlackStone && stoneTotal == 5)
                return true;

            if (stoneStatus == BoardLocationStatus.WhiteStone && stoneTotal >= 5)
                return true;
        }

        return false;
    }

    private void RenewBoardPrefab()
    {
        Quaternion rotation = Quaternion.identity;

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if (prefabOnBoardArray[i, j] != null)
                {
                    Destroy(prefabOnBoardArray[i, j]);
                    prefabOnBoardArray[i, j] = null;
                }

                Vector2 position = ConvertBoardIndexToUnityLocation(new Coord(i, j));

                switch (board[i, j])
                {
                    case BoardLocationStatus.BlackStone:
                        prefabOnBoardArray[i, j] = Instantiate(blackStonePrefab, position, rotation);
                        break;

                    case BoardLocationStatus.WhiteStone:
                        prefabOnBoardArray[i, j] = Instantiate(whiteStonePrefab, position, rotation);
                        break;

                    case BoardLocationStatus.ForbiddenMoveBlack:
                        prefabOnBoardArray[i, j] = Instantiate(forbiddenMoveBlackPrefab, position, rotation);
                        break;

                    default:
                        break;
                }
            }
        }
    }

    private void ClearForbiddenMove()
    {
        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if (board[i, j] == BoardLocationStatus.ForbiddenMoveBlack)
                    board[i, j] = BoardLocationStatus.Blank;
            }
        }
    }

    private void RenewForbiddenMove()
    {
        ClearForbiddenMove();

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if (board[i, j] != BoardLocationStatus.Blank) continue;

                bool isForbiddenMove = CheckForbiddenMove(new Coord(i, j));

                if (isForbiddenMove)
                    board[i, j] = BoardLocationStatus.ForbiddenMoveBlack;
            }
        }
    }

    private bool CheckForbiddenMove(Coord boardIndex)
    {
        if (!boardIndex.CheckCoordInBoardIndex()) return false;
        if (!CheckIsBlank(boardIndex)) return false;

        BoardLocationStatus previousStatus = board[boardIndex.x, boardIndex.y];
        board[boardIndex.x, boardIndex.y] = BoardLocationStatus.BlackStone;

        bool isForbiddenMove;

        if (CheckExactFive(boardIndex))
        {
            isForbiddenMove = false;
        }
        else if (CheckOverline(boardIndex))
        {
            isForbiddenMove = true;
        }
        else if (Check4Total(boardIndex) >= 2)
        {
            isForbiddenMove = true;
        }
        else
        {
            isForbiddenMove = Check3Total(boardIndex) >= 2;
        }

        board[boardIndex.x, boardIndex.y] = previousStatus;
        return isForbiddenMove;
    }

    private bool CheckExactFive(Coord boardIndex)
    {
        for (int i = 0; i < 4; i++)
        {
            int stoneTotal = CheckStraightBlackLineAtDirection(boardIndex, (Direction)i);

            if (stoneTotal == 5) return true;
        }

        return false;
    }

    // 장목 검사
    private bool CheckOverline(Coord boardIndex)
    {
        for (int i = 0; i < 4; i++)
        {
            int stoneTotal = CheckStraightBlackLineAtDirection(boardIndex, (Direction)i);

            if (stoneTotal >= 6) return true;
        }

        return false;
    }

    private int Check4Total(Coord boardIndex)
    {
        List<List<Coord>> found4List = new(4);

        for (int directionIndex = 0; directionIndex < 4; directionIndex++)
        {
            Direction direction = (Direction)directionIndex;

            for (int start = -4; start <= 0; start++)
            {
                List<Coord> blackStoneList = new(4);
                Coord blankLocation = default;
                int blankTotal = 0;
                bool isBlocked = false;

                for (int offset = 0; offset < 5; offset++)
                {
                    Coord currentLocation = GetMovedCoord(boardIndex, direction, start + offset);

                    if (!currentLocation.CheckCoordInBoardIndex())
                    {
                        isBlocked = true;
                        break;
                    }

                    BoardLocationStatus currentStatus = board[currentLocation.x, currentLocation.y];

                    if (currentStatus == BoardLocationStatus.WhiteStone)
                    {
                        isBlocked = true;
                        break;
                    }

                    if (currentStatus == BoardLocationStatus.BlackStone)
                    {
                        blackStoneList.Add(currentLocation);
                    }
                    else
                    {
                        blankLocation = currentLocation;
                        blankTotal++;
                    }
                }

                if (isBlocked || blankTotal != 1 || blackStoneList.Count != 4)
                    continue;

                if (!CheckMakeExactFiveAtDirection(blankLocation, direction))
                    continue;

                AddPatternIfNotOverlap(found4List, blackStoneList);

                if (found4List.Count >= 2) return 2;
            }
        }

        return found4List.Count;
    }

    private int Check3Total(Coord boardIndex)
    {
        List<List<Coord>> found3List = new(4);

        for (int i = 0; i < 4; i++) // 방향
        {
            Direction direction = (Direction)i;

            for (int j = -3; j <= 3; j++) // 검사할 꺼
            {
                if (j == 0) continue;

                Coord extensionLocation = GetMovedCoord(boardIndex, direction, j);

                if (!extensionLocation.CheckCoordInBoardIndex()) continue; // 나갔을 때
                if (!CheckIsBlank(extensionLocation)) continue; // 비어있지 않을 때

                // 검정색이라 가정
                BoardLocationStatus previousStatus = board[extensionLocation.x, extensionLocation.y];
                board[extensionLocation.x, extensionLocation.y] = BoardLocationStatus.BlackStone;

                List<List<Coord>> source3List = CheckStraight4AndGetSource3(boardIndex, extensionLocation, direction);

                bool isLegalExtension = source3List.Count > 0 && Check3ExtensionIsLegal(extensionLocation); 

                board[extensionLocation.x, extensionLocation.y] = previousStatus;

                if (!isLegalExtension) continue;

                foreach (List<Coord> source3 in source3List)
                {
                    AddPatternIfNotOverlap(found3List, source3);

                    if (found3List.Count >= 2) return 2;
                }
            }
        }

        return found3List.Count;
    }

    private bool Check3ExtensionIsLegal(Coord extensionLocation)
    {
        if (CheckExactFive(extensionLocation)) return false;
        if (CheckOverline(extensionLocation)) return false;
        if (Check4Total(extensionLocation) >= 2) return false; // 둘 곳이 44 = 거짓금수인지

        if (Check3Total(extensionLocation) >= 2) return false; // 이건 33이라 거짓금수인지

        return true;
    }

    private List<List<Coord>> CheckStraight4AndGetSource3(Coord boardIndex, Coord extensionLocation, Direction direction)
    {
        List<List<Coord>> source3List = new(2);

        for (int start = -3; start <= 0; start++)
        {
            List<Coord> straight4List = new(4);
            bool isStraight4 = true;
            bool isThereExtensionStone = false;

            for (int offset = 0; offset < 4; offset++)
            {
                Coord currentLocation = GetMovedCoord(boardIndex, direction, start + offset);

                if (!currentLocation.CheckCoordInBoardIndex() ||
                    board[currentLocation.x, currentLocation.y] != BoardLocationStatus.BlackStone)
                {
                    isStraight4 = false;
                    break;
                }

                straight4List.Add(currentLocation);

                if (CheckSameCoord(currentLocation, extensionLocation))
                    isThereExtensionStone = true;
            }

            if (!isStraight4 || !isThereExtensionStone) continue;

            Coord endBefore = GetMovedCoord(boardIndex, direction, start - 1);
            Coord endAfter = GetMovedCoord(boardIndex, direction, start + 4);

            if (!endBefore.CheckCoordInBoardIndex() || !endAfter.CheckCoordInBoardIndex())
                continue;

            if (!CheckIsBlank(endBefore) || !CheckIsBlank(endAfter))
                continue;

            if (!CheckMakeExactFiveAtDirection(endBefore, direction) ||
                !CheckMakeExactFiveAtDirection(endAfter, direction))
                continue;

            List<Coord> source3 = new(3);

            foreach (Coord straight4Stone in straight4List)
            {
                if (!CheckSameCoord(straight4Stone, extensionLocation))
                    source3.Add(straight4Stone);
            }

            AddPatternIfNotOverlap(source3List, source3);
        }

        return source3List;
    }

    private bool CheckMakeExactFiveAtDirection(Coord boardIndex, Direction direction)
    {
        if (!boardIndex.CheckCoordInBoardIndex()) return false;
        if (!CheckIsBlank(boardIndex)) return false;

        BoardLocationStatus previousStatus = board[boardIndex.x, boardIndex.y];
        board[boardIndex.x, boardIndex.y] = BoardLocationStatus.BlackStone;

        int stoneTotal = CheckStraightBlackLineAtDirection(boardIndex, direction);

        board[boardIndex.x, boardIndex.y] = previousStatus;
        return stoneTotal == 5;
    }

    private void AddPatternIfNotOverlap(List<List<Coord>> patternList, List<Coord> newPattern)
    {
        foreach (List<Coord> pattern in patternList)
        {
            if (CheckSamePattern(pattern, newPattern)) return;
        }

        patternList.Add(newPattern);
    }

    private bool CheckSamePattern(List<Coord> pattern, List<Coord> otherPattern)
    {
        if (pattern.Count != otherPattern.Count) return false;

        foreach (Coord patternStone in pattern)
        {
            bool isThereSameStone = false;

            foreach (Coord otherPatternStone in otherPattern)
            {
                if (CheckSameCoord(patternStone, otherPatternStone))
                {
                    isThereSameStone = true;
                    break;
                }
            }

            if (!isThereSameStone) return false;
        }

        return true;
    }

    private bool CheckSameCoord(Coord coord, Coord otherCoord)
    {
        return coord.x == otherCoord.x && coord.y == otherCoord.y;
    }

    private bool CheckIsBlank(Coord boardIndex)
    {
        BoardLocationStatus status = board[boardIndex.x, boardIndex.y];

        return status == BoardLocationStatus.Blank ||
               status == BoardLocationStatus.ForbiddenMoveBlack;
    }

    private Coord GetMovedCoord(Coord boardIndex, Direction direction, int distance)
    {
        boardIndex.x += directions[(int)direction].x * distance;
        boardIndex.y += directions[(int)direction].y * distance;

        return boardIndex;
    }

    private int CheckStraightBlackLineAtDirection(Coord boardIndex, Direction direction)
    {
        return CheckStraightLineAtDirection(boardIndex, direction, BoardLocationStatus.BlackStone);
    }

    private int CheckStraightLineAtDirection(Coord boardIndex, Direction direction, BoardLocationStatus stoneStatus)
    {
        bool isTurned = false;
        int stoneTotal = 1;

        Vector2Int d = new(directions[(int)direction].x, directions[(int)direction].y);
        Coord currentStone = boardIndex;

        while (true)
        {
            currentStone.x += d.x;
            currentStone.y += d.y;

            if (!currentStone.CheckCoordInBoardIndex())
            {
                if (!isTurned)
                {
                    Turn();
                    continue;
                }

                break;
            }

            if (board[currentStone.x, currentStone.y] != stoneStatus)
            {
                if (!isTurned)
                {
                    Turn();
                    continue;
                }

                break;
            }

            stoneTotal++;
        }

        return stoneTotal;

        void Turn()
        {
            isTurned = true;
            d = new(-directions[(int)direction].x, -directions[(int)direction].y);
            currentStone = boardIndex;
        }
    }

    private bool CheckBlackStoneRightThereAtDirection(Coord boardIndex, Direction direction)
    {
        boardIndex.x += directions[(int)direction].x;
        boardIndex.y += directions[(int)direction].y;

        if (!boardIndex.CheckCoordInBoardIndex()) return false;

        if (board[boardIndex.x, boardIndex.y] != BoardLocationStatus.BlackStone) return false;

        return true;
    }
}
