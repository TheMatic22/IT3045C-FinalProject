using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class Members
    {
        [Key]

        public int MembersId { get; set; }
        public required string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public required string Program { get; set; }
        public required string Year { get; set; }

        public Members()
        {
        }

        public Members(int membersId, string fullName, DateTime dateOfBirth, string program, string year)
        {
            MembersId = membersId;
            FullName = fullName;
            DateOfBirth = dateOfBirth;
            Program = program;
            Year = year;
        }

    }
}
