using System.ComponentModel.DataAnnotations;

namespace Dialy_Dairy.Models {
    public class DiaryEntry {
        //[Key]
        public int Id { get; set; }
        // we can also write the error message from here 
        [Required(ErrorMessage ="This Field is mandatory")]
        // or we can validate the length of the title.
        //[StringLength(50 ,MinimumLength =3 , ErrorMessage ="Length is not valid")]
        public string Title { get; set; } 
        [Required]
        public string Content { get; set; }
        [Required]
        public DateTime CreatedOn { get; set; }
    }
}
