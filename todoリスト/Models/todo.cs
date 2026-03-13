using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Todo
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; }

    public bool IsDone { get; set; }

    public string UserId { get; set; }
}
namespace todoリスト.Models
{
    public class todo
    {
    }
}
