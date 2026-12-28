using UnityEngine;

public class PlayerObject : MovableObject
{
    [SerializeField] private FamiliarObject[] _familiarObjects;
    [SerializeField] private GameObject _spellBookEffect;

    public void Init(Vector2 position)
    {
        InitPositionAndScale(position, new Vector2(0, 86), 0.5f, 1);
    }

    protected void OnEnable()
    {
        UserData.Instance.OnEquippedArtifactChanged -= RefreshArtifactSkin;
        UserData.Instance.OnEquippedArtifactChanged += RefreshArtifactSkin;
        UserData.Instance.OnFamiliarChanged -= RefreshFamiliars;
        UserData.Instance.OnFamiliarChanged += RefreshFamiliars;
        RefreshFamiliars();
        _spellBookEffect.SetActive(false);
    }

    protected void OnDisable()
    {
        UserData.Instance.OnEquippedArtifactChanged -= RefreshArtifactSkin;
        UserData.Instance.OnFamiliarChanged -= RefreshFamiliars;
    }

    protected override void Update()
    {
        base.Update();
        if (!GlobalManager.Instance.CanPlayerMove()) return;

        UpdateInput();
        UpdateFamiliarAnimation(Time.deltaTime);
    }

    private void UpdateInput()
    {
        var moveUp = Input.GetKey(KeyCode.W);
        var moveDown = Input.GetKey(KeyCode.S);
        var moveRight = Input.GetKey(KeyCode.D);
        var moveLeft = Input.GetKey(KeyCode.A);
        if (moveUp || moveDown || moveRight || moveLeft)
        {
            StopAutoMove();
        }
        if (IsAutoMoving) return;

        var previousMoveDirection = MoveDirection;
        MoveDirection = Vector2.zero;
        if (moveUp && moveDown)
        {
            MoveDirection += previousMoveDirection.y > 0 ? Vector2.up : Vector2.down;
        }
        else if (moveUp)
        {
            MoveDirection += Vector2.up;
        }
        else if (moveDown)
        {
            MoveDirection += Vector2.down;
        }

        if (moveLeft && moveRight)
        {
            MoveDirection += previousMoveDirection.x > 0 ? Vector2.right : Vector2.left;
        }
        else if (moveLeft)
        {
            MoveDirection += Vector2.left;
        }
        else if (moveRight)
        {
            MoveDirection += Vector2.right;
        }

        MoveDirection = MoveDirection.normalized;
        MoveSpeedRate = Input.GetKey(KeyCode.LeftShift) ? GameSetting.Instance.SpeedUpRate : 1f;
    }

    protected override int GetCharacterDataId()
    {
        return 1000011;
    }

    #region Familiar
    
    public void ShowSpellBookEffect()
    {
        _spellBookEffect.SetActive(false);
        _spellBookEffect.SetActive(true);
    }

    private void RefreshFamiliars()
    {
        var slotIndex = 0;
        foreach (var familiar in UserData.Instance.Familiars)
        {
            if (familiar.State is not FamiliarState.Summoned) continue;
            if (slotIndex >= _familiarObjects.Length) break;
            _familiarObjects[slotIndex].Show(familiar.FamiliarId);
            slotIndex++;
        }

        for (var i = slotIndex; i < _familiarObjects.Length; i++)
        {
            _familiarObjects[i].Hide();
        }
    }

    private void UpdateFamiliarAnimation(float dt)
    {
        foreach (var familiarObject in _familiarObjects)
        {
            if (familiarObject.FamiliarId == 0) continue;
            familiarObject.UpdateAnimation(CurrentMoveDirection, dt);
        }
    }

    #endregion

    #region Artifact

    protected override void OnSkeletonAnimationInitialized()
    {
        RefreshArtifactSkin();
    }

    private void RefreshArtifactSkin()
    {
        if (!UseSkeletonAnimation) return;

        PlayerSpineSkinUtil.ApplyArtifactSkin(SkeletonAnimation);
    }

    #endregion
}