using System;
using System.Collections.Generic;
using UnityEngine;

/*
    오목판에 돌 두기, 금수 보여주기, 마우스 올리면 놓이는 위치 보여주기

    승리 판정하기
    흑 금수 판정하기



    마우스->보드 배열 >
    보드 위치 기준
    -7.5 < x < +7.5 사이에 마우스가 있으면
    반올림해서 정수 단위로 바꾸기
    바꾼 정수 + 7로 보드 접근


    보드 배열->카메라 >
    보드 인덱스 - 7 + 보드 위치에 접근


    삼삼 - 돌 3개 x 돌 3개

    예외 (3 하나 기준) >
    중간에 돌 비는 거 1개 까지는 OK 근데 2개는 안됨
    열린 쪽 바로 한 칸이 막혀있으면 안됨
    열린 양쪽이 1칸 뒤 2번째 칸이 다 막혀있으면 안됨
    가로로 나열된 삼삼도 삼삼


    사사 - 돌 4개 x 돌 4개

    예외 (4 하나 기준) >
    중간에 돌 비는 거 1개까지는 괜찮은데 2개는 안됨
    열린 쪽 둘 다 닫혀있으면 안됨 (한 쪽이라도 열려있으면 OK)
    가로로 나열된 사사도 사사


    장목 - 뒀을 때 5개 초과한 돌


    특이사항 >
    거짓금수 (원래 금수인 곳(A라 가정)에 둠으로써 33, 44의 어느 특정한 곳이 금수로 막힌다면 그 곳(A)은 금수가 아님)

    -------------------------------------------------------------------------------------------------------------

    로직 >

    빈 곳 기준 금수 판정 (금수면 그 곳에 X 놓는 방식) :
    만약 주위 1칸에 돌 하나도 없으면 그냥 false 반환 (연산 줄이기용)
    근처 돌 방향으로 3(한 칸 띄기 허용 - 처음에 건너뛰었는지 반환, 건너뛴 곳 List에 넣기, 끝 튜플로 out), 4(한 칸 띄기 허용 - 처음에 건너뛰었는지 반환, 건너뛴 곳 List에 넣기, 끝 튜플로 out), 5(한 칸 띄기 미허용) 초과인지 확인 (3, 4의 경우 배열로 움직이면서 찾은 돌들 위치를 반환)

    3일 경우 -
    끝에 진행방향으로 1칸 막혀있는지(다른 색 돌 혹은 판의 끝) 확인 후 구조체1 List에 넣기
    모든 두 끝이 진행 방향으로 2칸 전진 시 막혀있는지 확인 후 구조체2 List에 넣기
    하나라도 된다면 true 반환
    아니라면 배열로 얻은 모든 돌에서 3 확인(해당 진행 방향 제외(반대는 포함)) (이 과정까지)
    3 찾았으면 만약 이 방향과 거꾸로 방향이 3으로 뜨면 둘 다 처음에 건너 뛰었는지 확인 하고 맞다면 true 아니면 false
    false 였으면 여태까지 list에 넣은 거 다 빼기

    4일 경우 -
    모든 두 끝이 진행 방향으로 1칸 전진 시 막혀있는지 확인 후 구조체2 List에 넣기
    다 막혀있으면 true 반환
    아니라면 배열로 얻은 모든 돌에서 4 확인(해당 진행 방향 제외(반대는 포함)) (이 과정까지)
    4 찾았으면 만약 이 방향과 거꾸로 방향이 4로 뜨면 둘 다 처음에 건너 뛰었는지 확인하고 맞다면 true 아니면 false 반환
    false 였으면 여태까지 list에 넣은 거 다 빼기

    5 초과일 경우 -
    그대로 true 반환


    225번 반복


    // 거짓금수 체크 로직
    구조체1 List에 있는 모든 요소들 ForbiddenMove에 뒀을 때 UnlockForbiddenMoveLocation이 금수가 아닌지 확인
    금수라면 ForbiddenMove 금수 취소

    구조체2 List의 경우 ForbiddenMove에 뒀을 때 UnlockForbiddenMoveCondition1, 2Location 둘 다 금수인지 확인해 아닌지 확인
    둘 다 금수라면 ForbiddenMove 금수 취소


    구조체 목록 >
    좌표 구조체 Coord { int x; int y }
    구조체 1 ForbiddenMoveUnlockCondition { Coord ForbiddenMove; Coord UnlockForbiddenMoveLocation; }
    구조체 2 FrobiddenMoveUnlockCondition2 { Coord ForbiddenMove; Coord UnlockForbiddenMoveCondition1Location; Coord UnlockForbiddenMoveCondition2Location; }
 */
/*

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
    public bool is3 { get; private set;}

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

public class Gomoku : MonoBehaviour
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
    private GameObject[,] prefabOnBoardArray = new GameObject[15, 15];

    [SerializeField] private GameObject blackStonePrefab = default;
    [SerializeField] private GameObject whiteStonePrefab = default;
    [SerializeField] private GameObject forbiddenMoveBlackPrefab = default;
    [SerializeField] private GameObject opaqueWhitePrefab = default;
    [SerializeField] private GameObject opaqueBlackPrefab = default;

    private GameObject opaqueWhiteObject = default;
    private GameObject opaqueBlackObject = default;

    private void Awake()
    {
        board = new BoardLocationStatus[15,15];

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
    }

    private void OnDestroy()
    {
        InputManager.Instance.OnLMBClicked -= OnLMBClicked;
    }

    private void Update()
    {
        Vector2 mouseLocation = InputManager.Instance.MouseLocation;

        bool isMouseXOnBoard = boardLocation.x + (-7.5f) < mouseLocation.x && mouseLocation.x < boardLocation.x + 7.5f;
        bool isMouseYOnBoard = boardLocation.y + (-7.5f) < mouseLocation.y && mouseLocation.y < boardLocation.y + 7.5f;

        bool isMouseOnBoard = isMouseXOnBoard && isMouseYOnBoard;

        if (!isMouseOnBoard) return;

        float x = Mathf.Round(mouseLocation.x);
        float y = Mathf.Round(mouseLocation.y);
        
        Vector2 boardMouseLocation = new(x, y);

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

    private void OnLMBClicked(Vector2 mouseLocation)
    {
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
        int x = Mathf.RoundToInt(mouseLocation.x - boardLocation.x + 7.5f);
        int y = Mathf.RoundToInt(mouseLocation.y - boardLocation.y + 7.5f);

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
        if (isBlackTurn)
        {
            Debug.Log("흑 승리!");
            return;
        }

        Debug.Log("백 승리!");
    }

    private void PlaceStone(Coord boardIndex)
    {
        // 해당 위치 금수인지 체크
        if (!CanPlace(boardIndex)) return;


        // 금수 아니라면 놓고 모든 곳 금수인지 확인
        board[boardIndex.x, boardIndex.y] = isBlackTurn ? BoardLocationStatus.BlackStone : BoardLocationStatus.WhiteStone;
        RenewForbiddenMove();

        for (int i = 0; i < 8; i++)
        {
            bool isStoneRightThere = CheckBlackStoneRightThereAtDirection(boardIndex, (Direction)i);

            if (!isStoneRightThere)
            {
                continue;
            }

            int stoneTotal = CheckStraightBlackLineAtDirection(boardIndex, (Direction)i);

            if (stoneTotal == 5)
            {
                Win();
                return;
            }
        }

        RenewBoardPrefab();

        // 턴 바꾸기
        isBlackTurn = !isBlackTurn;
    }

    private void RenewBoardPrefab()
    {
        Quaternion rotation = new Quaternion(0f, 0f, 0f, 0f);

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                if (prefabOnBoardArray[i, j] != null)
                    Destroy(prefabOnBoardArray[i, j]);

                Vector2 position = ConvertBoardIndexToUnityLocation(new Coord(i, j));

                switch (board[i , j])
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

    private void RenewForbiddenMove()
    {
        List<ForbiddenMoveUnlockCondition> forbiddenMoveConditionList = new(10);
        List<ForbiddenMoveUnlockCondition2> forbiddenMoveCondition2List = new(10);
        Dictionary<(Coord, bool), int> forbiddenMoveConditionOverlap = new(10);

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < 15; j++)
            {
                bool isThereStone = board[i, j] == BoardLocationStatus.WhiteStone || board[i, j] == BoardLocationStatus.BlackStone;

                if (isThereStone)
                {
                    continue;
                }

                if (board[i, j] == BoardLocationStatus.ForbiddenMoveBlack)
                {
                    board[i, j] = BoardLocationStatus.Blank;
                }

                bool isForbiddenMove = CheckForbiddenMove(new Coord(i, j), forbiddenMoveConditionList, forbiddenMoveCondition2List, forbiddenMoveConditionOverlap);
                if (isForbiddenMove) board[i, j] = BoardLocationStatus.ForbiddenMoveBlack;
            }
        }

        CheckFalseForbiddenMove(forbiddenMoveConditionList, forbiddenMoveCondition2List, forbiddenMoveConditionOverlap);
    }

    /// <summary>
    /// 이 위치가 금수인지 확인하는 메서드
    /// </summary>
    /// <returns></returns>
    private bool CheckForbiddenMove(Coord boardIndex, List<ForbiddenMoveUnlockCondition> forbiddenMoveConditionList, List<ForbiddenMoveUnlockCondition2> forbiddenMoveCondition2List, Dictionary<(Coord, bool), int> forbiddenMoveConditionOverlap)
    {
        List<Coord> componentsLocation = new(5);
        List<Coord> componentsLocationTemp = new(5);

        List<(Direction, bool)> foundDirectionList = new(8);
        List<(Direction, bool)> foundDirectionListTemp = new(8);

        int listAddTotal = 0;
        int overlap3 = 0;
        int overlap4 = 0;

        bool isStoneNear = false;

        // 장목 체크
        for (int i = 0; i < 8; i++)
        {
            bool isStoneRightThere = CheckBlackStoneRightThereAtDirection(boardIndex, (Direction)i);

            if (!isStoneRightThere)
            {
                continue;
            }

            isStoneNear = true;
            int stoneTotal = CheckStraightBlackLineAtDirection(boardIndex, (Direction)i);

            if (stoneTotal > 5)
            {
                return true;
            }
        }

        if (!isStoneNear) return false;

        // 3 개수 체크
        for (int i = 0; i < 8; i++)
        {
            bool is3 = Check3(boardIndex, forbiddenMoveConditionList, forbiddenMoveCondition2List, componentsLocation, foundDirectionList, i, ref overlap3, out int listAdded);
            if (!is3) continue;

            listAddTotal += listAdded;

            foreach (Coord componentStone in componentsLocation)
            {
                for (int j = 0; j < 8; j++)
                {
                    is3 = Check3(componentStone, forbiddenMoveConditionList, forbiddenMoveCondition2List, componentsLocationTemp, foundDirectionListTemp, j, ref overlap3, out int listAdded2);
                    if (!is3) continue;

                    listAddTotal += listAdded2;
                }

                foundDirectionListTemp.Clear();
            }

            componentsLocation.Clear();
        }

        foundDirectionList.Clear();

        // 4 개수 체크
        for (int i = 0; i < 8; i++)
        {
            bool is4 = Check4(boardIndex, forbiddenMoveConditionList, forbiddenMoveCondition2List, componentsLocation, foundDirectionList, i, ref overlap4, out int listAdded);
            if (!is4) continue;

            listAddTotal += listAdded;

            foreach (Coord componentStone in componentsLocation)
            {
                for (int j = 0; j < 8; j++)
                {
                    is4 = Check4(componentStone, forbiddenMoveConditionList, forbiddenMoveCondition2List, componentsLocationTemp, foundDirectionListTemp, j, ref overlap4, out int listAdded2);
                    if (!is4) continue;

                    listAddTotal += listAdded2;
                }

                foundDirectionListTemp.Clear();
            }

            componentsLocation.Clear();
        }


        // 금수 체크
        if (overlap3 < 2 && overlap4 < 2)
        {
            for (int i = 0; i < listAddTotal; i++)
            {
                forbiddenMoveConditionList.RemoveAt(forbiddenMoveConditionList.Count - 1);
            }

            return false;
        }

        forbiddenMoveConditionOverlap.Add((boardIndex, true), overlap3 - 2);
        forbiddenMoveConditionOverlap.Add((boardIndex, false), overlap4 - 2);

        return true;


        (bool, bool) CheckGoStraightToDirectionAndCheckIsBlocked(ref Coord endOfLineBeforeTurning, ref Coord endOfLineAfterTurning, int directionIndex)
        {
            endOfLineBeforeTurning.x += directions[directionIndex].x;
            endOfLineBeforeTurning.y += directions[directionIndex].y;

            endOfLineAfterTurning.x -= directions[directionIndex].x;
            endOfLineAfterTurning.y -= directions[directionIndex].y;

            bool isBlockingEndBeforeTurning = true;
            bool isBlockingEndAfterTurning = true;

            if (endOfLineBeforeTurning.CheckCoordInBoardIndex())
            {
                BoardLocationStatus endStatusBeforeTurning = board[endOfLineBeforeTurning.x, endOfLineBeforeTurning.y];
                isBlockingEndBeforeTurning = endStatusBeforeTurning != BoardLocationStatus.Blank && endStatusBeforeTurning != BoardLocationStatus.ForbiddenMoveBlack;
            }

            if (endOfLineAfterTurning.CheckCoordInBoardIndex())
            {
                BoardLocationStatus endStatusAfterTurning = board[endOfLineAfterTurning.x, endOfLineAfterTurning.y];
                isBlockingEndAfterTurning = endStatusAfterTurning != BoardLocationStatus.Blank && endStatusAfterTurning != BoardLocationStatus.ForbiddenMoveBlack;
            }

            return (isBlockingEndBeforeTurning, isBlockingEndAfterTurning);
        }

        bool Check3(Coord boardIndex, List<ForbiddenMoveUnlockCondition> forbiddenMoveConditionList, List<ForbiddenMoveUnlockCondition2> forbiddenMoveCondition2List, List<Coord> componentsLocation, List<(Direction, bool)> found3DirectionList, int directionIndex, ref int overlap3, out int listAddTotal)
        { 
            bool isStoneRightThere = CheckBlackStoneRightThereAtDirection(boardIndex, (Direction)directionIndex);

            if (!isStoneRightThere) 
            {
                listAddTotal = 0;
                return false;
            }

            int lineStonesTotal = CheckBrokenBlackLineAtDirection(boardIndex, (Direction)directionIndex, forbiddenMoveConditionList, componentsLocation, out bool isPassedBeforeTurning, out Coord endOfLineBeforeTurning, out Coord endOfLineAfterTurning, out listAddTotal);

            if (lineStonesTotal != 3) return false;

            foreach ((Direction, bool) found3 in found3DirectionList)
            {
                if ((int)(found3.Item1) - 4 == directionIndex)
                {
                    if (!found3.Item2 || !isPassedBeforeTurning)
                    {
                        for (int j = 0; j < listAddTotal; j++)
                        {
                            forbiddenMoveConditionList.RemoveAt(forbiddenMoveConditionList.Count - 1);
                        }

                        return false;
                    }
                }
            }

            (bool, bool) isBlocked = CheckGoStraightToDirectionAndCheckIsBlocked(ref endOfLineBeforeTurning, ref endOfLineAfterTurning, directionIndex);

            if (isBlocked.Item1 || isBlocked.Item2) 
            {
                for (int j = 0; j < listAddTotal; j++)
                {
                    forbiddenMoveConditionList.RemoveAt(forbiddenMoveConditionList.Count - 1);
                }

                return false;
            }

            forbiddenMoveConditionList.Add(new ForbiddenMoveUnlockCondition(boardIndex, endOfLineBeforeTurning, true));
            forbiddenMoveConditionList.Add(new ForbiddenMoveUnlockCondition(boardIndex, endOfLineAfterTurning, true));

            listAddTotal += 2;

            isBlocked = CheckGoStraightToDirectionAndCheckIsBlocked(ref endOfLineBeforeTurning, ref endOfLineAfterTurning, directionIndex);

            if (isBlocked.Item1 && isBlocked.Item2)
            {
                for (int j = 0; j < listAddTotal; j++)
                {
                    forbiddenMoveConditionList.RemoveAt(forbiddenMoveConditionList.Count - 1);
                }

                return false;
            }

            forbiddenMoveCondition2List.Add(new ForbiddenMoveUnlockCondition2(boardIndex, endOfLineBeforeTurning, endOfLineAfterTurning, true));

            overlap3++;
            found3DirectionList.Add(((Direction)directionIndex, isPassedBeforeTurning));
            return true;
        }


        bool Check4(Coord boardIndex, List<ForbiddenMoveUnlockCondition> forbiddenMoveConditionList, List<ForbiddenMoveUnlockCondition2> forbiddenMoveCondition2List, List<Coord> componentsLocation, List<(Direction, bool)> found3DirectionList, int directionIndex, ref int overlap4, out int listAddTotal)
        {
            bool isStoneRightThere = CheckBlackStoneRightThereAtDirection(boardIndex, (Direction)directionIndex);

            if (!isStoneRightThere) {
                listAddTotal = 0;
                return false;
            }

            int lineStonesTotal = CheckBrokenBlackLineAtDirection(boardIndex, (Direction)directionIndex, forbiddenMoveConditionList, componentsLocation, out bool isPassedBeforeTurning, out Coord endOfLineBeforeTurning, out Coord endOfLineAfterTurning, out listAddTotal);

            if (lineStonesTotal != 4) return false;

            foreach ((Direction, bool) found3 in found3DirectionList)
            {
                if ((int)(found3.Item1) - 4 == directionIndex)
                {
                    if (!found3.Item2 || !isPassedBeforeTurning)
                    {
                        for (int j = 0; j < listAddTotal; j++)
                        {
                            forbiddenMoveConditionList.RemoveAt(forbiddenMoveConditionList.Count - 1);
                        }

                        return false;
                    }
                }
            }

            (bool, bool) isBlocked = CheckGoStraightToDirectionAndCheckIsBlocked(ref endOfLineBeforeTurning, ref endOfLineAfterTurning, directionIndex);

            if (isBlocked.Item1 && isBlocked.Item2)
            {
                for (int j = 0; j < listAddTotal; j++)
                {
                    forbiddenMoveConditionList.RemoveAt(forbiddenMoveConditionList.Count - 1);
                }

                return false;
            }

            forbiddenMoveCondition2List.Add(new ForbiddenMoveUnlockCondition2(boardIndex, endOfLineBeforeTurning, endOfLineAfterTurning, false));

            overlap4++;
            found3DirectionList.Add(((Direction)directionIndex, isPassedBeforeTurning));
            return true;
        }
    } 

    private void CheckFalseForbiddenMove(List<ForbiddenMoveUnlockCondition> forbiddenMoveConditionList, List<ForbiddenMoveUnlockCondition2> forbiddenMoveCondition2List, Dictionary<(Coord, bool), int> forbiddenMoveConditionOverlap)
    {
        List<ForbiddenMoveUnlockCondition> tempList = new(10);
        List<ForbiddenMoveUnlockCondition2> temp2List = new(10);
        Dictionary<(Coord, bool), int> tempDictionary = new(10);

        foreach (ForbiddenMoveUnlockCondition forbiddenMoveCondition in forbiddenMoveConditionList)
        {
            bool shouldBeUnlocked = CheckForbiddenMove(forbiddenMoveCondition.unlockForbiddenMoveConditionLocation, tempList, temp2List, tempDictionary);
            
            if (shouldBeUnlocked)
            {
                int overlap = --forbiddenMoveConditionOverlap[(forbiddenMoveCondition.forbiddenMove, forbiddenMoveCondition.is3)];
                
                if (overlap <= -1)
                    board[forbiddenMoveCondition.forbiddenMove.x, forbiddenMoveCondition.forbiddenMove.y] = BoardLocationStatus.Blank;
            }
        }

        foreach (ForbiddenMoveUnlockCondition2 forbiddenMove2Condition in forbiddenMoveCondition2List)
        {
            bool shouldBeUnlocked = CheckForbiddenMove(forbiddenMove2Condition.unlockForbiddenMoveCondition1Location, tempList, temp2List, tempDictionary);
            bool shouldBeUnlocked2 = CheckForbiddenMove(forbiddenMove2Condition.unlockForbiddenMoveCondition2Location, tempList, temp2List, tempDictionary);

            if (shouldBeUnlocked && shouldBeUnlocked2)
            {
                int overlap = --forbiddenMoveConditionOverlap[(forbiddenMove2Condition.forbiddenMove, forbiddenMove2Condition.is3)];

                if (overlap <= -1)
                    board[forbiddenMove2Condition.forbiddenMove.x, forbiddenMove2Condition.forbiddenMove.y] = BoardLocationStatus.Blank;
            }
        }
    }

    private int CheckBrokenBlackLineAtDirection(Coord boardIndex, Direction direction, List<ForbiddenMoveUnlockCondition> forbiddenMoveConditionList, List<Coord> componentsLocationout, out bool isPassedBeforeTurning, out Coord endOfLineBeforeTurning, out Coord endOfLineAfterTurning, out int listAddTotal)
    {
        endOfLineBeforeTurning = default;
        endOfLineAfterTurning = default;
        listAddTotal = 0;

        isPassedBeforeTurning = false;
        bool isTurned = false;
        bool isPassed = false;
        int stoneTotal = 1;

        Coord passedPoint = default;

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
                    endOfLineBeforeTurning = new(currentStone.x - d.x, currentStone.y - d.y);
                    isPassedBeforeTurning = isPassed;
                    Turn();
                    continue;
                }

                endOfLineAfterTurning = new(currentStone.x - d.x, currentStone.y - d.y);
                break;
            }

            if (board[currentStone.x, currentStone.y] != BoardLocationStatus.BlackStone) 
            {
                // 안 점프했으면 점프, 점프하고도 없으면 안돌았으면 돌기
                if (!isPassed)
                {
                    Coord currentStonePass = currentStone;

                    currentStonePass.x += d.x;
                    currentStonePass.y += d.y;

                    if (!currentStonePass.CheckCoordInBoardIndex() || board[currentStonePass.x, currentStonePass.y] != BoardLocationStatus.BlackStone)
                    {
                        if (!isTurned)
                        {
                            endOfLineBeforeTurning = new(currentStone.x - d.x, currentStone.y - d.y);
                            isPassedBeforeTurning = isPassed;
                            Turn();
                            continue;
                        }

                        endOfLineAfterTurning = new(currentStone.x - d.x, currentStone.y - d.y);
                        break;
                    }

                    isPassed = true;
                    passedPoint = currentStone;
                    currentStone = currentStonePass;

                    componentsLocationout.Add(currentStone);
                    stoneTotal++;
                    continue;
                }
            }

            componentsLocationout.Add(currentStone);
            stoneTotal++;
        }

        if (stoneTotal == 3)
        {
            forbiddenMoveConditionList.Add(new(boardIndex, passedPoint, true));
        }
        else if (stoneTotal == 4)
        {
            forbiddenMoveConditionList.Add(new(boardIndex, passedPoint, false));
        }

        return stoneTotal;

        void Turn()
        {
            isTurned = true;
            d = new(-directions[(int)direction].x, -directions[(int)direction].y);
            currentStone = boardIndex;
        }
    }

    private int CheckStraightBlackLineAtDirection(Coord boardIndex, Direction direction)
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

            if (board[currentStone.x, currentStone.y] != BoardLocationStatus.BlackStone)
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
*/