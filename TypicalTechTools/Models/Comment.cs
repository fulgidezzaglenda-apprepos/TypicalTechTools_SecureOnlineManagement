using System.ComponentModel.DataAnnotations;

namespace TypicalTechTools.Models
{
    public class Comment
    {

        public int CommentId { get; set; }

        //The annotations below within the [] brackets set rules for the data on each 
        //of these properties to outline what data is excepted or not. This will be
        //used in the views to control what the user can input into the forms. It
        //will also be checked by the server from within the controller to ensure the 
        //validation rules are met before allowing any data to be processed.
        [Display(Name = "Comment")]
        public string CommentText { get; set; }

        [Display(Name = "Product Id")]
        public int ProductId { get; set; }

        public string? CreatedSession { get; set; }

        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Return a CSV formatted string of the a comment object
        /// </summary>
        /// <returns></returns>
        public string ToCSVString()
        {
            return $"{CommentId},{CommentText},{ProductId}";
        }


        public virtual Product Product { get; set; }

    }
}
