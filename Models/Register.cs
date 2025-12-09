using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Banking_Management_System.Models
{
    public class Users
    {
        [Key]
        public int UserId { get; set; }                    
        public string UserName { get; set; }               
        public string Email { get; set; }                  
        public string PhoneNumber { get; set; }            
        public DateTime DateOfBirth { get; set; }          
        public string AadharOrPAN { get; set; }            
        public string Address { get; set; }               
        public string City { get; set; }                   
        public string State { get; set; }                  
        public string Pincode { get; set; }                
        public string AccountType { get; set; }            
        public string Password { get; set; }               
        [NotMapped]
        public string ConfirmPassword { get; set; }       
    }

}
