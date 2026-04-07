public interface INotifyTitleChanged
{
    string TabTitle { get; }
    event EventHandler TitleChanged;
}