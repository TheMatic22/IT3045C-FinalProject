using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Api.Models
{
    public class Members
    {
        [Key]
        
        [Column(TypeName = "datetime")]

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
