namespace ImmutableDemo;

public class MutableDocument
{
    public MutableDocument(string text)
    {
        Text = text;
    }

    public string Text { get; private set; }

    public void SetText(string text)
    {
        Text = text;
    }
}

public record ImmutableDocument(string Text)
{
    public ImmutableDocument WithText(string text) => new(text);
}
