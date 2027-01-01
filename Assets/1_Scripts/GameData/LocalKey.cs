public readonly struct LocalKey
{
    public readonly string Value;
    public LocalKey(string value) => Value = value;

    public string Format(params object[] args)
    {
        if (!GameData.Instance.TryGetLocalString(Value, out var template)) return Value;
        return string.Format(template, args);
    }

    public string Text()
    {
        return GameData.Instance.GetLocalString(Value);
    }

    public string Text(params object[] args)
    {
        if (args is null or { Length: 0 }) return Text();
        return Format(args);
    }
}
