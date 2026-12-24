public class TitleManager : SingletonMonoBehaviour<TitleManager>
{
    protected override void Awake()
    {
        base.Awake();

        var titlePrefab = ResourceManager.Instance.LoadTitlePrefab();
        if (titlePrefab == null)
        {
            LogManager.LogError("[Title] TitleManager: title 프리팹을 찾을 수 없습니다.");
            return;
        }

        Instantiate(titlePrefab, transform);
    }

    protected override void Start()
    {
        GameData.Instance.LoadGameData();
        GlobalManager.Instance.SetCursor(CursorType.DefaultEmpty);
        PanelManager.Instance.ShowPanel(PanelManager.Type.TitleMain);
    }
}
