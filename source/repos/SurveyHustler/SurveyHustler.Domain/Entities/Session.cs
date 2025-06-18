using SurveyHustler.Domain.Common;

namespace SurveyHustler.Domain.Entities
{
    public class Session : AuditableBaseEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public ICollection<Person> Persons { get; } = [];
        public ICollection<School> Schools { get; } = [];

        private Session(
            string name,
            string? description)
        {
            Name = name;
            Description = description;
        }

        private Session() { }

        public static Session Create(string name, string? description)
        {
            return new Session(name, description);
        }

        public void UpdateSession(string name, string? description)
        {
            Name = name;
            Description = description;
        }
    }
}
