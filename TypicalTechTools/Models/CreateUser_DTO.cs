namespace TypicalTechTools.Models
{
    //This is one way of inherating two other methods from the loginUserDTO
    //class to CreateUserDTO
    public class CreateUser_DTO : LoginUser_DTO 
    {
        public string PasswordConfirmation { get; set; }
    }
}
