using System.ComponentModel.DataAnnotations;


namespace SmartFITBackend.Model
{
    public class WorkoutExercises
    {
        [Key] public int Id { get; set; }
        public string ? PlanJson { get; set; }
        public string ? Goal { get; set; }
        public string ? Day { get; set; }

    }
}
