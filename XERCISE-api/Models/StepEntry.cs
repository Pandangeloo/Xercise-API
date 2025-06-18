namespace xerciseAPI.Models;
public partial class StepEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Steps { get; set; } = 0;
    public DateTime Date { get; set; }
    public virtual User User { get; set; } = null!;
}