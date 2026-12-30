using System.Collections.Generic;
using DG.Tweening;
using Lunaria;
using UnityEngine;
using UnityEngine.EventSystems;

public partial class LibraryMinigamePanel : Panel<LibraryMinigamePanel>, IPointerDownHandler, IPointerUpHandler
{
    private const int BooksPerSelection = 3;
    private const int BooksPerShelf = LibraryMinigameConfig.BooksPerShelf;
    private const int ShelfRowCount = 3;
    private const int ShelfColumnCount = 5;
    private const int ShelfCellCount = ShelfRowCount * ShelfColumnCount;
    private const int DefaultMinigameSeconds = 60;
    private const float TimeAttackSeconds = 10f;
    private static readonly int TimeAttackState = Animator.StringToHash("Base Layer.item_minigame_timer_timeattack");

    [Tooltip("체크하면 1권씩, 해제하면 최대 3권씩 집습니다.")]
    [SerializeField] private bool _isSinglePick;

#if UNITY_EDITOR
    private bool IsSinglePick => EditorSinglePick || _isSinglePick;
#else
    private bool IsSinglePick => _isSinglePick;
#endif

    private readonly List<(Book Book, int CursorOffset)> _selectedBooks = new(BooksPerSelection);
    private readonly Book[,] _shelfBooks = new Book[ShelfCellCount, BooksPerShelf];
    private readonly bool[] _shelfMatchCounted = new bool[ShelfCellCount];
    private readonly Vector3[] _worldCorners = new Vector3[4];
    private float _minigameTime;
    private float _remainingTime;
    private Sequence _pickupSequence;
    private Sequence _resolutionSequence;
    private float _pickupProgress;
    private bool _canInteract;
    private bool _isResolving;
    private int _parchmentCount;

    /// <summary>완성한 서가 수(= 양피지 장수). 보상 산출용.</summary>
    public int ParchmentCount => _parchmentCount;

    protected override void OnShow(params object[] args)
    {
        var artifactData = GameData.Instance.GetArtifactData(UserData.Instance.EquippedArtifactId);
        var requiredArtifactType = GameData.Instance.GetMinigameInfoData(MinigameType.Library).EquippedArtifactType;
        if (artifactData.ArtifactType != requiredArtifactType)
        {
            LogManager.LogErrorPack($"[LibraryMinigame] Panel: {requiredArtifactType.GetDisplayName()}이(가) 장착되지 않았습니다.", artifactData.ArtifactType);
            HidePanel();
            return;
        }

        GlobalManager.Instance.IsMinigamePlaying = true;
        GameTimeManager.Instance.Pause(this);
        StartSession();
    }

    private void StartSession()
    {
        _parchmentCount = 0;
        StartRound();
    }

    private void StartRound()
    {
        CreateBoard();
        CreateBooks();
        InitTimer();
        RefreshParchmentCountUi();
#if UNITY_EDITOR
        CreateEditorRetryButton();
#endif

        var currentBoard = _boardRoot;
        PopupManager.Instance.ShowPopup(PopupManager.Type.CountDown, new CountDownPopupParameter
        {
            CountDownSeconds = 3,
        }).SetOnHideAction(() =>
        {
            if (currentBoard == null || _boardRoot != currentBoard) return;
            _canInteract = true;
#if UNITY_EDITOR
            _editorRetryButton.interactable = true;
#endif
        });
    }

    protected override void OnHide()
    {
        GlobalManager.Instance.IsMinigamePlaying = false;
        GameTimeManager.Instance.Resume(this);
        ClearRound();
    }

    private void ClearRound()
    {
        _canInteract = false;
        _isResolving = false;

        _pickupSequence?.Kill();
        _pickupSequence = null;
        _pickupProgress = 0f;
        _resolutionSequence?.Kill();
        _resolutionSequence = null;

        ClearBooksAndShelf();

        if (_boardRoot != null)
        {
            _boardRoot.gameObject.SetActive(false);
            Destroy(_boardRoot.gameObject);
            _boardRoot = null;
        }

        _timeAttackEffect = null;
#if UNITY_EDITOR
        _editorRetryButton = null;
#endif
        System.Array.Clear(_shelfCells, 0, _shelfCells.Length);
    }

    private void ClearBooksAndShelf()
    {
        foreach (var book in _books)
        {
            if (book.RectTransform == null) continue;
            book.RectTransform.DOKill();
            Destroy(book.Image.gameObject);
        }

        _books.Clear();
        _selectedBooks.Clear();
        System.Array.Clear(_shelfBooks, 0, _shelfBooks.Length);
        System.Array.Clear(_shelfMatchCounted, 0, _shelfMatchCounted.Length);
    }

    private void RestartBoardSet()
    {
        ClearBooksAndShelf();
        CreateBooks();
    }

    private void InitTimer()
    {
        var configuredSeconds = GameData.Instance.TryGetMinigameInfoData(MinigameType.Library, out var infoData) ? infoData.MinigameSeconds : 0;
        _minigameTime = configuredSeconds > 0 ? configuredSeconds : DefaultMinigameSeconds;
        _remainingTime = _minigameTime;

        _timeAttackEffect = Instantiate(_timeAttackEffectPrefab, _boardRoot, false);
        _timeAttackEffect.gameObject.SetActive(false);
        _timeAttackEffect.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
        Stretch(_timeAttackEffect);

        _timer.gameObject.SetActive(true);
        // 타이머 장식이 책을 집거나 놓는 입력을 가로채지 않게 합니다.
        var timerCanvasGroup = _timer.GetComponent<CanvasGroup>();
        if (timerCanvasGroup == null) timerCanvasGroup = _timer.gameObject.AddComponent<CanvasGroup>();
        timerCanvasGroup.blocksRaycasts = false;
        _timer.SetRemainTime(_remainingTime, _minigameTime);
    }

    private void Update()
    {
        if (!_canInteract) return;

        _remainingTime = Mathf.Max(0f, _remainingTime - Time.deltaTime);
        _timer.SetRemainTime(_remainingTime, _minigameTime);
        if (_remainingTime <= 0f)
        {
            _canInteract = false;
            ShowResult();
            return;
        }

        if (_remainingTime <= TimeAttackSeconds && !_timeAttackEffect.gameObject.activeSelf)
        {
            // 공용 테두리의 장식 위치는 1920×1080 UI 기준입니다.
            _timeAttackEffect.localScale = new Vector3(_boardRoot.rect.width / 1920f, _boardRoot.rect.height / 1080f, 1f);
            _timeAttackEffect.gameObject.SetActive(true);
            _timer.GetComponent<Animator>().Play(TimeAttackState, 0, 0f);
        }
    }

    private void LateUpdate()
    {
        if (!_canInteract || _isResolving || _selectedBooks.Count == 0) return;
        SetSelectedBooksAroundPointer(Input.mousePosition);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!_canInteract || _isResolving || _selectedBooks.Count > 0) return;

        var hitObject = eventData.pointerCurrentRaycast.gameObject;
        var book = _books.Find(candidate => candidate.Image.gameObject == hitObject);
        if (book != null)
        {
            BeginFloorBookDrag(book);
            return;
        }

        var cellIndex = System.Array.FindIndex(_shelfCells, cell => cell != null && cell.gameObject == hitObject);
        if (cellIndex >= 0) BeginShelfBookDrag(cellIndex);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        ResolveSelectedBooksAtPointer(eventData.position);
    }

    private void BeginFloorBookDrag(Book clickedBook)
    {
        if (clickedBook.IsPlaced || clickedBook.IsMoving) return;

        if (IsSinglePick)
        {
            _selectedBooks.Add((clickedBook, 0));
            AnimateBookPickup();
            return;
        }

        var randomCandidates = _books.FindAll(book => book != clickedBook && !book.IsPlaced && !book.IsMoving);
        if (randomCandidates.Count > 0)
        {
            var leftIndex = Random.Range(0, randomCandidates.Count);
            _selectedBooks.Add((randomCandidates[leftIndex], -1));
            randomCandidates.RemoveAt(leftIndex);
        }

        _selectedBooks.Add((clickedBook, 0));
        if (randomCandidates.Count > 0)
        {
            var rightIndex = Random.Range(0, randomCandidates.Count);
            _selectedBooks.Add((randomCandidates[rightIndex], 1));
        }

        AnimateBookPickup();
    }

    private void AnimateBookPickup()
    {
        // 책이 모이는 중에도 이동 목표는 현재 커서 위치를 따라갑니다.
        const float pickupDuration = 0.3f;
        _pickupProgress = 0f;
        _pickupSequence = DOTween.Sequence();
        _pickupSequence.Join(DOTween.To(() => _pickupProgress, value => _pickupProgress = value, 1f, pickupDuration)
            .SetEase(Ease.OutBack));
        foreach (var (book, _) in _selectedBooks)
        {
            book.PickupStartPosition = book.RectTransform.anchoredPosition;
            book.Image.raycastTarget = false;
            book.RectTransform.SetSiblingIndex(_timeAttackEffect.GetSiblingIndex() - 1);
            _pickupSequence.Join(book.RectTransform.DORotate(Vector3.zero, pickupDuration).SetEase(Ease.OutQuad));
        }

        _pickupSequence.OnComplete(() => _pickupSequence = null);
    }

    private void ResolveSelectedBooksAtPointer(Vector2 screenPosition)
    {
        if (!_canInteract || _isResolving || _selectedBooks.Count == 0) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_boardRoot, screenPosition, _uiCamera, out _)) return;

        // 모이는 연출이 끝나기 전에 놓아도 마우스를 놓은 위치에서 판정합니다.
        _pickupSequence?.Kill();
        _pickupSequence = null;
        _pickupProgress = 1f;
        SetSelectedBooksAroundPointer(screenPosition);
        _isResolving = true;
        var sequence = _resolutionSequence = DOTween.Sequence();
        var rejected = new List<Book>(BooksPerSelection);

        foreach (var (book, _) in _selectedBooks)
        {
            book.RectTransform.localRotation = Quaternion.identity;
            var targetCellIndex = FindOverlappingShelfCell(book.RectTransform);
            var targetSlot = targetCellIndex >= 0 ? FindNextCellSlot(targetCellIndex) : -1;
            if (targetSlot >= 0)
            {
                _shelfBooks[targetCellIndex, targetSlot] = book;
                book.IsPlaced = true;
                AnimateShelfPlacement(sequence, book, targetCellIndex, targetSlot);
            }
            else
            {
                rejected.Add(book);
            }
        }

        const float returnToFloorDuration = 0.36f;
        foreach (var book in rejected)
        {
            book.IsMoving = true;
            var fallPosition = book.FloorPosition;
            var fall = book.RectTransform.DOAnchorPos(fallPosition, returnToFloorDuration).SetEase(Ease.InQuad);
            sequence.Join(fall);
            var tilt = Random.Range(-18f, 18f);
            sequence.Join(book.RectTransform.DORotate(new Vector3(0, 0, tilt), returnToFloorDuration));
        }

        var completedSetCount = 0;
        for (var cell = 0; cell < ShelfCellCount; cell++)
        {
            if (!IsShelfComplete(cell)) continue;

            completedSetCount++;
            if (_shelfMatchCounted[cell]) continue;
            _shelfMatchCounted[cell] = true;
            _parchmentCount++;
            RefreshParchmentCountUi();
        }

        var boardComplete = completedSetCount >= ShelfCellCount;
        if (boardComplete) _canInteract = false;

        sequence.OnComplete(() =>
        {
            foreach (var book in rejected)
            {
                book.IsMoving = false;
                book.Image.raycastTarget = true;
                book.RectTransform.localRotation = Quaternion.identity;
            }

            _selectedBooks.Clear();
            _resolutionSequence = null;
            _isResolving = false;

            if (!boardComplete) return;

            // 선반을 모두 채우면 남은 시간으로 새 세트를 이어서 플레이합니다.
            RestartBoardSet();
            _canInteract = true;
        });
    }

    private void AnimateShelfPlacement(Sequence sequence, Book book, int cellIndex, int slot)
    {
        var cellRect = _shelfCells[cellIndex].rectTransform;
        var placeholder = (RectTransform)cellRect.GetChild(slot);
        var worldPosition = placeholder.TransformPoint(placeholder.rect.center);
        var target = _boardRoot.InverseTransformPoint(worldPosition);
        sequence.Join(book.RectTransform.DOAnchorPos(target, 0.42f).SetEase(Ease.OutBounce));
        sequence.Join(book.RectTransform.DORotate(Vector3.zero, 0.25f));
    }

    private bool IsShelfComplete(int cellIndex)
    {
        var left = _shelfBooks[cellIndex, 0];
        var middle = _shelfBooks[cellIndex, 1];
        var right = _shelfBooks[cellIndex, 2];
        if (left == null || middle == null || right == null) return false;

        var sameColor = left.Type.Color == middle.Type.Color && left.Type.Color == right.Type.Color;
        var samePattern = left.Type.Pattern == middle.Type.Pattern && left.Type.Pattern == right.Type.Pattern;
        if (!sameColor || !samePattern) return false;

        if (left.Type.SeriesNumber > 0 || middle.Type.SeriesNumber > 0 || right.Type.SeriesNumber > 0)
        {
            return left.Type.SeriesNumber == 1 && middle.Type.SeriesNumber == 2 && right.Type.SeriesNumber == 3;
        }

        return true;
    }

    private void BeginShelfBookDrag(int centerCellIndex)
    {
        if (_shelfBooks[centerCellIndex, 0] == null) return;

        var column = centerCellIndex % ShelfColumnCount;
        var firstCell = IsSinglePick || column == 0 ? centerCellIndex : centerCellIndex - 1;
        var lastCell = IsSinglePick || column == ShelfColumnCount - 1 ? centerCellIndex : centerCellIndex + 1;
        for (var cellIndex = firstCell; cellIndex <= lastCell; cellIndex++)
        {
            if (IsShelfComplete(cellIndex)) continue;

            // 책은 왼쪽부터 채워지므로 가장 오른쪽의 책이 마지막에 꽂힌 책입니다.
            for (var slot = _shelfBooks.GetLength(1) - 1; slot >= 0; slot--)
            {
                var book = _shelfBooks[cellIndex, slot];
                if (book == null) continue;

                _shelfBooks[cellIndex, slot] = null;
                book.IsPlaced = false;
                _selectedBooks.Add((book, cellIndex - centerCellIndex));
                break;
            }
        }

        if (_selectedBooks.Count > 0) AnimateBookPickup();
    }

    private void SetSelectedBooksAroundPointer(Vector2 screenPosition)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_boardRoot, screenPosition, _uiCamera, out var pointerPosition)) return;

        foreach (var (book, cursorOffset) in _selectedBooks)
        {
            var target = pointerPosition + new Vector2(cursorOffset * _bookCursorSpacing, 0f);
            book.RectTransform.anchoredPosition = Vector2.LerpUnclamped(book.PickupStartPosition, target, _pickupProgress);
        }
    }

    private int FindNextCellSlot(int cellIndex)
    {
        for (var slot = 0; slot < _shelfBooks.GetLength(1); slot++)
        {
            if (_shelfBooks[cellIndex, slot] == null) return slot;
        }
        return -1;
    }

    private int FindOverlappingShelfCell(RectTransform bookRect)
    {
        var bookBounds = GetRectInRuntimeUi(bookRect);
        var bestCellIndex = -1;
        var bestOverlapArea = 0f;
        for (var cellIndex = 0; cellIndex < _shelfCells.Length; cellIndex++)
        {
            var cell = _shelfCells[cellIndex];
            if (cell == null) continue;

            var cellBounds = GetRectInRuntimeUi(cell.rectTransform);
            var overlapWidth = Mathf.Min(bookBounds.xMax, cellBounds.xMax) - Mathf.Max(bookBounds.xMin, cellBounds.xMin);
            var overlapHeight = Mathf.Min(bookBounds.yMax, cellBounds.yMax) - Mathf.Max(bookBounds.yMin, cellBounds.yMin);
            var overlapArea = overlapWidth > 0f && overlapHeight > 0f ? overlapWidth * overlapHeight : 0f;
            if (overlapArea <= bestOverlapArea) continue;

            bestOverlapArea = overlapArea;
            bestCellIndex = cellIndex;
        }
        return bestCellIndex;
    }

    private Rect GetRectInRuntimeUi(RectTransform rectTransform)
    {
        rectTransform.GetWorldCorners(_worldCorners);
        var firstCorner = _boardRoot.InverseTransformPoint(_worldCorners[0]);
        var minX = firstCorner.x;
        var maxX = firstCorner.x;
        var minY = firstCorner.y;
        var maxY = firstCorner.y;

        for (var index = 1; index < _worldCorners.Length; index++)
        {
            var localCorner = _boardRoot.InverseTransformPoint(_worldCorners[index]);
            minX = Mathf.Min(minX, localCorner.x);
            maxX = Mathf.Max(maxX, localCorner.x);
            minY = Mathf.Min(minY, localCorner.y);
            maxY = Mathf.Max(maxY, localCorner.y);
        }

        return Rect.MinMaxRect(minX, minY, maxX, maxY);
    }
}
