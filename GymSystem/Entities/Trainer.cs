using GymSystem.Entities.Enums;

namespace GymSystem.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = null!;

    }
}
