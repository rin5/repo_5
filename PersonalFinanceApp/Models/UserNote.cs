namespace PersonalFinanceApp.Models;

public class UserNote
{
    public int      NoteID    { get; set; }
    public int      UserID    { get; set; }
    public string   Title     { get; set; } = string.Empty;
    public string   Content   { get; set; } = string.Empty;
    public DateTime NoteDate  { get; set; }
    public string?  Category  { get; set; }
    public bool     IsRead    { get; set; }
    public DateTime CreatedAt { get; set; }
}
